using Godot;
namespace Jianxia2.Client.UI;

/// <summary>Unmodified original UI atlas; Unity bottom-origin rectangles mapped to Godot top-origin.</summary>
public static class SourceIcons
{
    private static Texture2D? _atlas;
    private readonly record struct NativeIconDescriptor(string TexturePath, Rect2 Region, Rect2 Margin);
    private static Dictionary<string, NativeIconDescriptor>? _nativeDescriptors;
    private static readonly Dictionary<string, Texture2D> NativeTextures = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, Texture2D> NativeIcons = new(StringComparer.Ordinal);

    private static Dictionary<string, NativeIconDescriptor> LoadNativeDescriptors()
    {
        if (_nativeDescriptors is not null) return _nativeDescriptors;
        // Publish only a complete index. A failed read/parse may be retried next time.
        // Preserve the original item -> skill -> career override order.
        var descriptors = new Dictionary<string, NativeIconDescriptor>(StringComparer.Ordinal);
        foreach (string path in new[] { "res://assets/ui/source/runtime-item-icons.json", "res://assets/ui/source/runtime-skill-ui.json", "res://assets/ui/source/runtime-career-icons.json" })
        {
            if (!Godot.FileAccess.FileExists(path)) continue;
            using var data = System.Text.Json.JsonDocument.Parse(Godot.FileAccess.GetFileAsString(path));
            foreach (var icon in data.RootElement.GetProperty("icons").EnumerateObject())
            {
                string file = icon.Value.GetProperty("texture").GetString()!;
                if (!file.StartsWith("res://assets/ui/source/", StringComparison.Ordinal) || !file.EndsWith(".png", StringComparison.Ordinal)) continue;
                var r = icon.Value.GetProperty("rect");
                var p = icon.Value.GetProperty("padding");
                descriptors[icon.Name] = new NativeIconDescriptor(file,
                    new Rect2(r[0].GetSingle(), r[1].GetSingle(), r[2].GetSingle(), r[3].GetSingle()),
                    new Rect2(p[0].GetSingle(), p[1].GetSingle(), p[0].GetSingle() + p[2].GetSingle(), p[1].GetSingle() + p[3].GetSingle()));
            }
        }
        _nativeDescriptors = descriptors;
        return descriptors;
    }

    private static Texture2D LoadNativeTexture(string file)
    {
        if (NativeTextures.TryGetValue(file, out var cached)) return cached;
        Texture2D? texture;
        if (ResourceLoader.Exists(file)) texture = GD.Load<Texture2D>(file);
        else
        {
            if (!Godot.FileAccess.FileExists(file))
                throw new System.IO.InvalidDataException($"Source icon atlas is missing: {file}");
            using var image = Image.LoadFromFile(ProjectSettings.GlobalizePath(file));
            if (image is null || image.IsEmpty())
                throw new System.IO.InvalidDataException($"Source icon atlas cannot be decoded: {file}");
            texture = ImageTexture.CreateFromImage(image);
        }
        if (texture is null || texture.GetWidth() <= 0 || texture.GetHeight() <= 0)
            throw new System.IO.InvalidDataException($"Source icon atlas is invalid: {file}");
        // Never cache a failed load: correcting the resource allows a later retry.
        NativeTextures[file] = texture;
        return texture;
    }
    private static readonly Dictionary<string, Rect2> Regions=new()
    {
        ["80_80"]=new(2,669,80,80),
        ["Buff_01"]=new(1711,460,44,52),
        ["icon_0000"]=new(106,789,60,76),
        ["icon_0002"]=new(2,403,106,100),
        ["icon_0003"]=new(110,647,72,70),
        ["icon_0004"]=new(1004,390,70,56),
        ["icon_0005"]=new(1391,336,54,70),
        ["icon_0006"]=new(417,509,74,60),
        ["icon_0007"]=new(900,282,76,50),
        ["icon_0008"]=new(1005,340,72,48),
        ["icon_0009"]=new(1883,104,62,74),
        ["icon_0010"]=new(1517,390,58,60),
        ["icon_0011"]=new(1281,104,84,84),
        ["icon_0012"]=new(1195,104,84,84),
        ["icon_0013"]=new(1109,104,84,84),
        ["icon_0014"]=new(1023,104,84,84),
        ["icon_0015"]=new(336,273,84,84),
        ["icon_0016"]=new(336,187,84,84),
        ["icon_0017"]=new(435,153,84,84),
        ["icon_0018"]=new(1261,270,70,70),
        ["icon_0019"]=new(743,406,70,70),
        ["icon_0020"]=new(1005,274,78,64),
        ["icon_0021"]=new(940,585,48,46),
        ["icon_0022"]=new(759,350,55,54),
        ["icon_0023"]=new(1259,342,53,50),
        ["icon_0024"]=new(1519,270,60,58),
        ["icon_0025"]=new(1519,330,59,58),
        ["icon_0026"]=new(657,176,24,24),
        ["icon_0027"]=new(573,598,64,64),
        ["icon_0028"]=new(221,715,64,64),
        ["icon_0029"]=new(334,682,64,64),
        ["icon_0030"]=new(408,645,64,64),
        ["icon_0031"]=new(482,586,64,64),
        ["icon_0032"]=new(657,123,25,25),
        ["icon_0033"]=new(1004,448,52,53),
        ["icon_0034"]=new(1104,408,52,53),
        ["icon_0035"]=new(400,711,62,63),
        ["icon_0036"]=new(474,652,62,63),
        ["icon_0037"]=new(2031,330,12,12),
        ["icon_0038"]=new(2033,278,12,12),
        ["icon_0039"]=new(2033,264,12,12),
        ["icon_0040"]=new(2033,250,12,12),
        ["icon_0041"]=new(2033,236,12,12),
        ["icon_0042"]=new(2033,222,12,12),
        ["icon_0043"]=new(193,611,26,30),
        ["icon_0044"]=new(1333,336,56,58),
        ["icon_0045"]=new(1883,180,62,64),
        ["icon_0046"]=new(970,394,28,28),
        ["icon_0047"]=new(76,769,28,28),
        ["icon_0048"]=new(786,212,28,28),
        ["icon_0049"]=new(1627,508,36,36),
        ["icon_0050"]=new(354,2,174,62),
        ["icon_0051"]=new(178,2,174,62),
        ["icon_0052"]=new(2,2,174,62),
        ["icon_0053"]=new(1395,270,60,64),
        ["icon_0054"]=new(1333,270,60,64),
        ["icon_0055"]=new(2,885,60,64),
        ["icon_0056"]=new(110,565,81,80),
        ["icon_0057"]=new(2,587,81,80),
        ["icon_0058"]=new(334,443,81,81),
        ["icon_0059"]=new(2,505,81,80),
        ["icon_0060"]=new(110,483,81,80),
        ["icon_0061"]=new(222,477,81,80),
        ["icon_0062"]=new(64,823,38,42),
        ["icon_0063"]=new(1043,566,48,30),
        ["icon_0064"]=new(1800,354,46,30),
        ["icon_0065"]=new(1545,567,36,34),
        ["icon_0066"]=new(306,431,26,36),
        ["icon_0067"]=new(306,393,26,36),
        ["icon_0068"]=new(64,867,60,64),
        ["icon_0069"]=new(1447,400,54,50),
        ["icon_0092"]=new(1845,2,100,100),
        ["icon_0093"]=new(1743,2,100,100),
        ["icon_0094"]=new(422,239,98,100),
        ["icon_0095"]=new(578,527,69,69),
        ["icon_0096"]=new(727,526,68,69),
        ["icon_0097"]=new(305,501,27,37),
        ["icon_0098"]=new(786,170,28,40),
        ["icon_0099"]=new(295,572,37,37),
        ["icon_0102"]=new(1176,386,52,58),
        ["icon_0104"]=new(1803,500,44,44),
        ["icon_0105"]=new(1104,350,70,56),
        ["icon_bangHui"]=new(224,291,108,100),
        ["icon_bangpai"]=new(900,249,7,7),
        ["icon_bangZhuZhiYing"]=new(221,559,72,80),
        ["icon_bingpo"]=new(786,138,30,30),
        ["icon_biWuDaHui"]=new(226,187,108,102),
        ["icon_chaoZhiGou"]=new(502,504,74,80),
        ["icon_chongZhiHuoDong_1"]=new(655,483,70,46),
        ["icon_chongZhiHuoDong_2"]=new(815,490,70,46),
        ["icon_chongZhiHuoDong_3"]=new(887,459,70,46),
        ["icon_chongZhiHuoDong_4"]=new(743,478,70,46),
        ["icon_chongZhiHuoDong_5"]=new(815,442,70,46),
        ["icon_chongZhiHuoDong_6"]=new(893,411,70,46),
        ["icon_chongZhiHuoDong_7"]=new(815,490,70,46),
        ["icon_chongZhiHuoDong_8"]=new(887,459,70,46),
        ["icon_chongZhiHuoDong_9"]=new(743,478,70,46),
        ["icon_chuansong"]=new(1005,254,8,8),
        ["icon_ChuWuXiang_a-001"]=new(502,427,75,75),
        ["icon_ChuWuXiang_a-002"]=new(85,561,23,26),
        ["icon_daTiaoZhan"]=new(579,445,74,80),
        ["icon_dengJiFuLi"]=new(291,66,142,119),
        ["icon_dituxiaoqiz"]=new(422,187,11,14),
        ["icon_duiyou"]=new(909,240,7,7),
        ["icon_gongJiGuaiWu"]=new(1945,372,78,78),
        ["icon_gongJiWanJia"]=new(1865,314,78,78),
        ["icon_guaiwu"]=new(522,74,6,6),
        ["icon_haoYou"]=new(1785,274,78,78),
        ["icon_haoyoudu1"]=new(900,222,18,16),
        ["icon_haoyoudu2"]=new(900,204,18,16),
        ["icon_huajing"]=new(126,867,38,40),
        ["icon_huigou"]=new(590,368,75,75),
        ["icon_ImperialStreetBtn"]=new(1107,270,78,78),
        ["icon_jianDingTuBiao"]=new(2,819,60,64),
        ["icon_jiaohu"]=new(183,787,36,36),
        ["icon_jiaoYiHang"]=new(334,526,72,80),
        ["icon_jieSuoZhuangTai"]=new(183,745,36,40),
        ["icon_jiNeng"]=new(221,641,72,72),
        ["icon_liuGuang-001"]=new(1641,2,100,100),
        ["icon_liuGuang-002"]=new(1539,2,100,100),
        ["icon_liuGuang-003"]=new(1437,2,100,100),
        ["icon_liuGuang-004"]=new(1947,102,98,98),
        ["icon_liuGuang-005"]=new(1335,2,100,100),
        ["icon_liuGuang-006"]=new(1233,2,100,100),
        ["icon_liuGuang-007"]=new(1947,2,98,98),
        ["icon_liuGuang-008"]=new(1131,2,100,100),
        ["icon_liuGuang-009"]=new(1029,2,100,100),
        ["icon_liuGuang-010"]=new(684,138,100,100),
        ["icon_liuGuang-011"]=new(819,102,100,100),
        ["icon_liuGuang-012"]=new(927,2,100,100),
        ["icon_liuGuang-013"]=new(1539,2,100,100),
        ["icon_liuGuang-014"]=new(1437,2,100,100),
        ["icon_maiChu"]=new(816,365,75,75),
        ["icon_maiRu"]=new(893,334,75,75),
        ["icon_meiRiZhiYin"]=new(221,781,60,80),
        ["icon_MeltArrows"]=new(1581,282,42,30),
        ["icon_npc"]=new(1005,244,8,8),
        ["icon_npcChat"]=new(684,2,133,134),
        ["icon_PickUpItems"]=new(522,123,133,134),
        ["icon_qitawanjia"]=new(522,66,6,6),
        ["icon_qitawanjia2"]=new(900,240,7,7),
        ["icon_renWu"]=new(334,608,72,72),
        ["icon_SaiBeiBtn"]=new(114,285,108,102),
        ["icon_saiBeiJinGe"]=new(1705,274,78,78),
        ["icon_shanchu"]=new(1619,352,58,64),
        ["icon_shanghuirenwu_001"]=new(85,533,23,26),
        ["icon_shanghuirenwu_002"]=new(85,505,23,26),
        ["icon_shanghuirenwu_003"]=new(657,258,23,26),
        ["icon_shanHeSheJiTu"]=new(667,401,74,80),
        ["icon_shiTu"]=new(1625,272,78,78),
        ["icon_sit"]=new(921,104,100,92),
        ["icon_suoDingChuWuXiang"]=new(606,286,74,80),
        ["icon_wenZhiXiTong"]=new(1507,190,78,78),
        ["icon_xiTongCaiDan"]=new(408,571,72,72),
        ["icon_xiuGaiMiMa"]=new(682,324,75,75),
        ["icon_xiuLi"]=new(816,288,75,75),
        ["icon_xqian"]=new(2,187,110,112),
        ["icon_xunlubs"]=new(970,360,32,32),
        ["icon_yd1"]=new(2,301,108,100),
        ["icon_yd2"]=new(114,187,110,96),
        ["icon_yinLiang"]=new(1587,190,36,48),
        ["icon_youJian"]=new(1187,270,72,46),
        ["icon_yuXian"]=new(1107,270,78,78),
        ["icon_zhanChang"]=new(819,2,106,98),
        ["icon_zhuangBeiSuoDingAnNiu"]=new(1587,240,36,40),
        ["icon_zhuJieMianM1JueSeAnNiu"]=new(1427,190,78,78),
        ["icon_zhuJieMianM2JueSeAnNiu"]=new(1347,190,78,78),
        ["icon_zhuJieMianW1JueSeAnNiu"]=new(1267,190,78,78),
        ["icon_zhuJieMianW2JueSeAnNiu"]=new(1187,190,78,78),
        ["icon_zhuLuJiuZhou"]=new(112,389,108,92),
        ["icon_zishen"]=new(1005,234,8,8),
        ["icon_zuDui"]=new(1107,190,78,78),
        ["icon_zuobiao"]=new(1457,334,58,64),
        ["shop"]=new(530,2,152,119),
    };
    public static Texture2D? Get(string name)
    {
        if (NativeIcons.TryGetValue(name, out var native)) return native;
        if (LoadNativeDescriptors().TryGetValue(name, out var descriptor))
        {
            // A declared native icon never silently falls back to a legacy icon.
            native = new AtlasTexture { Atlas = LoadNativeTexture(descriptor.TexturePath),
                Region = descriptor.Region, Margin = descriptor.Margin, FilterClip = true };
            NativeIcons[name] = native;
            return native;
        }
        if(!Regions.TryGetValue(name,out var region))return null;
        if(_atlas is null){using var image=Image.LoadFromFile(ProjectSettings.GlobalizePath("res://assets/ui/source_icons.png"));_atlas=ImageTexture.CreateFromImage(image);}
        return new AtlasTexture{Atlas=_atlas,Region=region,FilterClip=true};
    }
    public static TextureRect View(string name,int size=48)
    {
        return new TextureRect{Texture=Get(name),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,
          StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,CustomMinimumSize=new Vector2(size,size),MouseFilter=Control.MouseFilterEnum.Ignore};
    }
}
