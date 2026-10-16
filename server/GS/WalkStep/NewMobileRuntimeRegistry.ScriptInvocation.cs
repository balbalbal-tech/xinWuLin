namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // This receipt is intentionally not IDisposable: ordinary Lua failure still
    // restores after native stack restoration, while a native unwind is not a
    // verified ordinary return. The Host must retire an unusable execution lease.
    public sealed class PlayerScriptInvocation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object PlayerIdentity;
        internal readonly uint SavedId;
        internal bool Completed;
        internal PlayerScriptInvocation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,object player,uint saved)
        {Registry=registry;Handle=handle;PlayerIdentity=player;SavedId=saved;}
        public void RestoreAfterOrdinaryReturn()=>Registry.RestorePlayerScriptInvocation(this);
    }
    private sealed partial class Player
    {
        internal readonly Stack<PlayerScriptInvocation> ScriptInvocations=new();
        internal uint ReadCurrentScriptId(){Live();return ownedSlot!.ScriptMenu.ReadCurrentScriptId();}
        internal void WriteCurrentScriptId(uint id){Live();ownedSlot!.ScriptMenu.WriteCurrentScriptId(id);}
    }
    public PlayerScriptInvocation BeginPlayerScriptInvocation(NewMobileRuntimeHandle handle,uint targetScriptId)
    {
        lock(gate)
        {
            var entry=ResolvePlayerBacking(handle,true);
            var invocation=new PlayerScriptInvocation(this,handle,entry.Player,entry.Player.ReadCurrentScriptId());
            // Allocate the exact LIFO receipt before the first source write.
            entry.Player.ScriptInvocations.Push(invocation);
            entry.Player.WriteCurrentScriptId(targetScriptId);
            return invocation;
        }
    }
    private void RestorePlayerScriptInvocation(PlayerScriptInvocation invocation)
    {
        lock(gate)
        {
            ArgumentNullException.ThrowIfNull(invocation);
            if(!ReferenceEquals(invocation.Registry,this)||invocation.Completed)
                throw new InvalidOperationException("player_script_invocation_retired");
            var entry=ResolvePlayerBacking(invocation.Handle,true);
            if(!ReferenceEquals(entry.Player,invocation.PlayerIdentity)||
               !entry.Player.ScriptInvocations.TryPeek(out var current)||!ReferenceEquals(current,invocation))
                throw new InvalidOperationException("player_script_invocation_owner_or_order");
            // Do not compare current ID to the borrowed ID: real nested permanent
            // SetPlayerScript may have changed it. Only invocation ownership is fixed.
            entry.Player.WriteCurrentScriptId(invocation.SavedId);
            entry.Player.ScriptInvocations.Pop();invocation.Completed=true;
        }
    }
}
