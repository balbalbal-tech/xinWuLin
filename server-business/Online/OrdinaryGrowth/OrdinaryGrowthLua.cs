using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryGrowth;

// NEW own empty-slot adapter; no native book/default/behavior claim. Every call
// outside the exact observed low-level source path aborts the private proposal.
internal sealed class OrdinaryGrowthLua
{
    private readonly byte[] module;
    internal Action<string>? BeforeHostCall { get; set; } // controlled fault seam, no wire access
    internal OrdinaryGrowthLua(string sourceRoot)
    {
        module = VerifiedPlayerGrowthEntry.Read(sourceRoot);
        PlayerGrowthLuaVm.RequireOrdinaryApi();
    }
    internal IReadOnlyList<string> LevelUp(StoredAdventurePlayer player, int newLevel, StoredOrdinaryGrowthTimer timer)
    {
        if (newLevel is < 2 or > OrdinaryGrowthPolicy.MaximumLevel) throw new InvalidDataException("ordinary_growth_level_domain");
        RequireEmptyBook(player);
        List<string> trace = [];
        using var vm = new PlayerGrowthLuaVm(call =>
        {
            BeforeHostCall?.Invoke(call.Name);
            if (call.Player != player.CharacterId) throw new InvalidDataException("ordinary_growth_lua_owner");
            string expected = trace.Count switch { 0 => "GetLevel", 1 => "CreateTrigger", 2 => "ContinueTimer", _ => "" };
            if (call.Name != expected) throw new InvalidDataException("ordinary_growth_lua_order:" + call.Name);
            trace.Add(call.Name);
            return call.Name switch
            {
                "GetLevel" => [WantedValue.Num(newLevel)],
                "CreateTrigger" => [WantedValue.Int(timer.Handle)],
                "ContinueTimer" when call.Arguments[0].RequireInteger() == timer.Handle => [],
                _ => throw new InvalidDataException("ordinary_growth_lua_handle")
            };
        });
        Require(vm.Load(module));
        // Distinct protected entry passes previousLevel; legacy86→87 ABI is unchanged.
        Require(vm.InvokeOrdinaryLevelUp(player.CharacterId, newLevel));
        if (trace.Count != 3) throw new InvalidDataException("ordinary_growth_lua_incomplete");
        return trace.AsReadOnly();
    }
    internal IReadOnlyList<string> Fire(StoredAdventurePlayer player, StoredOrdinaryGrowthTimer timer, long utcSeconds)
    {
        RequireEmptyBook(player);
        if (timer.ContextPolicy != OrdinaryGrowthPolicy.TimerContext || timer.Task2499 != 0 || utcSeconds <= 1)
            throw new InvalidDataException("ordinary_growth_timer_context");
        string[] order = ["PIdx2NpcIdx", "GetNpcBehaveStatus", "GetPlayerEquipIndex", "GetTime", "GetTask", "GetSubData"];
        List<string> trace = [];
        using var vm = new PlayerGrowthLuaVm(call =>
        {
            BeforeHostCall?.Invoke(call.Name);
            if (call.Player != player.CharacterId || trace.Count >= order.Length || call.Name != order[trace.Count])
                throw new InvalidDataException("ordinary_growth_timer_order:" + call.Name);
            trace.Add(call.Name);
            return call.Name switch
            {
                // NEW stable own actor↔NPC binding; not an original NPC pool index.
                "PIdx2NpcIdx" => [WantedValue.Num(player.CharacterId)],
                "GetNpcBehaveStatus" when call.Arguments[0].RequireInteger() == player.CharacterId => [WantedValue.Num(0)],
                "GetPlayerEquipIndex" => [WantedValue.Num(0)],
                "GetTime" => [WantedValue.Num(utcSeconds)],
                "GetTask" when call.Arguments[0].RequireInteger() == 2499 => [WantedValue.Num(timer.Task2499)],
                "GetSubData" when call.Arguments[1].RequireInteger() == 0 => [WantedValue.Nil],
                _ => throw new InvalidDataException("ordinary_growth_timer_host_scope")
            };
        });
        Require(vm.Load(module)); Require(vm.InvokeTimer(player.CharacterId));
        if (!trace.SequenceEqual(order)) throw new InvalidDataException("ordinary_growth_timer_incomplete");
        return trace.AsReadOnly();
    }
    internal static void RequireEmptyBook(StoredAdventurePlayer player)
    {
        if (player.Inventory.Equipment.ContainsKey(11)) throw new InvalidDataException("ordinary_growth_book_unsupported");
    }
    private static void Require(LuaResult result)
    { if (!result.Success) throw new InvalidDataException("ordinary_growth_lua_failed:" + result.Error); }
}
