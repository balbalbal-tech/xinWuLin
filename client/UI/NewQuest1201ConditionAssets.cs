namespace Jianxia2.Client.UI;

// Bounded local presentation assets; no historical fixed length or digest admission.
public static class NewQuest1201ConditionAssets
{
    private static readonly string[] Resources=[
        "res://assets/ui/source/LegacyDialogueForm.json",
        "res://assets/ui/source/NPCduihua_bg02_f7a14d2dce.png",
        "res://assets/ui/source/UI_BG_2_75b384c0e0.png",
        "res://assets/ui/source/UTM CAFETA_115_04d2424978.ttf",
        "res://assets/ui/source/simhei_aa4560dd8f.ttf",
    ];
    public static void Ensure()=>SourceUiResourceAssets.Ensure(Resources);
}
