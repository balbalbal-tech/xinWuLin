using System.ComponentModel;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
namespace Jianxia2.Tools.EquipmentCandidates;

internal static class LinuxSafeFiles
{
    private const int ReadOnly=0, ReadWrite=2, NonBlock=0x800, DirectoryFlag=0x10000, NoFollow=0x20000, CloseOnExec=0x80000, TmpFile=0x410000;
    private const int AtEmptyPath=0x1000, AtSymlinkNoFollow=0x100, AtSymlinkFollow=0x400;
    internal static void RequireLinux(){if(!OperatingSystem.IsLinux())throw new PlatformNotSupportedException("equipment_candidates_linux_only");}
    private static IOException Error(string operation)=>new(operation+":"+Marshal.GetLastPInvokeError(),new Win32Exception(Marshal.GetLastPInvokeError()));
    [DllImport("libc",SetLastError=true,EntryPoint="open")] private static extern int Open(string path,int flags);
    [DllImport("libc",SetLastError=true,EntryPoint="openat")] private static extern int OpenAt(SafeFileHandle directory,string path,int flags,uint mode);
    [DllImport("libc",SetLastError=true,EntryPoint="statx")] private static extern int Statx(SafeFileHandle file,string path,int flags,uint mask,[Out] byte[] stat);
    [DllImport("libc",SetLastError=true,EntryPoint="linkat")] private static extern int LinkAt(SafeFileHandle oldDirectory,string oldPath,SafeFileHandle newDirectory,string newPath,int flags);
    [DllImport("libc",SetLastError=true,EntryPoint="linkat")] private static extern int LinkProc(int oldDirectory,string oldPath,SafeFileHandle newDirectory,string newPath,int flags);
    private static SafeFileHandle Handle(int fd,string operation){if(fd<0)throw Error(operation);return new((IntPtr)fd,true);}
    private static string[] Components(string path)
    {
        if(string.IsNullOrEmpty(path)||path[0]!='/'||path.Contains('\0'))throw new ArgumentException("absolute_canonical_path_required");
        if(path=="/")return [];
        var parts=path.Split('/').Skip(1).ToArray();
        if(parts.Any(p=>p is "" or "." or ".."))throw new ArgumentException("absolute_canonical_path_required");
        return parts;
    }
    private static SafeFileHandle OpenDirectory(string path)
    {
        RequireLinux();var parts=Components(path);var current=Handle(Open("/",ReadOnly|DirectoryFlag|NoFollow|CloseOnExec),"open_root");
        try
        {
            foreach(string part in parts)
            {
                var next=Handle(OpenAt(current,part,ReadOnly|DirectoryFlag|NoFollow|CloseOnExec,0),"open_directory_nofollow");
                current.Dispose();current=next;
            }
            return current;
        }
        catch{current.Dispose();throw;}
    }
    private static (string Parent,string Name) Split(string path)
    {
        var parts=Components(path);if(parts.Length==0)throw new ArgumentException("file_path_required");
        return(parts.Length==1?"/":"/"+string.Join('/',parts[..^1]),parts[^1]);
    }
    private static void RequireRegular(SafeFileHandle handle)
    {
        // Linux statx has an architecture-independent 256-byte ABI; stx_mode is offset28.
        var stat=new byte[256];if(Statx(handle,"",AtEmptyPath|AtSymlinkNoFollow,1,stat)!=0)throw Error("statx_required");
        if((BitConverter.ToUInt16(stat,28)&0xf000)!=0x8000)throw new IOException("regular_file_required");
    }
    internal static byte[] Read(string path,int maximum)
    {
        RequireLinux();var split=Split(path);using var parent=OpenDirectory(split.Parent);
        using var handle=Handle(OpenAt(parent,split.Name,ReadOnly|NonBlock|NoFollow|CloseOnExec,0),"open_file_nofollow");
        RequireRegular(handle);using var stream=new FileStream(handle,FileAccess.Read);
        return ReadBounded(stream,maximum);
    }
    internal static byte[] ReadBounded(Stream stream,int maximum)
    {
        // Exactly ONE observed length. A later growth cannot enlarge this allocation.
        long length=stream.Length;
        if(length<1||length>maximum)throw new InvalidDataException("file_length_budget");
        var bytes=new byte[checked((int)length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("file_changed_after_length_snapshot");
        return bytes;
    }
    internal static void WriteNew(string path,byte[] bytes)
    {
        RequireLinux();if(bytes.Length is <1 or >1048576)throw new InvalidDataException("output_length_budget");
        var split=Split(path);using var parent=OpenDirectory(split.Parent);
        // Unnamed inode: any failure closes it. Never unlink a user-controlled name.
        using var temporary=Handle(OpenAt(parent,".",ReadWrite|TmpFile|CloseOnExec,0x180),"anonymous_temporary_file_required");
        RequireRegular(temporary);
        using var stream=new FileStream(temporary,FileAccess.ReadWrite);stream.Write(bytes);stream.Flush(true);
        if(LinkAt(temporary,"",parent,split.Name,AtEmptyPath)==0)return;
        int error=Marshal.GetLastPInvokeError();
        if(error is not(1 or 2))throw new IOException("atomic_publish_nooverwrite:"+error);
        // Unprivileged AT_EMPTY_PATH fallback: only our still-open kernel FD, never an input symlink.
        string proc="/proc/self/fd/"+temporary.DangerousGetHandle().ToInt64().ToString(System.Globalization.CultureInfo.InvariantCulture);
        if(LinkProc(-100,proc,parent,split.Name,AtSymlinkFollow)!=0)throw Error("atomic_publish_nooverwrite");
    }
}
