using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceWorld;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public MobileFixedShopPreviewConfiguration? FixedShopPreviewConfiguration { get; }
    public MobileFixedShopPreviewState? FixedShopPreview { get; private set; }
    private Task<bool> _fixedShopTail=Task.FromResult(true);
    private CancellationTokenSource? _fixedShopCancellation;
    private readonly List<(MobileFixedShopPreviewState State,long Sequence,Task<bool> Write)> _fixedShopWrites=[];
    private long _fixedShopPendingSequence,_fixedShopRequestedAt;
    private void InitializeFixedShopPreview()
    {
        RetireFixedShopPreview();
        if(FixedShopPreviewConfiguration is null||SourceFixedConfiguration is null||!SourceFixedAccepted||!SourceWorldAccepted||
            SourceFixedRoster is not {OwnerCurrent:true,IsCommitted:true,WorldEpoch:{},SelectionEpoch:{}} fixedRoster||
            SourceWorldRoster is not {OwnerCurrent:true,IsCommitted:true} dynamicRoster||OrdinaryScope is not {Active:true} ordinary)return;
        var instance=fixedRoster.Instance;var epoch=ScopeEpoch;
        bool Current()=>WorldOwnerCurrent&&Connection.Connected&&Phase==MobileBootstrapPhase.InMap&&ScopeEpoch==epoch&&
            SourceFixedAccepted&&SourceWorldAccepted&&ReferenceEquals(SourceFixedRoster,fixedRoster)&&ReferenceEquals(SourceWorldRoster,dynamicRoster)&&
            fixedRoster.OwnerCurrent&&dynamicRoster.OwnerCurrent&&fixedRoster.IsCommitted&&dynamicRoster.IsCommitted&&
            fixedRoster.WorldEpoch==dynamicRoster.WorldEpoch&&fixedRoster.SelectionEpoch==dynamicRoster.SelectionEpoch&&
            ReferenceEquals(OrdinaryScope,ordinary)&&ordinary.Active&&ReferenceEquals(ordinary.FixedRoster,fixedRoster)&&EnteredMap?.InstanceGuid==instance;
        bool Target(SourceFixedShopPreviewTarget target,object creation)
        {
            if(!Current()||!CanMutateLivingHero)return false;
            var id=ObjGuid.Create(target.RuntimeUid,10);var row=fixedRoster.Find(id);var entry=ordinary.Registry.FindController(id);
            return row is {Current:true}&&entry is not null&&ordinary.Current(entry)&&entry.Alive&&ReferenceEquals(entry.CreationIdentity,creation)&&
                ReferenceEquals(ordinary.FindSourcePresentation(id),row)&&row.Instance.Generation==target.Generation&&
                row.Instance.OriginIdentitySha256==target.OriginIdentitySha256&&row.OwnerInstance==instance&&
                row.PresentationDescriptor.PresentationKind==Jianxia2.Shared.SourceVisuals.SourceVisualPresentationKind.FixedIdleOnly&&
                !entry.Snapshot().Body.Unit.IsDead&&!entry.Snapshot().Body.Unit.Move.IsMoving;
        }
        _fixedShopCancellation=new();
        FixedShopPreview=new(FixedShopPreviewConfiguration,new(fixedRoster.WorldEpoch!,fixedRoster.SelectionEpoch!.Value,instance.Raw),Current,Target);
        if(FixedShopPreview.BeginCapabilities() is { } hello)QueueFixedShopPreview(SourceFixedShopPreviewWire.CapabilitiesRequest,hello,hello.Sequence);
    }
    public bool TryOpenFixedShopPreview(New_OrdinaryObject entry)
    {
        if(FixedShopPreview is not { } state||OrdinaryScope is not {Active:true} scope||!scope.Current(entry)||
            SourceFixedRoster?.Find(entry.Guid) is not {Current:true} row)return false;
        var request=state.Open(new(row.Instance.RuntimeUid,row.Instance.Generation,row.Instance.OriginIdentitySha256),entry.CreationIdentity);
        return request is not null&&QueueFixedShopPreview(SourceFixedShopPreviewWire.OpenOrPage,request,request.Sequence);
    }
    public bool TryPageFixedShopPreview(int index,object viewIdentity)
    {
        var request=FixedShopPreview?.ChangePage(index,viewIdentity);
        return request is not null&&QueueFixedShopPreview(SourceFixedShopPreviewWire.OpenOrPage,request,request.Sequence);
    }
    public void CloseFixedShopPreview(object? viewIdentity=null)
    {
        var request=FixedShopPreview?.Close(viewIdentity);
        if(request is not null)QueueFixedShopPreview(SourceFixedShopPreviewWire.Close,request,request.Sequence);
    }
    private bool QueueFixedShopPreview<T>(ushort opcode,T message,long sequence)
    {
        if(FixedShopPreview is not { } state||!Connection.Connected||Phase!=MobileBootstrapPhase.InMap||_fixedShopWrites.Count>=64||_fixedShopCancellation is null)
        {FixedShopPreview?.ExpirePending(sequence);return false;}
        try
        {
            byte[] bytes=SourceFixedShopPreviewWire.Encode(message);
            var write=WriteFixedShopPreview(_fixedShopTail,new(opcode,bytes),_fixedShopCancellation.Token,ConnectionGeneration,ScopeEpoch);
            _fixedShopTail=write;_fixedShopWrites.Add((state,sequence,write));
            if(state.PendingSequence==sequence){_fixedShopPendingSequence=sequence;_fixedShopRequestedAt=_milliseconds();}
            return true;
        }
        catch(InvalidDataException){state.ExpirePending(sequence);return false;}
    }
    private async Task<bool> WriteFixedShopPreview(Task<bool> prior,LegacyPacket packet,CancellationToken cancellation,long connectionGeneration,long scopeEpoch)
    {
        try
        {
            if(!await prior||cancellation.IsCancellationRequested||ConnectionGeneration!=connectionGeneration||ScopeEpoch!=scopeEpoch||!Connection.Connected)return false;
            await Connection.SendPacketAsync(packet,cancellation);return !cancellation.IsCancellationRequested&&Connection.Connected&&ConnectionGeneration==connectionGeneration&&ScopeEpoch==scopeEpoch;
        }
        catch(Exception error) when(error is IOException or OperationCanceledException or InvalidOperationException)
        {return false;}
    }
    private void TickFixedShopPreview()
    {
        for(int i=_fixedShopWrites.Count-1;i>=0;i--)
        {
            var write=_fixedShopWrites[i];if(!write.Write.IsCompleted)continue;
            if(write.Write.IsFaulted||write.Write.IsCanceled||!write.Write.Result)
            { _=write.Write.Exception;write.State.ExpirePending(write.Sequence); }
            _fixedShopWrites.RemoveAt(i);
        }
        if(FixedShopPreview is { } state&&state.PendingSequence==_fixedShopPendingSequence&&_fixedShopPendingSequence>0&&
            _milliseconds()-_fixedShopRequestedAt>=15000)state.ExpirePending(_fixedShopPendingSequence);
        _=FixedShopPreview?.Page; // owner/creation invalidation even while no panel is open
    }
    private bool TryReceiveFixedShopPreview(LegacyPacket packet)
    {
        if(packet.Opcode is not(SourceFixedShopPreviewWire.CapabilitiesResult or SourceFixedShopPreviewWire.PageResult))return false;
        if(FixedShopPreviewConfiguration is null||FixedShopPreview is not { } state||Phase!=MobileBootstrapPhase.InMap)return true;
        try
        {
            if(packet.Opcode==SourceFixedShopPreviewWire.CapabilitiesResult)
                state.ReceiveCapabilities(SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewCapabilitiesResult>(packet.Payload));
            else state.ReceivePage(SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(packet.Payload));
        }
        catch(InvalidDataException){state.Retire();} // local preview only; never Fail or legacy dialogue fallback
        return true;
    }
    private void RetireFixedShopPreview()
    {
        FixedShopPreview?.Retire();FixedShopPreview=null;_fixedShopPendingSequence=0;
        // Own cancellation scope. Dispose only after its entire in-flight writer
        // tail completes; never dispose the movement CTS or an active writer token.
        var retiredCancellation=_fixedShopCancellation;_fixedShopCancellation=null;
        if(retiredCancellation is not null)
        {
            retiredCancellation.Cancel();
            _= _fixedShopTail.ContinueWith(done=>{_=done.Exception;retiredCancellation.Dispose();},
                CancellationToken.None,TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
        }
        _fixedShopTail=Task.FromResult(true);
    }
}
