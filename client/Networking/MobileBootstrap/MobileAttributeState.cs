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
    private readonly int[]? values32;
    public bool OwnerHpFixture => values32 is null;
    public bool HasValues32 => values32 is not null;
    public MobileAttributeScope Scope { get; }
    public ObjectPropertyType Schema { get; }
    public bool Active { get; private set; } = true;
    public long AppliedMessages { get; private set; }
    public event Action<uint>? PropertyChanged;
    private bool applying;
    public MobileAttributeState(MobileAttributeScope scope, ObjectPropertyType schema, ReadOnlySpan<long> initial, int[]? initial32 = null)
    {
        ArgumentNullException.ThrowIfNull(scope); ArgumentNullException.ThrowIfNull(scope.CreationIdentity);
        if(initial.Length != AttributeCodec.GetShape(85, schema).ValueCount) throw new ArgumentException("attribute_initial_schema");
        if (initial32 is not null && (schema != ObjectPropertyType.Hero || initial32.Length != 38))
            throw new ArgumentException("attribute_initial32_schema");
        values32=initial32?.ToArray();
        Scope=scope; Schema=schema; values=new ulong[initial.Length];
        for(int i=0;i<values.Length;i++)values[i]=unchecked((ulong)initial[i]);
    }
    public ulong ReadRaw(ushort index)
    { if(!Active)throw new InvalidOperationException("attribute_scope_retired"); return values[index]; }
    public ulong[] SnapshotRaw() => Active ? (ulong[])values.Clone() : throw new InvalidOperationException("attribute_scope_retired");
    public int ReadRaw32(ushort index)
    { if(!Active || values32 is null)throw new InvalidOperationException("attribute32_scope_retired");return values32[index]; }
    public void ApplyPlayerLimited(AttributeUpdate update, bool auraOnly = false, bool allowGrowth = false, bool allowMana = false, Jianxia2.Shared.MobileTaskFlowExperienceDomain? taskFlowDomain = null)
    {
        if(taskFlowDomain is {ValidShape:false})throw new InvalidDataException("hero_task_flow_version");
        if (!Active || applying || values32 is null) throw new InvalidOperationException("attribute_scope_retired_or_reentry");
        if (update.Guid != Scope.Guid || update.ObjectType != ObjectPropertyType.Hero || update.Opcode is not (84 or 85) || auraOnly && !allowGrowth && !allowMana && update.Opcode != 84)
            throw new InvalidDataException("attribute_scope_or_schema");
        _=AttributeCodec.Encode(update);
        var mask=update.Mask!.Value.Span;
        for(int i=0;i<mask.Length;i++)
        {
            byte allowed=update.Opcode==84 && i==1 ? (auraOnly ? (byte)32 : (byte)38) : !auraOnly && update.Opcode==85 && i==0 ? (byte)24 : (byte)0;
            if(allowMana && update.Opcode==85 && i==0)allowed|=96;
            if(allowGrowth && update.Opcode==84 && i==0)allowed|=16;
            if(allowGrowth && update.Opcode==85 && i==2)allowed|=64;
            if((mask[i]&~allowed)!=0)throw new InvalidDataException("hero_attribute_mask");
        }
        foreach(var value in update.Values)
        {
            if(update.Opcode==84)
            {
                if (allowGrowth && value.Index == 4)
                { if(value.AsSigned32() is <1 or >2)throw new InvalidDataException("hero_growth_level_domain");continue; }
                if (value.Index == 13) continue; // Original raw aura bits, not a float or inferred effect.
                float speed=BitConverter.Int32BitsToSingle(value.AsSigned32());
                if(value.Index is not (9 or 10)||!float.IsFinite(speed)||speed<0)throw new InvalidDataException("hero_attribute_speed");
            }
            else if(allowMana && value.Index is 5 or 6)
            { if(value.RawBits>1_000_000 || value.Index==6&&value.RawBits==0)throw new InvalidDataException("hero_attribute_mana"); }
            else if(allowGrowth && value.Index==22)
            { if(taskFlowDomain is not null?value.RawBits>long.MaxValue||!taskFlowDomain.Contains((long)value.RawBits):value.RawBits>10)throw new InvalidDataException("hero_growth_experience_domain"); }
            else if(value.Index is not (3 or 4)||value.RawBits>int.MaxValue)throw new InvalidDataException("hero_attribute_health");
        }
        if(allowMana && update.Opcode==85)
        {
            ulong nextMp=values[5],nextMaxMp=values[6];
            foreach(var value in update.Values){if(value.Index==5)nextMp=value.RawBits;else if(value.Index==6)nextMaxMp=value.RawBits;}
            if(nextMaxMp is 0 or >1_000_000 || nextMp>nextMaxMp)throw new InvalidDataException("hero_attribute_mana_pair");
        }
        // NEW atomic commit: no notification can observe only half of an admitted pair.
        applying=true;
        try
        {
            foreach(var value in update.Values)
                if(update.Opcode==84)values32[value.Index]=value.AsSigned32();else values[value.Index]=value.RawBits;
            AppliedMessages++;
            foreach(var value in update.Values)
            { if(!Active)break;PropertyChanged?.Invoke((update.Opcode==85?1000u:0u)+value.Index); }
        }
        finally{applying=false;}
    }
    // Original86/87 are direct raw writes: unlike84/85 they do not broadcast
    // property-change notifications. Keep the existing finite Hero slot domain.
    public void ApplyHeroSingleLimited(AttributeUpdate update, bool auraOnly = false)
    {
        ArgumentNullException.ThrowIfNull(update);
        if (!Active || applying) throw new InvalidOperationException("attribute_scope_retired_or_reentry");
        if (Schema != ObjectPropertyType.Hero || update.ObjectType != Schema ||
            update.Guid != Scope.Guid || update.Opcode is not (86 or 87))
            throw new InvalidDataException("attribute_scope_or_schema");
        _ = AttributeCodec.Encode(update); // Exact one value, no mask, full raw width.
        var value = update.Values[0];
        if (update.Opcode == 86)
        {
            if (values32 is null || (auraOnly ? value.Index != 13 : value.Index is not (9 or 10 or 13)))
                throw new InvalidDataException("hero_single_attribute32_slot");
            int raw = value.AsSigned32();
            float speed = BitConverter.Int32BitsToSingle(raw);
            if (value.Index != 13 && (!float.IsFinite(speed) || speed < 0))
                throw new InvalidDataException("hero_attribute_speed");
            values32[value.Index] = raw;
        }
        else
        {
            if (auraOnly || value.Index is not (3 or 4) || values32 is null && value.Index != 3 || value.RawBits > int.MaxValue)
                throw new InvalidDataException("hero_single_attribute64_slot_or_value");
            values[value.Index] = value.RawBits;
        }
        AppliedMessages++;
    }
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
