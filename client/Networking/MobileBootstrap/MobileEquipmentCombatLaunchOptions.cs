namespace Jianxia2.Client.Networking.MobileBootstrap;
public static class MobileEquipmentCombatLaunchOptions
{
    public const string Flag="--mobile-equipment-combat";
    public const string Policy="new-mobile-equipment-combat-five10-gs35-v1";
    public static bool Parse(string[] arguments,bool weaponInstance,bool practice)
    {
        var flags=arguments.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();if(flags.Length==0)return false;
        if(flags.Length!=1||flags[0]!=Flag)throw new InvalidDataException("mobile_equipment_combat_flag_invalid");
        int index=Array.IndexOf(arguments,Flag);
        bool enabled=index+1<arguments.Length?arguments[index+1] switch{"true"=>true,"false"=>false,_=>throw new InvalidDataException("mobile_equipment_combat_boolean_required")}:throw new InvalidDataException("mobile_equipment_combat_boolean_required");
        if(enabled&&(!weaponInstance||!practice))throw new InvalidDataException("mobile_equipment_combat_requires_weapon_instance_practice");
        // Basic's separate profile still owns fixed100 inputs. Reject before any connection.
        if(enabled&&arguments.Select((x,i)=>(x,i)).Any(p=>p.x=="--mobile-combat-basic-attack"&&p.i+1<arguments.Length&&arguments[p.i+1]=="true"))
            throw new InvalidDataException("mobile_equipment_combat_basic_attack_incompatible");
        return enabled;
    }
}
