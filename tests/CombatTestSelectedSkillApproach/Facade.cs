using Jianxia2.Shared;
using Godot;
namespace Godot
{
    internal class GodotObject
    {
        internal bool Alive=true;
        internal static bool IsInstanceValid(GodotObject value)=>value.Alive;
    }
    // Explicit queue double: delivery occurs only when this fixture calls Drain.
    internal sealed class Callable(Action action)
    {
        private static readonly Queue<Action> Queue=new();
        internal static Callable From(Action action)=>new(action);
        internal void CallDeferred()=>Queue.Enqueue(action);
        internal static void Drain()
        {int remaining=100;while(Queue.Count>0){if(--remaining==0)throw new Exception("deferred loop");Queue.Dequeue()();}}
    }
    internal class InputEvent { }
    internal enum MouseButton { Left, Right }
    internal sealed class InputEventMouseButton : InputEvent
    { internal MouseButton ButtonIndex; internal bool Pressed; internal Vector2 Position; }
    internal readonly record struct Vector2(float X,float Y);
    internal static class Time { internal static ulong Now=1000; internal static ulong GetTicksMsec()=>Now; }
}
namespace Jianxia2.Client.World { internal static class FixtureNamespace { } }
namespace Jianxia2.Client.Business
{
    internal static class SourceClickGesture { internal static bool IsPointerOverGui(object view,Godot.Vector2 position)=>false; }
    // Controlled boundaries only; actual candidate + Cancel/Input/CanCast/TargetCurrent/Cast are linked separately.
    public partial class BusinessMain
    {
        internal sealed record Skill(int Level,int MaximumExecutableLevel,string Name,bool Supported=true,
            int WeaponRequirementMask=-1,string UnavailableCode="fixture_skill_unavailable");
        internal sealed record PendingMove(ushort Opcode);
        internal sealed record Travel(ushort Opcode);
        internal enum PathClientPhase { Active, Inactive }
        internal sealed record PathState(PathClientPhase Phase,long LastInputSequence,long AuthorityInputSequence);
        internal sealed partial class Ui : GodotObject
        {
            internal string Page="adventure"; internal bool ModalOpen;
            internal readonly List<string> Notices=[];
            internal string AdventureNotice="";
            private bool WantedEnvelopeProbeOnly=>false;
            internal Action? RenderHook;
            private readonly NoticeHud _adventureHud;
            private readonly NoticeLabel _status=new();
            internal Ui(){_adventureHud=new(this);}
            private void ShowAdventureShortNotice(string message){}
            internal sealed class NoticeLabel : GodotObject
            {internal string Text="",TooltipText="";}
            internal sealed class NoticeHud(Ui owner)
            {
                private readonly NoticeLabel _label=new();
                internal void SetText(string key,string text)
                {owner.Notices.Add(text);var hook=owner.RenderHook;owner.RenderHook=null;hook?.Invoke();}
                internal NoticeLabel Object(string key)=>_label;
            }
        }
        internal sealed class Window { internal bool Focused=true; internal bool HasFocus()=>Focused; }
        internal sealed class MapStub
        {
            internal Vec3 Destination=new(4.65f,0,5); internal bool Safe=true;
            internal bool TryCombatTestAttackDestination(Vec3 from,Vec3 target,out Vec3 point,double? reach)
            {point=Destination;return Safe;}
            internal bool IsWalkableSegment(Godot.Vector2 from,Godot.Vector2 target)=>Safe;
        }
        internal sealed class View
        {
            internal CombatTestTargetRef? SelectedCombatTestTarget; internal MapStub? Map=new();
            internal long LoadEpoch=11; internal bool CombatTestActorsReady=true;
            internal bool TryHitCombatTest(Godot.Vector2 point,out CombatTestTargetRef target)
            {target=SelectedCombatTestTarget!;return target is not null;}
        }
        internal sealed class Viewport { internal object GetScreenTransform()=>this; internal void SetInputAsHandled(){} }
        internal sealed class Gesture { internal void Cancel(){} internal void Begin(Godot.InputEventMouseButton e,object transform){} }
        internal sealed class Sync {internal bool Recovering,Failed;}
        private readonly Sync _combatTestWorldSync=new();
        private readonly Gesture _combatTestClick=new(),_adventureClick=new();
        private bool _combatTestTargetPointerOwned;
        private CombatTestTargetRef? _combatTestPressedTarget;
        private Viewport GetViewport()=>new();
        private void ClearCombatTestTargetInput(){_combatTestPressedTarget=null;}
        private void CompleteCombatTestTargetPointer(Godot.InputEventMouseButton mouse)=>throw new InvalidOperationException("release outside fixture");
        private readonly CombatTestClickAttackIntent _combatTestClickAttack=new();
        private CombatTestAttackChoice? _combatTestClickAttackChoice;
        private long _combatTestClickAttackLocalSequence;
        internal readonly Ui _ui=new(); internal readonly Window WindowValue=new();
        internal readonly View _adventure=new();
        internal AdventureMovementState? _adventureMovement;
        internal PendingMove? _pendingAdventureMovement;
        internal Travel? _pendingTravel;
        internal PathState? _pathClient;
        internal long _adventureSequence=10;
        internal CombatTestState? _combatTestState;
        private long _combatTestStateViewEpoch=11,_authenticationGeneration=7;
        private string _combatTestStateSession="movement",_combatTestStateMapEpoch="map";
        internal string? _pendingCombatTest;
        internal readonly Dictionary<int,Skill> Skills=new(){[200]=new(9,9,"chosen"),[600]=new(9,9,"replacement")};
        internal bool Owner=true,Ready=true,UiAlive=true,Mutation,NpcBusy,OwnPath,Resources=true,SendAccepted=true;
        internal readonly List<CombatTestActionRequest> Attempts=[];
        internal readonly List<Vec3> Moves=[];
        internal Action? OnMove;
        private bool CombatTestOwner=>Owner;
        private bool CombatTestMapScopeCurrent=>Owner;
        private bool AdventureGameplayReady=>Ready;
        private bool CombatTestUiAlive=>UiAlive;
        private bool CombatTestMutationPending=>Mutation;
        private bool CombatTestForeignMutation=>Mutation||NpcBusy||_pendingAdventureMovement is not null;
        private bool NpcApproachMutationBusy=>NpcBusy;
        private bool PathOwnsInput=>OwnPath;
        private Window GetWindow()=>WindowValue;
        private Skill? FindCombatTestLearnedSkill(int id)=>Skills.GetValueOrDefault(id);
        private bool CombatTestSnapshotCurrent(out string reason){reason="fixture_snapshot";return Owner;}
        private bool CombatTestSkillResourcesReady(CombatTestState state,out string reason){reason="fixture_resource";return Resources;}
        private static string CombatTestWeaponRequirement(int mask)=>"fixture_weapon";
        private static string CombatTestWeaponName(int type)=>"fixture_weapon";
        private bool SendCombatTestAction(CombatTestActionRequest request){Attempts.Add(request);return SendAccepted;}
        private void MoveAdventure(Vec3 point)
        {
            Moves.Add(point);_adventureSequence++;_pendingAdventureMovement=new(AdventureMovementOp.Move);
            var callback=OnMove;OnMove=null;callback?.Invoke();
        }
        internal CombatTestMonsterSnapshot Monster
        {
            get=>_combatTestState!.Combat!.Monsters[0];
            set=>_combatTestState=_combatTestState! with {Combat=_combatTestState.Combat! with {Monsters=[value]}};
        }
        internal static BusinessMain Fresh(bool near=false)
        {
            Godot.Time.Now=1000;var p=new BusinessMain();
            var epoch=new string('a',32);
            p._adventure.SelectedCombatTestTarget=new(9,2,"movement","map",epoch,105004,1,1,7,11);
            p._adventureMovement=new(){CharacterId=9,CharacterGeneration=2,Session="movement",GsMap=105,ClientMap=10008,
                LastSequence=10,PositionRevision=1,Position=near?new(4.65f,0,5):new(1,0,5),
                Destination=near?new(4.65f,0,5):new(1,0,5),Saved=true};
            p._combatTestState=new(){CharacterId=9,Generation=2,Map=105,Hp=100,EquippedWeaponType=2,
                Combat=new(){Epoch=epoch,Monsters=[new(){EntityId=105004,Generation=1,Revision=1,
                    Position=new(5,0,5),Hp=10,MaxHp=10,Lifecycle="alive"}]}};
            return p;
        }
        internal void Start(int skill=200,int level=3)=>RequestCombatTestSkillApproach(skill,level);
        internal void Tick()=>ProcessCombatTestSkillApproach();
        internal void Cancel()=>CancelCombatTestClickAttack("new_operation");
        internal bool TargetDown()=>CombatTestTargetInput(new Godot.InputEventMouseButton{ButtonIndex=Godot.MouseButton.Left,Pressed=true});
        internal bool Pending=>_combatTestSkillApproach.PendingAttack;
        internal bool MouseArmed=>_combatTestClickAttack.Selected is not null||_combatTestClickAttack.PendingAttack;
        internal void Arrive()
        {
            _pendingAdventureMovement=null;
            _adventureMovement=_adventureMovement! with {LastSequence=_adventureSequence,PositionRevision=2,
                Position=_adventure.Map!.Destination,Destination=_adventure.Map.Destination,Moving=false,Saved=true};
        }
    }
}
