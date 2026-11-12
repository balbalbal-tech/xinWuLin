using System;
using System.IO;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;

static class Program
{
 sealed class Clock:TimeProvider{public long Milliseconds;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Milliseconds;}
 static int checks;
 static void Need(bool v,string name){if(!v)throw new Exception(name);Console.WriteLine("CHECK "+name);checks++;}
 static void Main(string[] args)
 {
  var clock=new Clock();var state=new NewConfiguredNpcReadClientState(clock);
  // Controlled Open inputs only, not a catalog-admitted menu or authentication.
  var position=new NewConfiguredWorldPosition(1,1,1,1,0,0);
  var entity=new NewConfiguredEntityState(new(1,2,1,3,0,"fixture","Npc",0,0,0,0,"controlled-open",false,null,null,null,null),1,true);
  var first=state.Open(position,entity);
  Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(state,out var text)&&text==""&&state.Pending==first,"before_deadline_no_notice");
  clock.Milliseconds=30000;
  Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&text==""&&state.Pending==first,"exact30_preserves_strict_greater_deadline");
  clock.Milliseconds=30001;
  Need(NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&text=="NEW NPC 来源菜单读取超时，未确认来源内容；请重新点击NPC。"&&state.Pending is null&&state.Menu is null,"initial_no_reply_capture_before_clear");
  Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&text=="","repeat_expiry_no_notice");
  var second=state.Open(position,entity);state.Cancel();clock.Milliseconds=61002;
  Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&text=="","cancelled_no_notice");
  var third=state.Open(position,entity);
  Need(third.RequestId>second.RequestId&&second.RequestId>first.RequestId,"reopen_sequences_not_reused");
  Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&state.Pending==third,"new_open_not_old_timeout");
  // Classification truth table only: NOT evidence of accepted-menu State/codec paths.
  Need(NewConfiguredNpcReadExpiryNotice.ForExpired(true,true)=="NEW NPC 来源资料读取超时，未确认本次内容；已关闭本页，请重新点击NPC。","selector_only_pending_existing_menu");
  Need(NewConfiguredNpcReadExpiryNotice.ForExpired(false,true)=="NEW NPC 来源菜单已过期，请重新点击NPC","selector_only_idle_existing_menu");
  Need(args.Length==1&&Path.IsPathFullyQualified(args[0])&&Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[0]))).ToLowerInvariant()=="320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10","fixed_catalog_input");
  var catalog=NewConfiguredNpcSourceCatalog.Load(args[0]);
  var realEntity=new NewConfiguredEntityState(new(100013154,13154,1,1001,0,"少林方丈玄慈","Npc",-23.374500274658203,0,-28.06679916381836,180,"source-row",false,null,null,null,null,"creature_spawn","e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17"),1,true);
  catalog.RequireEntity(realEntity.Entity);
  NewConfiguredNpcReadResult Admit(string token)
  {
   var request=state.Open(position,realEntity);var page=catalog.Page(realEntity.Entity.EntityId,"",0);
   var encoded=new NewConfiguredNpcReadResult(1,catalog.IdentitySha256,request.RequestId,position.MapEpoch,position.Revision,1,100013154,13154,1001,1,token,30,realEntity.Entity.Name,realEntity.Entity.SourceRecordSha256,page.Kind,"",page.Title,page.Lines,page.Choices,0,page.Pages);
   // Same actual JSON options and Deserialize<T> path as Main.Decode; no Main construction.
   var bytes=JsonSerializer.SerializeToUtf8Bytes(encoded,NewConfiguredWorldContract.Json);
   var decoded=JsonSerializer.Deserialize<NewConfiguredNpcReadResult>(bytes,NewConfiguredWorldContract.Json)??throw new InvalidDataException("configured_world_packet_null");
   Need(state.Accept(decoded,position,new[]{realEntity},catalog)&&state.Menu is not null&&state.Pending is null,"actual_catalog_json_state_admission_"+token[0]);return decoded;
  }
  Admit(new string('a',64));clock.Milliseconds+=30000;
  Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&state.Menu is not null,"idle_menu_exact30_not_expired");
  clock.Milliseconds++;
  Need(NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&text=="NEW NPC 来源菜单已过期，请重新点击NPC"&&state.Menu is null,"real_idle_menu_expiry");
  var accepted=Admit(new string('b',64));var read=state.Read(position,accepted.Choices[0].Key,0);
  Need(state.Pending==read&&ReferenceEquals(state.Menu,accepted),"real_read_pending_retains_accepted_menu");
  clock.Milliseconds+=30000;
  Need(!NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&state.Pending==read&&state.Menu is not null,"pending_read_exact30_not_expired");clock.Milliseconds++;
  Need(NewConfiguredNpcReadExpiryNotice.TryExpire(state,out text)&&text=="NEW NPC 来源资料读取超时，未确认本次内容；已关闭本页，请重新点击NPC。"&&state.Pending is null&&state.Menu is null,"real_pending_read_expiry");
  Need(checks==17,"count");Console.WriteLine("PASS 18 (actual state/catalog/json and selector checks; not Main/Host)");
 }
}
