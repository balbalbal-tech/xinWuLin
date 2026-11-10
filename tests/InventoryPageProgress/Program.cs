using System.Collections.Immutable;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;
static class Program
{
 static int checks;
 static string H(char c)=>new(c,64);
 static void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
 sealed class Clock:TimeProvider{public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
 static readonly NewInventoryClientOwner Owner=new(new(),1,1,new("synthetic-owner",1,25,1,1));
 static NewInventoryClientIngress Ingress=>new(Owner.Transport,Owner.LocalGeneration,Owner.ReceiveGeneration);
 static (NewConfiguredInventoryReadClientState S,Clock C,NewInventoryReadRequest Q) Fresh()
 {var c=new Clock();var s=new NewConfiguredInventoryReadClientState(c);s.Activate(Owner,NewConfiguredInventoryRead.Mode);return(s,c,s.Refresh(Owner)!);}
 static NewInventoryReadReply[] Pages(NewInventoryReadRequest q,int count,long revision=1,long world=1)
 {
  var rows=Enumerable.Range(0,count).Select(i=>new NewInventoryReadRow("synthetic-key-"+i.ToString("D4"),i+1)).ToImmutableArray();
  var scope=new NewInventoryReadScope(q.Owner.CharacterId,q.Owner.ConnectionGeneration,q.Owner.MapId,q.Owner.MapEpoch,world,revision,H((char)('a'+revision)),NewConfiguredInventoryRead.InventorySha256(rows));int n=NewConfiguredInventoryRead.PageCount(count);
  return Enumerable.Range(0,n).Select(i=>new NewInventoryReadReply(1,NewConfiguredInventoryRead.Mode,q.RequestId,q.Owner,"Page","ok",scope,new(count,i,n,rows.Skip(i*64).Take(64).ToImmutableArray()))).ToArray();
 }
 static bool Receive(NewConfiguredInventoryReadClientState s,NewInventoryReadReply p)=>s.Receive(Ingress,Owner,true,NewConfiguredInventoryRead.EncodeReply(p));
 static void Main()
 {
  foreach(int count in new[]{0,1,64,65,129})
  {
   var(s,c,q)=Fresh();var pages=Pages(q,count);Check(s.Loading&&s.ReceivedPages==0&&s.ExpectedPages is null,"wait_has_no_invented_total_"+count);
   int received=0;foreach(var page in pages.Reverse())
   {
    Check(Receive(s,page),"current_fragment_admitted_"+count+"_"+page.Page!.PartIndex);received++;
    if(received<pages.Length)Check(s.Loading&&s.ReceivedPages==received&&s.ExpectedPages==pages.Length&&s.Display(Owner) is null,"partial_progress_not_inventory_"+count+"_"+received);
    else Check(!s.Loading&&s.ReceivedPages==0&&s.ExpectedPages is null&&s.Display(Owner)!.Entries.Length==count,"complete_publishes_and_clears_progress_"+count);
   }
  }
  foreach(string ending in new[]{"timeout","reject","retire","foreign-owner","mixed-root","duplicate","bad-hash"})
  {
   var(s,c,q)=Fresh();Receive(s,Pages(q,1)[0]);var previous=s.Display(Owner);var refresh=s.Refresh(Owner)!;var pages=Pages(refresh,65,2);Receive(s,pages[1]);
   Check(s.ReceivedPages==1&&s.ExpectedPages==2&&ReferenceEquals(s.Display(Owner),previous),ending+"_partial_retains_last_confirmed");
   bool fault=false;
   try
   {
    switch(ending)
    {
     case "timeout":c.Now=10000;s.Tick(Owner);break;
     case "reject":Receive(s,new(1,NewConfiguredInventoryRead.Mode,refresh.RequestId,refresh.Owner,"Rejected","not_ready"));break;
     case "retire":s.Retire();break;
     case "foreign-owner":s.Observe(Owner with{Transport=new()});break;
     case "mixed-root":Receive(s,pages[0] with{Scope=pages[0].Scope! with{AggregateSha256=H('f')}});break;
     case "duplicate":Receive(s,pages[1]);break;
     case "bad-hash":Receive(s,pages[0] with{Page=pages[0].Page! with{Entries=pages[0].Page!.Entries.SetItem(0,new("synthetic-key-0000",999))}});break;
    }
   }
   catch(InvalidDataException){fault=true;}
   Check(!s.Loading&&s.ReceivedPages==0&&s.ExpectedPages is null,ending+"_clears_progress");
   if(ending is "timeout" or "reject")Check(ReferenceEquals(s.Display(Owner),previous)&&s.Status==(ending=="timeout"?"TimedOut":"Rejected"),ending+"_keeps_only_old_snapshot");
   else Check(s.Display(Owner) is null&&fault==(ending is "mixed-root" or "duplicate" or "bad-hash"),ending+"_retired_or_faulted_no_snapshot");
  }
  {
   var(s,c,q)=Fresh();var pages=Pages(q,65);Receive(s,pages[1]);
   Check(!s.Receive(Ingress with{ReceiveGeneration=2},Owner,true,new byte[]{255})&&s.ExpectedPages==2&&s.ReceivedPages==1,"foreign_ingress_does_not_change_progress");
   Check(!Receive(s,pages[0] with{RequestId=q.RequestId+1})&&s.ExpectedPages==2&&s.ReceivedPages==1,"foreign_request_does_not_change_progress");
   c.Now=10000;Check(!Receive(s,pages[0])&&s.ExpectedPages is null&&s.ReceivedPages==0&&s.Status=="TimedOut","exact_deadline_clears_before_receive_without_tick");
   var retry=s.Refresh(Owner)!;Check(s.ExpectedPages is null&&s.ReceivedPages==0&&retry.RequestId>q.RequestId,"explicit_retry_starts_unknown_total");
  }
  {
   var(s,c,q)=Fresh();foreach(var p in Pages(q,65,1,2))Receive(s,p);
   Check(s.Status=="AwaitingWorld"&&s.ExpectedPages is null&&s.ReceivedPages==0&&s.Display(Owner) is null,"complete_future_world_has_no_active_progress");
   var newer=Owner with{Source=Owner.Source with{WorldRevision=2}};Check(s.Display(newer)!.Entries.Length==65&&s.Status=="Confirmed","world_catchup_publishes_verified_snapshot");
  }
  Console.WriteLine("INVENTORY_PAGE_PROGRESS PASS "+checks);
 }
}
