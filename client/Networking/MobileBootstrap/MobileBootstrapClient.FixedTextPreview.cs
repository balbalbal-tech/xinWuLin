using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared.SourceWorld;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    public MobileFixedTextPreviewConfiguration? FixedTextPreviewConfiguration { get; }
    public MobileFixedTextPreviewState? FixedTextPreview { get; private set; }
    private Task<bool> _fixedTextTail=Task.FromResult(true);
    private CancellationTokenSource? _fixedTextCancellation;
    private readonly List<(MobileFixedTextPreviewState State,long Sequence,Task<bool> Write)> _fixedTextWrites=[];
    private long _fixedTextPendingSequence,_fixedTextRequestedAt;
    private void InitializeFixedTextPreview()
    {
        RetireFixedTextPreview();
        if(FixedTextPreviewConfiguration is null||SourceFixedConfiguration is null||!SourceFixedAccepted||!SourceWorldAccepted||
            SourceFixedRoster is not {OwnerCurrent:true,IsCommitted:true,WorldEpoch:{},SelectionEpoch:{}} fixedRoster||
            SourceWorldRoster is not {OwnerCurrent:true,IsCommitted:true} dynamicRoster||OrdinaryScope is not {Active:true} ordinary)return;
        var instance=fixedRoster.Instance;var epoch=ScopeEpoch;
        bool Current()=>WorldOwnerCurrent&&Connection.Connected&&Phase==MobileBootstrapPhase.InMap&&ScopeEpoch==epoch&&
            SourceFixedAccepted&&SourceWorldAccepted&&ReferenceEquals(SourceFixedRoster,fixedRoster)&&ReferenceEquals(SourceWorldRoster,dynamicRoster)&&
            fixedRoster.OwnerCurrent&&dynamicRoster.OwnerCurrent&&fixedRoster.IsCommitted&&dynamicRoster.IsCommitted&&
            fixedRoster.WorldEpoch==dynamicRoster.WorldEpoch&&fixedRoster.SelectionEpoch==dynamicRoster.SelectionEpoch&&
            ReferenceEquals(OrdinaryScope,ordinary)&&ordinary.Active&&ReferenceEquals(ordinary.FixedRoster,fixedRoster)&&EnteredMap?.InstanceGuid==instance;
        bool Target(SourceFixedTextPreviewTarget target,object creation)
        {
            if(!Current()||!CanMutateLivingHero)return false;
            var id=ObjGuid.Create(target.RuntimeUid,10);var row=fixedRoster.Find(id);var entry=ordinary.Registry.FindController(id);
            return row is {Current:true}&&entry is not null&&ordinary.Current(entry)&&entry.Alive&&ReferenceEquals(entry.CreationIdentity,creation)&&
                ReferenceEquals(ordinary.FindSourcePresentation(id),row)&&row.Instance.Generation==target.Generation&&
                row.Instance.OriginIdentitySha256==target.OriginIdentitySha256&&row.OwnerInstance==instance&&
                row.PresentationDescriptor.PresentationKind==Jianxia2.Shared.SourceVisuals.SourceVisualPresentationKind.FixedIdleOnly&&
                !entry.Snapshot().Body.Unit.IsDead&&!entry.Snapshot().Body.Unit.Move.IsMoving;
        }
        _fixedTextCancellation=new();
        FixedTextPreview=new(FixedTextPreviewConfiguration,new(fixedRoster.WorldEpoch!,fixedRoster.SelectionEpoch!.Value,instance.Raw),Current,Target);
        if(FixedTextPreview.BeginCapabilities() is { } hello)QueueFixedTextPreview(SourceFixedTextPreviewWire.CapabilitiesRequest,hello,hello.Sequence);
    }
    public bool TryOpenFixedTextPreview(New_OrdinaryObject entry)
    {
        if(FixedTextPreview is not { } state||OrdinaryScope is not {Active:true} scope||!scope.Current(entry)||
            SourceFixedRoster?.Find(entry.Guid) is not {Current:true} row)return false;
        var request=state.Open(new(row.Instance.RuntimeUid,row.Instance.Generation,row.Instance.OriginIdentitySha256),entry.CreationIdentity);
        return request is not null&&QueueFixedTextPreview(SourceFixedTextPreviewWire.Open,request,request.Sequence);
    }
    public void CloseFixedTextPreview(object? viewIdentity=null)
    {
        var request=FixedTextPreview?.Close(viewIdentity);
        if(request is not null)QueueFixedTextPreview(SourceFixedTextPreviewWire.Close,request,request.Sequence);
    }
    private bool QueueFixedTextPreview<T>(ushort opcode,T message,long sequence)
    {
        if(FixedTextPreview is not { } state||!Connection.Connected||Phase!=MobileBootstrapPhase.InMap||_fixedTextWrites.Count>=64||_fixedTextCancellation is null)
        {FixedTextPreview?.ExpirePending(sequence);return false;}
        try
        {
            byte[] bytes=SourceFixedTextPreviewWire.Encode(message);
            var write=WriteFixedTextPreview(_fixedTextTail,new(opcode,bytes),_fixedTextCancellation.Token,ConnectionGeneration,ScopeEpoch);
            _fixedTextTail=write;_fixedTextWrites.Add((state,sequence,write));
            if(state.PendingSequence==sequence){_fixedTextPendingSequence=sequence;_fixedTextRequestedAt=_milliseconds();}
            return true;
        }
        catch(InvalidDataException){state.ExpirePending(sequence);return false;}
    }
    private async Task<bool> WriteFixedTextPreview(Task<bool> prior,LegacyPacket packet,CancellationToken cancellation,long connectionGeneration,long scopeEpoch)
    {
        try
        {
            if(!await prior||cancellation.IsCancellationRequested||ConnectionGeneration!=connectionGeneration||ScopeEpoch!=scopeEpoch||!Connection.Connected)return false;
            await Connection.SendPacketAsync(packet,cancellation);return !cancellation.IsCancellationRequested&&Connection.Connected&&ConnectionGeneration==connectionGeneration&&ScopeEpoch==scopeEpoch;
        }
        catch(Exception error) when(error is IOException or OperationCanceledException or InvalidOperationException)
        {return false;}
    }
    private void TickFixedTextPreview()
    {
        for(int i=_fixedTextWrites.Count-1;i>=0;i--)
        {
            var write=_fixedTextWrites[i];if(!write.Write.IsCompleted)continue;
            if(write.Write.IsFaulted||write.Write.IsCanceled||!write.Write.Result)
            { _=write.Write.Exception;write.State.ExpirePending(write.Sequence); }
            _fixedTextWrites.RemoveAt(i);
        }
        if(FixedTextPreview is { } state&&state.PendingSequence==_fixedTextPendingSequence&&_fixedTextPendingSequence>0&&
            _milliseconds()-_fixedTextRequestedAt>=15000)state.ExpirePending(_fixedTextPendingSequence);
        _=FixedTextPreview?.Page; // owner/creation invalidation even while no panel is open
    }
    private bool TryReceiveFixedTextPreview(LegacyPacket packet)
    {
        if(packet.Opcode is not(SourceFixedTextPreviewWire.CapabilitiesResult or SourceFixedTextPreviewWire.PageResult))return false;
        if(FixedTextPreviewConfiguration is null||FixedTextPreview is not { } state||Phase!=MobileBootstrapPhase.InMap)return true;
        try
        {
            if(packet.Opcode==SourceFixedTextPreviewWire.CapabilitiesResult)
                state.ReceiveCapabilities(SourceFixedTextPreviewWire.Decode<SourceFixedTextPreviewCapabilitiesResult>(packet.Payload));
            else state.ReceivePage(SourceFixedTextPreviewWire.Decode<SourceFixedTextPreviewPage>(packet.Payload));
        }
        catch(InvalidDataException){state.Retire();} // local preview only; never Fail or legacy dialogue fallback
        return true;
    }
    private void RetireFixedTextPreview()
    {
        FixedTextPreview?.Retire();FixedTextPreview=null;_fixedTextPendingSequence=0;
        // Own cancellation scope. Dispose only after its entire in-flight writer
        // tail completes; never dispose the movement CTS or an active writer token.
        var retiredCancellation=_fixedTextCancellation;_fixedTextCancellation=null;
        if(retiredCancellation is not null)
        {
            retiredCancellation.Cancel();
            _= _fixedTextTail.ContinueWith(done=>{_=done.Exception;retiredCancellation.Dispose();},
                CancellationToken.None,TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
        }
        _fixedTextTail=Task.FromResult(true);
    }
}
