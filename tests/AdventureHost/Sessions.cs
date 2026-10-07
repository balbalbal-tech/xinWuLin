using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;

internal sealed partial class AdventureHostSuite
{
    private async Task SessionAndRestart()
    {
        var fixture = Fixture("sessions-restart"); var credentials = AdventureFixture.Credentials();
        var intent = AdventureFixture.Intent("重启后新客");
        AdventureMovementState persisted;
        await using (fixture)
        {
            await fixture.Host.StartAsync();
            var client = await fixture.Register(credentials);
            var created = await AdventureFixture.Create(client, intent);
            var first = await AdventureFixture.Select(client, created.CharacterId);
            var started = (await client.Call(AdventureMovementOp.Move, AdventureFixture.Move(first, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>().State!;
            var advanced = await fixture.Step(client, started);
            await client.DisposeAsync(); await Task.Delay(130);
            fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(130);
            await using var reconnect = await fixture.Login(credentials);
            var rebound = await AdventureFixture.Select(reconnect, created.CharacterId);
            Check(!rebound.Moving && rebound.Saved && Position(rebound) == Position(advanced) && rebound.Session != first.Session,
                "disconnect preserves committed position and erases route plus movement session");
            Check(Code(await reconnect.Call(AdventureMovementOp.Move, AdventureFixture.Move(first, AdventureFixture.Target("weapons"), 2))) == "movement_context_mismatch", "late packet from disconnected session fenced");
            Check((await reconnect.Call(AdventureMovementOp.Move, AdventureFixture.Move(rebound, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>().Accepted,
                "reconnected owner can issue fresh intent");
            await using var replacement = await fixture.Login(credentials);
            var replaced = await AdventureFixture.Select(replacement, created.CharacterId);
            Check(!replaced.Moving && Position(replaced) == Position(rebound) && replaced.Session != rebound.Session, "actual second login and selection replaces prior owner and clears route");
            Check(Code(await reconnect.Call(AdventureMovementOp.Move, AdventureFixture.Move(rebound, AdventureFixture.Target("weapons"), 2))) == "character_required",
                "replaced connection cannot control old actor");
            Check(reconnect.Observed.Any(p => p.Opcode == Op.Result && p.Json<ActionResult>().Error == "session_replaced"), "real replacement notice sent to displaced peer");
            fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(130);
            Check(Position(await AdventureFixture.State(replacement)) == Position(replaced), "replaced route has no deferred progress");
            var expiryMove = (await replacement.Call(AdventureMovementOp.Move, AdventureFixture.Move(replaced, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>();
            Check(expiryMove.Accepted, "new owner starts route before auth expiry");
            await replacement.Call(Op.Ping, new EmptyRequest()); int expiredPackets = replacement.Observed.Count;
            fixture.Clock.Advance(TimeSpan.FromHours(2)); await Task.Delay(150);
            Check(Code(await replacement.Call(AdventureOp.WorldRequest, new EmptyRequest())) == "session_expired_or_revoked", "expired authentication never reads world state");
            Check(!replacement.Observed.Skip(expiredPackets).Any(p => p.Opcode is AdventureOp.World or AdventureMovementOp.Changed),
                "expired authentication receives no unsolicited world or movement identity data");
            Check(Position(replaced) == fixture.Host.Store.State.AdventurePlayers[created.CharacterId].Position, "expired ticket cannot advance latent movement");
            await using var relogin = await fixture.Login(credentials);
            var afterExpiry = await AdventureFixture.Select(relogin, created.CharacterId);
            Check(!afterExpiry.Moving && afterExpiry.Session != replaced.Session && Position(afterExpiry) == Position(replaced), "real reauthentication restores stopped new movement context");
            Check(Code(await relogin.Call(AdventureMovementOp.Move, AdventureFixture.Move(replaced, AdventureFixture.Target("weapons"), 2))) == "movement_context_mismatch", "pre-expiry movement context cannot be reused after login");
            Check((await relogin.Call(AdventureMovementOp.Move, AdventureFixture.Move(afterExpiry, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>().Accepted,
                "real route starts before leave");
            Check((await relogin.Call(Op.CharacterLeave, new EmptyRequest())).Json<ActionResult>().Success, "character leave succeeds");
            fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(130);
            var afterLeave = await AdventureFixture.Select(relogin, created.CharacterId);
            Check(!afterLeave.Moving && afterLeave.Session != afterExpiry.Session && Position(afterLeave) == Position(afterExpiry), "leave and reselect discard old movement context and route");
            Check((await relogin.Call(AdventureMovementOp.Move, AdventureFixture.Move(afterLeave, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>().Accepted,
                "real route starts before logout");
            Check((await relogin.Call(Op.Logout, new EmptyRequest())).Json<ActionResult>().Success, "actual logout succeeds");
            fixture.Clock.Advance(TimeSpan.FromSeconds(30)); await Task.Delay(130);
            Check((await relogin.Call(Op.AuthLogin, credentials)).Json<AuthResult>().Success, "same wire connection logs in again");
            var afterLogout = await AdventureFixture.Select(relogin, created.CharacterId);
            Check(!afterLogout.Moving && afterLogout.Session != afterLeave.Session && Position(afterLogout) == Position(afterLeave), "logout removes transient route and context");
            var finalMove = (await relogin.Call(AdventureMovementOp.Move, AdventureFixture.Move(afterLogout, AdventureFixture.Target("weapons")))).Json<AdventureMovementReply>();
            Check(finalMove.Accepted, "last real route starts before OS restart");
            persisted = await fixture.Step(relogin, finalMove.State!);
            Check(persisted.Moving && persisted.Saved && persisted.PositionRevision > advanced.PositionRevision, "process stops with durable progressed position and transient active route");
        }
        var result = await AdventureFreshProcess.Run(new(fixture.Root, fixture.Maps, fixture.Save, credentials, intent,
            persisted, fixture.Clock.GetTimestamp()));
        Check(result, "separate OS process verifies actual login durable creation replay and exact saved position with no resumed route");
        _evidence.Add(new { scenario = "fresh-os-reopen", separateProcess = true, authenticated = true, creationReplay = true,
            fixedX = persisted.XQ16, fixedY = persisted.YQ16, persisted.PositionRevision, routeResumed = false });
    }
}
