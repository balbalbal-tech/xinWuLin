using System.Text.Json;
using System.Buffers.Binary;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.Shared;

// Actual production decorator and shared compact codec. Synthetic identity-only
// OnlineState fixtures; no durable service transaction, server socket or UI claim.
if(args.Length!=1)throw new ArgumentException("UNIQUE_OUTPUT_DIRECTORY");
string output=Path.GetFullPath(args[0]);
if(File.Exists(output)||Directory.Exists(output))throw new IOException("fresh_output_required");
Directory.CreateDirectory(output);var checks=new List<string>();bool passed=false;string? error=null;
void Check(bool yes,string label){if(!yes)throw new InvalidDataException(label);checks.Add(label);Console.WriteLine("PASS YULONG_HOST "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,label);}
try
{
    var source=CombatTestCatalog.Definitions.Single(s=>s.SkillId==2328);
    var rules=CombatTestCombatRules.Load(null);
    Check(CombatTestCombatService.Executable(source),"existing2328_server_executable_unchanged");
    Check(source.WeaponRequirement==1,"original_weapon0_mask1");
    foreach(var body in new[]{(Appearance:1011u,Gender:"male",Coverage:"original-main-stage-only"),(Appearance:10212u,Gender:"female",Coverage:"unbound"),(Appearance:1011u,Gender:"female",Coverage:"unbound")})
    {
        var state=new OnlineState();state.AdventurePlayers.Add(1,new StoredAdventurePlayer{CharacterId=1,CharacterGeneration=1,AppearanceId=body.Appearance,Gender=body.Gender});
        var view=BusinessServer.DecorateCombatTestSkill(state,1,CombatTestCatalog.View(source,1),rules);
        string id=body.Appearance+"_"+body.Gender;
        Check(view is {Executable:true,ExecutionKind:"test-proxy-single-impact",SourceClientSkillId:1034,Level:1,WeaponRequirement:1}&&view.VisualCoverage==body.Coverage,"actual_production_decorator_"+id);
        byte[] wire=CombatTestSkillSyncCodec.Encode(new[]{view});var row=CombatTestSkillSyncCodec.Decode(wire,1).Single();
        Check(wire.Length==16&&wire[6]==0&&wire[7]==(body.Coverage=="unbound"?0:8)&&BinaryPrimitives.ReadInt32LittleEndian(wire.AsSpan(8))==1034,"exact_existing_compact_wire_indices_"+id);
        Check(row.SkillId==2328&&row.SourceClientSkillId==1034&&row.Executable&&row.ExecutionKind=="test-proxy-single-impact"&&row.VisualCoverage==body.Coverage,"actual_codec_roundtrip_"+id);
        Reject(()=>CombatTestSkillSyncCodec.Encode(new[]{view with{ExecutionKind="test-proxy-circle-pulse"}}),"no2439_circle_encode_for2328_"+id);
        var bad=(byte[])wire.Clone();bad[6]=6;Reject(()=>CombatTestSkillSyncCodec.Decode(bad,1),"no2439_circle_decode_for2328_"+id);
        Reject(()=>CombatTestSkillSyncCodec.Encode(new[]{view with{VisualCoverage="yulong-invented-full-gameplay"}}),"unchanged_visual_whitelist_reject_unknown_"+id);
    }
    passed=true;
}
catch(Exception e){error=e.ToString();Console.Error.WriteLine(error);}
File.WriteAllText(Path.Combine(output,"RESULT.json"),JsonSerializer.Serialize(new{passed,error,checks=checks.Count,assertions=checks,actualProductionDecorator=true,actualCompactCodec=true,syntheticIdentityFixtures=true,actualTcp=false,actualUi=false,originalSector=false,originalGsSubchain=false,originalSkillNumbers=false},new JsonSerializerOptions{WriteIndented=true}));
return passed?0:1;
