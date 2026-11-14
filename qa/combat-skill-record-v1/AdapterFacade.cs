// Compile-only host/packet types. Existing receiver gates are source-reviewed, not exercised.
namespace Jianxia2.Shared {
public sealed record CombatTestActionRequest:Versioned {public string Action="",OperationId="";public int SkillId,SkillLevel,TargetGeneration;public long TargetId;}
public sealed record CombatTestState(uint CharacterId,int Generation,Combat? Combat);public sealed record Combat(string Epoch);
public sealed record CombatTestReply(bool Accepted,bool Saved,string Code,CombatTestState? State);
}
namespace Jianxia2.Client.Business {
using Jianxia2.Shared;using Jianxia2.Client.UI;
public partial class BusinessMain {
 private sealed record CombatTestPending(string Id,Versioned Request);
 private sealed record Target(long EntityId,int TargetGeneration);private sealed class Adventure {internal Target? SelectedCombatTestTarget=null;}
 private CombatTestPending? _combatTestRequest=null;private CombatTestState? _combatTestState=null;private bool CombatTestMapScopeCurrent=>false;
 private long _connectionGeneration=1,_authenticationGeneration=1,_combatTestStateViewEpoch=1;private string _combatTestStateSession="",_combatTestStateMapEpoch="";private bool CombatTestUiAlive=>false;
 private GameUi _ui=null!;private Adventure _adventure=new();private CombatTestSkillView? FindCombatTestLearnedSkill(int id)=>null;
 private static string ExplainCombatTestRejection(string c,CombatTestState? s)=>c;
}
}
