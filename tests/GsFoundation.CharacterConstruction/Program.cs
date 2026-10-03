using System.Text.Json;
using Jianxia2.Server.GS.Actors;

internal static class Program
{
    private static long assertions;
    private static void Check(bool value,string caption) { assertions++;if(!value)throw new Exception(caption); }
    private static void Header(Recovered_FreshTreeHeader h)
    {
        Check(h.DwordAt08==0,"header dword0");Check(h.RootAt10 is null,"root null");Check(h.CountAt28==0,"count0");
        Check(ReferenceEquals(h.LeftAt18,h.HeaderAt08),"left self");Check(ReferenceEquals(h.RightAt20,h.HeaderAt08),"right self");
        Check(h.Recovered_CopyUnwrittenPrefix00To07().Length==8 && h.Recovered_CopyUnwrittenPrefix00To07().All(x=>x is null),"prefix unknown");
        Check(h.Recovered_CopyUnwrittenPadding0cTo0f().Length==4 && h.Recovered_CopyUnwrittenPadding0cTo0f().All(x=>x is null),"padding unknown");
    }
    private static void Main()
    {
        var tests=new(string,Action)[]{("Static normal closure",Evidence),("First source tree constructor",FirstTree),("Second source tree constructor",SecondTree),
            ("Distinct owned sentinels and unknown bytes",SentinelOwnership),("Core child pair order and independence",CoreChild),
            ("KNode base before KIndexNode virtual type",IndexNode),("Core does not initialize index or identity",CoreOnly),
            ("Character composed normal construction",Character),("Explicit identity observations are only preserved",Identity),
            ("Location extent, overlap and owned snapshots",Snapshots),("No constructor path materializes pool or NPC",Boundaries),
            ("Seeded normal-state oracle",RandomOracle)};
        foreach(var (name,run) in tests){run();Console.WriteLine($"PASS {name}");}
        Console.WriteLine($"PASS {tests.Length}/{tests.Length}; {assertions} assertions");
    }
    private static void Evidence()
    {
        using var d=JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"character-construction-contract.json")));var r=d.RootElement;
        Check(r.GetProperty("elfSha256").GetString()=="ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf","pin");
        Check(r.GetProperty("normalCalleeClosure").GetProperty("allTargetsAccountedFor").GetBoolean(),"closed callees");
        Check(!r.GetProperty("normalCalleeClosure").GetProperty("nativeAllocationInNormalPath").GetBoolean(),"no native allocator invoked");
        Check(r.GetProperty("freshTreeConstruction").GetProperty("freshEmptyDerivedFromActualWrites").GetBoolean(),"fresh proof");
        Check(r.GetProperty("freshTreeConstruction").GetProperty("orderedWritesBeforeFinalizer").GetArrayLength()==5,"five initial writes");
        Check(r.GetProperty("freshTreeConstruction").GetProperty("orderedFinalizerWrites").GetArrayLength()==4,"four finalizer writes");
        Check(r.GetProperty("normalCharacter").GetProperty("orderedOperations").GetArrayLength()==5,"five root stages");
        foreach(var b in r.GetProperty("boundaries").EnumerateObject())Check(!b.Value.GetBoolean(),b.Name);
    }
    private static void FirstTree()=>Header(Recovered_FreshTreeHeader.Recovered_ConstructAtD8cd74());
    private static void SecondTree()=>Header(Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe());
    private static void SentinelOwnership()
    {
        var a=Recovered_FreshTreeHeader.Recovered_ConstructAtD8cd74();var b=Recovered_FreshTreeHeader.Recovered_ConstructAtD8cd74();
        Check(!ReferenceEquals(a,b) && !ReferenceEquals(a.HeaderAt08,b.HeaderAt08),"fresh headers");
        var prefix=a.Recovered_CopyUnwrittenPrefix00To07();prefix[0]=255;Check(a.Recovered_CopyUnwrittenPrefix00To07()[0] is null,"prefix snapshot owned");
        var padding=a.Recovered_CopyUnwrittenPadding0cTo0f();padding[3]=255;Check(a.Recovered_CopyUnwrittenPadding0cTo0f()[3] is null,"padding snapshot owned");
        Header(a);Header(b);
    }
    private static void CoreChild()
    {
        var c=Recovered_FreshCoreChild.Recovered_ConstructAtD854ce();Header(c.TreeAt00);Header(c.TreeAt30);
        Check(!ReferenceEquals(c.TreeAt00,c.TreeAt30),"two objects");Check(!ReferenceEquals(c.TreeAt00.HeaderAt08,c.TreeAt30.HeaderAt08),"two sentinels");
    }
    private static void IndexNode()
    {
        var b=Recovered_FreshIndexNode.Recovered_ConstructKNodeAt4b9cc6();
        Check(b.SourceVirtualType==Recovered_SourceVirtualType.KNode,"base type");Check(b.LinkAt08 is null && b.LinkAt10 is null,"null links");
        Check(b.DwordAt18 is null && b.DwordAt1c is null,"base does not fill derived fields");
        Check(b.Recovered_CopyVirtualTypeTransitions().SequenceEqual(new[]{Recovered_SourceVirtualType.KNode}),"base trace");
        var i=Recovered_FreshIndexNode.Recovered_ConstructKIndexNodeAt4f24a4();
        Check(i.SourceVirtualType==Recovered_SourceVirtualType.KIndexNode,"index node type");Check(i.LinkAt08 is null && i.LinkAt10 is null,"derived links");
        Check(i.DwordAt18==0 && i.DwordAt1c==0,"derived words");
        Check(i.Recovered_CopyVirtualTypeTransitions().SequenceEqual(new[]{Recovered_SourceVirtualType.KNode,Recovered_SourceVirtualType.KIndexNode}),"base then derived");
    }
    private static void CoreOnly()
    {
        var c=Recovered_CoreCharacterConstruction.Recovered_ConstructCoreAt4f3376();
        Check(c.SourceVirtualType==Recovered_SourceVirtualType.KCoreObject,"core type");Check(c.ScalarFields.IndexAt0c is null,"core index unknown");
        Check(c.UnwrittenActorFields.IdentityAt08 is null,"identity unknown");Check(c.IndexNodeAtF0 is null && c.OwnerChildAt118 is null,"derived children not constructed");
        Check(c.ScalarFields.FirstByteAtAc is null && c.Recovered_CopyLocationBlock70ToAb() is null,"no derived reset");
        Check(c.Recovered_CopyVirtualTypeTransitions().SequenceEqual(new[]{Recovered_SourceVirtualType.KCoreObject}),"single type write");
        Header(c.CoreChildAt10.TreeAt00);Header(c.CoreChildAt10.TreeAt30);
        var known=Recovered_CoreCharacterConstruction.Recovered_ConstructCoreAt4f3376(0xdeadbeef,int.MinValue);
        Check(known.UnwrittenActorFields.IdentityAt08==0xdeadbeef && known.ScalarFields.IndexAt0c==int.MinValue,"prior observations untouched");
    }
    private static void Character()
    {
        var c=Recovered_CoreCharacterConstruction.Recovered_ConstructCharacterAt5ff9f8();
        Check(c.SourceVirtualType==Recovered_SourceVirtualType.KCharacter,"character type");
        Check(c.Recovered_CopyVirtualTypeTransitions().SequenceEqual(new[]{Recovered_SourceVirtualType.KCoreObject,Recovered_SourceVirtualType.KCharacter}),"core before character");
        Check(c.IndexNodeAtF0!.SourceVirtualType==Recovered_SourceVirtualType.KIndexNode,"index-node child");
        var owner=c.OwnerChildAt118!.Value;Check(owner.OwnerAt00.IsKnown && owner.OwnerAt00.Value is null,"source ctor owner null not self");
        Check(owner.DwordAt08==0 && owner.DwordAt0c==0 && owner.DwordAt10==0 && owner.DwordAt14==0 && owner.DwordAt18==0 && owner.DwordAt1c==0,"six owner words");
        Check(c.ScalarFields==new Recovered_CharacterScalarObservations(0,0,0,0,0,0,0,0,0,0),"existing reset used");
        Check(c.UnwrittenActorFields==default,"unwritten fields not invented");
    }
    private static void Identity()
    {
        foreach(uint? id in new uint?[]{null,0,1,0x7ff,0xffffffff})
        {
            var a=Recovered_CoreCharacterConstruction.Recovered_ConstructCharacterAt5ff9f8(id,0x12345678);
            var b=Recovered_CoreCharacterConstruction.Recovered_ConstructCharacterAt5ff9f8(id,-1);
            Check(a.UnwrittenActorFields.IdentityAt08==id && b.UnwrittenActorFields.IdentityAt08==id,"no identity mutation");
            Check(a.ScalarFields.IndexAt0c==0 && b.ScalarFields.IndexAt0c==0,"reset overrides prior index");
            Check(!ReferenceEquals(a,b),"identity observation does not imply same managed instance");
            Check(a.UnwrittenActorFields.NpcKindAt15c is null && a.UnwrittenActorFields.NpcHeartbeatStampAt18e8 is null,"no NPC fields fabricated");
        }
    }
    private static void Snapshots()
    {
        var c=Recovered_CoreCharacterConstruction.Recovered_ConstructCharacterAt5ff9f8();var b=c.Recovered_CopyLocationBlock70ToAb()!;
        Check(b.Length==60,"exact size");for(int j=0;j<60;j++)Check(b[j]==(j==0x24?32:0),"exact fill/overlap");
        b[0]=199;b[0x24]=199;Check(c.Recovered_CopyLocationBlock70ToAb()![0]==0 && c.Recovered_CopyLocationBlock70ToAb()![0x24]==32,"owned location");
        var types=c.Recovered_CopyVirtualTypeTransitions();types[0]=Recovered_SourceVirtualType.KNode;
        Check(c.Recovered_CopyVirtualTypeTransitions()[0]==Recovered_SourceVirtualType.KCoreObject,"root types owned");
        var nt=c.IndexNodeAtF0!.Recovered_CopyVirtualTypeTransitions();nt[0]=Recovered_SourceVirtualType.KCharacter;
        Check(c.IndexNodeAtF0.Recovered_CopyVirtualTypeTransitions()[0]==Recovered_SourceVirtualType.KNode,"node types owned");
    }
    private static void Boundaries()
    {
        var methods=typeof(Recovered_CoreCharacterConstruction).GetMethods();
        Check(!methods.Any(m=>m.Name.Contains("Npc") || m.Name.Contains("Materialize") || m.Name.Contains("Authenticate")),"no broad completion method");
        Check(typeof(Recovered_FreshTreeHeader).GetConstructors().Length==0,"fresh factories only");
        Check(!typeof(Recovered_FreshTreeHeader).GetMethods().Any(m=>m.Name.Contains("Clear") || m.Name.Contains("Insert")),"no unsupported tree operations");
    }
    private static void RandomOracle()
    {
        var r=new Random(0x5ff9f8);var bytes=new byte[8];
        for(int n=0;n<5000;n++)
        {
            r.NextBytes(bytes);uint? identity=n%3==0?null:BitConverter.ToUInt32(bytes);int prior=BitConverter.ToInt32(bytes,4);
            var c=Recovered_CoreCharacterConstruction.Recovered_ConstructCharacterAt5ff9f8(identity,prior);
            Check(c.UnwrittenActorFields.IdentityAt08==identity,"oracle identity");Check(c.ScalarFields.IndexAt0c==0,"oracle index overwritten");
            Header(c.CoreChildAt10.TreeAt00);Header(c.CoreChildAt10.TreeAt30);
            Check(!ReferenceEquals(c.CoreChildAt10.TreeAt00.HeaderAt08,c.CoreChildAt10.TreeAt30.HeaderAt08),"oracle independent headers");
            var loc=c.Recovered_CopyLocationBlock70ToAb()!;for(int j=0;j<60;j++)Check(loc[j]==(j==36?32:0),"oracle byte writes");
            Check(c.OwnerChildAt118!.Value.OwnerAt00.IsKnown && c.OwnerChildAt118.Value.OwnerAt00.Value is null,"oracle null owner");
            Check(c.IndexNodeAtF0!.DwordAt18==0 && c.IndexNodeAtF0.DwordAt1c==0,"oracle index child");
        }
    }
}
