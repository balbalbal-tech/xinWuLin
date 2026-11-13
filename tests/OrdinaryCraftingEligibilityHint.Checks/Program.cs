using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.UI;
internal static class Program
{
    private static int Main(string[] args)
    {
        if(args.Length!=3)return 2;
        string mode=args[0],output=args[1];string? error=null,baselineSha=null;int exit=0;
        try{
            Observation[]? baseline=null;
            if(mode=="candidate"){
                byte[] raw=File.ReadAllBytes(args[2]);baselineSha=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
                using var doc=JsonDocument.Parse(raw);
                if(doc.RootElement.GetProperty("status").GetString()!="BASELINE_GAPS_OBSERVED")throw new InvalidOperationException("baseline status");
                baseline=JsonSerializer.Deserialize<Observation[]>(doc.RootElement.GetProperty("matrix").GetRawText());
            }
            GameUi.Run(mode,baseline);
            if(GameUi.Completed.Count!=(mode=="before"?2:12))throw new InvalidOperationException("incomplete");
        }catch(Exception e){error=e.ToString();exit=1;Console.Error.WriteLine(error);}
        var result=new{schema=1,mode,status=exit==0?(mode=="before"?"BASELINE_GAPS_OBSERVED":"ELIGIBILITY_HINT_MANAGED_PASSED"):"FAILED",
            checks=GameUi.Completed,check_count=GameUi.Completed.Count,observations=GameUi.Assertions,matrix=GameUi.Matrix,baseline_sha256=baselineSha,error,
            native_executed=false,network_executed=false,scope="Whole actual Show/UI methods, real crafting DTO and Queue.Known with explicit managed Godot/Prefab/icon/life collaborators. No original constructor/GetImage, native layout, request execution, server writes or cancellation-receipt interpretation."};
        File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+result.status+" "+result.check_count);return exit;
    }
}
