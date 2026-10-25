using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Training;
using System.Security.Cryptography;
using System.Text;

string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
byte[] master=File.ReadAllBytes(Path.Combine(root,"native","skills.txt"));
byte[] helper=File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua"));
byte[] script=File.ReadAllBytes(Path.Combine(root,"npc701","701.lua"));
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine(label+":ok");}
void Reject(Action action,string error)
{
    try{action();throw new Exception("not_rejected:"+error);}
    catch(Exception ex) when(ex is InvalidDataException or NotSupportedException){Check(ex.Message==error,error);}
}
var p=MobileNpc701OriginalParameters.Read(701,2,master,helper,script);
Check(p.Coefficients==new FactorCoefficients(0,0,0,0,0,0,100,0,0)&&p.Maximum==0,"exact_L2_factor_vector");
Check((p.PA,p.PB,p.PC,p.PD,p.PX)==(0,0,0,100,100),"exact_helper_probability_defaults");
Check(MobileNpc701OriginalParameters.Current==p&&ReferenceEquals(MobileNpc701OriginalParameters.Current,MobileNpc701OriginalParameters.Current),"deployed_originals_cached_immutable");
foreach(int id in new[]{0,700,702})Reject(()=>MobileNpc701OriginalParameters.Read(id,2,[],[],[]),"npc701_original_L2_only");
foreach(int level in new[]{0,1,3,20,21})Reject(()=>MobileNpc701OriginalParameters.Read(701,level,[],[],[]),"npc701_original_L2_only");
for(int i=0;i<3;i++)
{
    byte[][] inputs=[master.ToArray(),helper.ToArray(),script.ToArray()];inputs[i][inputs[i].Length/2]^=1;
    Reject(()=>MobileNpc701OriginalParameters.Read(701,2,inputs[0],inputs[1],inputs[2]),"npc701_original_source_identity");
    inputs=[master.ToArray(),helper.ToArray(),script.ToArray()];inputs[i]=inputs[i][..^1];
    Reject(()=>MobileNpc701OriginalParameters.Read(701,2,inputs[0],inputs[1],inputs[2]),"npc701_original_source_identity");
}
Check(MobileNpc701PracticeSource.SkillId==701&&MobileNpc701PracticeSource.SkillLevel==2&&MobileNpc701PracticeSource.Attack==8&&MobileNpc701PracticeSource.RangeMetres==3,"unchanged_finite_practice_constants");
string Digest(string s)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(s))).ToLowerInvariant();
Check(MobileNpc701PracticeSource.SourceSha256==Digest(MobileNpc701PracticeSource.SourcePins)&&MobileNpc701RootSource.SourceSha256==MobileNpc701PracticeSource.SourceSha256,"unchanged_source_identity_contract");
Console.WriteLine($"PASS checks={checks}; pure configuration/static vectors only; Resolve/RNG/gameplay not invoked");
