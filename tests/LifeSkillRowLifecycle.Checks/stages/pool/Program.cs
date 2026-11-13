using System;
using System.IO;
using System.Text.Json;
using Jianxia2.Client.UI;
internal static class Program
{
    private static int Main(string[] args)
    {
#if CANDIDATE
        const string mode="candidate",success="CANDIDATE_LIFE_ROW_POOL_PASSED";const int count=29;
#else
        const string mode="baseline",success="BASELINE_SNAPSHOT_GROWTH_OBSERVED";const int count=1;
#endif
        if(args.Length!=2||args[0]!=mode)return 2;
        string? error=null;int exit=0;
        try{GameUi.RunChecks();if(GameUi.Completed.Count!=count)throw new InvalidOperationException("incomplete_checks");}
        catch(Exception e){error=e.ToString();exit=1;Console.Error.WriteLine(error);}
        var r=new{schema=1,mode,status=exit==0?success:"FAILED",checks=GameUi.Completed,check_count=GameUi.Completed.Count,observations=GameUi.Observations,error,native_executed=false,
          scope="Whole before/candidate Life UI, unchanged complete fenced OpenOrdinaryCrafting method, real admission model/Shared DTO; explicit managed Godot/Prefab/icon/queue/exception boundaries. Allocation and callback semantics only, no native pointer timing or atlas/resource-leak proof."};
        File.WriteAllText(args[1],JsonSerializer.Serialize(r,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+r.status+" "+r.check_count);return exit;
    }
}
