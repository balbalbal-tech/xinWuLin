using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
static class Probe
{
 static int checks;static void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine($"PASS {++checks}: {label}");}
 static string Hex(char c)=>new(c,64);
 static NewConfiguredEntityState Actor(NewTalkFamilyDisplayNpc n)=>new(new(n.EntityId,n.SpawnId,n.MapId,n.PrototypeId,0,n.Name,"Npc",n.X,n.Y,n.Z,n.Heading,"source identity/synthetic pose",false,null,null,null,null,"creature_spawn",n.SourceSha256),1,true);
 static void Main()
 {
  Proof.Verify();string dir="/workspace/scratch/82170c2f696a/xinwulin-clean-clone-20261108/config/new-configured-world";byte[] R(string n)=>File.ReadAllBytes(Path.Combine(dir,n));
  var binding=NewGuide1206BindingInput.Compile(R("ordinary-guide1206-1209-source-deployment.v2.json"),R("npc-readonly-source.v1.json.gz"),R("talk-family-source-dialogue.v1.json"),R("talk-kill-source-dialogue.v1.json"));
  foreach(uint quest in new uint[]{1206,1209})
  {
   foreach(string? name in new string?[]{null,""," \n",new('长',65),"普通侠客","侠[color=red]客[/color]"})Run(binding,quest,name,false);
   Run(binding,quest,"旧展示名",true);
  }
  Console.WriteLine($"ALL {checks} PASS; actual guide coordinator/state; synthetic transport/replies/clock; no native renderer/Main/Host");
 }
 static void Run(NewGuide1206BindingInput binding,uint quest,string? name,bool ownerCase)
 {
  var d=binding.RequireGuide(quest);var npc=Actor(d.Publisher);long clock=1;
  NewGuide1206ClientContext context=new(new object(),1,"owner",1,new(1,10001,1,1,npc.Entity.X,npc.Entity.Z),true){PlayerDisplayName=name};
  List<NewGuide1206Request> sent=[];var a=new NewGuide1206ClientCoordinator(()=>context,id=>id==npc.Entity.EntityId?npc:null,sent.Add,()=>clock);
  a.Bind(binding,true,binding.Identity);a.Activate(quest,npc);var inspect=sent.Single();
  NewGuide1206Snapshot Snap()=>new(quest,"NotAccepted",0,70,60,2,quest==1206?2:3,"");
  a.Receive(new(1,NewConfiguredGuide1206.Mode,binding.Identity,quest,inspect.RequestId,"Capability","ok",inspect.Scope with{RootRevision=2,RootSha256=Hex('a')},Snap(),new(quest,"Accept",Hex('b'),10000)));
  a.Request(a.Current!,NewSourceTaskFormAction.Accept);var begin=sent.Last();Check(begin.Operation==NewGuide1206Operation.Execute&&begin.Action=="Accept","explicit existing Accept starts pages");
  NewGuide1206Page Page(int index,char nonce){var p=d.BeforePages[index];return new(quest,new('d',32),p.ConditionIndex,p.GroupId,p.DialogueId,index,d.BeforePages.Length,p.Text,p.TextSha256,Hex(nonce),10000);}
  var first=Page(0,'c');a.Receive(new(1,NewConfiguredGuide1206.Mode,binding.Identity,quest,begin.RequestId,"Page","ok",begin.Scope,Snap(),Page:first));
  var display=a.Dialogue!;string expected=string.IsNullOrWhiteSpace(name)||name.Length>64||name.Any(char.IsControl)?"PlayerName":name;
  Check(display.PlayerDisplayName==expected&&display.NpcDisplayName==d.Publisher.Name,"current admitted display name or fallback and real source publisher");
  Check(ReferenceEquals(display.Page,first)&&display.Page.Text==d.BeforePages[0].Text&&display.Page.TextSha256==d.BeforePages[0].TextSha256,"source page object/text/hash unchanged");
  Check(a.IsDialogueCurrent(display)&&!display.Waiting,"actual live page gate retained");
  // Change only optional display property; every authority identity field stays exact.
  var before=context;context=context with{PlayerDisplayName="仅改名字[测试]"};
  Check(context.Transport==before.Transport&&context.TransportGeneration==before.TransportGeneration&&context.CharacterId==before.CharacterId&&context.ConnectionGeneration==before.ConnectionGeneration&&context.Position==before.Position&&context.CanInteract==before.CanInteract,"only display property changed");
  Check(a.IsDialogueCurrent(display),"new record display property is not an owner admission field");
  a.Acknowledge(display);var ack=sent.Last();var waiting=a.Dialogue!;
  Check(ack.Operation==NewGuide1206Operation.Acknowledge&&ack.Scope==begin.Scope&&ack.DeliveryId==first.DeliveryId&&ack.CompletionNonce==first.CompletionNonce&&ack.PageIndex==0&&ack.DialogueId==first.DialogueId&&ack.Token=="","unchanged original ACK scope and source nonce after display-name-only change");
  Check(waiting.Waiting&&ReferenceEquals(waiting.Page,first)&&waiting.PlayerDisplayName==context.PlayerDisplayName&&waiting.NpcDisplayName==d.Publisher.Name,"waiting display projects current name without changing source page");
  string wire=JsonSerializer.Serialize(ack);Check(!wire.Contains("DisplayName")&&!wire.Contains(context.PlayerDisplayName!,StringComparison.Ordinal),"display properties never enter emitted request");
  int count=sent.Count;a.Acknowledge(display);a.Acknowledge(waiting);Check(sent.Count==count,"old/disabled waiting callbacks cannot duplicate ACK");
  var second=Page(1,'e');var reply=new NewGuide1206Reply(1,NewConfiguredGuide1206.Mode,binding.Identity,quest,ack.RequestId,"Page","ok",ack.Scope,Snap(),Page:second);
  if(ownerCase)
  {
   context=context with{CharacterId="replacement",PlayerDisplayName="replacement-name"};a.Tick();
   Check(a.Dialogue is null&&!a.IsDialogueCurrent(waiting),"old owner retires display");
   int retired=sent.Count;a.Receive(reply);a.Acknowledge(waiting);Check(a.Dialogue is null&&sent.Count==retired,"late old-owner reply cannot expose names or issue ACK");
  }
  else
  {
   a.Receive(reply);var next=a.Dialogue!;Check(!next.Waiting&&ReferenceEquals(next.Page,second)&&next.PlayerDisplayName==context.PlayerDisplayName&&next.NpcDisplayName==d.Publisher.Name,"next source page uses same current display projection");
   Check(next.Page.TextSha256==d.BeforePages[1].TextSha256&&next.Page.Text==d.BeforePages[1].Text,"next source identity still byte exact");
  }
  a.Close(false);
 }
}
