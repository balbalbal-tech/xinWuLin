namespace Jianxia2.Shared.ConfiguredWorld;

// Bounded stop-and-wait roster delivery: map changes cannot mix partial populations.
public static class NewConfiguredWorldEntryProtocol
{
    public const ushort RosterAck=63007;
    public const int EntitiesPerPage=24,MaximumRosterPages=2048;
}
public sealed record NewConfiguredWorldRosterPage(long MapEpoch,int Page,int Pages,NewConfiguredEntityState[] Entities,
    NewConfiguredPortalStatus[] Portals,uint[] PlayableMapIds,string PopulationSha256="");
public sealed record NewConfiguredWorldRosterAck(long MapEpoch,int Page);
