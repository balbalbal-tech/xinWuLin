namespace Jianxia2.Client.Networking.MobileBootstrap;
public static class MobileWeaponSupplyLaunchOptions
{
    public const string Flag="--mobile-weapon-supply";
    public static bool Parse(string[] arguments,bool ironSpear)
    {
        var flags=arguments.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();if(flags.Length==0)return false;
        if(flags.Length!=1||flags[0]!=Flag)throw new InvalidDataException("mobile_weapon_supply_flag_invalid");
        int index=Array.IndexOf(arguments,Flag);
        bool enabled=index+1<arguments.Length?arguments[index+1] switch{"true"=>true,"false"=>false,_=>throw new InvalidDataException("mobile_weapon_supply_boolean_required")}:throw new InvalidDataException("mobile_weapon_supply_boolean_required");
        if(enabled&&!ironSpear)throw new InvalidDataException("mobile_weapon_supply_requires_iron_spear");
        return enabled;
    }
}
