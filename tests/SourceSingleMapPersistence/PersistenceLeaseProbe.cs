using System.Runtime.InteropServices;
internal static class PersistenceLeaseProbe
{
    [DllImport("libc",EntryPoint="flock",SetLastError=true)] private static extern int Flock(int fd,int operation);
    internal static int Run(string path,bool expectedBusy)
    {
        bool busy=false;
        try
        {
            using var file=new FileStream(path,FileMode.Open,FileAccess.ReadWrite,FileShare.Read|FileShare.Delete);
            if(OperatingSystem.IsLinux())busy=Flock(file.SafeFileHandle.DangerousGetHandle().ToInt32(),6)!=0;
            else if(!OperatingSystem.IsWindows())throw new PlatformNotSupportedException();
        }
        catch(IOException){busy=true;}
        Console.WriteLine(busy?"probe_lease_busy":"probe_lease_available");return busy==expectedBusy?0:1;
    }
}
