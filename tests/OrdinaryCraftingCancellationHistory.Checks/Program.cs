using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.UI;
internal static class Program
{
    private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static int Main(string[] args)
    {
        if(args.Length!=5)return 2;
        string mode=args[0],output=args[1];string? error=null,baselineSha=null;int exit=0;
        object? regression=null;string? oracleBeforeSha=null,oracleCandidateSha=null;
        try{
            if(mode is not("before" or "candidate"))throw new InvalidOperationException("mode");
            byte[] rawOldBefore=File.ReadAllBytes(args[3]),rawOldCandidate=File.ReadAllBytes(args[4]);
            oracleBeforeSha=Hash(rawOldBefore);oracleCandidateSha=Hash(rawOldCandidate);
            using var oldBefore=JsonDocument.Parse(rawOldBefore);using var oldCandidate=JsonDocument.Parse(rawOldCandidate);
            if(oldBefore.RootElement.GetProperty("status").GetString()!="BASELINE_GAPS_OBSERVED"||
                oldCandidate.RootElement.GetProperty("status").GetString()!="ELIGIBILITY_HINT_MANAGED_PASSED")throw new InvalidOperationException("original oracle status");
            var oldMatrix=JsonSerializer.Deserialize<Observation[]>(oldBefore.RootElement.GetProperty("matrix").GetRawText())!;
            GameUi.ResetChecks();GameUi.Run("candidate",oldMatrix);
            foreach(var (name,value) in new(string,object)[]{("checks",GameUi.Completed),("observations",GameUi.Assertions),("matrix",GameUi.Matrix)}){
                using var actual=JsonDocument.Parse(JsonSerializer.Serialize(value));
                using var expected=JsonDocument.Parse(oldCandidate.RootElement.GetProperty(name).GetRawText());
                if(JsonSerializer.Serialize(actual.RootElement)!=JsonSerializer.Serialize(expected.RootElement))throw new InvalidOperationException("legacy oracle "+name);
            }
            if(GameUi.Completed.Count!=12)throw new InvalidOperationException("legacy incomplete");
            regression=new{checks=GameUi.Completed.ToArray(),observations=GameUi.Assertions.ToArray(),matrix=GameUi.Matrix.ToArray(),check_count=12};
            GameUi.ResetChecks();
            Observation[]? baseline=null;
            if(mode=="candidate"){
                byte[] raw=File.ReadAllBytes(args[2]);baselineSha=Hash(raw);using var doc=JsonDocument.Parse(raw);
                if(doc.RootElement.GetProperty("status").GetString()!="CANCELLATION_BASELINE_GAPS_OBSERVED")throw new InvalidOperationException("baseline status");
                baseline=JsonSerializer.Deserialize<Observation[]>(doc.RootElement.GetProperty("matrix").GetRawText());
            }
            GameUi.RunCancellation(mode,baseline);
            if(GameUi.Completed.Count!=(mode=="before"?2:12))throw new InvalidOperationException("incomplete cancellation checks");
        }catch(Exception e){error=e.ToString();exit=1;Console.Error.WriteLine(error);}
        var result=new{schema=1,mode,status=exit==0?(mode=="before"?"CANCELLATION_BASELINE_GAPS_OBSERVED":"CANCELLATION_HISTORY_MANAGED_PASSED"):"FAILED",
            checks=GameUi.Completed,check_count=GameUi.Completed.Count,observations=GameUi.Assertions,matrix=GameUi.Matrix,
            regression,oracle_before_sha256=oracleBeforeSha,oracle_candidate_sha256=oracleCandidateSha,baseline_sha256=baselineSha,error,
            native_executed=false,network_executed=false,
            scope="Whole actual Show/UI methods, real DTO and Queue.Known; explicit managed Godot/Prefab/icon/life doubles. Fresh is a supplied Show parameter, not new network Accepted validation. No original constructor/GetImage, server writes, refunds or native layout."};
        File.WriteAllText(output,JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+result.status+" "+result.check_count);return exit;
    }
}
