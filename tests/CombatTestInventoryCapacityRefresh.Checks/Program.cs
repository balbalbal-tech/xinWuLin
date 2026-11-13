using System.Text.Json;
using Jianxia2.Client.UI;
#if BEFORE
const string variant="before";
#else
const string variant="candidate";
#endif
string? error=null;
try{GameUi.Run();}catch(Exception e){error=e.ToString();}
var report=new{schema=1,variant,status=error is null?"PASSED":"FAILED",groups=GameUi.Groups,details=GameUi.Details,group_count=GameUi.Groups.Count,assertions=GameUi.Details.Count,error,
scope="Exact complete UI Observe method, whole inventory gate/summary and State/Item records; explicit UI and unused peripheral DTO doubles. No native, original construction, requests or server admission."};
File.WriteAllText(args.Single(),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine("RESULT "+variant+" "+report.status+" "+report.group_count);
return error is null?0:1;
