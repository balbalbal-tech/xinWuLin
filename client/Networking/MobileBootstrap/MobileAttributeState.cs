using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.Client.Networking.MobileBootstrap;

/// NEW local ownership envelope. Mobile85 itself carries no creation/map epoch.
public sealed record MobileAttributeScope(Guid FacadeId, long ConnectionGeneration, long MapEpoch,
    ObjGuid Guid, object CreationIdentity);

/// Raw64 overlay over an admitted creation/schema. No business interpretation,
/// defaults for unknown properties, wire epoch inference or creation replacement.
public sealed class MobileAttributeState
{
    private readonly ulong[] values;
    public MobileAttributeScope Scope { get; }
    public ObjectPropertyType Schema { get; }
    public bool Active { get; private set; } = true;
    public long AppliedMessages { get; private set; }
    public event Action<uint>? PropertyChanged;
    private bool applying;
    public MobileAttributeState(MobileAttributeScope scope, ObjectPropertyType schema, ReadOnlySpan<long> initial)
    {
        ArgumentNullException.ThrowIfNull(scope); ArgumentNullException.ThrowIfNull(scope.CreationIdentity);
        if(initial.Length != AttributeCodec.GetShape(85, schema).ValueCount) throw new ArgumentException("attribute_initial_schema");
        Scope=scope; Schema=schema; values=new ulong[initial.Length];
        for(int i=0;i<values.Length;i++)values[i]=unchecked((ulong)initial[i]);
    }
    public ulong ReadRaw(ushort index)
    { if(!Active)throw new InvalidOperationException("attribute_scope_retired"); return values[index]; }
    public ulong[] SnapshotRaw() => Active ? (ulong[])values.Clone() : throw new InvalidOperationException("attribute_scope_retired");
    public void Retire() => Active=false;
    public void Apply(AttributeUpdate update)
    {
        ArgumentNullException.ThrowIfNull(update);
        if(!Active || applying)throw new InvalidOperationException("attribute_scope_retired_or_reentry");
        if(update.Opcode!=85 || update.Guid!=Scope.Guid || update.ObjectType!=Schema)
            throw new InvalidDataException("attribute_scope_or_schema");
        // NEW strict full validation precedes writes. The existing codec owns the
        // schema/mask rules. Notification exceptions retain the committed prefix.
        _=AttributeCodec.Encode(update);
        applying=true;
        try
        {
            foreach(var value in update.Values)
            {
                if(!Active)throw new InvalidOperationException("attribute_scope_retired_during_notification");
                values[value.Index]=value.RawBits;
                PropertyChanged?.Invoke(1000u+value.Index);
            }
            AppliedMessages++;
        }
        finally { applying=false; }
    }
}
