// Compile-only outer Main facade. Real receive/selection/health wiring is not executed.
using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.Client.Business.FieldAi;
namespace Jianxia2.Client.Business;
internal sealed record Options(bool All31CombatEnabled);
internal sealed class Connection {internal bool Connected;}
internal sealed record Owner(object Transport,int LocalGeneration,int ReceiveGeneration,uint MapId,uint RuntimeMapId,long MapEpoch,string InstanceId);
internal sealed class Click {internal bool Active;internal Owner? Owner;internal uint EntityId;internal long LifeGeneration;}
internal sealed class Registry {internal Dictionary<uint,object> Candidates=[];}
internal sealed class PublishedState {internal bool HasPublished,AttackPending,WaitingForHealth;internal string InstanceId="";internal Dictionary<uint,NewConfiguredAll31HealthRow> PublishedRows=[];internal Dictionary<uint,NewConfiguredAll31HealthRow> Published=>PublishedRows;}
internal sealed record Roster(NewConfiguredEntity Entity);
public partial class NewConfiguredWorldMain {
 private Options? options=null;private Connection connection=new();private bool ready=false;private object? presentation=null;private Registry? all31MapRegistry=null;private Owner? BasicAttackOwner=>null;private Owner? ClickAttackOwner=>null;private PublishedState all31Client=new();private Click clickAttack=new();private List<Roster> roster=[];
 private bool TryResolveBasicAttackTarget(out uint entity){entity=0;return false;}
 private bool PlayerHealthAllowsAction=>false;private NewFieldMapScopedScope? CurrentFieldAiV4Scope=>null;private NewFieldMapScopedScope? fieldAiV4Scope=null;private NewFieldMapScopedSnapshotAssembler fieldAiV4=new();private int generation=1;private double FieldAiNow=>0;
}
