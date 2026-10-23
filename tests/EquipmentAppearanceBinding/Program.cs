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
    internal static class CombatTestEquipmentAppearance
    {
        internal static bool BodySupported=true;
        internal static uint DonorOverride;
        internal static bool Registered(CombatTestWeaponAppearance value)=>true;
        internal static bool SupportsCosmeticBody(CombatTestWeaponAppearance value,int body)=>BodySupported;
        internal static uint LocomotionItem(CombatTestWeaponAppearance? value)=>value is null?0u:DonorOverride!=0?DonorOverride:value.UnityItem;
    }
}
namespace Jianxia2.Client.World
{
    internal static class SourceEquippedLocomotion { internal static int Body(string path)=>1; }
    internal static class SourceModelLoader
    { internal static int Loads; internal static string LastError=>""; internal static Node3D Instantiate(string path){Loads++;return new();} }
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
        private void RegisterSourceModel(Node node){}
        private void RemoveSourceNode(Node node){if(!node.Valid)throw new Exception("invalid handle access");node.GetParent()?.RemoveChild(node);node.QueueFree();}
        internal Node3D[] Parts()=>new[]{_weaponAttachment,_weaponSecondAttachment}.OfType<Node3D>().ToArray();
    }
}
