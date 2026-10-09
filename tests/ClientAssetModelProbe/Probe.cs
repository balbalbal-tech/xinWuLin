using Godot;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Client.World;
public partial class Probe : Node
{
    public override void _Ready()
    {
        string scratch=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"asset-model-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(scratch);
        List<string> checks=[];
        void Check(bool ok,string label){if(!ok)throw new Exception(label);checks.Add(label);}
        const string name="player_unity_1011.gltf",model="res://assets/characters/"+name;
        try
        {
            string source=System.IO.Path.Combine(OS.GetCmdlineUserArgs().Single(),"client/assets/characters");
            var data=JsonNode.Parse(System.IO.File.ReadAllBytes(System.IO.Path.Combine(source,name)))!;
            List<string> files=[name];
            files.AddRange(data["buffers"]!.AsArray().Select(n=>n!["uri"]!.GetValue<string>()));
            files.AddRange(data["images"]!.AsArray().Select(n=>n!["uri"]!.GetValue<string>()).Distinct());
            foreach(string file in files){string target=System.IO.Path.Combine(scratch,file);Directory.CreateDirectory(System.IO.Path.GetDirectoryName(target)!);System.IO.File.Copy(System.IO.Path.Combine(source,file),target);}
            System.IO.File.WriteAllText(System.IO.Path.Combine(scratch,"manifest.json"),"{\"models\":[{\"scene\":\""+model+"\"}]}");
            var expected=files.Select(file=>(Name:file,Bytes:1,Hash:"historical-digest-intentionally-not-used")).ToArray();
            using var loader=new SourceModelLoader(2,64L*1024*1024,scratch);
            var first=loader.Create(model);Check(first is not null,"original-model-load");first!.Free();loader.ClearCache();
            data["scenes"]![0]!["name"]="User local display";
            string changed=data.ToJsonString(new JsonSerializerOptions{WriteIndented=true}).Replace("\n","\r\n");
            System.IO.File.WriteAllText(System.IO.Path.Combine(scratch,name),changed);
            var modified=loader.Create(model);Check(modified is not null,"modified-crlf-model-load:"+loader.Error);
            Check(SourceModelLoader.HasExactLoadedSource(modified!,model,expected),"loaded-path-closure-without-historical-hash");modified!.Free();
            var cached=loader.Create(model);Check(cached is not null&&loader.CacheHits==1,"modified-model-cache-hit");cached!.Free();loader.ClearCache();
            System.IO.File.Delete(System.IO.Path.Combine(scratch,"player_unity_1011.bin"));Check(loader.Create(model) is null&&loader.Error.Contains("player_unity_1011.bin"),"missing-buffer-explicit-path");
            System.IO.File.Copy(System.IO.Path.Combine(source,"player_unity_1011.bin"),System.IO.Path.Combine(scratch,"player_unity_1011.bin"));
            data["buffers"]![0]!["uri"]="../escape.bin";System.IO.File.WriteAllText(System.IO.Path.Combine(scratch,name),data.ToJsonString());Check(loader.Create(model) is null&&loader.Error.Contains("unsafe-buffer-uri"),"unsafe-buffer-refused");
            System.IO.File.WriteAllText(System.IO.Path.Combine(scratch,name),"invalid json");Check(loader.Create(model) is null&&loader.Error.Contains(name),"invalid-json-explicit-path");
            GD.Print(JsonSerializer.Serialize(new{passed=true,checks,scope="headless Godot model import only; not Windows/gameplay/render acceptance"}));GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
        finally{Directory.Delete(scratch,true);}
    }
}
