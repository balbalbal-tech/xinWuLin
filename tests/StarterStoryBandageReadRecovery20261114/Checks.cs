using System;
using System.Collections.Generic;
using System.Linq;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
// Unused source-world target DTO boundary. All fixture target properties stay null;
// the real envelope rejects unknown target JSON before deserialization. Never silently succeeds.
namespace Jianxia2.Shared { public sealed record SourceFixedTaskTarget { public SourceFixedTaskTarget() => throw new NotSupportedException("source-world target outside this pure check"); } }
internal static class Checks
{
    static void Require(bool ok,string name) { if(!ok) throw new Exception(name); }
    static StarterStoryReply Reply(StarterStoryItemState item)
    {
        var tasks=new[]{new StarterStoryTaskState(261,"a","yesou","yesou",false,false,false,false,false,"","",[],[]),new StarterStoryTaskState(262,"b","yesou","weapons",false,false,false,false,false,"","",[],[]),new StarterStoryTaskState(263,"c","weapons","weapons",false,false,false,false,false,"","",[],[])};
        return new StarterStoryReply{RequestId="bandage-controlled-reply",RequestOpcode=2100,Enabled=true,Accepted=true,Saved=true,Code="ok",SwitchPolicy="new-explicit-starter261-263-enable-v1", State=new(7,1,4,1,0,0,63,0,100,0,0,tasks,[item],0,StarterStoryEnvelope.Catalog,"new-original-starter261-263-atomic-v1"),InventoryContext=new(new string('a',64),7,1,4,123)};
    }
    static bool Parse(StarterStoryItemState i,out StarterStoryReply result) => StarterStoryEnvelope.TryReply(new(2107,WireJson.Encode(Reply(i))),out result);
    public static void Main(string[] args)
    {
        bool after=args.Single()=="after";
        var bandage=new StarterStoryItemState(9,1,1,0,1,"绷带",1,0,0,0,1,"fb57dbbf33fe4364a89ce5d1aafbe5b54b053436767a09b65c4a6b8904014812");
        Require(Parse(bandage,out var reply)==after,"exact-bandage-before-after");
        if(after) {Require(reply.State!.Items.Single()==bandage,"instance-preserved");Require(reply.InventoryContext==Reply(bandage).InventoryContext,"context-preserved");}
        var bad=new[]{bandage with{Generation=2},bandage with{Quantity=2},bandage with{EquipmentSlot=2,BagCell=-1},bandage with{BagCell=64},bandage with{BagCell=-1},bandage with{SourceCatalogSha256=new string('b',64)},bandage with{Name="bad"},bandage with{Weight=1},bandage with{RequiredLevel=2},bandage with{Detail=3},bandage with{InstanceId=0}};
        foreach(var b in bad)Require(!Parse(b,out _),"malformed-bandage-rejected");
        Require(Parse(bandage with{Particular=1,Detail=1,Name="窝头"},out _),"old-loaf");
        var gear=bandage with{Genre=0,Detail=0,Particular=10015,Name="侠少护腕",Weight=35,SourceCatalogSha256=StarterStoryEnvelope.Catalog};
        Require(Parse(gear,out _),"old-gear-bag");Require(Parse(gear with{BagCell=-1,EquipmentSlot=2},out _),"old-gear-equipped");
        Console.WriteLine($"PASS {args[0]} full StarterStoryEnvelope.TryReply controlled payload; 11 malformed variants; old loaf/bag gear/equipped gear. No real save or service execution.");
    }
}
