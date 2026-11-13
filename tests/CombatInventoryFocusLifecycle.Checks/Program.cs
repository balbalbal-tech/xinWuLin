using System.Text.Json;
using Jianxia2.Client.UI;
string? error=null;
try{GameUi.Run();}catch(Exception e){error=e.ToString();}
var report=new{schema=1,status=error is null?"PASSED":"FAILED",groups=GameUi.Groups,details=GameUi.Details,
group_count=GameUi.Groups.Count,assertions=GameUi.Details.Count,error,production_changed=false,native_executed=false,request_executed=false,
scope="Unchanged exact GameUi close/reset/keyboard-focus methods and selection-reset span with real State/Item DTOs; explicit managed Godot/Prefab/viewport/modal collaborators. No native construction, rendering, GetImage, item request or server execution."};
File.WriteAllText(args.Single(),JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");
Console.WriteLine("RESULT "+report.status+" "+report.group_count);
return error is null?0:1;
