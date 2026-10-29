using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using GsAiStaticRecovery.WeightedTarget;
static class Program
{
    static int checks;
    static readonly List<string> cases = new();
    static void Check(bool b) { if (!b) throw new Exception("assertion_" + checks); checks++; }
    static int Select(M m) => WeightedTargetSelector.Select5E1F5C(m);
    static M Slots(params (int Index, int Score, short Modifier)[] rows)
    {
        var m = new M();
        for (int i = 0; i < 3; i++) { var r = i < rows.Length ? rows[i] : default; m.I[0x78+i*4]=r.Index; m.I[0x84+i*4]=r.Score; m.S[0x9c+i*2]=r.Modifier; }
        return m;
    }
    static void Case(string name, Action action) { action(); cases.Add(name); }
    static void Missing(Action a, string code) { try { a(); } catch (InvalidOperationException e) when(e.Message==code) { Check(true); return; } throw new Exception("missing_exact_rejection"); }
    static void Main()
    {
        Case("empty slots return zero without final index read",()=>{var m=Slots();Check(Select(m)==0);Check(m.Reads.Count==9);});
        Case("one positive slot",()=>Check(Select(Slots((12,7,0)))==12));
        Case("greatest weighted score not latest slot",()=>Check(Select(Slots((12,10,0),(13,5,200),(14,14,0)))==13));
        Case("equal scores retain earlier slot",()=>Check(Select(Slots((12,10,0),(13,5,100),(14,10,0)))==12));
        Case("nonpositive indexes do not qualify",()=>Check(Select(Slots((0,999,0),(-1,999,0),(14,1,0)))==14));
        Case("positive index zero score does not qualify",()=>Check(Select(Slots((12,0,0)))==0));
        Case("positive index negative score does not qualify",()=>Check(Select(Slots((12,-1,0)))==0));
        Case("modifier minus100 zeros score",()=>Check(Select(Slots((12,999,-100)))==0));
        Case("negative base and below-minus100 modifier",()=>Check(Select(Slots((12,-200,-101)))==12));
        Case("signed short minimum not unsigned",()=>Check(Select(Slots((12,1,short.MinValue)))==0));
        Case("signed short maximum",()=>Check(Select(Slots((12,1,short.MaxValue),(13,328,0)))==12));
        Case("int32 product wraps before division",()=>Check(Select(Slots((12,int.MaxValue,-98),(13,1,0)))==13));
        Case("intMin product with100 wraps to zero",()=>Check(Select(Slots((12,int.MinValue,0)))==0));
        Case("negative fractional quotient truncates toward zero",()=>Check(Select(Slots((12,1,-199)))==0));
        Case("positive fractional quotient truncates to zero",()=>Check(Select(Slots((12,1,-1)))==0));
        Case("selected index is reread after complete scan",()=>{var m=Slots((12,2,0));m.OnRead=(o,n)=>{if(o==0x80)m.I[0x78]=77;};Check(Select(m)==77);Check(string.Join(",",m.Reads)=="I84,S9c,I78,I88,S9e,I7c,I8c,Sa0,I80,I78");});
        Case("missing base is required even when index zero",()=>{var m=Slots();m.I.Remove(0x84);Missing(()=>Select(m),"missing_I84");Check(m.Reads.SequenceEqual(new[]{"I84"}));});
        Case("missing modifier read before index",()=>{var m=Slots();m.S.Remove(0x9c);Missing(()=>Select(m),"missing_S9c");Check(m.Reads.SequenceEqual(new[]{"I84","S9c"}));});
        Case("missing index follows score reads",()=>{var m=Slots();m.I.Remove(0x78);Missing(()=>Select(m),"missing_I78");Check(m.Reads.SequenceEqual(new[]{"I84","S9c","I78"}));});
        Case("NEW null managed boundary",()=>{try {WeightedTargetSelector.Select5E1F5C(null!);}catch(ArgumentNullException){Check(true);return;}throw new Exception("null_not_rejected");});
        if(cases.Count!=20||checks!=25)throw new Exception($"count:{cases.Count}/{checks}");
        Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_SOURCE_WEIGHTED_THREE_SLOT_INTEGER_READ_ORDER_ONLY",scenarios=cases.Count,checks,cases}));
    }
    sealed class M:IWeightedTargetMemory
    {
        public readonly Dictionary<int,int> I=new();public readonly Dictionary<int,short>S=new();public readonly List<string>Reads=new();public Action<int,int>? OnRead=null;
        public int ReadInt32(int o){Reads.Add("I"+o.ToString("x"));OnRead?.Invoke(o,Reads.Count);return I.TryGetValue(o,out int v)?v:throw new InvalidOperationException("missing_I"+o.ToString("x"));}
        public short ReadInt16(int o){Reads.Add("S"+o.ToString("x"));OnRead?.Invoke(o,Reads.Count);return S.TryGetValue(o,out short v)?v:throw new InvalidOperationException("missing_S"+o.ToString("x"));}
    }
}
