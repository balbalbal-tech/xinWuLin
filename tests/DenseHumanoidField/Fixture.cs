using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;

internal sealed class TestClock : TimeProvider
{
    private DateTimeOffset now=new(2026,10,12,8,0,0,TimeSpan.Zero);
    public override DateTimeOffset GetUtcNow()=>now;
    internal void Advance()=>now=now.AddSeconds(2);
    internal void Set(long unixMs)=>now=DateTimeOffset.FromUnixTimeMilliseconds(unixMs);
    internal long UnixMs=>now.ToUnixTimeMilliseconds();
    internal void ResumeAfter(long unixMs){if(unixMs>now.ToUnixTimeMilliseconds())now=DateTimeOffset.FromUnixTimeMilliseconds(unixMs);}
}
// Authentication/contact and placement are explicit bounded fixture inputs.
// Commands, serialization, file transactions and cold replay are real Host code.
internal sealed class Fixture : IDisposable
{
    internal readonly BusinessStore Store;
    internal readonly CombatTestService Service;
    internal readonly TestClock Clock=new();
    internal readonly CombatTestCaller Caller;
    internal readonly string File;
    internal static readonly CombatTestCombatRules Rules=CombatTestCombatRules.Load(null) with{HitPercent=100};
    internal bool Authorized=true,OtherSaved=true;
    internal Fixture(string path,bool create)
    {
        Store=QaEnvironment.OpenStore(path,true,Rules);File=Path.Combine(path,"business-world.json");
        Service=new(Store,true,(_,_)=>Authorized?null:"fixture_authority_denied",_=>null,()=>OtherSaved,Clock);
        QaEnvironment.HookService(Service,Rules,Clock);
        Service.DecorateSkill=(state,id,view)=>BusinessServer.DecorateCombatTestSkill(state,id,view,Rules);
        // Exact field-menu projection used by BusinessServer.CombatTestIntegration.
        // The underlying service/store/executor remain the production instances.
        var decorate=Service.DecorateState!;
        Service.DecorateState=(state,id,view)=>decorate(state,id,view) with
        {Menu=view.Map==105?[new("travel-return",view.Hp<=0?"复活回泉州（测试）":"返回泉州",true),new("reset-monsters","重置测试怪物",view.Hp>0)]:view.Menu};
        if(create)
        {
            var credential=PasswordCredentials.Create("NEW isolated humanoid deployment fixture");
            Store.State.Accounts.Add("testowner",new(){Username="testowner",Salt=credential.Salt,PasswordHash=credential.Hash});Store.Save();
            string key=AdventureInitialPolicy.Digest("humanoid-fixture-creation");
            Store.CreateAdventurePlayer("testowner",AdventureInitialPolicy.CreationKey("testowner",key),key,
                AdventureInitialPolicy.RequestDigest("测试角色",1011,"male"),"测试角色",1011,"male",Clock.GetUtcNow(),(_,_)=>()=>{});
        }
        Caller=new(1,Store.State.Gameplay.Actors[1].Generation,Store.State.Characters[1].Account,1);
        if(Store.State.CombatTestWorld?.Players.GetValueOrDefault(1u)?.Combat?.PopulationUpgrade is{} migration)Clock.ResumeAfter(migration.UnixMs);
        var receipts=Store.State.CombatTestWorld?.Players.GetValueOrDefault(1u)?.Receipts;
        if(receipts is {Count:>0})Clock.ResumeAfter(receipts.Max(r=>r.AcceptedUnixMs));
        if(Store.State.CombatTestWorld?.Players.GetValueOrDefault(1u)?.Combat?.Respawns is{Count:>0} rows)Clock.ResumeAfter(rows.Max(r=>r.UnixMs));
    }
    internal CombatTestActionRequest Request(string action)
    {
        Clock.Advance();
        if(CombatTestService.RequiresNpc(action)&&!Service.Open(Caller).Accepted)throw new InvalidOperationException("fixture_menu");
        var view=Service.View(Caller)??throw new InvalidOperationException("fixture_view");
        string operation=Guid.NewGuid().ToString("N");
        return new(){RequestId=operation,OperationId=operation,Action=action,Generation=1,
            ExpectedActorRevision=view.ActorRevision,ExpectedPlayerRevision=view.PlayerRevision,ExpectedTestRevision=view.Revision,
            MenuToken=view.MenuToken,TargetMap=action=="travel-out"?105:action=="travel-return"?100:0};
    }
    internal CombatTestActionRequest Act(string action)
    {
        var q=Request(action);var result=Service.Command(Caller,q);
        if(result is not{Accepted:true,Saved:true,WasReplay:false})throw new InvalidOperationException(action+":"+result.Code);
        return q;
    }
    internal CombatTestActionRequest Cast(long target)
    {
        var p=Store.State.AdventurePlayers[1];var a=Store.State.Gameplay.Actors[1];
        var c=Store.State.CombatTestWorld!.Players[1].Combat!;var m=c.Monsters[target];
        // Same explicit canonical fixture-placement seam as original QaCases.
        // Not a movement/TCP claim; navigation is separately tested by Load/TryPlan.
        p.Position=m.Position;p.Revision++;a.Map=p.Position.Map;a.X=p.Position.ScriptX;a.Y=p.Position.ScriptY;a.Revision++;Store.Save();
        int weapon=CombatTestItemPolicy.EquippedStats(p).WeaponType;
        var skill=CombatTestCatalog.Definitions.First(s=>CombatTestCombatService.Executable(s)&&CombatTestCombatService.WeaponAllowed(s.WeaponRequirement,weapon));
        var q=Request("cast-skill") with{SkillId=skill.SkillId,SkillLevel=1,CombatEpoch=c.Epoch,
            TargetId=target,TargetGeneration=m.Generation,ExpectedTargetRevision=m.Revision};
        var result=Service.Command(Caller,q);
        if(result is not{Accepted:true,Saved:true,WasReplay:false})throw new InvalidOperationException("fixture_cast:"+result.Code);
        return q;
    }
    internal CombatTestState View()=>Service.View(Caller)??throw new InvalidOperationException("fixture_view");
    internal byte[] Live()=>JsonSerializer.SerializeToUtf8Bytes(Store.State,BusinessStore.Json);
    internal StoredCombatTestCombat Combat=>Store.State.CombatTestWorld!.Players[1].Combat!;
    public void Dispose()=>Store.Dispose();
}
