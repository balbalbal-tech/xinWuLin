using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.Server.GS.IntrusiveLists;
using N = Jianxia2.Server.GS.IntrusiveLists.Recovered_KNode;
using L = Jianxia2.Server.GS.IntrusiveLists.Recovered_DualSentinelList;

internal static class Program
{
    private static int assertions;
    private static readonly List<string> scenarios = [];
    private static readonly List<object> vectors = [];
    private static void Check(bool value, string label)
    {
        assertions++;
        if (!value) throw new Exception(label);
    }
    private static void Test(string name, Action action) { action(); scenarios.Add(name); }
    private static N Node() => N.Recovered_ConstructAt4b9cc6();
    private static L List(int maximum = L.ManagedDefaultMaximumNodes) => L.Recovered_ConstructAt4b9cfa(maximum);
    private static void Throws<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { Check(true, typeof(T).Name); return; }
        throw new Exception("Expected " + typeof(T).Name);
    }
    private static void State(L list, params N[] expected)
    {
        Check(list.ManagedCount == expected.Length, "count");
        Check(list.ManagedIsEmpty == (expected.Length == 0), "empty convenience");
        Check(list.HeadAt00.LinkAt10 is null && list.TailAt18.LinkAt08 is null, "outward nulls");
        Check(list.HeadAt00.ManagedIsSentinel && list.TailAt18.ManagedIsSentinel, "sentinels");
        Check(ReferenceEquals(list.HeadAt00.ManagedOwner, list) && ReferenceEquals(list.TailAt18.ManagedOwner, list), "sentinel owners");
        Check(ReferenceEquals(list.Recovered_FirstAt4f23a8(), expected.FirstOrDefault()), "first");
        Check(ReferenceEquals(list.Recovered_LastAtF5e24e(), expected.LastOrDefault()), "last");
        Check(list.HeadAt00.Recovered_BothLinksAt4d47dc() == 0 && list.TailAt18.Recovered_BothLinksAt4d47dc() == 0, "sentinel both-links false");
        var snapshot = list.ManagedCopyMembers();
        Check(snapshot.SequenceEqual(expected), "membership snapshot");
        Check(ReferenceEquals(list.HeadAt00.LinkAt08, expected.FirstOrDefault() ?? list.TailAt18), "head forward");
        Check(ReferenceEquals(list.TailAt18.LinkAt10, expected.LastOrDefault() ?? list.HeadAt00), "tail backward");
        for (var i = 0; i < expected.Length; i++)
        {
            var node = expected[i];
            Check(ReferenceEquals(node.LinkAt08, i + 1 < expected.Length ? expected[i + 1] : list.TailAt18), "raw next");
            Check(ReferenceEquals(node.LinkAt10, i > 0 ? expected[i - 1] : list.HeadAt00), "raw previous");
            Check(ReferenceEquals(node.Recovered_NextAt4f230c(), i + 1 < expected.Length ? expected[i + 1] : null), "suppressed next sentinel");
            Check(ReferenceEquals(node.Recovered_PreviousAtF5e1b6(), i > 0 ? expected[i - 1] : null), "suppressed previous sentinel");
            Check(ReferenceEquals(node.ManagedOwner, list) && !node.ManagedIsSentinel, "member owner");
            Check(node.Recovered_BothLinksAt4d47dc() == 1, "both-links member");
        }
    }
    private static void Detached(N node)
    {
        Check(node.LinkAt08 is null && node.LinkAt10 is null && node.ManagedOwner is null, "detached");
        Check(node.Recovered_NextAt4f230c() is null && node.Recovered_PreviousAtF5e1b6() is null, "detached queries");
        Check(node.Recovered_BothLinksAt4d47dc() == 0, "detached both-links");
    }
    public static void Main(string[] args)
    {
        Test("fresh KNode", () => { var n = Node(); Detached(n); Check(n.SourceVirtualType == "KNode" && !n.ManagedIsSentinel, "source identity"); });
        Test("fresh dual sentinels", () => { var l = List(); State(l); Check(!ReferenceEquals(l.HeadAt00, l.TailAt18), "distinct sentinels"); });
        Test("fresh lists have independent object identities", () => { var a = List(); var b = List(); Check(!ReferenceEquals(a.HeadAt00,b.HeadAt00) && !ReferenceEquals(a.TailAt18,b.TailAt18),"owned identities"); State(a); State(b); });
        Test("append FIFO", () => { var l = List(); var a = Node(); var b = Node(); l.Recovered_AppendAt4d4810(a); State(l,a); l.Recovered_AppendAt4d4810(b); State(l,a,b); });
        Test("head insert-after prepends", () => { var l = List(); var a = Node(); var b = Node(); l.HeadAt00.Recovered_InsertAfterAtF5e1ee(a); l.HeadAt00.Recovered_InsertAfterAtF5e1ee(b); State(l,b,a); });
        Test("insert-before middle", () => { var l = List(); var a = Node(); var b = Node(); var c = Node(); l.Recovered_AppendAt4d4810(a); l.Recovered_AppendAt4d4810(c); c.Recovered_InsertBeforeAt4d4770(b); State(l,a,b,c); });
        Test("insert-after middle", () => { var l = List(); var a = Node(); var b = Node(); var c = Node(); l.Recovered_AppendAt4d4810(a); l.Recovered_AppendAt4d4810(c); a.Recovered_InsertAfterAtF5e1ee(b); State(l,a,b,c); });
        Test("null candidates source no-op", () => { var l = List(0); l.Recovered_AppendAt4d4810(null); l.HeadAt00.Recovered_InsertAfterAtF5e1ee(null); Node().Recovered_InsertBeforeAt4d4770(null); State(l); });
        Test("outer sentinel anchors source no-op", () => { var l = List(); var n = Node(); l.HeadAt00.Recovered_InsertBeforeAt4d4770(n); l.TailAt18.Recovered_InsertAfterAtF5e1ee(n); State(l); Detached(n); });
        Test("detached anchors source no-op", () => { var a = Node(); var b = Node(); a.Recovered_InsertBeforeAt4d4770(b); a.Recovered_InsertAfterAtF5e1ee(b); Detached(a); Detached(b); });
        Test("native no-op precedes NEW candidate validation", () => { var l = List(); var n = Node(); l.Recovered_AppendAt4d4810(n); l.HeadAt00.Recovered_InsertBeforeAt4d4770(n); l.TailAt18.Recovered_InsertAfterAtF5e1ee(l.HeadAt00); Node().Recovered_InsertBeforeAt4d4770(n); State(l,n); });
        Test("unlink single and repeated detached", () => { var l = List(); var n = Node(); l.Recovered_AppendAt4d4810(n); n.Recovered_UnlinkAt4f2344(); State(l); Detached(n); n.Recovered_UnlinkAt4f2344(); State(l); Detached(n); });
        Test("unlink interior first last", () => { var l = List(); var n = Enumerable.Range(0,4).Select(_=>Node()).ToArray(); foreach(var x in n)l.Recovered_AppendAt4d4810(x); n[1].Recovered_UnlinkAt4f2344(); State(l,n[0],n[2],n[3]); n[0].Recovered_UnlinkAt4f2344(); State(l,n[2],n[3]); n[3].Recovered_UnlinkAt4f2344(); State(l,n[2]); });
        Test("explicit unlink permits cross-list reuse", () => { var a = List(); var b = List(); var n = Node(); a.Recovered_AppendAt4d4810(n); n.Recovered_UnlinkAt4f2344(); b.Recovered_AppendAt4d4810(n); State(a); State(b,n); });
        Test("NEW duplicate insertion rejection is atomic", () => { var l = List(); var n = Node(); l.Recovered_AppendAt4d4810(n); Throws<InvalidOperationException>(()=>l.Recovered_AppendAt4d4810(n)); State(l,n); Throws<InvalidOperationException>(()=>l.HeadAt00.Recovered_InsertAfterAtF5e1ee(n)); State(l,n); });
        Test("NEW self insertion rejection is atomic", () => { var l = List(); var n = Node(); l.Recovered_AppendAt4d4810(n); Throws<InvalidOperationException>(()=>n.Recovered_InsertBeforeAt4d4770(n)); Throws<InvalidOperationException>(()=>n.Recovered_InsertAfterAtF5e1ee(n)); State(l,n); });
        Test("NEW foreign-list insertion rejection preserves both lists", () => { var a = List(); var b = List(); var n = Node(); a.Recovered_AppendAt4d4810(n); Throws<InvalidOperationException>(()=>b.Recovered_AppendAt4d4810(n)); State(a,n); State(b); });
        Test("NEW sentinel insertion and removal rejected", () => { var a = List(); var b = List(); foreach(var n in new[]{a.HeadAt00,a.TailAt18,b.HeadAt00,b.TailAt18}) { Throws<InvalidOperationException>(()=>a.Recovered_AppendAt4d4810(n)); Throws<InvalidOperationException>(()=>n.Recovered_UnlinkAt4f2344()); } State(a); State(b); });
        Test("NEW explicit node budget and pre-write failure", () => { var l = List(1); var a = Node(); var b = Node(); l.Recovered_AppendAt4d4810(a); Throws<InvalidOperationException>(()=>l.Recovered_AppendAt4d4810(b)); State(l,a); Detached(b); a.Recovered_UnlinkAt4f2344(); l.Recovered_AppendAt4d4810(b); State(l,b); });
        Test("NEW zero and invalid budget", () => { var l = List(0); var n = Node(); Throws<InvalidOperationException>(()=>l.Recovered_AppendAt4d4810(n)); State(l); Detached(n); Throws<ArgumentOutOfRangeException>(()=>List(-1)); Throws<ArgumentOutOfRangeException>(()=>List(L.ManagedHardMaximumNodes+1)); State(List(L.ManagedHardMaximumNodes)); });
        Test("membership snapshot owns array only", () => { var l = List(); var a = Node(); l.Recovered_AppendAt4d4810(a); var copy = l.ManagedCopyMembers(); copy[0]=Node(); State(l,a); a.Recovered_UnlinkAt4f2344(); State(l); });
        Test("no public link setters or inheritance mutation", () => { Check(typeof(N).IsSealed && typeof(L).IsSealed,"sealed"); foreach(var name in new[]{"LinkAt08","LinkAt10","ManagedOwner"})Check(typeof(N).GetProperty(name)!.SetMethod is null,"no external setter"); Check(typeof(N).GetConstructors().Length==0,"factory ownership"); });
        Test("bounded model sequence and independent trace", Model);
        Test("large list iterative traversal", () => { var l = List(8192); var nodes=Enumerable.Range(0,8192).Select(_=>Node()).ToArray(); foreach(var n in nodes)l.Recovered_AppendAt4d4810(n); State(l,nodes); for(var i=nodes.Length-1;i>=0;i--)nodes[i].Recovered_UnlinkAt4f2344(); State(l); foreach(var n in nodes)Detached(n); });
        Test("no native call or scheduler dependency", () => { var a=typeof(L).Assembly; Check(a.GetReferencedAssemblies().All(x=>x.Name=="System.Runtime" || x.Name!.StartsWith("System.",StringComparison.Ordinal)),"BCL-only"); foreach(var t in a.GetTypes())foreach(var m in t.GetMethods(BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static))Check(m.GetCustomAttribute<DllImportAttribute>() is null,"no PInvoke"); Check(!typeof(IDisposable).IsAssignableFrom(typeof(L)) && !typeof(IDisposable).IsAssignableFrom(typeof(N)),"no fake destructor API"); });
        var output=args.Length==1?args[0]:throw new ArgumentException("Output directory required"); Directory.CreateDirectory(output);
        File.WriteAllText(Path.Combine(output,"tests.json"),JsonSerializer.Serialize(new {status="PASS",scenarios=scenarios.Count,assertions,passed=scenarios,originalGsExecuted=false},new JsonSerializerOptions {WriteIndented=true})+"\n");
        File.WriteAllText(Path.Combine(output,"list-vectors.json"),JsonSerializer.Serialize(vectors)+"\n");
        Console.WriteLine($"INTRUSIVE_LISTS_PASS scenarios={scenarios.Count} assertions={assertions} vectors={vectors.Count}");
    }
    private static void Model()
    {
        var random = new Random(20261003); var lists = new[]{List(32),List(32),List(32)};
        var nodes=Enumerable.Range(0,32).Select(_=>Node()).ToArray(); var models=new[]{new List<int>(),new List<int>(),new List<int>()};
        for(var step=0;step<8000;step++)
        {
            var id=random.Next(nodes.Length); var selected=random.Next(lists.Length); var where=Array.FindIndex(models,x=>x.Contains(id));
            string op; int anchor=-1;
            if(where>=0){op="unlink";nodes[id].Recovered_UnlinkAt4f2344();models[where].Remove(id);}
            else
            {
                var choice=random.Next(4);var m=models[selected];var l=lists[selected];
                if(choice==0 || m.Count==0){op="append";l.Recovered_AppendAt4d4810(nodes[id]);m.Add(id);}
                else if(choice==1){op="prepend";l.HeadAt00.Recovered_InsertAfterAtF5e1ee(nodes[id]);m.Insert(0,id);}
                else
                {
                    var index=random.Next(m.Count);anchor=m[index];op=choice==2?"before":"after";
                    if(choice==2)nodes[anchor].Recovered_InsertBeforeAt4d4770(nodes[id]);else nodes[anchor].Recovered_InsertAfterAtF5e1ee(nodes[id]);
                    m.Insert(index+(choice==2?0:1),id);
                }
            }
            for(var i=0;i<lists.Length;i++)State(lists[i],models[i].Select(x=>nodes[x]).ToArray());
            foreach(var n in nodes)if(n.ManagedOwner is null)Detached(n);
            // Compact trace contains only our synthetic integer labels, never native addresses.
            if(step<200)vectors.Add(new {step,op,id,selected,anchor,lists=models.Select(m=>m.ToArray()).ToArray(),links=nodes.Select(n=>new[]{Array.IndexOf(nodes,n.Recovered_NextAt4f230c()),Array.IndexOf(nodes,n.Recovered_PreviousAtF5e1b6()),n.Recovered_BothLinksAt4d47dc()}).ToArray()});
        }
    }
}
