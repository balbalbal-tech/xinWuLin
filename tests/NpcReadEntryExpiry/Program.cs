using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

static class Program
{
 sealed class Clock:TimeProvider { public long Milliseconds;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Milliseconds; }
 static void Need(bool v,string n){if(!v)throw new Exception(n);}
 static void Main(string[] args)
 {
  Need(args.Length==1&&Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[0]))).ToLowerInvariant()=="320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10","catalog_identity");
  var catalog=NewConfiguredNpcSourceCatalog.Load(args[0]);
  var p=new NewConfiguredWorldPosition(1,1,1,1,0,0);
  var e=new NewConfiguredEntityState(new(100013154,13154,1,1001,0,"少林方丈玄慈","Npc",-23.374500274658203,0,-28.06679916381836,180,"source-row",false,null,null,null,null,"creature_spawn","e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17"),1,true);
  catalog.RequireEntity(e.Entity);
  (Clock Clock,MainReadEntrySlice View) Setup()
  {
   var clock=new Clock();var state=new NewConfiguredNpcReadClientState(clock);var request=state.Open(p,e);var page=catalog.Page(e.Entity.EntityId,"",0);
   var reply=new NewConfiguredNpcReadResult(1,catalog.IdentitySha256,request.RequestId,p.MapEpoch,p.Revision,1,100013154,13154,1001,1,new string('a',64),30,e.Entity.Name,e.Entity.SourceRecordSha256,page.Kind,"",page.Title,page.Lines,page.Choices,0,page.Pages);
   var bytes=JsonSerializer.SerializeToUtf8Bytes(reply,NewConfiguredWorldContract.Json);
   var decoded=JsonSerializer.Deserialize<NewConfiguredNpcReadResult>(bytes,NewConfiguredWorldContract.Json)??throw new InvalidDataException("null_reply");
   Need(state.Accept(decoded,p,new[]{e},catalog),"real_state_admission");
   return(clock,new MainReadEntrySlice(state,p));
  }
  {
   var (c,v)=Setup();c.Milliseconds=30001;v.Click();
   Need(v.CloseCalls==1&&v.ContinuationCalls==0&&v.status.Text=="NEW NPC 来源菜单已过期，请重新点击NPC"&&v.npcClient.Menu is null&&v.npcClient.Pending is null,"click_expiry");
   Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(v.npcClient,out var notice)&&notice=="","periodic_after_click");
   Console.WriteLine("CHECK expired_click_before_periodic_notice_once");
  }
  {
   var (c,v)=Setup();var menu=v.npcClient.Menu;c.Milliseconds=30000;v.Click();
   Need(v.CloseCalls==0&&v.ContinuationCalls==1&&v.status.Text=="unchanged"&&ReferenceEquals(menu,v.npcClient.Menu),"strict_boundary");
   c.Milliseconds++;v.Click();Need(v.CloseCalls==1&&v.ContinuationCalls==1,"entry_does_not_extend_deadline");
   Console.WriteLine("CHECK exact30_continues_without_deadline_extension");
  }
  {
   var (c,v)=Setup();var menu=v.npcClient.Menu??throw new Exception("menu");var request=v.npcClient.Read(p,menu.Choices[0].Key,0);c.Milliseconds=30001;v.Click();
   Need(v.CloseCalls==0&&v.ContinuationCalls==0&&v.status.Text=="unchanged"&&v.npcClient.Pending==request&&ReferenceEquals(v.npcClient.Menu,menu),"pending_guard");
   Console.WriteLine("CHECK pending_click_guard_precedes_expiry");
  }
  {
   var (c,v)=Setup();var menu=v.npcClient.Menu;c.Milliseconds=30001;
   v.ready=false;v.Click();v.ready=true;v.PlayerHealthAllowsAction=false;v.Click();v.PlayerHealthAllowsAction=true;v.position=null;v.Click();
   Need(v.CloseCalls==0&&v.ContinuationCalls==0&&v.status.Text=="unchanged"&&ReferenceEquals(v.npcClient.Menu,menu),"permission_guards");
   Console.WriteLine("CHECK ready_health_position_guards_unchanged");
  }
  {
   var (c,v)=Setup();c.Milliseconds=30001;v.Click();v.status.Text="later_status";v.Click();v.npcClient.Cancel();v.Click();
   Need(v.CloseCalls==1&&v.ContinuationCalls==0&&v.status.Text=="later_status"&&!NewConfiguredNpcReadExpiryNotice.TryExpire(v.npcClient,out _),"repeat_closed");
   Console.WriteLine("CHECK repeated_closed_click_no_notice_or_continuation");
  }
  Console.WriteLine("PASS 5 controlled entry-prefix cases; not Main execution");
 }
}
