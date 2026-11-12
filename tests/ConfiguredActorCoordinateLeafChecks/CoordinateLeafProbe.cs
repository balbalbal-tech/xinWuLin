using Godot;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.World;
using Jianxia2.Shared.ConfiguredWorld;
public partial class CoordinateLeafProbe : Node
{
    readonly List<string> checks=new();
    void Check(bool ok,string label){if(!ok)throw new InvalidDataException(label);checks.Add(label);GD.Print("CHECK "+label);}
    static void Set(MapLoader loader,string name,object? value)
    {var field=typeof(MapLoader).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??throw new MissingFieldException(name);field.SetValue(loader,value);}
    // Explicit fixture assembly bypasses Load/admission. It cannot prove a playable map.
    public override void _Ready()
    {
        MapLoader? loader=null;
        try
        {
            if(typeof(MapLoader).Assembly.ManifestModule.ModuleVersionId.ToString()!="3bbb23be-f568-40b0-a9fe-2abece979213")throw new InvalidDataException("loader_module");
            if(typeof(NewConfiguredWorldRoadNavigationAdapter).Assembly.ManifestModule.ModuleVersionId.ToString()!="470b77f7-518f-459a-91f9-be0130b6b7f4")throw new InvalidDataException("shared_module");
            GD.Print("MODULE loader=3bbb23be-f568-40b0-a9fe-2abece979213 shared=470b77f7-518f-459a-91f9-be0130b6b7f4");
            using var pins=JsonDocument.Parse(File.ReadAllBytes(System.Environment.GetEnvironmentVariable("LEAF_INPUT_MANIFEST")??throw new InvalidDataException("manifest_env")));
            byte[] Read(string key){var p=pins.RootElement.GetProperty(key);var bytes=File.ReadAllBytes(p.GetProperty("path").GetString()!);if(bytes.Length!=p.GetProperty("bytes").GetInt64()||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=p.GetProperty("sha256").GetString())throw new InvalidDataException("input_pin_"+key);return bytes;}
            var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(Read("configuration"),NewConfiguredWorldContract.Json)??throw new InvalidDataException("config");
            loader=new MapLoader(); // Deliberately not added to scene; no map/texture/renderer initialization.
            var native=config.Maps.Single(r=>r.ClientMapId==25);var entry=NewConfiguredWorldNavigationPolicy.ConfiguredEntry(native);
            using var ground=Jianxia2.Shared.NewMapBundleIdentityContract.ParseSidecar(Read("ground25"));
            Set(loader,"_sourceGround",SourceGroundSampler.FromJson(ground.RootElement));
            using var prior=JsonDocument.Parse(Read("cpu25_report"));var sample=prior.RootElement.GetProperty("samples")[0];
            if(sample.GetProperty("x").GetDouble()!=entry.X||sample.GetProperty("z").GetDouble()!=entry.Z)throw new InvalidDataException("prior_sample_coordinates");
            float nativeY=sample.GetProperty("groundY").GetSingle()+.29f;
            Check(loader.RenderConfiguredActorPosition(entry.X,entry.Z)==new Vector3((float)entry.X,nativeY,-(float)entry.Z),"native25_real_entry_ground_offset_axis");
            Set(loader,"_sourceGround",null);
            Check(loader.RenderConfiguredActorPosition(1.25,-2.5)==new Vector3(1.25f,0,2.5f),"synthetic_native_no_sampler_fallback");
            foreach(uint id in new uint[]{168,170})
            {
                var row=config.Maps.Single(r=>r.ClientMapId==id);
                var road=NewConfiguredWorldRoadNavigationAdapter.Compile(row,config.Profile,config.UnityRevision,Read("navigation"+id));
                Set(loader,"_experimentalRoad",road);var p=road.EntryCandidate;
                if(!road.TryGetHeight(p.X,p.Z,out double y))throw new InvalidDataException("road_oracle_entry");
                // Oracle is existing registered road height, not a new proof of triangulation or clearance.
                Check(loader.RenderConfiguredActorPosition(p.X,p.Z)==new Vector3((float)p.X,(float)(y+.29),-(float)p.Z),"road"+id+"_real_entry_offset_axis");
                if(road.TryGetHeight(10000,10000,out _))throw new InvalidDataException("outside_precondition");
                bool rejected=false;try{loader.RenderConfiguredActorPosition(10000,10000);}catch(InvalidDataException e) when(e.Message=="NEW_source_road_authoritative_position_outside_road"){rejected=true;}
                Check(rejected,"road"+id+"_outside_wrapper_error");Set(loader,"_experimentalRoad",null);
            }
            GD.Print("PASS coordinate_leaf 6");GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr(e.ToString());GetTree().Quit(1);}
        finally{if(loader is not null){Set(loader,"_experimentalRoad",null);Set(loader,"_sourceGround",null);loader.Free();}}
    }
}
