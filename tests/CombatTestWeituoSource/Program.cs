using System.Text.Json;
using System.Numerics;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Weituo;

var checks=new List<string>();
void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);Console.WriteLine("PASS WEITUO_PURE "+label);}
bool Reject(Action f){try{f();return false;}catch(ArgumentException){return true;}catch(InvalidDataException){return true;}}
var bytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"weituo-ready-source.json"));var data=WeituoSourceData.Parse(bytes);
Check(data.Tracks.Count==123&&data.Tracks.Select(t=>t.Path).Distinct().Count()==41,"original123tracks41paths");
Check(data.Vertices.Count==48&&data.Indices.Count==117,"original48vertices117indices");
Check(data.Indices.All(i=>i>=0&&i<48)&&data.Uvs.Count==48&&data.Normals.Count==48,"complete_source_geometry");
Check(data.StartSize==new Vector3(13,13,12)&&data.EmitterPosition==new Vector3(0,.1f,0),"source_ready_transform_and_size");
Check(Math.Abs(data.SizeCurve.Sample(0)-.3005371)<1e-9&&Math.Abs(data.SizeCurve.Sample(.5)-.65026855)<1e-8&&data.SizeCurve.Sample(1)==1,"source_size_curve_endpoints_midpoint");
var whitespace=System.Text.Encoding.UTF8.GetBytes("\n"+System.Text.Encoding.UTF8.GetString(bytes)+"\n");
Check(WeituoSourceData.Parse(whitespace).Tracks.Count==123,"valid_profile_whitespace_allowed");
var altered=System.Text.Json.Nodes.JsonNode.Parse(bytes)!.AsObject();altered["Version"]=2;
Check(Reject(()=>WeituoSourceData.Parse(System.Text.Encoding.UTF8.GetBytes(altered.ToJsonString()))),"profile_schema_version_rejected");
using(var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"source-golden.json"))))
{
    int n=0;
    foreach(var g in doc.RootElement.GetProperty("samples").EnumerateArray())
    {
        var track=data.Tracks.Single(t=>t.Path==g.GetProperty("Path").GetString()&&t.Kind==g.GetProperty("Kind").GetString());double time=g.GetProperty("Time").GetDouble();
        double[] actual;if(track.Kind=="Rotation"){var q=track.Rotation(Math.Min(time,.6));actual=[q.X,q.Y,q.Z,q.W];}else{var v=track.Vector(Math.Min(time,.6));actual=[v.X,v.Y,v.Z];}
        var expected=g.GetProperty("Value").EnumerateArray().Select(x=>x.GetDouble()).ToArray();
        Check(actual.Zip(expected,(a,b)=>Math.Abs(a-b)<.00002).All(x=>x),"original_curve_golden_"+n++);
    }
    Check(n==615,"all_independent_golden_samples");
}
var clock=new WeituoReadyTimeline();Check(!clock.Begin(0)&&!clock.Begin(-1),"nonpositive_owner_rejected");Check(clock.Begin(1)&&clock.Active&&clock.ParticleVisible,"first_owner_burst_at_zero");
Check(!clock.Begin(1)&&!clock.Begin(0)&&!clock.Advance(2,.1)&&!clock.Retire(2)&&clock.Age==0,"stale_and_wrong_owner_no_mutation");
Check(!clock.Advance(1,double.NaN)&&!clock.Advance(1,double.PositiveInfinity)&&!clock.Advance(1,-.1)&&!clock.Advance(1,60.1)&&clock.Age==0,"invalid_delta_no_mutation");
Check(clock.Advance(1,.15)&&clock.ParticleVisible&&Math.Abs(clock.RotationRadians-(-1.25663715))<1e-10,"half_life_constant_radians_integral");
Check(clock.Advance(1,.15)&&!clock.ParticleVisible&&Math.Abs(clock.RotationRadians-(-2.5132743))<1e-10,"particle_retires_exact_point3");
Check(clock.Advance(1,.45)&&clock.AnimationActive&&clock.SampleTime==.6,"tail_pose_hold_after_key_extent");
Check(clock.Advance(1,.25)&&!clock.AnimationActive&&clock.Active,"animation_finishes_at_source_stop1");
Check(clock.Advance(1,.5)&&!clock.Active&&!clock.ParticleVisible,"root_retires_at_source1point5");
Check(!clock.Advance(1,0)&&!clock.Retire(1)&&!clock.Begin(1),"completed_owner_cannot_resurrect");
Check(clock.Begin(2)&&clock.Advance(2,.1)&&clock.Begin(3)&&clock.Age==0,"new_owner_preempts_and_resets_age");
Check(!clock.Retire(2)&&!clock.Advance(2,.2)&&clock.Active&&clock.Age==0,"old_retire_cannot_stop_new_owner");
Check(clock.Retire(3)&&!clock.Active&&!clock.Begin(3)&&clock.Begin(4),"retire_preserves_highwater");clock.Exit();Check(!clock.Begin(5)&&!clock.Advance(4,0)&&!clock.Retire(4),"exit_permanently_closed");
var a=new WeituoReadyTimeline();var b=new WeituoReadyTimeline();a.Begin(1);b.Begin(1);a.Advance(1,.27);for(int i=0;i<27;i++)b.Advance(1,.01);
Check(Math.Abs(a.Age-b.Age)<1e-12&&Math.Abs(a.RotationRadians-b.RotationRadians)<1e-12,"frame_partition_independent_rotation");
var constant=new UnitySourceCurve([new(0,-8.377581,0,0),new(1,-8.377581,0,0)]);
Check(Math.Abs(WeituoReadyTimeline.CurveRotation(constant,.15,.3)-WeituoReadyTimeline.ConstantRotation(-8.377581,.15,.3))<1e-10,"constant_matches_normalized_curve_integral");
var ramp=new UnitySourceCurve([new(0,0,1,1),new(1,1,1,1)],2);
Check(Math.Abs(WeituoReadyTimeline.CurveRotation(ramp,1,2)-.5)<1e-10,"velocity_curve_integral_not_angle_sample");
Check(Reject(()=>WeituoReadyTimeline.ConstantRotation(1,-1,.3))&&Reject(()=>WeituoReadyTimeline.ConstantRotation(double.NaN,0,.3))&&Reject(()=>WeituoReadyTimeline.CurveRotation(constant,1,0)),"invalid_angular_clock_inputs_rejected");
Check(Reject(()=>WeituoReadyTimeline.ConstantRotation(double.MaxValue,2,2)),"angular_overflow_rejected");
var max=new WeituoReadyTimeline();Check(max.Begin(long.MaxValue)&&max.Retire(long.MaxValue)&&!max.Begin(long.MaxValue),"max_owner_never_wraps");
Console.WriteLine("WEITUO_PURE_RESULT "+JsonSerializer.Serialize(new{passed=true,checks=checks.Count,assertions=checks,scope="source_clip_ready_only_no_sdk_gameplay_or_receipts"}));
