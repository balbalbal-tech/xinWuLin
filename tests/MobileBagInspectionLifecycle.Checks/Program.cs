using System.Text.Json;
using Jianxia2.Client.UI;
internal static class Program
{
    private static int Main(string[] args)
    {
        if(args.Length!=1)return 2;
        string? error=null;int exit=0;
        try{GameUi.RunChecks();if(GameUi.Completed.Count!=12)throw new InvalidOperationException("incomplete_checks");}
        catch(Exception e){error=e.ToString();exit=1;Console.Error.WriteLine(error);}
        var result=new{schema=1,status=exit==0?"READONLY_EQUIPMENT_UI_CONTRACT_PASSED":"FAILED",checks=GameUi.Completed,check_count=GameUi.Completed.Count,observations=GameUi.Observations,error,native_executed=false,network_executed=false,production_changed=false,
            scope="Whole production inspection UI/display/DTO plus exact formatter, enum and helpers. Explicit managed Godot/Prefab/equipment-state collaborators, no original constructor/GetImage, TCP/Auth/Store or server writes. Not native lifecycle, font layout, admission or full Client validation."};
        File.WriteAllText(args[0],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+result.status+" "+result.check_count);return exit;
    }
}
