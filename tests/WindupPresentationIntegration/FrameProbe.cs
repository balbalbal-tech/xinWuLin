using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business.FieldAi;
using XinWuLin.All31SourceMonsters;
static class FrameProbe
{
 static int checks;static void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}static void Reject(Action action,string name){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(name);}
 internal static void Run()
 {
  var registry=All31Registry.LoadFile(Path.GetFullPath("config/new-configured-world/all31-monster-registry.v1.json"));var config=JsonNode.Parse(File.ReadAllText("config/new-configured-world/field-prototype-policy.new.v4.json"))!;config["enabled"]=true;var member=NewMapScopedFieldPolicyBundle.Parse(JsonSerializer.SerializeToUtf8Bytes(config),registry).RequireMap(9);
  var scope=new NewFieldMapScopedScope(1,9,1000009,1,new string('a',32),member.Identity);var poses=member.Actors.Values.OrderBy(x=>x.Identity.EntityId).Select(x=>new NewFieldMapScopedPose(x.Identity.EntityId,x.Identity.PrototypeId,x.Identity.ModelId,1,1,1,x.Identity.X,x.Identity.Z,false,x.Presentation.MotionKind,x.Presentation.PresentationKind)).ToArray();var chosen=member.Actors.Values.First(x=>x.Presentation.Attack is not null);var attack=chosen.Presentation.Attack!;uint id=chosen.Identity.EntityId;
  NewFieldMapScopedSnapshotAssembler Assembler(bool enabled=true){var a=new NewFieldMapScopedSnapshotAssembler();a.Bind(1,scope,member,enabled,enabled?1:0);a.ObserveHealth(1,scope,poses.Select(x=>new NewFieldMapScopedLife(x.EntityId,1,1,true)).ToArray());return a;}
  var a=Assembler();var poll=a.BeginPoll(1,scope,1,0)!;var cue=new NewFieldMapScopedCue(1,id,1,1,1,attack.DisplaySpellId,attack.SourceLevelRecordId,attack.AnimationKey,chosen.Presentation.PresentationKind,0,100,500);var fact=new NewFieldWindupPresentationRow(id,1,1,1,1,1,1,0,100);
  var parts=NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[cue],[fact]);Check(parts.Length>1,"actual map requires multiple parts");NewFieldMapScopedBatch? batch=null;for(int i=0;i<parts.Length;i++){batch=a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(parts[i]),150);Check((batch is not null)==(i==parts.Length-1),"partial does not publish cancel or pose");}Check(batch!.Cues.Length==1&&batch.Windups!.Length==0,"valid young cue but RTT-expired intent filtered");
  var old=NewConfiguredMapScopedFieldPresentation.Split(poll,2,poses,[]);Check(old.All(x=>!Encoding.UTF8.GetString(NewConfiguredMapScopedFieldPresentation.Encode(x)).Contains("windups")),"default wire exact field omission");
  a=Assembler(false);var oldPoll=a.BeginPoll(1,scope,1,0)!;var unsolicited=NewConfiguredMapScopedFieldPresentation.Split(oldPoll,1,poses,[],[]);Reject(()=>a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(unsolicited[0]),10),"unnegotiated empty still forbidden");
  a=Assembler();poll=a.BeginPoll(1,scope,1,0)!;var missing=NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[]);Reject(()=>a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(missing[0]),10),"negotiated omitted not cancellation");
  a=Assembler();poll=a.BeginPoll(1,scope,1,0)!;parts=NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[],[fact with{PlayerLife=2}]);Reject(()=>{foreach(var p in parts)a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(p),10);},"foreign player life rejected");
  Reject(()=>NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[],[fact,fact]),"duplicate entity rejected");Reject(()=>NewFieldWindupPresentation.Validate(fact with{RemainingMilliseconds=10001}),"duration budget");
  a=Assembler();poll=a.BeginPoll(1,scope,1,0)!;parts=NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[],[]);foreach(var p in parts)batch=a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(p),10);Check(batch?.Windups?.Length==0,"successful complete empty explicitly admitted");Check(a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(parts[0]),11) is null,"late old frame cannot republish");
  a=Assembler();poll=a.BeginPoll(1,scope,1,0)!;parts=NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[],[]);Check(a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(parts[0]),10) is null,"missing parts no completed cancellation");Reject(()=>a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(parts[0]),11),"duplicate part rejected");
  a=Assembler();poll=a.BeginPoll(1,scope,1,0)!;parts=NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[],[]);Check(a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(parts[0]),501) is null,"late incomplete frame not empty");
  a=Assembler();poll=a.BeginPoll(1,scope,1,0)!;parts=NewConfiguredMapScopedFieldPresentation.Split(poll,1,poses,[],[]);a.Bind(1,scope,member,true,2);a.ObserveHealth(1,scope,poses.Select(x=>new NewFieldMapScopedLife(x.EntityId,1,1,true)).ToArray());_=a.BeginPoll(1,scope,1,0);Check(a.Accept(1,scope,1,NewConfiguredMapScopedFieldPresentation.Encode(parts[0]),10) is null,"same scope new player life retires pending request");
  var nextScope=scope with{MapEpoch=2,InstanceId=new string('d',32)};a.Bind(1,nextScope,member,true,2);a.ObserveHealth(1,nextScope,poses.Select(x=>new NewFieldMapScopedLife(x.EntityId,1,1,true)).ToArray());_=a.BeginPoll(1,nextScope,2,0);Check(a.Accept(1,nextScope,2,NewConfiguredMapScopedFieldPresentation.Encode(parts[0]),10) is null,"previous map-entry frame cannot mutate new owner");
  var json=JsonNode.Parse(NewConfiguredMapScopedFieldPresentation.Encode(parts[0]))!;json["windups"]=null;Reject(()=>NewConfiguredMapScopedFieldPresentation.Decode(JsonSerializer.SerializeToUtf8Bytes(json)),"explicit null not mistaken for omitted capability");
  Console.WriteLine("PASS_WINDUP_FRAME "+checks+" actual codec/map assembler; no Actor/Main");
 }
}
