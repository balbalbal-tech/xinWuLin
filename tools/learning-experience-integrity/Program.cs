using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length is <1 or >2)throw new ArgumentException("Usage: LearningExperienceIntegrity <repository-root> [luohan-teacher-base64]");
string root=Path.GetFullPath(args[0]);string teacherRoot=Path.Combine(root,"server-business/Online/CombatSkills/Resources/teacher");
byte[] helper=File.ReadAllBytes(Path.Combine(teacherRoot,"skill_tree.lua"));
byte[] luohan=Convert.FromBase64String(File.ReadAllText(args.Length==2?args[1]:Path.Combine(teacherRoot,"luohan35.source.base64")));
byte[] other=File.ReadAllBytes(Path.Combine(teacherRoot,"teacher.lua"));
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
var parameters=new[]{SourceLearningExperienceParameters.Parse(luohan,helper,"38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3",35),SourceLearningExperienceParameters.Parse(other,helper,"dade0a4b34c7c095f5888fd2120bf0a4fb9add8a911ed1c5a8f6fe48fd3863e7",1228)};
long[][] expected=[[1500,1500,2700,5100,8700,13500,19500],[90000,90000,114000,162000,234000,330000,450000,594000]];
int comparisons=0,rejected=0;
for(int i=0;i<2;i++)
{
    Check(parameters[i].MaximumLevel==expected[i].Length,"unchanged_maximum");
    for(int current=0;current<expected[i].Length;current++){Check(parameters[i].Cost(current)==expected[i][current],"old_experience_equivalence");comparisons++;}
    foreach(int bad in new[]{int.MinValue,-1,expected[i].Length,int.MaxValue})
    {bool fail=false;try{_=parameters[i].Cost(bad);}catch(ArgumentOutOfRangeException){fail=true;}Check(fail,"current_level_domain");rejected++;}
}
foreach(var teacher in new[]{Array.Empty<byte>(),luohan.Concat(new byte[]{32}).ToArray()})Reject(()=>SourceLearningExperienceParameters.Parse(teacher,helper,Hash(luohan),35));
Reject(()=>SourceLearningExperienceParameters.Parse(luohan,helper.Concat(new byte[]{32}).ToArray(),Hash(luohan),35));
Reject(()=>SourceLearningExperienceParameters.Parse(luohan,helper,Hash(luohan),99999));
const string basis="SKILLS={\n[35]={levelless={3,1,0,34,1},[1]={1,12,1500,30},[2]={2,15,1200,30},[3]={7,30,0,30},}\n}";
foreach(string invalid in new[]{basis.Replace("[2]","[1]"),basis.Replace("1200","01200"),basis.Replace("1200","-1"),basis.Replace("1200","2147483648"),basis.Replace("[3]={7,30,0,30},",""),basis.Replace("levelless={3,1,0,34,1}","levelless={3,1,0}"),basis.Replace("[3]={7","[3]={2"),basis.Replace("1200,30}","1200,30,,}"),basis.Replace("[3]={7,30,0,30},","[3]={7,30,0,30},unknown=RunLua(),")})
{byte[] bytes=Encoding.ASCII.GetBytes(invalid);Reject(()=>SourceLearningExperienceParameters.Parse(bytes,helper,Hash(bytes),35));}
Console.WriteLine(JsonSerializer.Serialize(new{status="LEARNING_EXPERIENCE_SOURCE_PARAMETER_INTEGRITY_PASS",sourceSkillIds=new[]{35,1228},parameters,experienceComparisons=comparisons,rejectedCases=rejected,learningLevelInterpolationChanged=false,learningAdmissionChanged=false,gameplayExecuted=false,luaExecuted=false}));
void Reject(Action action){bool fail=false;try{action();}catch(InvalidDataException){fail=true;}Check(fail,"malformed_or_unpinned_teacher");rejected++;}
static void Check(bool value,string name){if(!value)throw new InvalidDataException(name);}
