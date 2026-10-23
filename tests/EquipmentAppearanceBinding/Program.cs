using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;

int checks=0;
void Check(bool value,string name){if(!value)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
var dual=new CombatTestWeaponAppearance("dual",2,["right","left"]);
var single=new CombatTestWeaponAppearance("single",1,["right"]);
var hand0=new CombatTestWeaponAppearance("hand0",3,[]);
var actor=new ActorView();
actor.SetCombatTestEquipmentAppearance(dual);
var first=actor.Parts();
actor.SetCombatTestEquipmentAppearance(dual);
Check(actor.Parts().SequenceEqual(first),"healthy duplicate retains independent instances");
actor.Right.RemoveChild(first[0]);
actor.SetCombatTestEquipmentAppearance(dual);
Check(actor.Parts()[0].GetParent()==actor.Right && first.All(x=>x.IsQueuedForDeletion()),"detached hand rebuilds both exact bindings");
var wrong=actor.Parts();
actor.Right.RemoveChild(wrong[0]); actor.Left.AddChild(wrong[0]);
actor.SetCombatTestEquipmentAppearance(dual);
Check(actor.Parts()[0].GetParent()==actor.Right && actor.Parts()[1].GetParent()==actor.Left,"wrong socket cannot pass duplicate fast path");
var retiring=actor.Parts();retiring[1].QueueFree();
actor.SetCombatTestEquipmentAppearance(dual);
Check(!actor.Parts()[1].IsQueuedForDeletion() && retiring[0].IsQueuedForDeletion(),"deferred-free attachment rebuilds before deletion");
var modelRetiring=actor.Parts();modelRetiring[0].GetChild(0).QueueFree();
actor.SetCombatTestEquipmentAppearance(dual);
Check(!actor.Parts()[0].GetChild(0).IsQueuedForDeletion(),"deferred-free model cannot masquerade as live hand");
var aggregate=actor.Parts();var model=aggregate[0].GetChild(0);aggregate[0].RemoveChild(model);aggregate[1].AddChild(model);
Check(actor.EquippedAppearanceAttachmentCount==2,"aggregate count remains two for malformed zero plus two");
actor.SetCombatTestEquipmentAppearance(dual);
Check(actor.Parts().All(x=>x.GetChildCount()==1),"each hand requires its own single model");
actor.SetCombatTestEquipmentAppearance(single);
Check(actor.Parts().Length==1 && actor.Parts()[0].GetParent()==actor.Right,"dual to single retires left hand");
actor.SetCombatTestEquipmentAppearance(hand0);int loads=SourceModelLoader.Loads;
actor.SetCombatTestEquipmentAppearance(hand0);
Check(actor.Parts().Length==0 && actor.EquippedAppearanceIdentity=="hand0" && actor.Class==3 && SourceModelLoader.Loads==loads,"model0 identity remains equipped without load");
actor.SetCombatTestEquipmentAppearance(null);
Check(actor.EquippedAppearanceIdentity=="unarmed" && actor.Class==0,"unequip remains distinct from model0");
actor.SetCombatTestEquipmentAppearance(dual);var freed=actor.Parts();freed[0].Valid=false;
actor.SetCombatTestEquipmentAppearance(dual);
Check(actor.Parts().All(GodotObject.IsInstanceValid),"freed attachment handle does not block rebind");
Check(actor.SkillOwner=="skill-token" && actor.Position==7,"binding repairs leave skill lease and position untouched");
CombatTestEquipmentAppearance.DonorOverride=77;
actor.SetCombatTestEquipmentAppearance(single);
Check(actor.Class==77,"validated cosmetic alias selects donor locomotion");
CombatTestEquipmentAppearance.BodySupported=false;
bool wrongBody=false;try{actor.SetCombatTestEquipmentAppearance(dual);}catch(InvalidDataException){wrongBody=true;}
Check(wrongBody && actor.EquippedAppearanceIdentity=="single","unsupported alias body cannot publish a new binding");
CombatTestEquipmentAppearance.BodySupported=true;CombatTestEquipmentAppearance.DonorOverride=0;
actor.SetCombatTestEquipmentAppearance(dual);
actor.Right.QueueFree();
bool rejected=false;try{actor.SetCombatTestEquipmentAppearance(dual);}catch(InvalidDataException){rejected=true;}
Check(rejected && actor.Parts().Length==0 && actor.EquippedAppearanceIdentity=="", "retiring source socket fails closed without publishing binding");
// Actual Actor fallback consumer with fake engine primitives; metadata validation is tested by the pure production registry suite.
var fallbackActor=new ActorView();var stickFallback=new CombatTestWeaponFallbackDisplay(new("stick","wea_stick_4",new[]{1}),5,new[]{"right"});
var daggerFallback=new CombatTestWeaponFallbackDisplay(new("dagger","wea_sword_23",new[]{1}),14,new[]{"right","left"});
fallbackActor.SetCombatTestEquipmentAppearance(single);
fallbackActor.SetCombatTestEquipmentDisplay(null,stickFallback,5);
Check(fallbackActor.Parts().Length==1&&fallbackActor.Class==6&&fallbackActor.EquippedAppearanceIdentity.StartsWith("NEW-fallback:"),"known to independent fallback clears identity and selects NEW source-type motion");
var retained=fallbackActor.Parts();fallbackActor.SetCombatTestEquipmentDisplay(null,stickFallback,5);
Check(fallbackActor.Parts().SequenceEqual(retained),"fallback healthy duplicate idempotent");
fallbackActor.SetCombatTestEquipmentDisplay(null,daggerFallback,14);
Check(retained[0].IsQueuedForDeletion()&&fallbackActor.Parts().Length==2&&fallbackActor.Class==15,"stick to dagger creates two independent hands");
var both=fallbackActor.Parts();fallbackActor.SetCombatTestEquipmentDisplay(null,null,-1);
Check(both.All(x=>x.IsQueuedForDeletion())&&fallbackActor.Parts().Length==0&&fallbackActor.Class==0,"fallback to none clears both hands and presentation action");
fallbackActor.SetCombatTestEquipmentDisplay(null,daggerFallback,14);SourceEquippedLocomotion.CurrentBody=2;
fallbackActor.SetCombatTestEquipmentDisplay(null,daggerFallback,14);
Check(fallbackActor.Parts().Length==0&&fallbackActor.EquipmentFallbackDiagnostic=="fallback_body_unsupported:2"&&fallbackActor.Class==0,"female switch cannot retain male fallback");
SourceEquippedLocomotion.CurrentBody=1;fallbackActor.SetCombatTestEquipmentDisplay(null,stickFallback,5);
Check(fallbackActor.Parts().Length==1,"male switch can reconstruct permitted display");
void RejectDisplay(Action action,string label){bool bad=false;try{action();}catch(InvalidDataException){bad=true;}Check(bad&&fallbackActor.Parts().Length==0&&fallbackActor.Class==0,label);}
RejectDisplay(()=>fallbackActor.SetCombatTestEquipmentDisplay(null,stickFallback,14),"wrong source wear type clears stale model and rejects");
fallbackActor.SetCombatTestEquipmentAppearance(single);
RejectDisplay(()=>fallbackActor.SetCombatTestEquipmentDisplay(single,stickFallback,5),"mapped and fallback cannot coexist");
fallbackActor.SetCombatTestEquipmentAppearance(single);SourceModelLoader.FailOnLoad=SourceModelLoader.Loads+1;
RejectDisplay(()=>fallbackActor.SetCombatTestEquipmentDisplay(null,stickFallback,5),"bad fallback resource is rejected not substituted");
SourceModelLoader.FailOnLoad=SourceModelLoader.Loads+2;
RejectDisplay(()=>fallbackActor.SetCombatTestEquipmentDisplay(null,daggerFallback,14),"second hand failure removes partial first hand");
SourceModelLoader.FailOnLoad=0;fallbackActor.SetCombatTestEquipmentDisplay(null,daggerFallback,14);
Check(fallbackActor.SkillOwner=="skill-token"&&fallbackActor.Position==7,"fallback never modifies skill lease or position");
fallbackActor.SetCombatTestEquipmentDisplay(single,null,3);
Check(fallbackActor.EquippedAppearanceIdentity=="single"&&fallbackActor.EquipmentFallbackDiagnostic=="none","fallback to known original clears temporary descriptor");
SourceModelLoader.FailOnLoad=SourceModelLoader.Loads+1;bool mappedFailure=false;try{fallbackActor.SetCombatTestEquipmentDisplay(dual,null,7);}catch(InvalidDataException){mappedFailure=true;}
Check(mappedFailure&&fallbackActor.Parts().Length==0&&!fallbackActor.EquippedAppearanceIdentity.StartsWith("NEW-fallback:"),"mapped load failure never tries fallback");
SourceModelLoader.FailOnLoad=0;
// Rejected mapped transitions may not retain either temporary hand or its motion.
void RejectMappedTransition(Action prepare,Action restore,string label)
{
    var transition=new ActorView();transition.SetCombatTestEquipmentDisplay(null,daggerFallback,14);
    var previous=transition.Parts();prepare();bool failed=false;
    try{transition.SetCombatTestEquipmentDisplay(dual,null,2);}catch(InvalidDataException){failed=true;}
    finally{restore();}
    Check(failed&&transition.Parts().Length==0&&previous.All(x=>x.IsQueuedForDeletion())&&
        transition.EquippedAppearanceIdentity==""&&transition.Class==0&&
        transition.EquipmentFallbackDiagnostic=="fallback_to_mapped_rejected",label);
}
RejectMappedTransition(()=>CombatTestEquipmentAppearance.BodySupported=false,()=>CombatTestEquipmentAppearance.BodySupported=true,"fallback to bad mapped body clears both hands identity and motion");
RejectMappedTransition(()=>CombatTestEquipmentAppearance.RegisteredValue=false,()=>CombatTestEquipmentAppearance.RegisteredValue=true,"fallback to unregistered mapped binding clears both hands identity and motion");
RejectMappedTransition(()=>SourceModelLoader.FailOnLoad=SourceModelLoader.Loads+2,()=>SourceModelLoader.FailOnLoad=0,"fallback to mapped second hand load failure clears partial attachment and motion");
var socketTransition=new ActorView();socketTransition.SetCombatTestEquipmentDisplay(null,daggerFallback,14);
var oldTemporary=socketTransition.Parts();socketTransition.Left.QueueFree();bool socketFailed=false;
try{socketTransition.SetCombatTestEquipmentDisplay(dual,null,2);}catch(InvalidDataException){socketFailed=true;}
Check(socketFailed&&socketTransition.Parts().Length==0&&oldTemporary.All(x=>x.IsQueuedForDeletion())&&socketTransition.Class==0&&socketTransition.EquipmentFallbackDiagnostic=="fallback_to_mapped_rejected","fallback to mapped bad second socket clears both old and partial hands");
var exactTransition=new ActorView();exactTransition.SetCombatTestEquipmentDisplay(single,null,1);
CombatTestEquipmentAppearance.BodySupported=false;bool exactFailed=false;
try{exactTransition.SetCombatTestEquipmentDisplay(dual,null,2);}catch(InvalidDataException){exactFailed=true;}
CombatTestEquipmentAppearance.BodySupported=true;
Check(exactFailed&&exactTransition.Parts().Length==1&&exactTransition.EquippedAppearanceIdentity=="single"&&exactTransition.Class==1,"wrapper preserves legacy exact to exact validation rejection semantics");
Console.WriteLine($"EQUIPMENT_APPEARANCE_BINDING_PASS checks={checks}");

namespace Godot
{
    public class GodotObject { public bool Valid=true; public static bool IsInstanceValid(GodotObject o)=>o.Valid; }
    public class Node:GodotObject
    {
        private readonly List<Node> children=[]; private Node? parent; private bool queued;
        public string Name {get;set;}="";
        public int GetChildCount()=>children.Count;
        public Node GetChild(int index)=>children[index];
        public Node? GetParent()=>parent;
        public void AddChild(Node child){children.Add(child);child.parent=this;}
        public void RemoveChild(Node child){children.Remove(child);child.parent=null;}
        public void QueueFree()=>queued=true;
        public bool IsQueuedForDeletion()=>queued;
    }
    public class Node3D:Node {}
}
namespace Jianxia2.Client.Business
{
    internal sealed record CombatTestWeaponAppearance(string Identity,uint UnityItem,IReadOnlyList<string> SourceSockets)
    {
        public bool RequiresFemaleBody=>false;
        public bool HasNoHandheldModel=>SourceSockets.Count==0;
        public string Path=>Identity;
        public string Resource=>Identity;
    }
    internal sealed record FallbackProfile(string Key,string Resource,IReadOnlyList<int> SupportedBodies);
    internal sealed record CombatTestWeaponFallbackDisplay(FallbackProfile Profile,int SourceWeaponType,IReadOnlyList<string> SourceSockets)
    { internal string Path=>Profile.Resource;internal string Identity=>"NEW-fallback:"+Profile.Key; }
    internal static class CombatTestEquipmentAppearance
    {
        internal static bool RegisteredFallback(CombatTestWeaponFallbackDisplay value,int type)=>value.SourceWeaponType==type&&type is 5 or 14;
        internal static int FallbackMotionClass(CombatTestWeaponFallbackDisplay value,int type,int body)=>type==5?6:15;
        internal static bool BodySupported=true;
        internal static uint DonorOverride;
        internal static bool RegisteredValue=true;
        internal static bool Registered(CombatTestWeaponAppearance value)=>RegisteredValue;
        internal static bool SupportsCosmeticBody(CombatTestWeaponAppearance value,int body)=>BodySupported;
        internal static uint LocomotionItem(CombatTestWeaponAppearance? value)=>value is null?0u:DonorOverride!=0?DonorOverride:value.UnityItem;
    }
}
namespace Jianxia2.Client.World
{
    internal static class SourceEquippedLocomotion { internal static int CurrentBody=1;internal static int Body(string path)=>CurrentBody; }
    internal static class SourceModelLoader
    { internal static int Loads,FailOnLoad; internal static string LastError=>"test load failure"; internal static Node3D Instantiate(string path){Loads++;if(Loads==FailOnLoad)throw new InvalidDataException("bad resource");return new();} }
    public partial class ActorView
    {
        private Node3D? _weaponAttachment;
        private Node3D? _model=new();
        private string _weaponDefinition="";
        public bool NativePresentation=>true;
        public string ModelPath=>"male";
        internal Node3D Right=new(), Left=new();
        internal uint Class;
        internal string SkillOwner="skill-token";
        internal int Position=7;
        private Node3D? ResolveSourceSocket(string socket)=>socket=="right"?Right:Left;
        private void SetLocomotionEquipment(uint value)=>Class=value;
        private void SetLocomotionSourceClass(int value)=>Class=checked((uint)value);
        private void RegisterSourceModel(Node node){}
        private void RemoveSourceNode(Node node){if(!node.Valid)throw new Exception("invalid handle access");node.GetParent()?.RemoveChild(node);node.QueueFree();}
        internal Node3D[] Parts()=>new[]{_weaponAttachment,_weaponSecondAttachment}.OfType<Node3D>().ToArray();
    }
}
