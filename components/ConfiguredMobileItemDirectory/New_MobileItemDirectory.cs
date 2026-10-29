using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
namespace Jianxia2.Shared.ConfiguredWorld;

// NEW internal key namespace. Existing opaque inventory keys are never reinterpreted.
// Presentation only: this component grants no ownership, equipment or use capability.
public sealed record NewMobileItemSourceMetadata(string Name,uint Stack,uint Class,uint SubClass,uint ThirdClass);
public sealed record NewMobileItemIcon(uint IconId,string BindingKey,string Texture,string TextureSha256,int X,int Y,int Width,int Height,int PaddingLeft,int PaddingTop,int PaddingRight,int PaddingBottom,int LogicalWidth,int LogicalHeight);
public sealed record NewMobileItemDescription(uint ItemTypeId,NewMobileItemSourceMetadata? Metadata,NewMobileItemIcon Icon,bool SourcePrototypeAndIconJoinVerified);
public static class NewMobileItemDirectory
{
 public const string Prefix="NEW-mobile-item-v1:";
 public const string Rule="NEW-mobile-item-presentation-directory-v1";
 public static IReadOnlyDictionary<uint,NewMobileItemDescription> Entries {get;}=Create();
 public static bool TryResolve(string? rawKey,out NewMobileItemDescription? description)
 {
  description=null;
  if(rawKey is null||!rawKey.StartsWith(Prefix,StringComparison.Ordinal))return false;
  ReadOnlySpan<char> text=rawKey.AsSpan(Prefix.Length);
  if(text.Length is <1 or >10||text[0]=='0')return false;
  foreach(char c in text)if(c<'0'||c>'9')return false;
  if(!uint.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out uint id))return false;
  return Entries.TryGetValue(id,out description);
 }
 private static IReadOnlyDictionary<uint,NewMobileItemDescription> Create()
 {
  var entries=new Dictionary<uint,NewMobileItemDescription>();
  entries.Add(1001u,new(1001u,new("\u6212\u5200",1u,1u,1u,4u),new(10001u,"UI_Item:wea_bla_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",1523,2,104,112,9,4,7,4,120,120),true));
  entries.Add(1002u,new(1002u,new("\u67f3\u53f6\u53cc\u5200",1u,1u,1u,8u),new(10002u,"UI_Item:wea_ddao_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",2,612,120,120,0,0,0,0,120,120),true));
  entries.Add(1003u,new(1003u,new("\u7075\u86c7\u5251",1u,1u,1u,3u),new(10003u,"UI_Item_1:wea_swd_003a0","res://assets/ui/source/UI_Item_1_48766e6738.png","48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0",1646,243,110,112,7,4,3,4,120,120),true));
  entries.Add(1004u,new(1004u,new("\u767d\u7fbd",1u,1u,1u,14u),new(10004u,"UI_Item_1:Wea_lingzhi_001a0","res://assets/ui/source/UI_Item_1_48766e6738.png","48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0",246,734,118,120,1,0,1,0,120,120),true));
  entries.Add(1005u,new(1005u,new("\u98de\u9c7c\u624b",1u,1u,1u,1u),new(10005u,"UI_Item:wea_han_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",1931,2,90,94,17,17,13,9,120,120),true));
  entries.Add(1006u,new(1006u,new("\u94c1\u67aa",1u,1u,1u,7u),new(10006u,"UI_Item_1:wea_qan_001a0","res://assets/ui/source/UI_Item_1_48766e6738.png","48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0",766,1182,112,108,8,12,0,0,120,120),true));
  entries.Add(1007u,new(1007u,new("\u67f3\u53f6\u5200",1u,1u,1u,2u),new(10007u,"UI_Item:wea_dar_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",2,856,120,120,0,0,0,0,120,120),true));
  entries.Add(1008u,new(1008u,new("\u7af9\u6728\u5f13",1u,1u,1u,5u),new(30619u,"UI_Item:wea_gon_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",1494,980,88,94,14,14,18,12,120,120),true));
  entries.Add(1009u,new(1009u,new("\u6c34\u706b\u68cd",1u,1u,1u,6u),new(30649u,"UI_Item_1:wea_sta_003a0","res://assets/ui/source/UI_Item_1_48766e6738.png","48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0",1425,354,110,116,7,1,3,3,120,120),true));
  entries.Add(1010u,new(1010u,new("\u9521\u6756",1u,1u,1u,9u),new(30597u,"UI_Item:wea_can_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",364,363,118,118,0,0,2,2,120,120),true));
  entries.Add(1011u,new(1011u,new("\u5224\u5b98\u7b14",1u,1u,1u,10u),new(30591u,"UI_Item:wea_bru_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",246,485,116,120,0,0,4,0,120,120),true));
  entries.Add(1012u,new(1012u,new("\u7389\u97f5\u7434",1u,1u,1u,11u),new(30641u,"UI_Item_1:wea_qin_003a0","res://assets/ui/source/UI_Item_1_48766e6738.png","48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0",541,844,120,108,0,0,0,12,120,120),true));
  entries.Add(1013u,new(1013u,new("\u9ed1\u94c1\u722a",1u,1u,1u,12u),new(30663u,"UI_Item_1:wea_zhua_001a0","res://assets/ui/source/UI_Item_1_48766e6738.png","48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0",309,1619,80,86,18,19,22,15,120,120),true));
  entries.Add(1014u,new(1014u,new("\u77ed\u7b1b",1u,1u,1u,13u),new(30617u,"UI_Item:Wea_di_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",1629,226,98,88,14,20,8,12,120,120),true));
  entries.Add(1015u,new(1015u,new("\u65b0\u624b\u5315\u9996",1u,1u,1u,15u),new(30672u,"UI_Item:wea_dagger_01aa0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",124,124,120,118,0,0,0,2,120,120),true));
  entries.Add(1084u,new(1084u,new("\u5224\u5b98\u7b14",1u,1u,1u,10u),new(30591u,"UI_Item:wea_bru_003a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",246,485,116,120,0,0,4,0,120,120),true));
  entries.Add(21001u,new(21001u,new("\u6768\u95e8\u521d\u7ea7\u6218\u9a6c",1u,1u,14u,0u),new(31284u,"UI_Item_1:horse_07a0","res://assets/ui/source/UI_Item_1_48766e6738.png","48766e6738720d16a9a9df6dfba6e1b9cad3e146a9dbcb5f921bbb61060571c0",659,1062,114,112,3,7,3,1,120,120),true));
  entries.Add(31509u,new(31509u,new("\u5154\u5c3e",999u,3u,3u,0u),new(30003u,"UI_Item:coll_002a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",460,1876,76,76,0,0,4,4,80,80),true));
  entries.Add(31570u,new(31570u,new("\u6697\u5668",9999u,4u,3u,0u),new(30584u,"UI_Item:skius_005a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",1745,1132,80,79,0,0,0,0,80,79),true));
  entries.Add(31827u,new(31827u,new("\u7bad\u7c07",9999u,4u,3u,1u),new(31243u,"UI_Item:wea_jian_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",993,1802,72,76,4,3,4,1,80,80),true));
  entries.Add(32056u,new(32056u,new("\u673a\u5173",9999u,3u,1u,0u),new(32242u,"UI_Item_3:skius_006a0","res://assets/ui/source/UI_Item_3_b3c11bbe84.png","b3c11bbe8483735944a54cd3020569d38ed65d28e845d715ad237978dcc594f7",627,1894,80,80,0,0,0,0,80,80),true));
  entries.Add(34546u,new(34546u,new("\u7a9d\u5934",999u,4u,0u,5u),new(30405u,"UI_Item:food_001a0","res://assets/ui/source/UI_Item_d6c2b728b1.png","d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3",1316,1798,70,76,0,0,10,4,80,80),true));
  entries.Add(34801u,new(34801u,new("\u86ca",20000u,4u,3u,2u),new(31935u,"UI_Item_2:prop_0561","res://assets/ui/source/UI_Item_2_d95c5f0aa4.png","d95c5f0aa4a71fc4df3cd3abc8bff90cc5e81e2fcc871443086c1d85b3e1872b",368,832,70,56,8,15,2,9,80,80),true));
  entries.Add(34901u,new(34901u,new("\u767d\u8c82",0u,4u,3u,3u),new(31440u,"UI_Item_2:prop_0397","res://assets/ui/source/UI_Item_2_d95c5f0aa4.png","d95c5f0aa4a71fc4df3cd3abc8bff90cc5e81e2fcc871443086c1d85b3e1872b",838,1653,80,76,0,1,0,3,80,80),true));
  entries.Add(34925u,new(34925u,new("\u7075\u5251",0u,4u,3u,5u),new(32588u,"UI_Item_4:wea_hugesword_01a0","res://assets/ui/source/UI_Item_4_cf87ba3a63.png","cf87ba3a63d8603a47761dd7ccadf79639cef827ceca199489498216e746ec2e",1506,1702,76,80,2,0,2,0,80,80),true));
  return new ReadOnlyDictionary<uint,NewMobileItemDescription>(entries);
 }
}
