using System.Reflection;
using System.Text.Json;
using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Client.World;
using Jianxia2.Client.All31SourceMotionCandidate;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
// Native original-resource COMPONENT fixture: typed admitted receipt/HP inputs,
// not a live server kill. Main acceptance remains the separate real-pointer QA.
public partial class SourceActorProbe:Node
{
 const BindingFlags Any=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
 int checks;readonly List<string> labels=[];
 readonly MotionScope scope=new(1,3,1000003,6,new string('a',32));
 NewAll31ClientMapRegistry registry=null!;
 const uint Entity=100013634;
 void Check(bool value,string label){if(!value)throw new Exception(label);checks++;labels.Add(label);}
 static object? F(object o,string n)=>o.GetType().GetField(n,Any)!.GetValue(o);
 static object? P(object o,string n)=>o.GetType().GetProperty(n,Any)!.GetValue(o);
 static object? Call(object o,string n,params object[] args)=>o.GetType().GetMethod(n,Any)!.Invoke(o,args);
 ActorView Actor(){var a=new ActorView();AddChild(a);a.Initialize(Entity,"无赖","res://assets/characters/monster_10019.gltf",Colors.White,true);return a;}
 void Hp(ActorView a,long gen,long rev,int hp)=>Check((bool)Call(a,"ApplyNewConfiguredCombatHealth",gen,rev,hp,100)!,"accepted health "+gen+"/"+rev+"/"+hp);
 object? Owner(ActorView a)=>P(F(a,"_all31Death")!,"Owner");
 NewConfiguredAll31HealthRow Row(uint id,long gen,long rev,int hp)=>new(id,gen,$"{scope.InstanceId}:{id}:{gen}",rev,hp,100);
 NewConfiguredAll31HealthSnapshot Snapshot(long targetGeneration,long targetRevision,int targetHp,long combat=4)=>new(1,3,1000003,6,1,scope.InstanceId,combat,NewConfiguredAll31CombatProtocol.RegistrySha256,registry.SubsetSha256,new string('b',64),registry.Candidates.Keys.Select(id=>Row(id,id==Entity?targetGeneration:1,id==Entity?targetRevision:1,id==Entity?targetHp:100)).ToArray());
 (Node adapter,ActorView actor,AnimationPlayer player) Prepare(bool death=true,bool cancelPending=false)
 {
  var actor=Actor();var hero=Actor();var type=typeof(ActorView).Assembly.GetType("Jianxia2.Client.World.All31SourceMotionPresentation")!;var adapter=(Node)Activator.CreateInstance(type)!;AddChild(adapter);
  Call(adapter,"Bind",scope,registry,hero,(Func<uint,ActorView?>)(id=>id==Entity?actor:null));
  Hp(actor,1,4,death?25:100);var before=Row(Entity,1,4,death?25:100);var request=new NewConfiguredAll31Attack(1,1,3,6,1,Entity,1,4);
  Call(adapter,"Issued",scope,request,before,3L);if(cancelPending)Call(adapter,"Cancel");
  Call(adapter,"AcceptedResult",scope,new NewConfiguredAll31AttackResult(1,1,3,6,1,"Committed",scope.InstanceId,4,new string('b',64)));
  Hp(actor,1,5,death?0:75);Call(adapter,"AcceptedHealth",scope,Snapshot(1,5,death?0:75));
  return(adapter,actor,(AnimationPlayer)F(actor,"_anim")!);
 }
 async Task Frame()=>await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
 async Task Until(Func<bool> done,string label){long start=System.Environment.TickCount64;while(!done()){if(System.Environment.TickCount64-start>3000)throw new Exception("bounded wait "+label);await Frame();}Check(true,label);}
 public override async void _Ready()
 {
  try
  {
   Check(typeof(ActorView).Assembly.GetType("Jianxia2.Client.Business.NewOrdinaryDeathPlaybackState") is null,"held new HP owner class absent from candidate assembly");
   Check(typeof(ActorView).GetField("_ordinaryDeath",Any) is null,"held HP partial field absent from candidate actor");
   registry=new(All31Registry.LoadFile(ProjectSettings.GlobalizePath("res://all31-monster-registry.v1.json")),3);
   var t=Prepare();var a=t.actor;string clip=t.player.GetAnimationList().Single(n=>n=="death"||n.EndsWith("/death"));var animation=t.player.GetAnimation(clip);
   Check(animation.Length==1&&animation.LoopMode==Animation.LoopModeEnum.None&&animation.GetTrackCount()==99,"actual retained die267 import 1s nonloop99");
   Check(a.Dead&&a.Visible&&a.CurrentClip=="death"&&Owner(a) is not null,"existing receipt starts original visible server-dead corpse");
   object owner=Owner(a)!;int natural=0;bool signalVisible=false;t.player.AnimationFinished+=(StringName finished)=>{if(finished.ToString()==clip){natural++;signalVisible=a.Visible&&a.Dead;Call(t.adapter,"Cancel");}};
   Call(t.adapter,"Cancel");Call(t.adapter,"Cancel");
   Check(a.Visible&&a.Dead&&t.player.IsPlaying()&&Owner(a)==owner,"double interaction cancellation keeps exact existing owner and animation");
   Check((bool)Call(a,"RetainAll31DeathForInteraction",1183u,4058u,scope,1L)!,"actual original actor current-owner gate accepts");
   Check(!(bool)Call(a,"RetainAll31DeathForInteraction",1184u,4058u,scope,1L)!,"same model path cannot stand in for other prototype");
   Check(!(bool)Call(a,"RetainAll31DeathForInteraction",1183u,4058u,scope with{MapEpoch=7},1L)!,"foreign epoch gate refuses");
   await Frame();Hp(a,1,5,0);Call(t.adapter,"AcceptedHealth",scope,Snapshot(1,5,0));Check(a.Visible&&Owner(a)==owner,"duplicate fullHP preserves owner without restart");
   await Until(()=>natural==1&&!a.Visible,"actual AnimationFinished then deferred hide survives input cancel");Check(signalVisible&&Owner(a) is null,"real finish observer visible then owner retired");
   Hp(a,1,5,0);Call(t.adapter,"AcceptedHealth",scope,Snapshot(1,5,0));Check(!a.Visible&&Owner(a) is null,"completed corpse never replays on duplicate HP");
   var clear=Prepare();Call(clear.adapter,"Clear");Check(!clear.actor.Visible&&Owner(clear.actor) is null&&!clear.player.IsPlaying(),"scope Clear strongly retires current death");
   var exit=Prepare();RemoveChild(exit.actor);Check(Owner(exit.actor) is null&&F(exit.actor,"_all31Finished") is null&&!exit.player.IsPlaying(),"Actor ExitTree disconnects and strongly retires");exit.actor.QueueFree();
   var hurt=Prepare(false);Call(hurt.adapter,"Cancel");Check(!hurt.actor.Dead&&hurt.actor.Visible&&Owner(hurt.actor) is null&&hurt.actor.CurrentClip!="hurt","ordinary hurt cancellation remains unchanged");
   var pending=Prepare(cancelPending:true);Check(pending.actor.Dead&&!pending.actor.Visible&&Owner(pending.actor) is null,"pending receipt cancelled before commit cannot invent death playback");
   var replace=Prepare();int replacementFinish=0;replace.player.AnimationFinished+=(StringName n)=>{if(n.ToString()==clip){replacementFinish++;Hp(replace.actor,2,6,100);Call(replace.adapter,"AcceptedHealth",scope,Snapshot(2,6,100,5));}};
   await Until(()=>replacementFinish==1,"real finish signal generation replacement");await Frame();await Frame();Check(replace.actor.Visible&&!replace.actor.Dead&&Owner(replace.actor) is null,"old deferred finish cannot hide new generation");
   Finish(true,"");
  }catch(Exception e){Finish(false,e.ToString());}
 }
 void Finish(bool passed,string error){System.IO.File.WriteAllText(ProjectSettings.GlobalizePath("res://result.json"),JsonSerializer.Serialize(new{passed,error,checks,labels},new JsonSerializerOptions{WriteIndented=true}));GD.Print("DEATH_INTERACTION_NATIVE "+passed+" "+checks+" "+error);GetTree().Quit(passed?0:1);}
}
