using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public static class MobileFixedShopPreviewLaunchOptions
{
    public const string ModeFlag="--mobile-shop-preview-mode",ContractFlag="--mobile-shop-preview-contract",PinFlag="--mobile-shop-preview-pin";
    public const string ExplicitMode="same-version-read-only-v1";
    internal static bool IsFlag(string value)=>value is ModeFlag or ContractFlag or PinFlag;
    public static MobileFixedShopPreviewConfiguration? Parse(string[] args,SourceFixedClientConfiguration? fixedConfiguration)
    {
        string? Read(string flag)
        {
            var found=args.Select((value,index)=>(value,index)).Where(x=>x.value.StartsWith(flag,StringComparison.Ordinal)).ToArray();
            if(found.Length==0)return null;
            if(found.Length!=1||found[0].value!=flag||found[0].index+1>=args.Length||args[found[0].index+1].StartsWith("--",StringComparison.Ordinal))
                throw new InvalidDataException("fixed_preview_launch_flag");
            return args[found[0].index+1];
        }
        var mode=Read(ModeFlag);var path=Read(ContractFlag);var pin=Read(PinFlag);
        if(mode is null&&path is null&&pin is null)return null;
        if(mode!=ExplicitMode||fixedConfiguration is null||path is null||pin is null||!Path.IsPathFullyQualified(path))
            throw new InvalidDataException("fixed_preview_explicit_same_version_required");
        try
        {
            using var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
            if(input.Length is <1 or >SourceFixedShopPreviewWire.MaximumPayloadBytes)throw new InvalidDataException("fixed_preview_file_budget");
            var bytes=new byte[checked((int)input.Length)];input.ReadExactly(bytes);
            return new(bytes,pin,fixedConfiguration.Identity);
        }
        catch(Exception error) when(error is IOException or UnauthorizedAccessException)
        {throw new InvalidDataException("fixed_preview_file_unavailable",error);}
    }
}
