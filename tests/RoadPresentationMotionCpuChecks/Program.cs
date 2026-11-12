using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;

if(args.Length!=2)throw new ArgumentException("inputs-manifest report-output");
using var pins=JsonDocument.Parse(File.ReadAllBytes(args[0]));
byte[] Read(string key){var r=pins.RootElement.GetProperty(key);var b=File.ReadAllBytes(r.GetProperty("path").GetString()!);if(b.LongLength!=r.GetProperty("bytes").GetInt64()||Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant()!=r.GetProperty("sha256").GetString())throw new InvalidDataException("pin_"+key);return b;}
// Full real implementation comes from the pinned existing Shared, not a copied model or test double.
if(typeof(NewConfiguredPointRoadPresentationMotion).Assembly.ManifestModule.ModuleVersionId.ToString()!="470b77f7-518f-459a-91f9-be0130b6b7f4")throw new InvalidDataException("shared_loaded_mvid");
Read("shared_dll");Read("shared_pdb");
var config=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(Read("configuration"),NewConfiguredWorldContract.Json)??throw new InvalidDataException("configuration");
var checks=new List<string>();var errors=new List<object>();var observations=new List<object>();
void Check(bool ok,string name){if(!ok)throw new InvalidDataException(name);checks.Add(name);Console.WriteLine("CHECK "+name);}
bool Same(NewConfiguredPointRoadPresentationMotion a,NewConfiguredPointRoadPresentationMotion b)=>a.Position.X==b.Position.X&&a.Position.Y==b.Position.Y&&a.Position.Z==b.Position.Z&&a.Moving==b.Moving;
foreach(uint id in new uint[]{168,170})
{
    string label="road"+id+"_";
    var row=config.Maps.Single(r=>r.ClientMapId==id);
    var road=NewConfiguredWorldRoadNavigationAdapter.Compile(row,config.Profile,config.UnityRevision,Read("navigation"+id));
    var entry=road.EntryCandidate;double tx=entry.X+1,tz=entry.Z;
    var route=road.FindPath(entry.X,entry.Z,tx,tz);
    Check(road.Contains(entry.X,entry.Z)&&road.Contains(tx,tz)&&road.ContainsSegment(entry.X,entry.Z,tx,tz)&&route is not null&&route.Count==2&&route[0].X==entry.X&&route[0].Z==entry.Z&&route[1].X==tx&&route[1].Z==tz&&NewConfiguredWorldContract.Speed==6,label+"real_local_route_precondition");
    NewConfiguredPointRoadPresentationMotion Fresh(){var m=new NewConfiguredPointRoadPresentationMotion(road,entry.X,entry.Z);m.Retarget(tx,tz);if(!m.Moving)throw new InvalidDataException("expected_nonempty_queue");return m;}
    void Surface(NewConfiguredPointRoadPresentationMotion m){if(!road.TryGetHeight(m.Position.X,m.Position.Z,out double y)||Math.Abs(m.Position.Y-y)>1e-12)throw new InvalidDataException("observed_position_off_surface");}
    bool At(NewConfiguredPointRoadPresentationMotion m,double x,double z,bool moving)
    {return Math.Abs(m.Position.X-x)<=1e-12&&Math.Abs(m.Position.Z-z)<=1e-12&&m.Moving==moving&&road.TryGetHeight(x,z,out double y)&&Math.Abs(m.Position.Y-y)<=1e-12;}
    bool FollowSame(NewConfiguredPointRoadPresentationMotion a,NewConfiguredPointRoadPresentationMotion b,bool reset=false){for(int n=0;n<16;n++){a.Advance(.02);b.Advance(.02);Surface(a);Surface(b);if(!Same(a,b))return false;}return At(a,reset?entry.X:tx,reset?entry.Z:tz,false)&&At(b,reset?entry.X:tx,reset?entry.Z:tz,false);}
    var a=Fresh();var b=Fresh();a.Advance(.02);b.Advance(.02);if(!At(a,entry.X+.12,entry.Z,true)||!At(b,entry.X+.12,entry.Z,true))throw new InvalidDataException("first_step_absolute_progress");a.Retarget(tx,tz);
    Check(Same(a,b)&&FollowSame(a,b),label+"duplicate_target_preserves_remaining_trace");
    a=Fresh();b=Fresh();a.Advance(.02);b.Advance(.02);
    if(road.FindPath(a.Position.X,a.Position.Z,10000,10000) is not null)throw new InvalidDataException("outside_precondition");
    bool rejected=false;try{a.Retarget(10000,10000);}catch(InvalidDataException e)when(e.Message=="NEW"+id+"_presentation_target_no_source_path"){rejected=true;errors.Add(new{id,operation="Retarget",error=e.Message});}
    Check(rejected&&Same(a,b)&&FollowSame(a,b),label+"failed_target_preserves_remaining_trace");
    a=Fresh();a.Advance(.02);a.Reset(entry.X,entry.Z);b=new(road,entry.X,entry.Z);
    Check(Same(a,b)&&At(a,entry.X,entry.Z,false)&&At(b,entry.X,entry.Z,false)&&FollowSame(a,b,true),label+"reset_clears_pending_queue");
    a=Fresh();b=Fresh();a.Advance(0);
    Check(Same(a,b)&&FollowSame(a,b),label+"zero_delta_preserves_remaining_trace");
    bool invalid=true;
    foreach(double delta in new[]{-1d,double.NaN,double.PositiveInfinity,double.NegativeInfinity})
    {
        a=Fresh();b=Fresh();bool caught=false;
        try{a.Advance(delta);}catch(ArgumentOutOfRangeException e)when(e.ParamName=="deltaSeconds"){caught=true;errors.Add(new{id,operation="Advance",input=double.IsNaN(delta)?"NaN":double.IsPositiveInfinity(delta)?"+Infinity":double.IsNegativeInfinity(delta)?"-Infinity":"-1",error="ArgumentOutOfRangeException",parameter=e.ParamName});}
        invalid&=caught&&Same(a,b)&&FollowSame(a,b);
    }
    Check(invalid,label+"four_invalid_deltas_preserve_remaining_trace");
    a=Fresh();b=Fresh();a.Advance(100);b.Advance(.1);Surface(a);Surface(b);
    Check(Same(a,b)&&At(a,entry.X+.6,entry.Z,true)&&At(b,entry.X+.6,entry.Z,true)&&FollowSame(a,b),label+"large_delta_matches_point1_clamp");
    observations.Add(new{id,entryX=entry.X,entryZ=entry.Z,targetX=tx,targetZ=tz,routePoints=route!.Count});
}
var report=new{scope="REAL_SHARED_ROAD_PRESENTATION_STATE_ONLY",checks,errors,observations,sharedLoadedMvid=typeof(NewConfiguredPointRoadPresentationMotion).Assembly.ManifestModule.ModuleVersionId.ToString(),directImplementation=true,authority=false,complexCornerCoverage=false,godot=false,loader=false,mainEntry=false};
File.WriteAllText(args[1],JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine("PASS road_presentation_state 14");
