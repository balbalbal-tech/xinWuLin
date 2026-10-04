using System.Text.Json;
using Jianxia2.Server.GS.LuaContextSelection;
using Fragment = Jianxia2.Server.GS.LuaContextSelection.Recovered_ContextSelectionFragment;
using Word = Jianxia2.Server.GS.LuaContextSelection.New_ObservedContextWord;
using Blocks = Jianxia2.Server.GS.LuaContextSelection.Recovered_ContextProducerWords;

static class Program
{
    static int checks, scenarios;
    static readonly List<object> vectors = [];
    static void Check(bool value, string name) { checks++; if (!value) throw new Exception(name); }
    static void Scenario(string name, Action body) { body(); scenarios++; Console.WriteLine("PASS " + name); }
    static void Main(string[] args)
    {
        string output = args.Single(); Directory.CreateDirectory(output);
        Scenario("original provenance enum values preserved", () => {
            Check((int)New_WordEvidence.Unobserved == 0 && (int)New_WordEvidence.ExplicitPriorObservation == 1 &&
                (int)New_WordEvidence.SourceOldSelectionStoreAtF86d21 == 2 && (int)New_WordEvidence.SourceRequestedSelectionStoreAtF86d2a == 3, "prior values unchanged");
            Check(Enum.GetValues<New_WordEvidence>().Length == 11 && (int)New_WordEvidence.SourceColdSelectionStoreAtF8e71b == 10 && (int)New_WordEvidence.SourceInitialContextCountStoreAtF8e4f4 == 8 && (int)New_WordEvidence.SourceInitialContextSelectionStoreAtF8e502 == 9, "exact reviewed producer and initial-context evidence values");
        });
        Scenario("normal publication writes the same held words in source order", () => {
            var f = Fragment.NewFromObservedWords(7, 2); var count = f.CountAtD4; var current = f.SelectionAtD8; var outputWord = Word.NewFromObservation(null);
            var r = Blocks.Recovered_PublishAtF86ba4(f, outputWord);
            Check(r.Outcome == Recovered_ContextWordOutcome.ReachedF86bdc && r.SelectedIndex == 7 && r.OldOutputStoreValue == 2, "normal source boundary");
            Check(ReferenceEquals(count, f.CountAtD4) && ReferenceEquals(current, f.SelectionAtD8), "identity retained");
            Check(count.Observe() == new New_WordObservation(8, New_WordEvidence.SourceContextCountStoreAtF86bd6) && current.Observe() == new New_WordObservation(7, New_WordEvidence.SourceNewContextSelectionStoreAtF86bc9), "held mutations/provenance");
            Check(outputWord.Observe() == new New_WordObservation(2, New_WordEvidence.SourceOldSelectionStoreAtF86bb9), "old output provenance");
        });
        Scenario("old-output null skips previous selection read", () => {
            var f = Fragment.NewFromObservedWords(3, null); var r = Blocks.Recovered_PublishAtF86ba4(f);
            Check(r.Outcome == Recovered_ContextWordOutcome.ReachedF86bdc && !r.OldOutputWritten && f.CountAtD4.Observe().Value == 4 && f.SelectionAtD8.Observe().Value == 3, "unknown old current not required");
        });
        Scenario("old current read precedes unknown count and preserves earlier output", () => {
            var f = Fragment.NewFromObservedWords(null, 41); var outputWord = Word.NewFromObservation(99);
            var r = Blocks.Recovered_PublishAtF86ba4(f, outputWord);
            Check(r.Outcome == Recovered_ContextWordOutcome.NewUnobservedCount && r.NewStoppedBeforeInstruction == 0xf86bbf, "stops before count read");
            Check(r.OldOutputWritten && r.OldOutputStoreValue == 41 && outputWord.Observe().Value == 41 && !r.CountWritten && !r.SelectionWritten, "prior source output not rolled back");
            Check(f.CountAtD4.Observe().Value is null && f.SelectionAtD8.Observe().Value == 41, "receiver unchanged at missing count");
        });
        Scenario("old output aliases count and must be re-read", () => {
            foreach (int? prior in new int?[] { null, -123, 99 })
            {
                var f = Fragment.NewFromObservedWords(prior, 17); var r = Blocks.Recovered_PublishAtF86ba4(f, f.CountAtD4);
                Check(r.Outcome == Recovered_ContextWordOutcome.ReachedF86bdc && r.SelectedIndex == 17 && f.CountAtD4.Observe().Value == 18 && f.SelectionAtD8.Observe().Value == 17, "output fills/replaces count before read");
                Check(r.OldOutputStoreValue == 17 && r.OldOutputWritten && r.CountWritten, "first store and later counter store tracked separately");
            }
        });
        Scenario("old output aliases current with distinct output history", () => {
            var f = Fragment.NewFromObservedWords(9, 2); var r = Blocks.Recovered_PublishAtF86ba4(f, f.SelectionAtD8);
            Check(r.OldOutputStoreValue == 2 && r.SelectedIndex == 9 && f.SelectionAtD8.Observe().Value == 9 && f.CountAtD4.Observe().Value == 10, "old output is not final current slot");
        });
        Scenario("missing receiver/current program points and no fabricated zero", () => {
            var outputWord = Word.NewFromObservation(55);
            Check(Blocks.Recovered_PublishAtF86ba4(null, outputWord).NewStoppedBeforeInstruction == 0xf86baf, "nonnull old output reads current first");
            Check(Blocks.Recovered_PublishAtF86ba4(null).NewStoppedBeforeInstruction == 0xf86bbf, "null old output proceeds to count");
            var f = Fragment.NewFromObservedWords(8, null); var r = Blocks.Recovered_PublishAtF86ba4(f, outputWord);
            Check(r.Outcome == Recovered_ContextWordOutcome.NewUnobservedSelection && !r.OldOutputWritten && outputWord.Observe().Value == 55 && f.CountAtD4.Observe().Value == 8, "missing old current preserves state");
        });
        Scenario("DWORD increment wraps and is not a size validation", () => {
            foreach (int count in new[] { int.MinValue, -1, 0, int.MaxValue })
            {
                var f = Fragment.NewFromObservedWords(count, 0); var r = Blocks.Recovered_PublishAtF86ba4(f);
                Check(r.SelectedIndex == count && f.SelectionAtD8.Observe().Value == count && f.CountAtD4.Observe().Value == unchecked(count + 1), "32-bit source stores");
            }
        });
        Scenario("final null output reads nothing even with missing receiver", () => {
            var r = Blocks.Recovered_OutputAtF86caa(null);
            Check(r.Outcome == Recovered_ContextWordOutcome.ReachedReturnZeroAtF86cc1 && !r.NewOutputWritten && r.NewStoppedBeforeInstruction is null, "null final output branch");
            var f = Fragment.NewFromObservedWords(null, null); r = Blocks.Recovered_OutputAtF86caa(f);
            Check(r.Outcome == Recovered_ContextWordOutcome.ReachedReturnZeroAtF86cc1 && f.SelectionAtD8.Observe().Value is null, "no artificial knownness demand");
        });
        Scenario("final output uses only current and supports both field aliases", () => {
            foreach (int mode in new[] { 1, 2, 3 })
            {
                var f = Fragment.NewFromObservedWords(null, 33); var external = Word.NewFromObservation(22); var dest = mode == 1 ? external : mode == 2 ? f.CountAtD4 : f.SelectionAtD8;
                var r = Blocks.Recovered_OutputAtF86caa(f, dest);
                Check(r.Outcome == Recovered_ContextWordOutcome.ReachedReturnZeroAtF86cc1 && r.NewOutputStoreValue == 33 && dest.Observe() == new New_WordObservation(33, New_WordEvidence.SourceNewContextOutputStoreAtF86cbf), "final output alias/provenance");
            }
            var d = Word.NewFromObservation(22); var stop = Blocks.Recovered_OutputAtF86caa(Fragment.NewFromObservedWords(9, null), d);
            Check(stop.NewStoppedBeforeInstruction == 0xf86cb5 && d.Observe().Value == 22, "missing final current stops without output");
        });
        Scenario("same external slot receives old then new index", () => {
            var f = Fragment.NewFromObservedWords(5, 2); var slot = Word.NewFromObservation(null);
            var first = Blocks.Recovered_PublishAtF86ba4(f, slot); Check(slot.Observe().Value == 2, "old output stage");
            var last = Blocks.Recovered_OutputAtF86caa(f, slot); Check(slot.Observe().Value == 5 && first.OldOutputStoreValue == 2 && last.NewOutputStoreValue == 5, "ordered shared external slot");
        });
        Scenario("complete nullable/alias matrix matches independent state oracle", () => {
            int?[] values = [null, int.MinValue, -1, 0, 1, 17, int.MaxValue];
            foreach (bool present in new[] { false, true }) foreach (int? count in values) foreach (int? current in values)
            for (int mode = 0; mode < (present ? 4 : 2); mode++) foreach (bool final in new[] { false, true })
                Compare(present, count, current, mode, final, true);
        });
        Scenario("deterministic full-width differential", () => {
            uint state = 0x39aa176d;
            int Next() { state = unchecked(state * 1664525 + 1013904223); return unchecked((int)state); }
            for (int i = 0; i < 12000; i++) { int count = Next(), current = Next(); for (int mode = 0; mode < 4; mode++) { Compare(true, count, current, mode, false, i < 24); Compare(true, count, current, mode, true, i < 24); } }
        });
        Scenario("existing f86ce1 operates on the same updated fragment", () => {
            var f = Fragment.NewFromObservedWords(3, 1); Blocks.Recovered_PublishAtF86ba4(f);
            var saved = Word.NewFromObservation(null); var r = Recovered_ContextSelection.Recovered_SelectAtF86ce1(f, 1, saved);
            Check(r.OriginalReturn == 0 && saved.Observe().Value == 3 && f.SelectionAtD8.Observe().Value == 1 && f.CountAtD4.Observe().Value == 4, "no detached counter/current projection");
        });
        File.WriteAllText(Path.Combine(output,"word-vectors.json"),JsonSerializer.Serialize(vectors,new JsonSerializerOptions{WriteIndented=true})+"\n");
        File.WriteAllText(Path.Combine(output,"results.json"),JsonSerializer.Serialize(new {scenarios,checks,vectors=vectors.Count,contextArrayImplemented=false,nativeOrLuaExecuted=false},new JsonSerializerOptions{WriteIndented=true})+"\n");
        Console.WriteLine($"PASS {scenarios} scenarios / {checks} checks / {vectors.Count} portable vectors");
    }

    static void Compare(bool present,int? count,int? current,int mode,bool final,bool export)
    {
        var f=present?Fragment.NewFromObservedWords(count,current):null;var ext=Word.NewFromObservation(987);
        var dest=mode switch {0=>null,1=>ext,2=>f!.CountAtD4,_=>f!.SelectionAtD8};
        var r=final?Blocks.Recovered_OutputAtF86caa(f,dest):Blocks.Recovered_PublishAtF86ba4(f,dest);
        // Independent scalar-location oracle. Location IDs preserve aliases; reads occur at source points.
        int?[] words=[present?count:null,present?current:null,987];int target=mode switch{0=>-1,1=>2,2=>0,_=>1};uint? stop=null;int? oldStore=null,newStore=null,index=null;bool old=false,sw=false,cw=false,nw=false;
        Recovered_ContextWordOutcome outcome;
        if(final)
        {
            if(target<0)outcome=Recovered_ContextWordOutcome.ReachedReturnZeroAtF86cc1;
            else if(!present){outcome=Recovered_ContextWordOutcome.NewMissingReceiver;stop=0xf86cb5;}
            else if(words[1] is null){outcome=Recovered_ContextWordOutcome.NewUnobservedSelection;stop=0xf86cb5;}
            else {words[target]=newStore=words[1];nw=true;outcome=Recovered_ContextWordOutcome.ReachedReturnZeroAtF86cc1;}
        }
        else
        {
            outcome=Recovered_ContextWordOutcome.ReachedF86bdc;
            if(target>=0)
            {
                if(!present){outcome=Recovered_ContextWordOutcome.NewMissingReceiver;stop=0xf86baf;}
                else if(words[1] is null){outcome=Recovered_ContextWordOutcome.NewUnobservedSelection;stop=0xf86baf;}
                else {words[target]=oldStore=words[1];old=true;}
            }
            if(stop is null)
            {
                if(!present){outcome=Recovered_ContextWordOutcome.NewMissingReceiver;stop=0xf86bbf;}
                else if(words[0] is null){outcome=Recovered_ContextWordOutcome.NewUnobservedCount;stop=0xf86bbf;}
                else {int value=words[0]!.Value;words[1]=index=value;sw=true;words[0]=unchecked(value+1);cw=true;}
            }
        }
        Check(f?.CountAtD4.Observe().Value==words[0] && f?.SelectionAtD8.Observe().Value==words[1] && ext.Observe().Value==words[2],"oracle final locations");
        Check(r==new Recovered_ContextWordResult(outcome,stop,old,oldStore,sw,cw,nw,newStore,index),"oracle reads/writes and program point");
        if(export)vectors.Add(new{present,count,current,mode,final,afterCount=f?.CountAtD4.Observe().Value,afterCurrent=f?.SelectionAtD8.Observe().Value,afterExternal=ext.Observe().Value,result=new{outcome=r.Outcome.ToString(),r.NewStoppedBeforeInstruction,r.OldOutputWritten,r.OldOutputStoreValue,r.SelectionWritten,r.CountWritten,r.NewOutputWritten,r.NewOutputStoreValue,r.SelectedIndex}});
    }
}
