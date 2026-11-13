using System;
using System.IO;
using System.Text.Json;
using Jianxia2.Client.UI;
internal static class Program
{
    private static int Main(string[] args)
    {
#if CANDIDATE
        const string mode="candidate",success="CANDIDATE_LIFECYCLE_CONTRACT_PASSED";
        const int expected=16;
#else
        const string mode="baseline",success="BASELINE_GROWTH_OBSERVED";
        const int expected=1;
#endif
        if(args.Length!=2||args[0]!=mode){Console.Error.WriteLine("usage: mode output.json");return 2;}
        string? error=null;int code=0;
        try{GameUi.RunChecks();if(GameUi.Completed.Count!=expected)throw new InvalidOperationException("incomplete_cases");}
        catch(Exception ex){error=ex.ToString();code=1;Console.Error.WriteLine(error);}
        var result=new {schema=1,mode,status=code==0?success:"FAILED",check_count=GameUi.Completed.Count,
            checks=GameUi.Completed,observations=GameUi.Observations,error,native_executed=false,
            scope="Whole GameUi skills and tooltip partials plus real ShortcutBook; controlled managed Godot/Prefab/Hint collaborators. No native press cancellation, renderer, prefab construction or resource release proof."};
        File.WriteAllText(args[1],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine("RESULT "+result.status+" "+result.check_count);return code;
    }
}
