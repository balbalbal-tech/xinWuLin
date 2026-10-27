using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;

namespace XinWuLin.NewQuest1201.Persistence.Durability;

/// <summary>OS-specific publication primitives, not a power-loss or hostile-directory security guarantee.</summary>
public static class QuestStoreDurability
{
    public const string LinuxContractId = "Linux-dir-fsync-v1";
    public const string WindowsContractId = "Windows-NTFS-process-crash-v1";
    internal const uint WindowsMoveFlags = 0x8; // WRITE_THROUGH only: never REPLACE_EXISTING/COPY_ALLOWED.
    private const UnixFileMode PrivateDirectory = UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute;
    private const UnixFileMode PrivateFile = UnixFileMode.UserRead | UnixFileMode.UserWrite;

    public static string ContractId => OperatingSystem.IsLinux() ? LinuxContractId :
        OperatingSystem.IsWindows() ? WindowsContractId : throw Unsupported();

    /// <summary>Accept an absolute, non-root directory on the actual supported OS. Does not create it.</summary>
    public static void EnsureSupportedRoot(string root)
    {
        _ = ContractId;
        string full = CheckedPath(root, directory: true);
        if (full == Path.GetPathRoot(full)) throw Invalid("filesystem_root_forbidden");
    }

    /// <summary>Create a root, preserving parent ACLs/modes. Fresh/empty is the store's responsibility.</summary>
    public static void PrepareNewDirectory(string root)
    {
        EnsureSupportedRoot(root);
        root = Path.GetFullPath(root);
        if (OperatingSystem.IsLinux())
        {
            Directory.CreateDirectory(root, PrivateDirectory);
            File.SetUnixFileMode(root, PrivateDirectory);
        }
        else if (OperatingSystem.IsWindows()) Directory.CreateDirectory(root); // default inherited ACL
        else throw Unsupported();
        EnsureSupportedRoot(root);
    }

    /// <summary>Only immutable creation, read-only recovery and the exclusive lease modes are supported.</summary>
    public static FileStream OpenFile(string path, FileMode mode, FileAccess access, FileShare share, FileOptions options = FileOptions.None)
    {
        _ = ContractId;
        string full = CheckedPath(path, directory: false);
        bool allowed = mode == FileMode.CreateNew && access == FileAccess.Write && share == FileShare.None ||
                       mode == FileMode.OpenOrCreate && access == FileAccess.ReadWrite && share == FileShare.None ||
                       mode == FileMode.Open && access == FileAccess.Read && (share == FileShare.Read || share == FileShare.None);
        if (!allowed || (options & ~(FileOptions.WriteThrough | FileOptions.SequentialScan)) != 0)
            throw Invalid("unsafe_file_open_contract");
        var config = new FileStreamOptions { Mode = mode, Access = access, Share = share, Options = options };
        if (OperatingSystem.IsLinux() && mode != FileMode.Open) config.UnixCreateMode = PrivateFile;
        return new FileStream(full, config);
    }

    /// <summary>Linux: real fsync of directory. Windows: deliberately no directory flush/power-loss claim.</summary>
    public static void SyncDirectory(string path)
    {
        _ = ContractId;
        string full = CheckedPath(path, directory: true);
        if (!Directory.Exists(full)) throw new DirectoryNotFoundException("quest_durability_sync_missing_directory");
        if (OperatingSystem.IsWindows()) return; // Windows-NTFS-process-crash-v1 only.
        if (!OperatingSystem.IsLinux()) throw Unsupported();
        // Linux constants: O_RDONLY(0) | O_DIRECTORY | O_NOFOLLOW | O_CLOEXEC.
        int fd = LinuxNative.open(full, 0x10000 | 0x20000 | 0x80000);
        if (fd < 0) throw NativeFailure("open_directory", Marshal.GetLastPInvokeError());
        try { if (LinuxNative.fsync(fd) != 0) throw NativeFailure("directory_fsync", Marshal.GetLastPInvokeError()); }
        finally { LinuxNative.close(fd); }
    }

    /// <summary>Publish a regular file within the exact same directory, never overwrite an existing name.</summary>
    public static void MoveNoReplace(string src, string dst)
    {
        _ = ContractId;
        string source = CheckedPath(src, directory: false), destination = CheckedPath(dst, directory: false);
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!string.Equals(Path.GetDirectoryName(source), Path.GetDirectoryName(destination), comparison))
            throw Invalid("same_directory_publication_required");
        if (string.Equals(source, destination, comparison)) throw Invalid("distinct_publication_paths_required");
        if (!File.Exists(source)) throw new FileNotFoundException("quest_durability_source_missing", source);
        if (OperatingSystem.IsWindows())
        {
            if (!WindowsNative.MoveFileExW(source, destination, WindowsMoveFlags))
                throw NativeFailure("MoveFileExW", Marshal.GetLastPInvokeError());
        }
        else if (OperatingSystem.IsLinux()) File.Move(source, destination, overwrite: false);
        else throw Unsupported();
    }

    private static string CheckedPath(string path, bool directory)
    {
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path)) throw Invalid("absolute_path_required");
        if (OperatingSystem.IsWindows()) ValidateWindowsLexicalPath(path);
        string full = Path.GetFullPath(path);
        // Reject mapped network/non-NTFS drives before any child/ancestor attribute I/O.
        if (OperatingSystem.IsWindows()) EnsureWindowsVolume(full);
        for (string? p = full; p is not null; p = Path.GetDirectoryName(p))
        {
            FileAttributes? attributes = ExistingAttributes(p);
            if (attributes is null) continue;
            if ((attributes.Value & FileAttributes.ReparsePoint) != 0) throw Invalid("reparse_or_symlink_forbidden");
            if ((p != full || directory) && (attributes.Value & FileAttributes.Directory) == 0) throw Invalid("directory_required");
            if (p == full && !directory && (attributes.Value & FileAttributes.Directory) != 0) throw Invalid("regular_file_required");
        }
        return full;
    }

    private static FileAttributes? ExistingAttributes(string path)
    {
        try { return File.GetAttributes(path); }
        catch (FileNotFoundException) { return null; }
        catch (DirectoryNotFoundException) { return null; }
        // Unauthorized, malformed, or unexpected I/O errors must fail closed.
    }

    // Pure lexical guard is independently tested on Linux. It does not pretend to inspect Windows.
    internal static void ValidateWindowsLexicalPath(string path)
    {
        if (string.IsNullOrEmpty(path) || path.Length < 3 || path.Length >= 260 ||
            !char.IsAsciiLetter(path[0]) || path[1] != ':' || path[2] != '\\' ||
            path.Any(c => c < 32 || c is '/' or '<' or '>' or '"' or '|' or '?' or '*') || path.IndexOf(':', 2) >= 0)
            throw Invalid("windows_canonical_drive_path_required");
        if (path.Length == 3) return; // Volume root is allowed for parent sync, not as save root.
        foreach (string component in path[3..].Split('\\'))
        {
            if (component.Length == 0 || component is "." or ".." || component.EndsWith('.') || component.EndsWith(' '))
                throw Invalid("windows_canonical_component_required");
            string stem = component.Split('.')[0].ToUpperInvariant();
            if (stem is "CON" or "PRN" or "AUX" or "NUL" ||
                stem.Length == 4 && (stem.StartsWith("COM", StringComparison.Ordinal) || stem.StartsWith("LPT", StringComparison.Ordinal)) &&
                (stem[3] is >= '1' and <= '9' or '¹' or '²' or '³'))
                throw Invalid("windows_reserved_component");
        }
    }

    private static void EnsureWindowsVolume(string full)
    {
        if (!OperatingSystem.IsWindows()) throw Unsupported();
        string volume = Path.GetPathRoot(full) ?? throw Invalid("windows_volume_required");
        if (WindowsNative.GetDriveTypeW(volume) != 3) throw Invalid("windows_local_fixed_drive_required");
        var fs = new StringBuilder(32);
        if (!WindowsNative.GetVolumeInformationW(volume, null, 0, out _, out _, out _, fs, fs.Capacity))
            throw NativeFailure("GetVolumeInformationW", Marshal.GetLastPInvokeError());
        if (!string.Equals(fs.ToString(), "NTFS", StringComparison.OrdinalIgnoreCase)) throw Invalid("windows_ntfs_required");
    }

    private static InvalidDataException Invalid(string reason) => new("quest_durability_" + reason);
    private static PlatformNotSupportedException Unsupported() => new("quest_durability_linux_or_local_windows_ntfs_only");
    private static IOException NativeFailure(string operation, int error) => new("quest_durability_" + operation + "_failed native_error=" + error, new Win32Exception(error));

    private static class LinuxNative
    {
        [DllImport("libc", SetLastError = true)] internal static extern int open(string path, int flags);
        [DllImport("libc", SetLastError = true)] internal static extern int fsync(int fd);
        [DllImport("libc", SetLastError = true)] internal static extern int close(int fd);
    }
    private static class WindowsNative
    {
        [DllImport("kernel32.dll", EntryPoint = "MoveFileExW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)] internal static extern bool MoveFileExW(string source, string destination, uint flags);
        [DllImport("kernel32.dll", EntryPoint = "GetDriveTypeW", CharSet = CharSet.Unicode, ExactSpelling = true)]
        internal static extern uint GetDriveTypeW(string rootPathName);
        [DllImport("kernel32.dll", EntryPoint = "GetVolumeInformationW", CharSet = CharSet.Unicode, ExactSpelling = true, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)] internal static extern bool GetVolumeInformationW(string rootPathName, StringBuilder? volumeNameBuffer,
            int volumeNameSize, out uint volumeSerialNumber, out uint maximumComponentLength, out uint fileSystemFlags,
            StringBuilder fileSystemNameBuffer, int fileSystemNameSize);
    }
}
