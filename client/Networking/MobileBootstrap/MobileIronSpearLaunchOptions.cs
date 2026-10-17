namespace Jianxia2.Client.Networking.MobileBootstrap;
public static class MobileIronSpearLaunchOptions
{
    public const string Flag="--mobile-iron-spear";
    public static bool Parse(string[] arguments,bool mobileWorld,bool equipmentCrossMap,bool starter261,bool practice)
    {
        var flags=arguments.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();if(flags.Length==0)return false;
        if(flags.Length!=1||flags[0]!=Flag)throw new InvalidDataException("mobile_iron_spear_flag_invalid");
        int index=Array.IndexOf(arguments,Flag);
        bool enabled=index+1<arguments.Length?arguments[index+1] switch{"true"=>true,"false"=>false,_=>throw new InvalidDataException("mobile_iron_spear_boolean_required")}:throw new InvalidDataException("mobile_iron_spear_boolean_required");
        if(enabled&&(!mobileWorld||!equipmentCrossMap||!starter261||!practice))throw new InvalidDataException("mobile_iron_spear_profile_conflict");
        return enabled;
    }
}
