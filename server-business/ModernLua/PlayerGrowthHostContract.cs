namespace Jianxia2.BusinessScripts;

// Admission for this finite module, not an implementation of native APIs.
// Actual state/effect/persistence validation belongs to the authoritative host.
internal static class PlayerGrowthHostContract
{
    internal static void ValidateCall(WantedHostCall call)
    {
        if (call.Player <= 0) throw new InvalidDataException("growth_player_context");
        var a = call.Arguments;
        void Count(int n) { if (a.Count != n) throw new InvalidDataException("growth_argument_count: " + call.Name); }
        long Integer(int i) => a[i].RequireInteger();
        void Equal(int i, long expected) { if (Integer(i) != expected) throw new InvalidDataException("growth_argument_value: " + call.Name); }
        switch (call.Name)
        {
            case "GetLevel": case "GetPKEnmityState": case "GetTime": Count(0); break;
            case "ForbitLevelUp": Count(1); Equal(0, 1); break;
            case "CreateTrigger": Count(3); Equal(0, 1); Equal(1, 2024); Equal(2, 2024); break;
            case "ContinueTimer": Count(1); if (a[0].Kind != 1 || Integer(0) <= 0) throw new InvalidDataException("growth_trigger_handle"); break;
            case "GetTask": Count(1); if (Integer(0) is not (3510 or 1538 or 2499)) throw new InvalidDataException("growth_task_scope"); break;
            case "SetTask":
                if (a.Count == 3) { Equal(0, 1538); Equal(2, 0); }
                else { Count(2); Equal(0, 2499); }
                _ = Integer(1); break;
            case "SetByte": Count(3); _ = Integer(0); Equal(1, 1); Equal(2, 0); break;
            case "CastState":
                Count(5); Equal(2, -1); Equal(3, 1); _ = Integer(1);
                byte[] name = a[0].RequireBytes();
                if (name.AsSpan().SequenceEqual("state_destiny_attack_point_add"u8)) Equal(4, 122745);
                else if (name.AsSpan().SequenceEqual("state_ignore_poison_damage"u8)) { Equal(1, 100); Equal(4, 222890); }
                else throw new InvalidDataException("growth_state_scope");
                break;
            case "Talk": Count(3); Equal(0, 1); if (a[1].RequireBytes().Length != 0 || a[2].RequireBytes().Length is < 1 or > 4096) throw new InvalidDataException("growth_talk_shape"); break;
            case "NewWorld": Count(3); Equal(0, 100); Equal(1, 1414); Equal(2, 2985); break;
            case "SetFightState": Count(1); Equal(0, 0); break;
            case "PIdx2NpcIdx": Count(1); if (a[0].Kind != 1) throw new InvalidDataException("growth_player_identity_type"); Equal(0, call.Player); break;
            case "GetNpcBehaveStatus": Count(1); _ = Integer(0); break;
            case "GetPlayerEquipIndex": Count(1); Equal(0, 11); break;
            case "GetSubData": Count(4); Equal(0, 1); _ = Integer(1); Equal(2, 65537); Equal(3, -1); break;
            case "SetReadSpeed": Count(1); Equal(0, 9999999); break;
            default: throw new InvalidDataException("growth_api_scope: " + call.Name);
        }
    }
}
