using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
if(args.Length!=1)throw new ArgumentException("Usage: SkillTableParameterIntegrity <repository-root>");
string root=Path.GetFullPath(args[0]);
using var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-costs.json")));
var pin=manifest.RootElement.GetProperty("table");string local=pin.GetProperty("localPath").GetString()!;
if(Path.IsPathRooted(local)||local.Split('/').Any(x=>x is "." or ".."))throw new InvalidDataException("table_path");
byte[] bytes=File.ReadAllBytes(Path.Combine(root,"config/runtime-skill-sources",local));
Check(bytes.Length==pin.GetProperty("bytes").GetInt32()&&Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==pin.GetProperty("sha256").GetString(),"original_table_identity");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var lines=new List<byte[]>();int start=0;
for(int i=0;i<=bytes.Length;i++)if(i==bytes.Length||bytes[i]==10){int count=i-start;if(count>0&&bytes[i-1]==13)count--;lines.Add(bytes.AsSpan(start,count).ToArray());start=i+1;}
string[] Decode(byte[] line)=>Encoding.GetEncoding("GB18030").GetString(line).Split('\t');
using var catalog=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root,"server-business/Online/ActiveSkills/Resources/source-skill-catalog-v1.json")));
var columns=catalog.RootElement.GetProperty("columns").EnumerateArray().Select(x=>x.GetString()!).ToArray();
Check(Decode(lines[0]).SequenceEqual(columns),"original_column_identity");
var expected=new Dictionary<int,SourceSkillTableParameters>{{35,new(1,144,4)},{177,new(1,96,0)},{178,new(0,96,0)},{36,new(1,160,3)},{179,new(1,96,0)},{180,new(0,96,0)},{38,new(1,96,3)},{182,new(1,96,0)},{39,new(1,96,2)},{184,new(1,96,0)},{185,new(0,96,0)},{46,new(0,600,18)}};
var result=new List<object>();int rejects=0;int levelRows=0;
foreach(var item in expected)
{
    var row=catalog.RootElement.GetProperty("skills").EnumerateArray().Single(x=>x.GetProperty("sourceSkillId").GetInt32()==item.Key);
    byte[] original=lines[row.GetProperty("sourceLine").GetInt32()-1];
    Check(Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant()==row.GetProperty("rawRowSha256").GetString(),"source_line_identity");
    string[] cells=row.GetProperty("cells").EnumerateArray().Select(x=>x.GetString()!).ToArray();Check(Decode(original).SequenceEqual(cells),"original_cell_identity");
    var value=SourceSkillTableParameters.Compile(columns,cells);Check(value==item.Value,"existing_table_parameter_parity");
    int levels=item.Key is 35 or 177 or 178?7:1;levelRows+=levels;result.Add(new{sourceSkillId=item.Key,existingLevels=levels,parameters=value});
    foreach(var change in new[]{(17,""),(17,"2"),(17,"01"),(26,"-1"),(26,"+1"),(26,"2147483648"),(39,"0"),(39," 96")})
    {var copy=cells.ToArray();copy[change.Item1]=change.Item2;Reject(()=>SourceSkillTableParameters.Compile(columns,copy));}
    Reject(()=>SourceSkillTableParameters.Compile(columns,cells[..60]));
    var wrong=columns.ToArray();wrong[26]="NextSkillWaitTime";Reject(()=>SourceSkillTableParameters.Compile(wrong,cells));
}
Console.WriteLine(JsonSerializer.Serialize(new{status="SKILL_TABLE_PARAMETER_SOURCE_INTEGRITY_PASS",sourceIds=result.Count,existingLevelRows=levelRows,parameters=result,rejectedCases=rejects,gameplayExecuted=false,rngExecuted=false,hostEntryPointExecuted=false}));
void Reject(Action action){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid_table_parameters");rejects++;}
static void Check(bool condition,string name){if(!condition)throw new InvalidDataException(name);}
