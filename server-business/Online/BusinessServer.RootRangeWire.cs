using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Called after all host RequestId/session/replay decoration. Only the optional
    // read-only hint is expendable; original catalogs/events and failure behavior stay.
    private static T FitOptionalRootRanges<T>(T value)where T:Versioned
    {
        Versioned? stripped=value switch
        {
            ActiveSkillState {RootRanges:not null} s=>s with{RootRanges=null},
            ActiveSkillReply {State.RootRanges:not null} r=>r with{State=r.State with{RootRanges=null}},
            OrdinaryCombatState {Combat.RootRanges:not null} s=>s with{Combat=s.Combat with{RootRanges=null}},
            OrdinaryCombatReply {State.Combat.RootRanges:not null} r=>r with{State=r.State with{Combat=r.State.Combat with{RootRanges=null}}},
            _=>null
        };
        return stripped is not null&&WireJson.Encode(value).Length>FrameCodec.MaxPayload?(T)stripped:value;
    }
}
