using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

int checks=0;
void Check(bool ok,string name)
{
    if(!ok)throw new InvalidOperationException(name);
    Console.WriteLine("PASS "+(++checks)+" "+name);
}

var manifest=new string('a',64);var binding=new string('b',64);var hash1=new string('c',64);var hash2=new string('d',64);
var negotiation=new NewDefault1267Negotiation(1,NewDefault1267Protocol.Mode,22,
    NewDefault1267Protocol.Profile,manifest,binding,"quest-status-test",4,9);
var agreement=new NewDefault1267Agreement(1,negotiation.Mode,22,negotiation.Profile,manifest,binding);
NewDefault1267RootScope Scope(string state,long? revision=null,string? hash=null,long? generation=null,long? epoch=null)=>
    new(negotiation with{ConnectionGeneration=generation??negotiation.ConnectionGeneration,MapEpoch=epoch??negotiation.MapEpoch},state,revision,hash);
NewDefault1267Reply Reply(string status,string phase,long revision,string rootHash,int request,bool acknowledged=false,string receipt="",long generation=4,long epoch=9)=>
    new(1,negotiation.Mode,1267,manifest,binding,negotiation.CharacterId,generation,
        epoch,request,status,"",revision,rootHash,phase,phase is "Ready" or "Completed"?1:0,
        70,receipt,acknowledged,"",0,null);

var tracker=new NewDefault1267VerifiedStatus();
tracker.Admit(agreement,Scope("AwaitingRosterAck"));
tracker.Observe(Scope("Ready",10,hash1));
tracker.ObserveReply(Reply("Snapshot","Active",10,hash1,1));
Check(tracker.Current is{Phase:"Active",Progress:0,Stale:false}&&
      tracker.Current.Text.Contains("上次服务端核验：进行中",StringComparison.Ordinal)&&
      !tracker.Current.Text.Contains("经验",StringComparison.Ordinal),
      "active snapshot is clearly historical and carries no cached reward entitlement");

tracker.MarkMutationPending();
Check(tracker.Current is{Stale:true}&&tracker.Current.Text.Contains("需重新核验",StringComparison.Ordinal),
      "a task mutation marks the prior snapshot stale before sending");
tracker.ObserveReply(Reply("Committed","Ready",11,hash2,2,true));
Check(tracker.Current is{Phase:"Ready",Progress:1,RootRevision:11,Stale:false}&&
      tracker.Current.Text.Contains("到访已记录，待提交",StringComparison.Ordinal),
      "only a persisted authoritative reply replaces the stale phase");

tracker.MarkMutationPending();
tracker.ObserveReply(Reply("Page","NotAccepted",12,new string('e',64),3));
Check(tracker.Current is null,"an intermediate page cannot leave the previous completed task phase visible");
tracker.ObserveReply(Reply("Snapshot","Ready",12,new string('e',64),4));
Check(tracker.Current is{Phase:"Ready",Stale:false},"a new read-only snapshot can re-establish status after a known intermediate response");

tracker.Observe(Scope("Ready",13,new string('f',64)));
Check(tracker.Current is{Stale:true},"a later root revision marks the captured phase stale");
tracker.Observe(Scope("Ready",12,new string('e',64)));
Check(tracker.Current is{Stale:true},"a delayed older scope snapshot cannot freshen stale task state");
tracker.ObserveReply(Reply("Snapshot","Active",12,new string('e',64),5));
Check(tracker.Current is null,"a delayed older Host reply cannot repopulate status after a newer root was observed");

tracker.ObserveUnknownOutcome();
Check(tracker.Current is null,"unknown write outcome clears the cached task phase");
tracker.ObserveReply(Reply("Snapshot","Completed",15,new string('f',64),3));
Check(tracker.Current is null,"outcome-unknown lock rejects a reply before a new authorized scope read");

tracker.Observe(Scope("ReadOnly"));
tracker.Observe(Scope("ReadOnly"));
Check(tracker.Current is null,"cold read-only scope clears status and accepts repeated observations");
tracker.Observe(Scope("Ready",16,hash1));
tracker.ObserveReply(Reply("Snapshot","Completed",16,hash1,4,false,hash2));
Check(tracker.Current is null,"read-only scope cannot become actionable by receiving a later Ready snapshot");
var rejoined=negotiation with{ConnectionGeneration=5,MapEpoch=10};
tracker.Admit(agreement,new(rejoined,"AwaitingRosterAck",null,null));
tracker.Observe(new(rejoined,"Ready",17,hash2));
tracker.ObserveReply(Reply("Snapshot","Completed",17,hash2,5,false,hash2,5,10));
Check(tracker.Current is{Phase:"Completed",Stale:false},"same-owner completed snapshot can be shown after a fresh authorized read");

tracker.Observe(new(rejoined with{MapEpoch=11},"Ready",18,hash1));
Check(tracker.Current is null,"map epoch change clears the prior task snapshot");
tracker.ObserveReply(Reply("Snapshot","Active",19,hash2,6,false,"",5,10));
Check(tracker.Current is null,"reply from a previous map epoch cannot repopulate the tracker");

tracker.Observe(new(rejoined with{ConnectionGeneration=6,MapEpoch=11},"Ready",20,hash1));
Check(tracker.Current is null,"connection generation change keeps prior phase retired");
tracker.ObserveReply(Reply("Snapshot","Active",21,hash2,7,false,"",5,10));
Check(tracker.Current is null,"reply from a retired connection cannot repopulate the tracker");

Console.WriteLine($"PASS TOTAL {checks} CURRENT_SOURCE_DEFAULT1267_LAST_VERIFIED_STATUS");
