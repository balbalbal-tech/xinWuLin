using Godot;
namespace Jianxia2.Shared {public class CombatTestState {public int Map,Hp;}}
namespace Jianxia2.Client.Business {
internal sealed record CombatTestTargetRef(long EntityId);
internal sealed class Monster {public long EntityId;public bool Alive;public int Hp;public string Name="";}
internal sealed class Frame {public object Binding=new();public List<Monster> Monsters=[];}
internal sealed class Projection {public Frame? Frame; public CombatTestTargetRef? Selected; public CombatTestTargetRef? Target(long id)=>null;}
internal partial class AdventureView:Node {bool CombatTestActorsReady=>true;object? CurrentCombatViewBinding()=>null;Projection _combatProjection=new();Dictionary<long,(Node3D Actor,int Other)> _combatActors=[];bool TryCombatScreenBounds(Node3D a,out Rect2 r){r=default;return false;}internal long LoadEpoch=>1;internal bool SelectCombatTestTarget(CombatTestTargetRef t)=>false;}
internal class Ui {public string Page="";public bool ModalOpen,TextFocused;public void SetAdventureNotice(string s){}public void ResetCombatTestItems(){}public bool TryOpenCombatTestSkills()=>false;public bool CombatTestSkillsInput(InputEvent i)=>false;}
public partial class BusinessMain:Node {
 bool CombatTestOwner=>true;bool AdventureGameplayReady=>true;bool CombatTestUiAlive=>true;bool CombatTestMutationPending=>false;bool CombatTestForeignMutation=>false;Ui _ui=new();Jianxia2.Shared.CombatTestState? _combatTestState;long _combatTestStateViewEpoch;AdventureView _adventure=new();bool CombatTestSnapshotCurrent(out string s){s="";return false;}bool CombatTestTargetCurrent(CombatTestTargetRef t,out Monster m){m=new();return false;}void ClearCombatTestTargetInput(){}void CancelCombatTestClickAttack(string s){}
 partial void InitializeCombatTestAdditionalUi();partial void ObserveCombatTestAdditionalState(Jianxia2.Shared.CombatTestState s,bool saved,bool resolved);partial void RetireCombatTestAdditionalUi(bool preserveSkills);partial void ProcessCombatTestAdditionalUi();partial void OpenCombatTestSkills(ref bool handled);partial void CombatTestAdditionalInput(InputEvent i,ref bool handled);
 void InitializeCombatTestSkillUi(){}void InitializeCombatTestItems(){}void ObserveCombatTestSkillState(Jianxia2.Shared.CombatTestState s,bool a,bool b){}void ObserveCombatTestItems(Jianxia2.Shared.CombatTestState s,bool b){}void ClearCombatTestSkillRecord(){}void RetireCombatTestSkillSync(bool b){}void RefreshCombatTestSkillRecord(){}void ProcessCombatTestSkillUi(){}void ProcessCombatTestItems(){}bool CombatTestItemsInput(InputEvent i)=>false;
}}
