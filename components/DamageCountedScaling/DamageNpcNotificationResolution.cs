namespace Jianxia2.SourceComponents;
public interface INotificationRootObject
{
    int Virtual8();
    int Virtual10();
}
public interface INotificationPlayerObject : INotificationRootObject,IDamageNpcPosition
{
    int ReadNpcIndex178();
    int Flag4d49b8(int mask);
}
public interface INotificationNpcObject : INotificationRootObject,IAssociationNpcIdentity,IDamageNpcPosition,IDamageNotificationState
{
    int Query4b9eee();
    INotificationPlayerObject? Resolve5ffb94();
}
public sealed record ResolvedNotificationObjects(IDamageNpcPosition Original,INotificationNpcObject Npc,INotificationPlayerObject? Player);
public static class DamageNpcNotificationResolution
{
    // Null/unsupported virtual type is the original early return, not an empty NPC.
    public static ResolvedNotificationObjects? Resolve64a1ae(INotificationRootObject? argument,
        Func<int,INotificationNpcObject?> lookup4bb42e)
    {
        if(argument is null)return null;
        if(argument.Virtual8()!=0)
        {
            if(argument is not INotificationPlayerObject player)
                throw new NotSupportedException("Managed object does not provide the native player layout.");
            var npc=lookup4bb42e(player.ReadNpcIndex178());
            if(npc is null)throw new NotSupportedException("Original later NPC dereference would fault; not a silent no-op.");
            return new(player,npc,player);
        }
        if(argument.Virtual10()==0)return null;
        if(argument is not INotificationNpcObject actor)
            throw new NotSupportedException("Managed object does not provide the native NPC layout.");
        INotificationPlayerObject? owner=null;
        if(actor.Query4b9eee()!=0)owner=actor.Resolve5ffb94();
        return new(actor,actor,owner);
    }
    public static DamageNpcNotificationTail? BuildBody64a1ae(INotificationRootObject? argument,
        Func<int,INotificationNpcObject?> lookup4bb42e,Func<int,IDamagePositionWorld> world,
        int observedInitialX,int observedInitialY)
    {
        var resolved=Resolve64a1ae(argument,lookup4bb42e);
        if(resolved is null)return null;
        byte[] prefix=DamageNpcPositionPacket.BuildReached64a280(resolved.Npc,resolved.Original,world,observedInitialX,observedInitialY);
        var body=new DamageNpcNotificationTail(prefix);
        body.ContinueAt64a2db(resolved.Npc,resolved.Player is null?null:resolved.Player.Flag4d49b8);
        return body;
    }
}
