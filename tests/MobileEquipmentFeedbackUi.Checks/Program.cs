
using System.Text.Json;
using Jianxia2.Client.UI;
internal static class Program
{
    private static int Main(string[] args)
    {
        if(args.Length!=1)return 2;string? error=null;int exit=0;
        try{GameUi.Run();if(GameUi.Groups.Count!=4)throw new InvalidOperationException("incomplete");}
        catch(Exception e){error=e.ToString();Console.Error.WriteLine(error);exit=1;}
        var result=new{schema=1,status=exit==0?"EQUIPMENT_FEEDBACK_UI_CONTRACT_PASSED":"FAILED",groups=GameUi.Groups,details=GameUi.Details,
            group_count=GameUi.Groups.Count,assertions=GameUi.Groups.Sum(x=>x.Assertions),error,native_executed=false,network_executed=false,production_changed=false,
            scope="Whole real UI/feedback methods including Render on explicit empty-layout/state/notice doubles. No packet-state validation, request, original resource constructor/GetImage, native or server execution."};
        File.WriteAllText(args[0],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+result.status+" "+result.group_count);return exit;
    }
}
