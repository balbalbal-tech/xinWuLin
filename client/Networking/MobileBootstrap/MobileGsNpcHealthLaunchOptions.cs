namespace Jianxia2.Client.Networking.MobileBootstrap;
public static class MobileGsNpcHealthLaunchOptions
{
    public const string Flag="--mobile-gs-npc-health-v2";
    public static bool Parse(string[] args,bool mobileWorld,bool basicAttack)
    {
        var flags=args.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();
        if(flags.Length==0)return false;
        int index=Array.IndexOf(args,Flag);
        if(flags.Length!=1||flags[0]!=Flag||index<0||index+1>=args.Length)throw new InvalidDataException("mobile_gs_npc_health_flag");
        bool enabled=args[index+1] switch{"true"=>true,"false"=>false,_=>throw new InvalidDataException("mobile_gs_npc_health_boolean")};
        if(enabled&&(!mobileWorld||!basicAttack))throw new InvalidDataException("mobile_gs_npc_health_requires_basic_path");
        return enabled;
    }
}
