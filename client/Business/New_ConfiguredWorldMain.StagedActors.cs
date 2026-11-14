using Godot;
using Jianxia2.Client.World;
using Jianxia2.Client.Business.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    private sealed class NativeMapActors:IDisposable
    {
        private readonly NewConfiguredWorldMain owner;
        private readonly NativeMapLoadTicket ticket;
        private readonly MapLoader loader;
        private readonly Node3D root;
        private IEnumerator<int>? steps;
        private bool complete,transferred,disposed;
        internal ActorView Hero{get;private set;}=null!;
        internal NewConfiguredWorldPresentation View{get;private set;}=null!;
        internal NativeMapActors(NewConfiguredWorldMain owner,NativeMapLoadTicket ticket,MapLoader.NewStagedNativeInstallation installation)
        {
            this.owner=owner;this.ticket=ticket;loader=installation.Loader;
            root=loader.GetParent() as Node3D??throw new InvalidDataException("staged_actor_root_missing");
            if(root.IsInsideTree()||!owner.NativeMapLoadCurrent(ticket))throw new InvalidDataException("staged_actor_initial_owner");
            steps=Prepare().GetEnumerator();
        }
        private IEnumerable<int> Prepare()
        {
            Hero=new ActorView();Hero.BeginDetachedPreparation();root.AddChild(Hero);
            if(owner.options!.SourceMotionEnabled||owner.options.All31MotionEnabled)Hero.InitializeNewWorldMotionHero(1,owner.OrdinaryHeroDisplayName,Colors.White);
            else Hero.Initialize(1,owner.OrdinaryHeroDisplayName,TrainingAssets.Model,Colors.White);
            Hero.UpdateState(loader.RenderConfiguredActorPosition(ticket.Position.X,ticket.Position.Z),false,owner.PlayerHealthHeroDead,true);
            yield return 1; // One hero, not a duration promise.
            View=new NewConfiguredWorldPresentation();root.AddChild(View);
            var entities=owner.roster.Where(e=>!e.Entity.IsPortal).Select(s=>{var e=s.Entity;var resource=NewConfiguredPresentationPolicy.KnownResource(e.PrototypeId,e.ModelId);return new NewConfiguredEntityPresentation(e.EntityId,e.ClientMapId,e.PrototypeId,e.ModelId,e.Name,e.Role,e.X,e.Y,e.Z,e.Heading,resource??"",resource is not null,false,e.SourceId,s.Generation,s.Alive);}).ToArray();
            var portals=owner.portals.Select(s=>{var p=s.Portal;var source=owner.roster.FirstOrDefault(e=>e.Entity.IsPortal&&e.Entity.SourceId==p.SpawnId)?.Entity;return new NewConfiguredPortalPresentation(p.Key,p.SourceClientMapId,p.SpawnId,p.PrototypeId,p.Name,p.X,source?.Y??0,p.Z,source?.Heading??0,p.TargetClientMapId,s.Available,s.Code);}).ToArray();
            foreach(var step in View.PrepareDetached(loader,ticket.Position.ClientMapId,ticket.Position.MapEpoch,entities,portals,epoch=>!owner.exiting&&owner.position?.MapEpoch==epoch))yield return step;
        }
        internal bool Step()
        {
            if(disposed||transferred||root.IsInsideTree()||!owner.NativeMapLoadCurrent(ticket))throw new InvalidDataException("staged_actor_step_owner");
            if(complete)return true;
            if(steps!.MoveNext())return false;
            steps.Dispose();steps=null;complete=true;return true;
        }
        internal void RequireMount(Node3D candidate,MapLoader map,NewConfiguredWorldPosition position)
        {
            if(disposed||transferred||!complete||!ReferenceEquals(candidate,root)||!ReferenceEquals(loader,map)||position!=ticket.Position||!owner.NativeMapLoadCurrent(ticket)||!root.IsInsideTree()||!ReferenceEquals(Hero.GetParent(),root)||!ReferenceEquals(View.GetParent(),root))throw new InvalidDataException("staged_actor_mount_owner");
        }
        internal void MarkTransferred(){if(disposed||transferred||!complete)throw new InvalidOperationException("staged_actor_transfer");transferred=true;}
        public void Dispose()
        {
            if(disposed)return;disposed=true;
            try{steps?.Dispose();steps=null;}
            finally{if(!transferred&&GodotObject.IsInstanceValid(root))NewConfiguredWorldPresentation.ReleaseDetachedResources(root);}
        }
    }
}
