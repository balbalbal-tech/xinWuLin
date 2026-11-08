using System.IO.Compression;
using System.Text.Json;
using Jianxia2.Shared;
JsonDocument Read(string p){if(!p.EndsWith(".gz"))return JsonDocument.Parse(File.ReadAllBytes(p));using var s=File.OpenRead(p);using var g=new GZipStream(s,CompressionMode.Decompress);return JsonDocument.Parse(g);}
using var map=Read(args[0]);using var nav=Read(args[1]);using var ground=Read(args[2]);using var render=Read(args[3]);
NewMapBundleIdentityContract.Validate(map.RootElement,nav.RootElement,ground.RootElement,render.RootElement,"Assets/AssetUse/Scene/10518_tianlao.unity",10518);
int checks=1;
foreach(var key in new[]{"sourceCommit","name","id"}){
 var changed=System.Text.Json.Nodes.JsonNode.Parse(map.RootElement.GetRawText())!;
 if(key=="id")changed[key]=518;else changed[key]="invalid";
 using var bad=JsonDocument.Parse(changed.ToJsonString());bool rejected=false;
 try{NewMapBundleIdentityContract.Validate(bad.RootElement,nav.RootElement,ground.RootElement,render.RootElement,"Assets/AssetUse/Scene/10518_tianlao.unity",10518);}catch(InvalidDataException){rejected=true;}
 if(!rejected)throw new Exception("identity mutation accepted");checks++;
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_PRODUCTION_IDENTITY_METHODS_NOT_FULL_LOADER",checks,mapOpened=false}));
