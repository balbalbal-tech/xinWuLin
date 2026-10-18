namespace Jianxia2.Client.Networking.MobileBootstrap;

public static class MobileFemaleProfileLaunchOptions
{
    public const string Flag = "--mobile-female-map25-v1";
    public const string EquipmentFlag = "--mobile-female-equipment-map25-v1";
    public const string TwoPlayerFlag = "--mobile-two-female-equipment-map25-v1";
    public static bool Parse(string[] args, bool mobile, bool repeated)
    {
        var candidates=args.Where(x=>x.StartsWith("--mobile-female",StringComparison.Ordinal)||x.StartsWith("--mobile-two-female",StringComparison.Ordinal)).ToArray();
        if(candidates.Length==0)return false;
        bool equipment=candidates.Contains(EquipmentFlag),twoPlayer=candidates.Contains(TwoPlayerFlag);
        if(!mobile||!repeated||candidates.Length!=(twoPlayer?3:equipment?2:1)||twoPlayer&&(!equipment||candidates.Count(x=>x==TwoPlayerFlag)!=1)||candidates.Count(x=>x==Flag)!=1||
            equipment&&candidates.Count(x=>x==EquipmentFlag)!=1||
            candidates.Any(flag=>{int i=Array.IndexOf(args,flag);return i+1<args.Length&&!args[i+1].StartsWith("--",StringComparison.Ordinal);})||
            args.Any(x=>x.StartsWith("--mobile-",StringComparison.Ordinal)&&x!=Flag&&x!=EquipmentFlag&&x!=TwoPlayerFlag&&x!="--mobile-repeated-v1"))
            throw new InvalidDataException("mobile_female_profile_isolated_map25_required");
        return true;
    }
    public static bool TwoPlayer(string[] args,bool femaleEquipment)=>femaleEquipment&&args.Contains(TwoPlayerFlag,StringComparer.Ordinal);
    public static bool Equipment(string[] args,bool female)=>female&&args.Contains(EquipmentFlag,StringComparer.Ordinal);
}
