using Godot;
namespace Jianxia2.Client.Business;
internal sealed partial class NewRebindQueuedSessionRoot
{
 // The caller explicitly selects original groups. No implicit filtering of
 // unsupported models and no downgrade from roles-v2 to publisher-v1.
 internal void MountRoleActors(IReadOnlyList<NewRebindNpcRoleActions.EntityGroup> groups)
 {
  ArgumentNullException.ThrowIfNull(groups);
  if(retired||!IsInsideTree()||IsQueuedForDeletion()||npcActors is not null)throw new InvalidOperationException("queued_role_actor_mount");
  var actions=coordinator.RoleActions;var chosen=groups.ToArray();
  if(chosen.Length<1)throw new InvalidDataException("queued_role_actor_count");
  var unique=new HashSet<uint>();
  foreach(var group in chosen)
  {
   if(group is null||!actions.IsSourceAlive(group)||!unique.Add(group.Entity))throw new InvalidDataException("queued_role_actor_group");
   var entity=group.Rows[0].Entity;
   try{_=NewRebindNpcActorSelection.ModelPath(entity.PrototypeId,entity.ModelId);}
   catch(InvalidDataException error){throw new InvalidDataException($"queued_role_actor_unsupported entity={entity.EntityId} prototype={entity.PrototypeId} model={entity.ModelId}",error);}
  }
  if(chosen.Length>3)throw new InvalidDataException("queued_role_actor_count");
  var entries=chosen.Select(group=>{var entity=group.Rows[0].Entity;return new NewRebindNpcActorSelection.Entry(group,entity.EntityId,entity.PrototypeId,entity.ModelId,entity.Name,new((float)entity.X,(float)entity.Y,(float)entity.Z),(float)entity.Heading);}).ToArray();
  var display=new NewRebindNpcActorSelection{Name="NewRebindRoleActors"};
  bool Current(object value)=>GodotObject.IsInstanceValid(this)&&!retired&&!coordinator.IsRetired&&IsInsideTree()&&!IsQueuedForDeletion()&&GodotObject.IsInstanceValid(display)&&display.IsPresentationAlive&&ReferenceEquals(npcActors,display)&&value is NewRebindNpcRoleActions.EntityGroup group&&chosen.Any(candidate=>ReferenceEquals(candidate,group))&&actions.IsSourceAlive(group);
  Task<bool> Select(object value,CancellationToken stop)
  {
   if(stop.IsCancellationRequested||!Current(value))return Task.FromResult(false);
   var group=(NewRebindNpcRoleActions.EntityGroup)value;
   // A busy session is not an expired Actor source. Decline this click without
   // retiring the display; opening a menu does not issue Begin/Submit itself.
   if(!actions.CanChoose(group))return Task.FromResult(false);
   return Task.FromResult(OpenRoleMenu(group));
  }
  try{npcActors=display;AddChild(display);display.Mount(entries,Current,Select);}
  catch{RetireNpcActors();throw;}
 }
}
