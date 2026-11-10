using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
using System.Reflection;
public partial class NumberCompositionProbe:Node3D
{
 Func<string>? diagnostic;
 int checks;void Check(bool ok,string message){if(!ok)throw new InvalidOperationException(message);checks++;}
 async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 async Task Until(Func<bool> predicate,string label)
 {long start=System.Environment.TickCount64,end=start+1500,next=start;int reports=0;
  while(!predicate()&&System.Environment.TickCount64<end){if(reports<5&&System.Environment.TickCount64>=next){GD.Print("DIAGNOSTIC "+label+" "+diagnostic?.Invoke());reports++;next=start+reports*250;}await Frame();}
  if(!predicate())GD.Print("DIAGNOSTIC FINAL "+label+" "+diagnostic?.Invoke());Check(predicate(),label);}
 NewOrdinaryPlayerLifeMessage Snapshot(NewOrdinaryPlayerLifeState s)=>new(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,0,true,"Snapshot",s);
 NewOrdinaryPlayerLifeMessage Hit(NewOrdinaryPlayerLifeState before,uint attacker,long seq,int amount)=>new(1,NewConfiguredOrdinaryPlayerLifeProtocol.Mode,0,true,"Damaged",before with{StoreRevision=before.StoreRevision+1,AggregateSha256=new string('d',64),HealthRevision=before.HealthRevision+1,Hp=before.Hp-amount,Phase=before.Hp==amount?"Dead":"Alive",DeathNonce=before.Hp==amount?new string('e',64):""},before,new(seq,attacker,1,1,amount));
 void Publish(NewConfiguredWorldMain main,NewAll31ClientMapRegistry registry)
 {
  var scope=main.MonsterOwner;string instance=scope.ExpectedInstanceId;
  var rows=registry.Candidates.Keys.Order().Select(id=>new NewConfiguredAll31HealthRow(id,1,$"{instance}:{id}:1",1,100,100)).ToArray();
  var snapshot=new NewConfiguredAll31HealthSnapshot(1,registry.MapId,registry.RuntimeMapId,1,1,instance,0,NewConfiguredAll31CombatProtocol.RegistrySha256,registry.SubsetSha256,new string('b',64),rows);
  int pages=Math.Max(1,(rows.Length+31)/32);
  for(int i=0;i<pages;i++)Check(main.Monsters.AcceptHealth(scope,new(1,registry.MapId,registry.RuntimeMapId,1,1,instance,0,snapshot.RegistrySha256,registry.SubsetSha256,snapshot.Checkpoint,NewConfiguredAll31CombatProtocol.Hash(snapshot),i,pages,rows.Length,rows.Skip(i*32).Take(32).ToArray()))==(i==pages-1),"real full ordered roster health publication");
 }
 (NewConfiguredWorldMain Main,ActorView Hero) Mount(NewAll31ClientMapRegistry registry,char instanceChar)
 {
  var world=new Node3D();AddChild(world);var hero=new ActorView();world.AddChild(hero);var main=new NewConfiguredWorldMain();AddChild(main);string instance=new(instanceChar,32);
  main.Setup(registry,world,hero,instance);Publish(main,registry);
  main.Accept(Snapshot(new(new("fixture-character",17,registry.MapId,(int)registry.RuntimeMapId,1,instance),1,1,new string('c',64),1,1,100,100,"Alive","")));
  Check(main.CanAct&&main.Life?.Hp==100&&main.NumberQueue is null,"real initial life admission never fabricates a damage number");return(main,hero);
 }
 public override async void _Ready()
 {
  int exit=1;
  try
  {
   GD.Print("FIXTURE viewport before="+GetViewport().GetVisibleRect());
   GetTree().Root.ContentScaleSize=new(800,600);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;GetTree().Root.Size=new(800,600);await Frame();
   Check(GetViewport().GetVisibleRect().Size==new Vector2(800,600),"actual viewport is800x600 before numeric display assertions");
   Check(new[]{typeof(NewOrdinaryPlayerLifeClientState),typeof(NewAll31CombatClientState),typeof(NewConfiguredCombatNumbers),typeof(NewConfiguredCombatNumberQueue),typeof(SourceFonts),typeof(All31Registry)}.All(t=>t.Assembly==GetType().Assembly),"current actual source types; no historical product DLL");
   var eye=new Camera3D{Position=new(0,0,10),Current=true};AddChild(eye);eye.LookAt(Vector3.Zero);
   var registry=new NewAll31ClientMapRegistry(All31Registry.LoadFile(System.Environment.GetEnvironmentVariable("NUMBER_REGISTRY")!),93);uint attacker=registry.Candidates.Keys.Min();
   var (main,hero)=Mount(registry,'a');diagnostic=main.DescribeNumbers;await Frame();
   var alive=main.Life!;
   try{main.Accept(Snapshot(alive with{StoreRevision=2,HealthRevision=2,Hp=90}));throw new InvalidOperationException("snapshot unexpectedly invented damage");}catch(InvalidDataException){checks++;}
   Check(main.Life==alive&&main.NumberQueue is null,"invalid HP snapshot leaves state and display unchanged");
   main.Accept(Hit(alive,uint.MaxValue,99,25));Check(main.Life==alive&&main.NumberQueue is null,"foreign attacker does not poison event sequence or display");
   var hit=Hit(alive,attacker,1,25);main.Accept(hit with{Damage=hit.Damage! with{AttackerGeneration=2}});Check(main.Life==alive&&main.NumberQueue is null,"foreign attacker life rejected by actual current source-health gate");
   main.Accept(hit);Check(main.Life?.Hp==75&&main.NumberQueue?.Entries.Count==1,"admitted proof creates one actual numeric queue entry");
   var entry=main.NumberQueue!.Entries.Single();Check(entry.Style.Text=="25"&&entry.Style.Incoming&&!entry.Style.Defeated&&!entry.Style.Miss,"explicit incoming damage amount and actual style, no inferred critical or defeat");
   main.Accept(hit);Check(main.NumberQueue!.Entries.Count==1&&main.Life?.Hp==75,"duplicate damage proof does not add a second entry");
   await Until(()=>main.NumberLabels.Any(l=>l.Visible&&l.Text=="25"),"actual Godot Label visibly renders admitted25");
   Check(SourceFonts.CachedFontCount==2,"actual source font and CJK fallback loaded, no substitute provider");
   main.ClearNumbers();await Frame();Check(main.NumberQueue!.Entries.Count==0&&main.NumberLabels.Length==0,"actual display clear retires labels without undoing health");
   var lethal=Hit(main.Life!,attacker,2,75);main.Accept(lethal);
   Check(main.Life?.Hp==0&&!main.CanAct&&hero.Dead,"actual lethal state is applied; fixture actor receives death pose");
   string[] calls=["warning","click","inventory","tracker","generic.Invalidate","kill.Invalidate","guide1206.Invalidate","npc","selection","worldMap.Close","readonly-npc","manual.Cancel","guide1203.Cancel","quest.Invalidate","quest1202.Invalidate","field","motion"];
   Check(main.RetirementCalls.SequenceEqual(calls),"exact actual retirement method invokes every required cancellation in order");
   Check(main.DeathCommandsRetired,"actual retirement clears portal, queued move, command revision and travel flag");
   Check((bool)typeof(NewAll31CombatClientState).GetField("feedbackRetired",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(main.Monsters)!,"actual All31 windup feedback retirement, not a spy");
   Check(main.NumberQueue!.Entries.Count==1&&main.NumberQueue!.Entries[0].Style.Text=="75","last lethal proof displayed after retirement without CanAct gate");
   main.Accept(lethal);main.Accept(Snapshot(main.Life!));Check(main.NumberQueue!.Entries.Count==1&&main.RetirementCalls.SequenceEqual(calls),"repeated lethal proof and same-state snapshot neither replay nor re-retire");
   await Until(()=>main.NumberLabels.Any(l=>l.Visible&&l.Text=="75"),"final lethal number survives actual current-owner predicate and renders");
   await Until(()=>main.NumberQueue!.Entries.Count==0&&main.NumberLabels.Length==0,"actual lifetime expires last number and label");
   main.Accept(lethal);Check(main.NumberQueue!.Entries.Count==0,"expired lethal event does not replay");
   var (missing,hero2)=Mount(registry,'f');diagnostic=missing.DescribeNumbers;missing.DetachHeroReference();var missed=Hit(missing.Life!,attacker,1,25);missing.Accept(missed);
   Check(missing.Life?.Hp==75&&missing.NumberQueue is null,"missing hero consumes genuine proof without queueing deferred number");
   missing.RestoreHeroReference(hero2);missing.Accept(missed);Check(missing.NumberQueue is null,"restoring hero and replaying old proof never displays it late");
   var next=Hit(missing.Life!,attacker,2,25);missing.Accept(next);Check(missing.Life?.Hp==50&&missing.NumberQueue?.Entries.Count==1,"new explicit proof can display after hero returns");
   await Until(()=>missing.NumberLabels.Any(l=>l.Visible&&l.Text=="25"),"returned hero new event uses actual display");
   missing.RetireConnection();await Until(()=>missing.NumberQueue!.Entries.Count==0&&missing.NumberLabels.Length==0,"owner retirement prunes actual queued/rendered number");missing.Accept(next);Check(missing.Life?.Hp==50&&missing.NumberQueue!.Entries.Count==0,"retired connection cannot replay old event");
   var (queued,hero3)=Mount(registry,'9');hero3.QueueFree();var queuedHit=Hit(queued.Life!,attacker,1,25);queued.Accept(queuedHit);
   Check(queued.Life?.Hp==75&&queued.NumberQueue?.Entries.Count==0,"queued-for-deletion hero rejected by actual number validity, event still consumed");await Frame();
   var replacement=new ActorView();AddChild(replacement);queued.RestoreHeroReference(replacement);queued.Accept(queuedHit);Check(queued.NumberQueue!.Entries.Count==0,"replacement actor cannot replay consumed proof");
   GD.Print($"PASS {checks} ordinary damage proof/Main number/death-retirement composition checks; real state, number Node, fonts and Godot labels; fixture outer owner/transport/actor and cancellation collaborators, not full Main/TCP/original176");exit=0;
  }
  catch(Exception e){GD.PrintErr(e);}
  finally
  {
   foreach(var node in GetChildren())node.QueueFree();await Frame();await Frame();GetTree().Quit(exit);
  }
 }
}
