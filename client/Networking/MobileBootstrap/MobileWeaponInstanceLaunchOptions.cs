namespace Jianxia2.Client.Networking.MobileBootstrap;
public static class MobileWeaponInstanceLaunchOptions
{
    public const string Flag="--mobile-weapon-instance";
    public static bool Parse(string[] arguments,bool weaponSupply)
    {
        var flags=arguments.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();if(flags.Length==0)return false;
        if(flags.Length!=1||flags[0]!=Flag)throw new InvalidDataException("mobile_weapon_instance_flag_invalid");
        int index=Array.IndexOf(arguments,Flag);
        bool enabled=index+1<arguments.Length?arguments[index+1] switch{"true"=>true,"false"=>false,_=>throw new InvalidDataException("mobile_weapon_instance_boolean_required")}:throw new InvalidDataException("mobile_weapon_instance_boolean_required");
        if(enabled&&!weaponSupply)throw new InvalidDataException("mobile_weapon_instance_requires_weapon_supply");
        return enabled;
    }
}
