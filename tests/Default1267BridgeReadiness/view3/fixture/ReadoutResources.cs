using Godot;
public partial class TrainingReadoutAgreementProbe
{
    private void RequireResources()
    {
        // Exact full resource closure, before creating any actual view. No fallback.
        var assets = new (string Path, long Bytes, string Sha)[]
        {
            ("res://assets/fonts/simhei.ttf", 9753388L, "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
            ("res://assets/ui/source/UI_BG_9edae7ec1a.png", 2741649L, "9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec"),
            ("res://assets/ui/source/simhei_aa4560dd8f.ttf", 9753388L, "aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8"),
            ("res://assets/ui/source/UI_Common_ad1d1c5a29.png", 140580L, "ad1d1c5a295a4ca98dc79ea9110f48e15374949edb34cdd8c5d113da79a5cbb4"),
            ("res://assets/ui/source/UI_Item_1_48766e6738.png", 5747703L, "48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0"),
            ("res://assets/ui/source/UI_Icon_0329f7e3ca.png", 2308429L, "0329f7e3ca3e45a7586e6105ede2308e1d1627cad6df9e97ae6bad7db72c26aa"),
            ("res://assets/ui/source/UTM CAFETA_98_04d2424978.ttf", 166836L, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
            ("res://assets/ui/source/UTM CAFETA_73_04d2424978.ttf", 166836L, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
            ("res://assets/ui/source/LegacyRoleBagForm.json", 657315L, "ba11b856835d336ea154c713ab1ec99b2457acc345dc4f0beb4282e2d909f5ce"),
            ("res://assets/ui/source/beibaogezi_bg001_fbad40f8eb.png", 104063L, "fbad40f8eb2294f2ce9fb2d01bae030f6c183d26e89b76c2339b7315b0e12dbc"),
            ("res://assets/ui/source/UI_Button_f88be553bf.png", 427602L, "f88be553bf1d7ea72a38559e8f26c27bba15bc17a3c28da92e579f8c9d25cc5e"),
            ("res://assets/ui/source/UI_BG_1_389440ff29.png", 209472L, "389440ff29add23342494cb3dddca0d53343b608327def6a1c40bb89e4707d89"),
            ("res://assets/ui/source/form_tbg_33bc8db3e7.png", 40457L, "33bc8db3e7bffd0d02ba88c4bc84e936ad5b8676031b42e3817f3669e86ac58d"),
            ("res://assets/ui/source/UI_Item_d6c2b728b1.png", 4680734L, "d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3"),
            ("res://assets/ui/source/LegacyItemTips.json", 94625L, "f6d720ac0279dac434599090fa335b825348c487184c3d0f58e9cc9b7ccc67ce"),
            ("res://assets/ui/source/UTM CAFETA_107_04d2424978.ttf", 166836L, "04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8"),
        };
        foreach (var asset in assets)
        {
            using var file = Godot.FileAccess.Open(asset.Path, Godot.FileAccess.ModeFlags.Read);
            Need(file is not null && file.GetLength() == (ulong)asset.Bytes, "resource_length:" + asset.Path);
            byte[] bytes = file!.GetBuffer(asset.Bytes);
            Need(bytes.LongLength == asset.Bytes && file.GetLength() == (ulong)asset.Bytes &&
                Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(bytes)).ToLowerInvariant() == asset.Sha,
                "resource_sha256:" + asset.Path);
        }
    }
}
