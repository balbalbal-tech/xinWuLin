// Real Godot API, explicit BusinessMain/GameUi outer facades; compile only.
namespace Jianxia2.Client.Business {
using Godot;using Jianxia2.Shared;using Jianxia2.Client.UI;
internal sealed class Connection {internal bool Connected=true;internal Task SendAsync(ushort op,Versioned q)=>Task.CompletedTask;}
internal sealed record Combat(string RulesSha256);
internal sealed record State(uint CharacterId,int Generation,Combat? Combat);
internal sealed record SkillStream(string Session,long Revision,string Hash);
internal sealed record Learned(bool Supported,int MaximumExecutableLevel);
internal sealed record CombatTestSkillView(int SkillId,int Level,bool Passive);
internal static class CombatTestStaticSkillCatalog {internal const string Sha256="bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb";}
public partial class BusinessMain:Node {
 private State? _combatTestState=null;private Connection _connection=new();private GameUi _ui=null!;
 private bool IndependentSkillSyncReady=>false;private bool CombatTestOwner=>false;private bool _combatTestSaved=false;private bool CombatTestUiAlive=>false;
 private string CurrentSkillSyncOwner=>"";private SkillStream _combatTestSkillSync=new("",0,"");
 private Learned? FindCombatTestLearnedSkill(int id)=>null;
}
}
namespace Jianxia2.Client.UI {
using Godot;
public partial class SourcePrefabView:Control {}
public partial class GameUi:Control {private bool CombatTestPanelCurrent(SourcePrefabView panel)=>false;public bool CombatTestSkillsAvailable=>false;}
}
