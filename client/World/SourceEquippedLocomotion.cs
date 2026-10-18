namespace Jianxia2.Client.World;

// jian2Code AnimationComponent.EnterState: body*10000 + Item.Get3rdClass()*100 + state.
// Unity item3rdClass is NOT the GS itemCatalog detail or the model's handType.
internal static class SourceEquippedLocomotion
{
    internal readonly record struct Selection(int Index, string SourceClip, string FallbackAlias, string Diagnostic);
    internal static int ThirdClass(uint unityItem) => unityItem switch
    { 0 => 0, 1001 or 2171 => 4, 2249 => 3, 1010 or 2177 => 9, 1006 => 7, 1008 => 5, 1009 => 6, 1011 => 10, 1002 => 8, 1005 => 1, 1007 => 2, 1013 => 12, 1015 => 15, 1012 => 11, 1014 => 13, 1004 => 14, _ => -1 };
    internal static int Body(string model) => model switch
    {
        "res://assets/characters/player_unity_1011.gltf" => 1,
        "res://assets/characters/player_unity_10212.gltf" => 2,
        _ => 0
    };
    internal static Selection Select(int body, int thirdClass, bool running, bool walking = false)
    {
        int state = running ? (walking ? 2 : 3) : 0;
        int index = body * 10000 + thirdClass * 100 + state;
        string fallback = running ? "locomotion_run" : "locomotion_idle";
        string suffix = body == 1 ? "m1" : "w1";
        // Exact Body2 auto_basic_actions rows. In particular flute Run3 uses
        // b_walk_w1 and spirit-branch Walk2 uses d_move_w1: no filename inference.
        if (body == 2 && thirdClass is 11 or 13 or 14)
        {
            string clip = (thirdClass, state) switch
            {
                (11, 0) => "qin_stand2_w1", (11, 2 or 3) => "qin_walk_w1",
                (13, 0) => "d_stand2_w1", (13, 2) => "d_walk_w1", (13, 3) => "b_walk_w1",
                (14, 0) => "b_stand2_w1", (14, 2) => "d_move_w1", (14, 3) => "d_walk_w1",
                _ => throw new InvalidOperationException("female_weapon_action_contract")
            };
            return new(index, clip, fallback, $"source_basic_action:{index}:{clip}");
        }
        if (running && walking)
        {
            // Exact auto_basic_actions: admitted male classes and female empty-hand20002.
            // Walk2 is not Run3: d_move/c_move differ from d_walk/c_walk.
            string walk = (body, thirdClass) switch
            {
                (1, 0 or 1 or 2 or 12 or 15) => "z_move_m1",
                (2, 0) => "z_move_w1",
                (1, 3 or 4 or 10) => "d_move_m1",
                (1, 9) => "c_move_m1",
                (1, 7) => "q_move_m1",
                (1, 5) => "g_move_m1",
                (1, 6) => "gun_move_m1",
                (1, 8) => "s_move_m1",
                _ => throw new InvalidOperationException("source_walk_contract")
            };
            return new(index, walk, "locomotion_idle", $"source_basic_action:{index}:{walk}");
        }
        // Explicit finite export of the recovered auto_basic_actions rows.
        // Equipping alone never requests Battle_Stand(1) or Walk(2).
        string? group = (body, thirdClass) switch
        { (1 or 2, 0) => "k", (1, 1 or 2) => "k", (1 or 2, 3 or 4) => "d", (1, 9) => "c", (1, 7) => "q", (1, 5) => "g", (1, 6) => "gun", (1, 10) => "b", (1, 8) => "s", (1, 12) => "z", (1, 15) => "renxia", _ => null };
        if (group is null)
            return new(index, "", fallback, (body, thirdClass) == (2, 9)
                ? $"source_basic_action_empty:{index};new_fallback:{fallback}"
                : $"unverified_basic_action:{index};new_fallback:{fallback}");
        string source = group + (running ? "_walk_" : "_stand2_") + suffix;
        return new(index, source, fallback, $"source_basic_action:{index}:{source}");
    }
}
