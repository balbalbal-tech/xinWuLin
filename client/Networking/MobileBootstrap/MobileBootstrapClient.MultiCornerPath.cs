using Jianxia2.Shared;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableMultiCornerPath { get; }
    private bool _multiCornerPathAccepted;
    public bool MultiCornerPathAccepted => EnableMultiCornerPath && _multiCornerPathAccepted;
    private Versioned PrepareMultiCornerPathAuthentication(ushort opcode,Versioned value)
    {
        if(opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if(a.MultiCornerPath&&!EnableMultiCornerPath)throw new InvalidOperationException("mobile_multicorner_path_not_enabled");
            _multiCornerPathAccepted=false;
            return a with {MultiCornerPath=EnableMultiCornerPath};
        }
        if(opcode==Op.AuthResume && value is ResumeRequest r)
        {
            if(r.MultiCornerPath&&!EnableMultiCornerPath)throw new InvalidOperationException("mobile_multicorner_path_not_enabled");
            _multiCornerPathAccepted=false;
            return r with {MultiCornerPath=EnableMultiCornerPath};
        }
        return value;
    }
}
