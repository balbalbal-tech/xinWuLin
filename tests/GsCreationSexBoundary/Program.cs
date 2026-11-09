using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
string repo=args.Single();string path=typeof(StoredAdventurePlayer).Assembly.Location;
if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant()!="9a563c34657eff7dd46b8fcf36e5cb5bad6f617175cbc5270f2550f69d3060be")throw new Exception("unverified_host_types");
int checks=0;void Check(bool ok,string n){if(!ok)throw new Exception(n);checks++;Console.WriteLine("PASS "+n);}void Reject(Action a,string n){try{a();}catch(InvalidDataException){Check(true,n);return;}throw new Exception("accepted_"+n);}
Check(typeof(AdventureInitialPolicy).Assembly==typeof(Program).Assembly,"actual_current_policy_source_compiled_not_old_policy_dll");
foreach(var gender in new[]{"male","female"})
{
 uint appearance=gender=="male"?1011u:10212u;string policy=gender=="male"?AdventureInitialPolicy.Id:AdventureInitialPolicy.FemaleId;int version=gender=="male"?1:2;
 var p=AdventureInitialPolicy.NewPlayer(44,DateTimeOffset.UnixEpoch,appearance,gender);
 Check(AdventureInitialPolicy.ProfileValid(p)&&AdventureInitialPolicy.PresentationValid(appearance,gender)&&AdventureInitialPolicy.RequestPolicyValid(policy,version,gender),"real_fresh_policy_identity_"+gender);
 Check(p.Gender==gender&&AdventureInitialPolicy.SourceSex(p.Gender)==(gender=="male"?1:2),"original_source_sex_from_explicit_gender_"+gender);
 Check(p.Experience==0&&p.Tasks.Values.All(x=>x==0)&&p.Inventory.BagSlots.All(x=>x==0)&&p.CharacterGeneration==1,"no_prerequisite_progress_or_items_"+gender);
 var cold=JsonSerializer.Deserialize<StoredAdventurePlayer>(JsonSerializer.Serialize(p))!;
 Check(AdventureInitialPolicy.ProfileValid(cold)&&cold.Gender==gender&&cold.AppearanceId==appearance&&cold.PolicySha256==p.PolicySha256,"in_memory_codec_preserves_identity_"+gender);
 cold.Gender=gender=="male"?"female":"male";Check(!AdventureInitialPolicy.ProfileValid(cold),"reject_gender_relabel_only_"+gender);
 cold.Gender=gender;cold.AppearanceId=gender=="male"?10212u:1011u;Check(!AdventureInitialPolicy.ProfileValid(cold),"reject_other_cosmetic_"+gender);
 cold.AppearanceId=appearance;cold.PolicySha256=new('f',64);Check(!AdventureInitialPolicy.ProfileValid(cold),"reject_policy_hash_"+gender);
 cold.PolicySha256=p.PolicySha256;cold.PolicyVersion=99;Check(!AdventureInitialPolicy.ProfileValid(cold),"reject_policy_version_"+gender);
 Check(!AdventureInitialPolicy.RequestPolicyValid(policy,version,gender=="male"?"female":"male"),"reject_cross_sex_creation_request_"+gender);
}
foreach(string value in new[]{"","Male","Female","MALE"," female","female ","1","2","career1","career2","unknown"})
{
 Check(!AdventureInitialPolicy.GenderValid(value),"noncanonical_gender_"+value);Reject(()=>AdventureInitialPolicy.SourceSex(value),"no_implicit_sex_alias_"+value);
 var unadmitted=AdventureInitialPolicy.NewPlayer(44,DateTimeOffset.UnixEpoch,1011,value);Check(!AdventureInitialPolicy.ProfileValid(unadmitted),"unchecked_constructor_is_not_admission_"+value);
}
Check(!AdventureInitialPolicy.GenderValid(null)&&!AdventureInitialPolicy.PresentationValid(1011,null),"missing_identity_fails_closed");
Check(AdventureInitialPolicy.RequestDigest("角色",1011,"male")!=AdventureInitialPolicy.RequestDigest("角色",10212,"female"),"creation_digest_binds_gender_and_visual");
Check(AdventureInitialPolicy.Sha256!=AdventureInitialPolicy.FemaleSha256,"distinct_creation_policies_not_relabeling");
Console.WriteLine("POLICY_SOURCE_SHA256 "+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(repo,"server-business/Online/Adventure/AdventureInitialPolicy.cs")))).ToLowerInvariant());
Console.WriteLine($"GS_CREATION_SEX_BOUNDARY {checks} PASS; actual Adventure policy component, no Store/session/profile16 migration");
