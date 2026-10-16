namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class PlayerIssuedSayMenu
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object PlayerIdentity;
        private readonly byte[] title;
        private readonly byte[][] labels;
        public uint ScriptId {get;}
        public ReadOnlyMemory<byte> TitleBytes=>(byte[])title.Clone();
        public IReadOnlyList<ReadOnlyMemory<byte>> DisplayLabels=>labels.Select(x=>new ReadOnlyMemory<byte>((byte[])x.Clone())).ToArray();
        internal PlayerIssuedSayMenu(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,object player,
            uint scriptId,byte[] title,byte[][] labels)
        {Registry=registry;Handle=handle;PlayerIdentity=player;ScriptId=scriptId;this.title=title;this.labels=labels;}
    }
    public sealed class PlayerSayChoice
    {
        private readonly byte[] callback;
        public uint ScriptId {get;}
        public ReadOnlyMemory<byte> CallbackBytes=>(byte[])callback.Clone();
        internal PlayerSayChoice(uint scriptId,byte[] callback){ScriptId=scriptId;this.callback=callback;}
    }
    private sealed partial class Player
    {
        // NEW one-active-mobile-output capability; original saved3 records remain
        // in the same actual slot and follow only their recovered mutation rules.
        internal PlayerIssuedSayMenu? ActiveSayMenu;
        internal (uint ScriptId,byte[] Title,byte[][] Labels) IssueSay(ReadOnlySpan<byte> title,IReadOnlyList<ReadOnlyMemory<byte>> options)
        {Live();return ownedSlot!.ScriptMenu.IssueSay(title,options);}
        internal byte[] ConsumeSay(uint scriptId,int index)
        {Live();return ownedSlot!.ScriptMenu.ConsumeNamedChoice(scriptId,index);}
    }
    private Entry ResolveSayPlayer(NewMobileRuntimeHandle handle)
    {
        var entry=ResolvePlayerBacking(handle,true);
        if(entry.Player.Read(0x178,4)!=(uint)entry.NpcPoolIndex||entry.Player.Read(0x180,8)!=entry.Topology||
            playerPoolState is null||!ReferenceEquals(playerPoolState.AvatarNpcs.Resolve(entry.NpcPoolIndex),entry.Root))
            throw new InvalidOperationException("player_say_actual_avatar_required");
        return entry;
    }
    public PlayerIssuedSayMenu IssuePlayerSayMenu(NewMobileRuntimeHandle handle,ReadOnlyMemory<byte> title,
        IReadOnlyList<ReadOnlyMemory<byte>> rawOptions)
    {
        ArgumentNullException.ThrowIfNull(rawOptions);
        lock(gate)
        {
            var entry=ResolveSayPlayer(handle);
            var value=entry.Player.IssueSay(title.Span,rawOptions);
            var result=new PlayerIssuedSayMenu(this,handle,entry.Player,value.ScriptId,value.Title,value.Labels);
            entry.Player.ActiveSayMenu=result;return result;
        }
    }
    public void ValidateIssuedPlayerSayMenu(NewMobileRuntimeHandle handle,PlayerIssuedSayMenu issued)
    {
        ArgumentNullException.ThrowIfNull(issued);
        lock(gate)
        {
            var entry=ResolveSayPlayer(handle);
            if(!ReferenceEquals(issued.Registry,this)||!ReferenceEquals(issued.Handle,handle)||
                !ReferenceEquals(issued.PlayerIdentity,entry.Player)||!ReferenceEquals(entry.Player.ActiveSayMenu,issued))
                throw new InvalidOperationException("player_say_issued_owner_changed");
        }
    }
    public PlayerSayChoice ConsumePlayerSayChoice(NewMobileRuntimeHandle handle,PlayerIssuedSayMenu issued,int index)
    {
        lock(gate)
        {
            ValidateIssuedPlayerSayMenu(handle,issued);
            var entry=ResolveSayPlayer(handle);
            byte[] callback=entry.Player.ConsumeSay(issued.ScriptId,index);
            entry.Player.ActiveSayMenu=null;
            return new(issued.ScriptId,callback);
        }
    }
}
