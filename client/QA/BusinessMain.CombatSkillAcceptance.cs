using Godot;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
 internal void RunCombatSkillControllerAcceptance()
 {
  var cases=new List<string>();void Check(bool b,string name){if(!b)throw new Exception(name);cases.Add(name);}
  _authenticated=true;_inAdventure=true;_selected=1;_combatSkillOpen=true;
  _cachedBusinessState=new BusinessActorState{CharacterId=1,Generation=1,Revision=1,Name="边界测试",Level=53};
  _ui.ShowAdventureWorld(_cachedBusinessState);
  var state=new CombatSkillState{CharacterId=1,Generation=1,Revision=1,PlayerRevision=1,Enabled=true,IsolatedQaProfile=true,ContactAuthority="new-isolated-qa-contact-no-original-npc-placement",Saved=true,SharedFrame=1,Hp=10,MaxHp=100,Experience=5000000,Cash=5000000,PlayerLevel=53,Learned=[new(1223,1,1)],Quote=new(1,40,90000,45000,700,false,true,"")};
  void Pending(string id,ushort op=CombatSkillOp.StateRequest){_pending[id]=new(op,_connectionGeneration,_authenticationGeneration,1);_pendingCombatSkill=new(id,op,_combatSkillEpoch,1,1,_combatSkillState?.Revision??0);}
  void State(CombatSkillState s,ushort op=CombatSkillOp.State)=>Handle(new(op,WireJson.Encode(s)));
  Pending("initial");State(state with{RequestId="foreign"});Check(_combatSkillState is null&&_pendingCombatSkill?.Id=="initial","unknown id ignored");
  State(state with{RequestId="initial",CharacterId=2});Check(_combatSkillState is null,"wrong actor ignored");
  State(state with{RequestId="initial",Generation=2});Check(_combatSkillState is null,"wrong generation ignored");
  State(state with{RequestId="initial"});Check(_combatSkillState?.Hp==10&&_pendingCombatSkill is null,"owned snapshot acquired");
  var initial=_combatSkillState!;
  State(state with{Revision=2,SharedFrame=180,Hp=36,PlayerRevision=2,LastHealFrame=180,LastHealBefore=10,LastHealAfter=36},CombatSkillOp.Changed);
  Check(_combatSkillState!.Hp==36,"real changed accepted without pending");var healed=_combatSkillState;
  State(state,CombatSkillOp.Changed);Check(ReferenceEquals(healed,_combatSkillState),"stale revision push ignored");
  State(healed! with{Hp=99},CombatSkillOp.Changed);Check(ReferenceEquals(healed,_combatSkillState),"same revision hp rewrite ignored");
  State(healed! with{CharacterId=2,Revision=3},CombatSkillOp.Changed);Check(ReferenceEquals(healed,_combatSkillState),"foreign changed owner ignored");
  Pending("old");long epoch=_combatSkillEpoch;CloseCombatSkills();Check(_pendingCombatSkill is null&&!_pending.ContainsKey("old")&&!_combatSkillOpen&&_combatSkillEpoch>epoch,"close retires request and view");
  _combatSkillOpen=true;Pending("new");State(healed! with{RequestId="old"});Check(_pendingCombatSkill?.Id=="new","late prior view cannot unlock new request");
  State(healed! with{RequestId="new",PlayerRevision=3,Experience=5000100});Check(_pendingCombatSkill is null&&_combatSkillState!.Experience==5000100,"walking and story revision accepted on reopen");
  Pending("learn",CombatSkillOp.LearnOrUpgrade);
  var before=_combatSkillState;
  foreach(string payload in new[]{"null","[]","{}","{","{\"requestId\":\"learn\",\"requestOpcode\":2082}","{\"version\":1,\"version\":1,\"requestId\":\"learn\",\"requestOpcode\":2082,\"success\":false,\"error\":\"x\"}"})
  {Handle(new(Op.Result,Encoding.UTF8.GetBytes(payload)));Check(_pendingCombatSkill?.Id=="learn","malformed action cannot retire: "+payload);}
  Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId="learn",RequestOpcode=CombatSkillOp.Remove,Success=false,Error="wrong"})));Check(_pendingCombatSkill?.Id=="learn","wrong action opcode ignored");
  Handle(new(Op.Result,WireJson.Encode(new ActionResult{RequestId="learn",RequestOpcode=CombatSkillOp.LearnOrUpgrade,Success=false,Error="denied"})));Check(_pendingCombatSkill is null&&ReferenceEquals(before,_combatSkillState),"owned action refusal clears only pending");
  Pending("max",CombatSkillOp.LearnOrUpgrade);
  var maximum=_combatSkillState! with{RequestId="",Revision=3,PlayerRevision=4,Learned=[new(1223,1,1),new(1228,8,8)],Quote=new(0,53,0,0,700,false,false,"combat_skill_at_maximum")};
  Handle(new(CombatSkillOp.Reply,WireJson.Encode(new CombatSkillReply{RequestId="max",RequestOpcode=CombatSkillOp.LearnOrUpgrade,Accepted=true,Saved=true,State=maximum})));Check(_pendingCombatSkill is null&&_combatSkillState!.Learned.Last().EffectiveLevel==8,"terminal max reply clears pending");
  Pending("escape");Check(CombatSkillInput(new InputEventKey{Pressed=true,Keycode=Key.Escape}),"escape consumed by skill panel");Check(_inAdventure&&!_combatSkillOpen&&_pendingCombatSkill is null,"escape closes panel without leaving character");
  State(maximum with{Revision=4,SharedFrame=200},CombatSkillOp.Changed);Check(!_combatSkillOpen,"changed cannot reopen closed panel");
  RetireCombatSkills();State(maximum with{Revision=5,SharedFrame=201},CombatSkillOp.Changed);Check(_combatSkillState is null,"retired cache cannot acquire unsolicited owner");
  _combatSkillOpen=true;Pending("retired");_authenticationGeneration++;State(maximum with{RequestId="retired",Revision=6});Check(_combatSkillState is null,"authentication generation rejects old pending");
  string report=JsonSerializer.Serialize(new{success=true,count=cases.Count,cases,scope="Production controller with explicit synthetic envelope boundary fixtures; not visual or host evidence"},new JsonSerializerOptions{WriteIndented=true});string path=OS.GetEnvironment("COMBAT_CONTROLLER_REPORT");if(path.Length>0)File.WriteAllText(path,report);GD.Print("COMBAT_CONTROLLER_PASS "+cases.Count);
 }
}
