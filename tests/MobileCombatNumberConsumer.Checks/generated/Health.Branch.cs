namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public IReadOnlyList<MobileCombatPracticeEvent> CombatPracticeEvents=>_combatEvents.AsReadOnly();
    private void ReceiveCreatureHealthExcerpt(MobilePacket packet)
    {
        switch (packet.Opcode)
        {
            case 85 or 87 when EnableOrdinaryCreature:
                if (!WorldOwnerCurrent || OrdinaryScope is not { } healthScope || !healthScope.Registry.Active ||
                    Phase is not (MobileBootstrapPhase.InMap or MobileBootstrapPhase.AwaitingLoad or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter))
                    throw new InvalidDataException("mobile_creature_health_scope");
                var healthUpdate = AttributeCodec.Decode(packet, ObjectPropertyType.Creature);
                long? healthValue = null, maximumValue = null;
                foreach (var value in healthUpdate.Values)
                {
                    if (value.Index is not (3 or 4) || value.RawBits > int.MaxValue)
                        throw new InvalidDataException("mobile_creature_health_profile_payload");
                    if (value.Index == 3) healthValue = (long)value.RawBits;
                    else maximumValue = (long)value.RawBits;
                }
                // Unknown GUID is a decoded no-op, as the source lookup. Local
                // identity cannot distinguish delayed same-GUID wire updates.
                healthScope.ApplyHealth64(healthUpdate.Guid, healthValue, maximumValue);
                return;
            default: throw Outside("85/87 health only");
        }
    }
}
