using System.Text;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.PlayerGrowth;
internal sealed partial class PlayerGrowthService
{
    private WantedValue[] Host(StoredPlayerGrowth p, WantedHostCall call, bool timer)
    {
        if (!_executing || call.Player != p.CharacterId || Actor(p.CharacterId).Generation != p.CharacterGeneration || _dirty || !_npc.IsSaved)
            throw new InvalidOperationException("player_growth_source_context_changed");
        PlayerGrowthHostContract.ValidateCall(call); ObserveHostForTest?.Invoke(call);
        var a = call.Arguments; var c = p.Context; var actor = Actor(p.CharacterId);
        long Int(int i) => a[i].RequireInteger();
        void Scope(bool expected) { if (!expected) throw new InvalidOperationException("player_growth_source_scope"); }
        void Effect(string receipt, Action mutation)
        {
            string[] order = ["CreateTrigger2024", "ContinueTimer2024", "CastStateDestiny", "CastStatePoison", "SetTask1538", "SetReadSpeed", "SetTask2499"];
            Scope(p.Receipt!.SourceReceipts.Count < order.Length && order[p.Receipt.SourceReceipts.Count] == receipt);
            _dirty = true; mutation(); actor.Revision++; p.Revision++; p.Receipt.SourceReceipts.Add(receipt); Save("Source:" + receipt);
        }
        switch (call.Name)
        {
            case "GetLevel": Scope(!timer && actor.Level == 87); return [WantedValue.Num(actor.Level)];
            case "GetPKEnmityState": Scope(!timer && c.PkEnmity <= 0); return [WantedValue.Num(c.PkEnmity)];
            case "GetTask":
                Scope(timer ? Int(0) == 2499 : Int(0) is 3510 or 1538);
                return [WantedValue.Num(c.Tasks[checked((int)Int(0))])];
            case "CreateTrigger":
                Scope(!timer && p.Timer is null && c.NextTriggerHandle < int.MaxValue);
                long handle = c.NextTriggerHandle;
                Effect("CreateTrigger2024", () => { p.Timer = new() { Handle = handle }; c.NextTriggerHandle++; });
                return [WantedValue.Int(handle)];
            case "ContinueTimer":
                Scope(!timer && p.Timer is { Phase: "Created" } && p.Timer.Handle == Int(0));
                Effect("ContinueTimer2024", () => { p.Timer!.DueUtc = _clock.GetUtcNow().AddMilliseconds(p.Policy.TriggerDelayMilliseconds); p.Timer.Phase = "Waiting"; });
                return [];
            case "CastState":
                Scope(!timer);
                string name = Encoding.ASCII.GetString(a[0].RequireBytes()); long amount = Int(1); int source = checked((int)Int(4));
                bool destiny = name == "state_destiny_attack_point_add";
                Scope(destiny ? amount == c.Tasks[3510] + 74 : name == "state_ignore_poison_damage" && amount == 100);
                var derived = p.Policy.Derive(destiny ? amount : p.Effects[0].Amount, p.Effects.Count + 1); derived.Validate();
                Effect(destiny ? "CastStateDestiny" : "CastStatePoison", () =>
                {
                    p.Effects.Add(new(name, amount, source));
                    var combat = _state.WantedCombat!.Players[p.CharacterId]; combat.Profile = derived; combat.Revision++;
                });
                return [];
            case "SetByte":
                Scope(!timer && Int(0) == c.Tasks[1538]);
                // Explicit NEW low byte convention. Native SetByte masking remains unproved.
                return [WantedValue.Num(unchecked((int)(unchecked((uint)(int)Int(0)) & 0xffffff00u)))];
            case "SetTask":
                int task = checked((int)Int(0)); long value = Int(1);
                Scope(value is >= int.MinValue and <= int.MaxValue);
                if (timer)
                {
                    Scope(task == 2499 && p.Timer is { Phase: "Dispatching", ReadSpeedApplied: true } && value >= 0);
                    Effect("SetTask2499", () => { c.Tasks[2499] = value; p.Timer!.TaskApplied = true; p.Timer.TaskValue = value; });
                }
                else
                {
                    Scope(task == 1538 && value == unchecked((int)(unchecked((uint)(int)c.Tasks[1538]) & 0xffffff00u)));
                    Effect("SetTask1538", () => c.Tasks[1538] = value);
                }
                return [];
            case "PIdx2NpcIdx": Scope(timer); return [WantedValue.Num(c.ActorNpcIndex)];
            case "GetNpcBehaveStatus": Scope(timer && Int(0) == c.ActorNpcIndex); return [WantedValue.Num(c.BehaviorStatus)];
            case "GetPlayerEquipIndex": Scope(timer); ValidateBook(c, p.CharacterId, p.CharacterGeneration); return [WantedValue.Num(c.EquippedBookIndex)];
            case "GetTime": Scope(timer); return [WantedValue.Num(UnixTime())];
            case "GetSubData":
                Scope(timer && Int(1) == c.EquippedBookIndex); ValidateBook(c, p.CharacterId, p.CharacterGeneration);
                return [c.BookSubDataKind switch { "nil" => WantedValue.Nil, "boolean" => WantedValue.Bool(c.BookSubDataBoolean), "number" => WantedValue.Num(c.BookSubDataNumber), _ => throw new InvalidDataException("player_growth_book_scalar") }];
            case "SetReadSpeed":
                Scope(timer && p.Timer is { Phase: "Dispatching" } && c.BehaviorStatus == 17);
                Effect("SetReadSpeed", () => { c.ReadSpeed = checked((int)Int(0)); p.Timer!.ReadSpeedApplied = true; });
                return [];
            // The pinned bodies retain these branches. This admitted 86→87/PK<=0
            // profile cannot reach them; do not silently pretend they succeeded.
            default: throw new InvalidOperationException("player_growth_source_branch_unsupported");
        }
    }
    internal static int FilterDamage(OnlineState state, uint id, string damageKind, int damage)
    {
        if (damage < 0 || damageKind is not ("physical" or "poison")) throw new InvalidOperationException("player_growth_damage_kind_unsupported");
        // NEW typed damage filter. There is no poison-attack scheduler in v1.
        return damageKind == "poison" && state.PlayerGrowth.TryGetValue(id, out var p) &&
            p.Effects.Any(e => e.Name == "state_ignore_poison_damage" && e.Amount == 100) ? 0 : damage;
    }
}
