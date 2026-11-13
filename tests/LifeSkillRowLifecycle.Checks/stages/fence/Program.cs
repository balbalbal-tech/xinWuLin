using System;
using System.IO;
using System.Text.Json;
using Jianxia2.Client.UI;
internal static class Program
{
    private static int Main(string[] args)
    {
#if CANDIDATE
        const string mode="candidate",success="CANDIDATE_TAB_PANEL_FENCE_PASSED";const int count=19;
#else
        const string mode="baseline",success="BASELINE_OLD_TAB_REDIRECT_OBSERVED";const int count=1;
#endif
        if(args.Length!=2||args[0]!=mode)return 2;
        string? error=null;int exit=0;
        try{GameUi.RunChecks();if(GameUi.Completed.Count!=count)throw new InvalidOperationException("incomplete_checks");}
        catch(Exception e){error=e.ToString();exit=1;Console.Error.WriteLine(error);}
        var r=new{schema=1,mode,status=exit==0?success:"FAILED",checks=GameUi.Completed,check_count=GameUi.Completed.Count,observations=GameUi.Observations,error,native_executed=false,
          scope="Whole verified Tab LifeSkillJournal, exact complete before/candidate OpenOrdinaryCrafting method, real admission model/Shared DTO; managed Godot/Prefab/icon/queue boundaries. Manually invoked late delegate, not a native signal reproduction. No original construction/GetImage or crafting permission execution."};
        File.WriteAllText(args[1],JsonSerializer.Serialize(r,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+r.status+" "+r.check_count);return exit;
    }
}
