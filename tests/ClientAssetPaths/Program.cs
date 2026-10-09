using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.IO.Compression;
using Jianxia2.Client.World;
using Jianxia2.Client.Business;

if(args.Length!=1)throw new ArgumentException("Supply repository root for unchanged original-resource test.");
string repository=Path.GetFullPath(args[0]);
List<string> checks=[];
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks.Add(name);}
void Reject(Action action,string name,string? detail=null){try{action();}catch(Exception e)when(e is IOException or InvalidDataException or JsonException or InvalidOperationException or KeyNotFoundException){Check(detail is null||e.Message.Contains(detail,StringComparison.Ordinal),name+"_detail");checks.Add(name);return;}throw new Exception("not_rejected:"+name);}
_ = StationAssets.Verify(Path.Combine(repository,"client"),CancellationToken.None);checks.Add("original-station-full-closure");
string root=Path.Combine(Path.GetTempPath(),"client-assets-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
try
{
 void Put(string name,byte[] bytes){var p=Path.Combine(root,name);Directory.CreateDirectory(Path.GetDirectoryName(p)!);File.WriteAllBytes(p,bytes);}
 void Text(string name,string text)=>Put(name,Encoding.UTF8.GetBytes(text));
 byte[] png=Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+aD1sAAAAASUVORK5CYII=");
 byte[] gzip;using(var memory=new MemoryStream()){using(var stream=new GZipStream(memory,CompressionMode.Compress,true))stream.Write("{}"u8);gzip=memory.ToArray();}
 var config=JsonNode.Parse(File.ReadAllBytes(Path.Combine(repository,"client/Business/presentation-station.json")))!.AsObject();
 foreach(var entry in config["assets"]!.AsArray())
 {
  string relative=entry!["path"]!.GetValue<string>()[6..];
  byte[] data=Path.GetExtension(relative) switch{".png"=>png,".gz"=>gzip,".bin"=>[1,2,3,4],".gltf"=>Encoding.UTF8.GetBytes("{\"asset\":{\"version\":\"2.0\"}}"),_=>"{}"u8.ToArray()};
  Put(relative,data);
 }
 Text("assets/maps/10025_quanzhou/map.json","{\"textures\":{\"one\":{\"path\":\"res://assets/maps/textures/test.png\"}}}");Put("assets/maps/textures/test.png",png);
 Put("assets/fonts/simhei.ttf",[0,1,0,0,0,0,0,0,0,0,0,0]);
 void Save()=>Text("Business/presentation-station.json",config.ToJsonString(new JsonSerializerOptions{WriteIndented=true}));
 Save();_ = StationAssets.Verify(root,CancellationToken.None);checks.Add("changed-local-assets-and-nonhistorical-byte-counts-accepted");
 config["presentation"]!["npcTitle"]="自定义显示";config["presentation"]!["clientX"]=123.25;Save();
 Check(StationAssets.Verify(root,CancellationToken.None).Title=="自定义显示","readable-config-content-change-accepted");
 string configPath=Path.Combine(root,"Business/presentation-station.json");string valid=File.ReadAllText(configPath);
 Text("Business/presentation-station.json",valid.Replace("\n","\r\n"));_ = StationAssets.Verify(root,CancellationToken.None);checks.Add("crlf-accepted");
 Text("Business/presentation-station.json",config.ToJsonString());_ = StationAssets.Verify(root,CancellationToken.None);checks.Add("minified-accepted");
 Text("Business/presentation-station.json",valid.Replace("\"version\": 1","\"version\": 1, \"version\": 1"));Reject(()=>StationAssets.Verify(root,CancellationToken.None),"duplicate-key-refused","presentation-station.json");
 Text("Business/presentation-station.json","{");Reject(()=>StationAssets.Verify(root,CancellationToken.None),"bad-json-refused","presentation-station.json");Save();
 config.Remove("semantic");Save();Reject(()=>StationAssets.Verify(root,CancellationToken.None),"missing-semantic-refused");config=JsonNode.Parse(valid)!.AsObject();Save();
 config["version"]=2;Save();Reject(()=>StationAssets.Verify(root,CancellationToken.None),"unsupported-config-version-refused");config["version"]=1;Save();
 File.Delete(Path.Combine(root,"assets/characters/npc_10088.bin"));Reject(()=>StationAssets.Verify(root,CancellationToken.None),"missing-file-path-reported","npc_10088.bin");Put("assets/characters/npc_10088.bin",[9,8,7]);
 Text("assets/characters/npc_10088.gltf","{\"asset\":{\"version\":\"1.0\"}}");Reject(()=>StationAssets.Verify(root,CancellationToken.None),"wrong-gltf-version-refused","npc_10088.gltf");Text("assets/characters/npc_10088.gltf","{\"asset\":{\"version\":\"2.0\"}}");
 Put("assets/maps/textures/test.png","invalid PNG"u8.ToArray());Reject(()=>StationAssets.Verify(root,CancellationToken.None),"bad-png-refused","test.png");Put("assets/maps/textures/test.png",png);
 Reject(()=>AssetFile.Read(root,"../escape.json",CancellationToken.None),"traversal-refused");Reject(()=>AssetFile.Read(root,"C:/escape.json",CancellationToken.None),"drive-path-refused");Reject(()=>AssetFile.Read(root,"assets\\x.json",CancellationToken.None),"backslash-refused");
 Text("large.json","{\"value\":123456}");Reject(()=>AssetFile.Read(root,"large.json",CancellationToken.None,4),"oversized-refused","large.json");
 config["assets"]![0]!["path"]="res://../bad.json";Save();Reject(()=>StationAssets.Verify(root,CancellationToken.None),"asset-reference-mismatch-refused");
 Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,scope="Linux linked production readers; no Windows or rendered-Godot claim"}));
}
finally{Directory.Delete(root,true);}
