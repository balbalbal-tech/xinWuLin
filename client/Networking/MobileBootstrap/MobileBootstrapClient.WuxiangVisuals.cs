using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

// Emitted only after existing 188 and exact stage validation. No new wire fields.
public sealed record MobileWuxiangVisualEvent(long Sequence,long ScopeEpoch,object Hero,
    ObjGuid Caster,uint Serial,ulong Instance,ushort Opcode,bool Cancelled);
public sealed partial class MobileBootstrapClient
{
    private readonly List<MobileWuxiangVisualEvent> _wuxiangVisualEvents=[];
    private long _wuxiangVisualSequence;
    public IReadOnlyList<MobileWuxiangVisualEvent> WuxiangVisualEvents=>_wuxiangVisualEvents;
    private void AddWuxiangVisual(WuxiangRoot root,ushort opcode,bool cancelled=false)
    {
        if(_wuxiangVisualSequence==long.MaxValue)throw new InvalidDataException("wuxiang_visual_capacity");
        _wuxiangVisualEvents.Add(new(++_wuxiangVisualSequence,root.Epoch,root.Hero,HeroGuid,root.Serial,root.Instance,opcode,cancelled));
        if(_wuxiangVisualEvents.Count>64)_wuxiangVisualEvents.RemoveAt(0);
    }
}
