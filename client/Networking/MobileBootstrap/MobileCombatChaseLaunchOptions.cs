namespace Jianxia2.Client.Networking.MobileBootstrap;
// NEW opt-in received-hit chase, independent of idle wandering and old retaliation.
public static class MobileCombatChaseLaunchOptions
{
    public const string Flag="--mobile-combat-chase";
    public static bool Parse(string[] arguments,bool mobileWorld,bool wander,bool retaliation)
    {
        var flags=arguments.Where(value=>value.StartsWith(Flag,StringComparison.Ordinal)).ToArray();
        if(flags.Length==0)return false;
        if(flags.Length!=1||flags[0]!=Flag)throw new InvalidDataException("mobile_combat_chase_flag_invalid");
        int index=Array.IndexOf(arguments,Flag);
        bool enabled=index+1<arguments.Length?arguments[index+1] switch
        {"true"=>true,"false"=>false,_=>throw new InvalidDataException("mobile_combat_chase_boolean_required")}
        :throw new InvalidDataException("mobile_combat_chase_boolean_required");
        if(enabled&&(!mobileWorld||!wander||!retaliation))throw new InvalidDataException("mobile_combat_chase_profile_conflict");
        return enabled;
    }
}
