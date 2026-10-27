namespace Jianxia2.Client.UI;

// Bounded local presentation assets; no historical fixed length or digest admission.
public static class NewManualLevelAssets
{
    private static readonly string[] Resources=[
        "res://assets/ui/source/LegacyManuallevelupForm.json",
        "res://assets/ui/source/UI_BG_1_389440ff29.png",
        "res://assets/ui/source/UI_Button_f88be553bf.png",
        "res://assets/ui/source/UTM CAFETA_97_04d2424978.ttf",
        "res://assets/ui/source/simhei_aa4560dd8f.ttf",
    ];
    public static void Ensure()=>SourceUiResourceAssets.Ensure(Resources);
}
