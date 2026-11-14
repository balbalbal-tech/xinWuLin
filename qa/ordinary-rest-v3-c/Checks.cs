using System;
using System.Collections.Generic;
using Jianxia2.Shared;
using Jianxia2.Client.Business;
using Jianxia2.BusinessHost.OrdinaryCrafting;
static class Checks
{
 static void Need(bool ok,string name){if(!ok)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Main()
 {
  CreationChecks.Run();
  var o=new RestObservation(1,1,3,3,90,"owner","aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa","map",1000,1000,true,true,true,true);
  var cmd=new RestCommand("bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb","bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb",1,1,3,3);
  var h=new List<RestRecord>();var start=OrdinaryRestModel.Start(3,h,cmd,o);
  Need(start.Accepted&&OrdinaryRestModel.PreviewStart(h,o)=="","shared preview/start admission");
  Need(OrdinaryRestModel.PreviewStart(h,o with{Stamina=100})=="rest_unavailable"&&!OrdinaryRestModel.Start(3,h,cmd,o with{Stamina=100}).Accepted,"full stamina stays blocked");
  Need(OrdinaryRestModel.PreviewStart(new[]{start.Record!},o)=="rest_history_or_pending","pending exclusive");
  var done=OrdinaryRestModel.Advance(start.Record!,o with{ActorRevision=4,PlayerRevision=4,UtcMs=11000,MonotonicMs=11000});
  Need(done.Accepted&&done.NextStamina==100&&done.Record!.Credit==10,"ten second bounded partial credit");
  var attempt=new OrdinaryRestMutationAttempt();var request=new OrdinaryRestStartRequest{RequestId=cmd.Id,Generation=1,ExpectedActorRevision=3,ExpectedPlayerRevision=3};
  Need(attempt.Begin("a",1,OrdinaryRestOp.Start,request)&&!attempt.Begin("b",2,OrdinaryRestOp.Start,request)&&!attempt.SameOwner("b",1,1),"owner immutable unresolved barrier");
  var weak=new OrdinaryCraftingReply{RequestId=cmd.Id,RequestOpcode=OrdinaryRestOp.Start,Saved=false,Accepted=false,Code="rest_unavailable"};
  Need(!attempt.Settle(weak,"a",1,1)&&attempt.Blocked,"unsaved denial cannot unlock");
  Need(!attempt.Settle(weak with{Saved=true,Code="rest_id_conflict"},"a",1,1)&&attempt.Blocked,"conflict remains unknown");
  Need(attempt.Settle(weak with{Saved=true},"a",1,1)&&!attempt.Blocked,"exact saved pre-proposal denial resolves");
  Need(OrdinaryRestOp.CreateCharacter!=AdventureOp.Create,"no old server opcode fallback");
 }
}
