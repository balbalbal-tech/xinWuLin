namespace Jianxia2.Client.UI;

// Bounded local presentation assets; no historical fixed length or digest admission.
public static class NewQuest1202Assets
{
    private static readonly string[] Resources=[
        "res://assets/ui/source/LegacyTaskForm.json",
        "res://assets/ui/source/UI_BG_9edae7ec1a.png",
        "res://assets/ui/source/UI_Button_f88be553bf.png",
        "res://assets/ui/source/UI_Item_d6c2b728b1.png",
        "res://assets/ui/source/UTM CAFETA_63_04d2424978.ttf",
        "res://assets/ui/source/simhei_aa4560dd8f.ttf",
    ];
    public static void Ensure()=>SourceUiResourceAssets.Ensure(Resources);
}
