using System.Numerics;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Client.SkillVisual.Wenshu;

var checks=new List<string>();
void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);Console.WriteLine("PASS WENSHU_PURE "+label);}
bool Near(double a,double b)=>Math.Abs(a-b)<1e-8;
bool Rejects(Action a){try{a();return false;}catch(ArgumentOutOfRangeException){return true;}}
try
{
    byte[] source=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"wenshu-source.json"));
    using var json=JsonDocument.Parse(source);using var golden=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"source-golden.json")));
    var profile=json.RootElement;var oracle=golden.RootElement;
    Check(Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant()==oracle.GetProperty("ProfileSha256").GetString(),"exact_profile_digest");
    Check(oracle.GetProperty("Policy").GetString()==WenshuParticleTimeline.Policy,"explicit_new_emission_policy");
    var definitions=profile.GetProperty("Layers").EnumerateArray().Select(p=>new WenshuParticleTimeline.Definition(p.GetProperty("Delay").GetDouble(),p.GetProperty("Duration").GetDouble(),p.GetProperty("Lifetime").GetDouble(),p.GetProperty("Capacity").GetInt32(),p.GetProperty("Rate").GetDouble(),p.GetProperty("Bursts").EnumerateArray().Sum(b=>b.GetProperty("countCurve").GetProperty("scalar").GetInt32()),p.GetProperty("RandomSeed").GetUInt32(),p.GetProperty("Capacity").GetInt32()==0?1:.06)).ToArray();
    int scheduleIndex=0;
    foreach(var row in oracle.GetProperty("Scheduling").EnumerateArray())
    {
        double time=row.GetProperty("Time").GetDouble();var timeline=new WenshuParticleTimeline();
        Check(timeline.Begin(1,definitions)&&timeline.Advance(1,time),"schedule_begin_"+scheduleIndex);
        foreach(var expected in row.GetProperty("Samples").EnumerateArray())
        {
            int layer=expected.GetProperty("Layer").GetInt32();var got=timeline.Samples[layer];var xyz=expected.GetProperty("Position");
            Check(got.Visible==expected.GetProperty("Visible").GetBoolean()&&got.BirthOrdinal==expected.GetProperty("Ordinal").GetInt32()&&Near(got.BirthTime,expected.GetProperty("Birth").GetDouble())&&Near(got.ParticleAge,expected.GetProperty("Age").GetDouble()),$"original_parameters_new_schedule_{scheduleIndex}_{layer}");
            Check(Vector3.Distance(got.ShapePosition,new(xyz[0].GetSingle(),xyz[1].GetSingle(),xyz[2].GetSingle()))<1e-7f,$"declared_seed_disk_{scheduleIndex}_{layer}");
        }
        var partition=new WenshuParticleTimeline();partition.Begin(1,definitions);
        for(int i=0;i<10;i++)partition.Advance(1,time/10);
        Check(partition.Samples.Zip(timeline.Samples).All(p=>p.First.Visible==p.Second.Visible&&p.First.BirthOrdinal==p.Second.BirthOrdinal&&Near(p.First.BirthTime,p.Second.BirthTime)&&Near(p.First.ParticleAge,p.Second.ParticleAge)),"presentation_partition_independent_"+scheduleIndex++);
    }
    var owner=new WenshuParticleTimeline();
    Check(!owner.Begin(0,definitions)&&!owner.Begin(-1,definitions)&&!owner.Begin(1,definitions.Take(4)),"invalid_owner_and_layer_count_rejected");
    Check(!owner.Begin(1,null!)&&!owner.Begin(1,definitions.Append(definitions[0])),"null_or_excess_definitions_rejected");
    Check(owner.Begin(1,definitions)&&owner.Advance(1,.15)&&owner.Samples[1].BirthOrdinal==1,"burst_is_replenished_after_lifetime");
    Check(owner.Samples[3].BirthOrdinal==0&&owner.Samples[3].Visible,"full_capacity_retains_original_living_particle");
    Check(owner.Begin(2,definitions)&&owner.Age==0&&owner.Owner==2,"new_owner_resets_geometry_clock");
    Check(!owner.Advance(1,.5)&&!owner.Retire(1)&&!owner.Begin(1,definitions)&&owner.Age==0&&owner.Active,"stale_callbacks_cannot_affect_new_owner");
    Check(!owner.Advance(2,double.NaN)&&!owner.Advance(2,double.PositiveInfinity)&&!owner.Advance(2,-.1)&&!owner.Advance(2,61)&&owner.Age==0,"invalid_delta_no_mutation");
    int invalidIndex=0;
    foreach(var invalid in new[]{definitions[1] with {Capacity=2},definitions[1] with {Rate=double.NaN},definitions[1] with {Lifetime=0},definitions[1] with {Delay=-1},definitions[1] with {Rate=61},definitions[1] with {Radius=2}})
    {var d=definitions.ToArray();d[1]=invalid;Check(!owner.Begin(3,d)&&owner.Owner==2,"invalid_definition_"+invalidIndex++);}
    Check(owner.Advance(2,1.499999)&&owner.Active&&owner.Samples.All(s=>!s.Visible),"root_outlives_all_particles");
    Check(owner.Advance(2,.000001)&&!owner.Active&&owner.Samples.Count==0,"original_root_one_point5_retires");
    Check(!owner.Begin(2,definitions)&&owner.Begin(3,definitions)&&owner.Retire(3)&&!owner.Advance(3,0),"retired_token_cannot_restart");
    owner.Exit();Check(!owner.Begin(4,definitions)&&!owner.Retire(3)&&!owner.Advance(3,0),"exit_permanently_fails_closed");
    for(int i=0;i<300;i++)
    {var a=WenshuParticleTimeline.Disk(613373832,i,.06);Check(a.Z==0&&a.Length()<=.0600001&&a==WenshuParticleTimeline.Disk(613373832,i,.06),"disk_bounded_deterministic_"+i);}
    Check(Rejects(()=>WenshuParticleTimeline.Disk(1,-1,.06))&&Rejects(()=>WenshuParticleTimeline.Disk(1,301,.06))&&Rejects(()=>WenshuParticleTimeline.Disk(1,0,double.NaN)),"invalid_disk_inputs_rejected");
    var radians=new Vector3(.3f,.7f,-.2f);var input=new Vector3(.8f,.2f,-.5f);
    var sequential=Vector3.Transform(Vector3.Transform(Vector3.Transform(input,Quaternion.CreateFromAxisAngle(Vector3.UnitZ,radians.Z)),Quaternion.CreateFromAxisAngle(Vector3.UnitX,radians.X)),Quaternion.CreateFromAxisAngle(Vector3.UnitY,radians.Y));
    Check(Vector3.Distance(Vector3.Transform(input,WenshuParticleTimeline.UnityEulerZxy(radians)),sequential)<1e-6f,"declared_general_unity_zxy_rotation");
    var tracks=profile.GetProperty("Tracks").EnumerateArray().ToArray();
    Check(tracks.Length==123&&tracks.Select(t=>(t.GetProperty("Path").GetString(),t.GetProperty("Kind").GetString())).Distinct().Count()==123,"all123_original_tracks_unique");
    int sampleIndex=0;
    foreach(var row in oracle.GetProperty("Curves").EnumerateArray())
    {
        var t=tracks[row.GetProperty("Track").GetInt32()];var values=row.GetProperty("Values");double time=row.GetProperty("Time").GetDouble();
        for(int component=0;component<values.GetArrayLength();component++)
        {
            int c=component;var curve=new UnitySourceCurve(t.GetProperty("Keys").EnumerateArray().Select(k=>new UnitySourceCurve.Key(k[0].GetDouble(),k[1][c].GetDouble(),k[2][c].GetDouble(),k[3][c].GetDouble())));
            Check(Near(curve.Sample(time),values[c].GetDouble()),$"source_hermite_{sampleIndex}_{c}");
        }
        sampleIndex++;
    }
    for(int i=0;i<tracks.Length;i++)
    {
        var t=tracks[i];int dims=t.GetProperty("Kind").GetString()=="Rotation"?4:3;var keys=t.GetProperty("Keys").EnumerateArray().ToArray();
        Check(Enumerable.Range(0,dims).All(c=>
        {
            var curve=new UnitySourceCurve(keys.Select(k=>new UnitySourceCurve.Key(k[0].GetDouble(),k[1][c].GetDouble(),k[2][c].GetDouble(),k[3][c].GetDouble())));
            return Near(curve.Sample(.75),keys[^1][1][c].GetDouble())&&Near(curve.Sample(1),keys[^1][1][c].GetDouble());
        }),"source_tail_hold_"+i);
    }
    foreach(var layer in profile.GetProperty("Layers").EnumerateArray().Skip(1))
    {
        var curve=UnitySourceCurve.Read(layer.GetProperty("SizeCurve"));
        Check(curve.Sample(0)>0&&Near(curve.Sample(1),1),"original_size_curve_"+layer.GetProperty("Id").GetString());
    }
    Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks=checks.Count,assertions=checks,scope="source-curves-and-declared-new-emission-policy",realHost=false,unityNativeParity=false}));
    return 0;
}
catch(Exception e){Console.WriteLine(JsonSerializer.Serialize(new{passed=false,error=e.ToString(),checks=checks.Count,assertions=checks}));return 1;}
