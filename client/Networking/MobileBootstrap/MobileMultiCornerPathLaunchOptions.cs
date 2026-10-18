namespace Jianxia2.Client.Networking.MobileBootstrap;

/// <summary>NEW opt-in policy. Wire47 remains the original point-list schema.</summary>
public static class MobileMultiCornerPathLaunchOptions
{
    public const string Flag="--mobile-multicorner-path";
    public static bool Parse(string[] args,bool mobileWorld,bool repeated)
    {
        var flags=args.Where(x=>x.StartsWith(Flag,StringComparison.Ordinal)).ToArray();
        if(flags.Length==0)return false;
        if(flags.Length!=1||flags[0]!=Flag)throw new InvalidDataException("mobile_multicorner_path_flag_invalid");
        int at=Array.IndexOf(args,Flag);
        bool enabled=at+1<args.Length?args[at+1] switch
        {"true"=>true,"false"=>false,_=>throw new InvalidDataException("mobile_multicorner_path_boolean_required")}
        :throw new InvalidDataException("mobile_multicorner_path_boolean_required");
        string[] excluded=["--mobile-one-path-v1","--mobile-owner-hp-fixture-v1","--mobile-ordinary-creature-v1","--mobile-crossmap-v1","--mobile-npc-walk-demo-v1","--mobile-two-player-v1","--mobile-two-player-crossmap-v1","--mobile-equipment-preview-v1","--mobile-equipment-crossmap-v1"];
        if(enabled&&(!mobileWorld||!repeated||args.Any(x=>excluded.Contains(x,StringComparer.Ordinal))))throw new InvalidDataException("mobile_multicorner_path_single_player_map25_required");
        return enabled;
    }
}
