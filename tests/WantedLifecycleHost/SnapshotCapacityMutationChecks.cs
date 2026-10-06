using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessHost.Training;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.Shared;

internal sealed partial class LifecycleHostSuite
{
    // One genuine two-quest fixture is reused across all unrelated-mutator checks.
    // Setup changes only explicit synthetic filler while the server is stopped.
    private async Task SharedCapacityMutationChecks()
    {
        string path = await CapacityPath("shared-capacity-mutations");
        string file = Path.Combine(path, "business-world.json");
        const string rejectedAccount = "capacity_denied_registration";
        using (var store = new BusinessStore(path))
        {
            // Leave a legal ownership slot so the stopped import below reaches its
            // new whole-snapshot guard, rather than the independent actor-count cap.
            store.State.Training.Remove(999);
            store.State.WantedLifecycles.Remove(999);
            store.State.Gameplay.Actors.Remove(999);
            store.State.Characters.Remove(999);
            // This valid empty round must grow when a real Strike replaces it.
            store.State.Training[3] = new(TrainingService.ProfileId, 1, new string('0', 32),
                1, 0, "active", 180, 180, 1, 1, []);
            RetuneToProtectedLimit(store);
        }

        string? retainedShrink = null;
        await using (var server = Server(path))
        {
            await server.StartAsync();
            server.Training.SeedForTest = () => 1;
            await using var seed = await Login(server);
            await using var replacement = await Login(server, "capacity_000", 3);
            string before = Snapshot(server.Store.State);
            byte[] disk = File.ReadAllBytes(file);
            int writes = 0; server.Store.BeforeReplace = () => writes++;

            var start = (await seed.Call(TrainingOp.Start, new TrainingCommandRequest())).Json<TrainingReply>();
            Check(!start.Accepted && start.Saved && start.Code == "online_snapshot_budget" && start.Round is null,
                "new training round cannot consume another owner's terminal reserve");
            Check(!server.Store.State.Training.ContainsKey(1) && writes == 0 && before == Snapshot(server.Store.State) && disk.SequenceEqual(File.ReadAllBytes(file)),
                "rejected new training round leaves no staged record, checkpoint or disk change");

            var old = (await replacement.Call(TrainingOp.StateRequest, new EmptyRequest())).Json<TrainingReply>().Round!;
            var strike = (await replacement.Call(TrainingOp.Strike,
                new TrainingCommandRequest { RoundId = old.RoundId, Revision = old.Revision })).Json<TrainingReply>();
            Check(!strike.Accepted && strike.Saved && strike.Code == "online_snapshot_budget" && Snapshot(strike.Round!) == Snapshot(old),
                "growing training replacement restores exact prior HP, seeds, revision and round");
            Check(writes == 0 && before == Snapshot(server.Store.State) && disk.SequenceEqual(File.ReadAllBytes(file)),
                "rejected training replacement never reaches checkpoint or changes either snapshot");

            Check(BusinessStore.MetadataBytes(server.Store.State) < BusinessStore.MetadataLimit - OnlineSnapshotCapacity.AccountGrowthBytes,
                "registration fixture has ordinary account metadata room");
            await using var registration = await TcpFixture.Connect(server.Port);
            var auth = (await registration.Call(Op.AuthRegister,
                new AuthRequest { Username = rejectedAccount, Password = _password })).Json<AuthResult>();
            Check(!auth.Success && auth.Error == "online_snapshot_budget" && auth.Token.Length == 0 &&
                !server.Store.State.Accounts.ContainsKey(rejectedAccount),
                "real registration capacity refusal creates neither account nor authentication token");
            var login = (await registration.Call(Op.AuthLogin,
                new AuthRequest { Username = rejectedAccount, Password = _password })).Json<AuthResult>();
            Check(!login.Success && login.Error == "invalid_credentials" && writes == 0 &&
                before == Snapshot(server.Store.State) && disk.SequenceEqual(File.ReadAllBytes(file)),
                "rejected registration cannot later log in and leaves memory and disk unchanged");

            // Restarting a complete two-exchange filler round shrinks it. It must
            // remain possible at the very same boundary that refused growth.
            Check((await replacement.Call(Op.CharacterSelect, new CharacterSelectRequest { CharacterId = 4 })).Json<ActionResult>().Success,
                "same verified filler account selects its other owned training character");
            var full = (await replacement.Call(TrainingOp.StateRequest, new EmptyRequest())).Json<TrainingReply>().Round!;
            int oldBytes = OnlineSnapshotCapacity.Bytes(server.Store.State);
            var shrink = (await replacement.Call(TrainingOp.Start,
                new TrainingCommandRequest { RoundId = full.RoundId, Revision = full.Revision })).Json<TrainingReply>();
            Check(shrink.Accepted && shrink.Saved && shrink.Round is { Turn: 0, LastExchange.Count: 0 } &&
                shrink.Round.RoundId != full.RoundId && shrink.Round.Revision == full.Revision + 1,
                "shrinking staged training replacement remains admitted at protected capacity");
            Check(writes == 1 && OnlineSnapshotCapacity.Bytes(server.Store.State) < oldBytes &&
                OnlineSnapshotCapacity.ProtectedBytes(server.Store.State) <= OnlineSnapshotCapacity.MaximumBytes,
                "shrinking replacement actually commits once and releases shared space");
            retainedShrink = Snapshot(server.Store.State.Training[4]);
            server.Store.BeforeReplace = null;
        }

        using (var store = new BusinessStore(path))
        {
            Check(retainedShrink == Snapshot(store.State.Training[4]) && !store.State.Training.ContainsKey(1) &&
                store.State.Training[3] is { Turn: 0, Revision: 1 } && !store.State.Accounts.ContainsKey(rejectedAccount),
                "reopen confirms shrinking commit and all rejected mutations remained absent");
            RetuneToProtectedLimit(store);
            var input = new TrustedCharacterImport
            {
                Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "Explicit stopped capacity-admission fixture",
                Characters = [new()
                {
                    Account = "lifecycleqa", Name = "Capacity imported", Level = 70, Map = 100, X = 1, Y = 1,
                    AuthorizedBusinessNpcs = [], Skills = [],
                    Economy = new() { Cash = 0, ForgetTask1941 = 0, Skill3Recipes = [] }, Travel = null
                }]
            };
            string before = Snapshot(store.State); byte[] disk = File.ReadAllBytes(file);
            var owner = store.State; uint next = owner.NextCharacterId; int writes = 0;
            store.BeforeReplace = () => writes++;
            try { store.Import(input); throw new InvalidOperationException("missing_import_snapshot_capacity_refusal"); }
            catch (InvalidDataException ex) { Check(ex.Message == "online_snapshot_budget", "stopped import reaches exact aggregate capacity refusal"); }
            Check(ReferenceEquals(owner, store.State) && store.State.NextCharacterId == next && !store.State.Characters.ContainsKey(next) &&
                writes == 0 && before == Snapshot(store.State) && disk.SequenceEqual(File.ReadAllBytes(file)),
                "rejected stopped import retains owner identity, next ID, membership and exact durable snapshot");

            // The identical input succeeds once actual room is supplied, proving
            // the refusal above was neither invalid input nor another section cap.
            SnapshotCapacityFixture.Retune(store.State, ProtectedLimit(store.State) - 16 * 1024); store.Save(); writes = 0;
            var added = store.Import(input);
            Check(added.SequenceEqual(new[] { next }) && store.State.Characters.ContainsKey(next) && writes == 1 &&
                OnlineSnapshotCapacity.ProtectedBytes(store.State) <= OnlineSnapshotCapacity.MaximumBytes,
                "same stopped import commits with sufficient shared room");
            store.BeforeReplace = null;
            CheckLegacyCapacityAdmissions(store, path);
        }
    }

    private static int ProtectedLimit(OnlineState state) => checked(OnlineSnapshotCapacity.MaximumBytes -
        (int)OnlineSnapshotCapacity.LifecycleReserveBytes(state, WantedLifecycleService.SnapshotGrowthReserveBytes));

    private void RetuneToProtectedLimit(BusinessStore store)
    {
        int target = ProtectedLimit(store.State);
        Check(SnapshotCapacityFixture.Retune(store.State, target).SnapshotBytes == target,
            "combined fixture exactly reaches the future-terminal protected boundary");
        store.Save();
    }

    private void CheckLegacyCapacityAdmissions(BusinessStore store, string path)
    {
        const uint actorId = 998;
        var state = store.State;
        // Separate filler ownership leaves both actual canonical assignments intact.
        Check(!state.WantedLifecycles.ContainsKey(actorId), "legacy capacity actor has no canonical authority overlap");
        var catalog = WantedKillerCatalog.Load(Path.GetFullPath(Path.Combine(_root, "..", "MonsterConfiguration", "Sources")));
        var pick = catalog.ResolveSelection(70, 1036, catalog.EligiblePositions(70)[0].PositionId);
        WantedDialogueService.Import(state, new()
        {
            Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "Explicit isolated legacy capacity context",
            Assignments = [new()
            {
                CharacterId = actorId, CharacterGeneration = 1, TargetIdentity = 800998, TargetGeneration = 7,
                TargetName = "杀手测试", PlayerSex = "少侠", SourceCommit = WantedQuestSource.Commit,
                KillerId = pick.Template.KillerId, PositionId = pick.Position.PositionId, TemplateName = pick.Template.TemplateName,
                Map = pick.Position.MapId, RawWorldX = pick.Position.RawWorldX, RawWorldY = pick.Position.RawWorldY,
                RawSpawnArguments = [pick.Position.MapId, pick.Position.RawWorldX, pick.Position.RawWorldY, -1, 1, 1, 450],
                ScriptBinding = WantedQuestContext.TalkScript, LifetimeSeconds = 1800, Timer500Handle = 950998,
                Timer500Active = true, Tasks = new() { [1100] = 2, [1105] = 800998 }
            }]
        }, catalog);
        var assignment = state.Wanted[actorId];
        WantedTurnInService.Import(state, new()
        {
            Version = 1, ProvenanceKind = "new-test-fixture", ProvenanceDescription = "Explicit isolated legacy turn-in capacity context",
            Profiles = [new()
            {
                CharacterId = actorId, CharacterGeneration = 1, AssignmentId = assignment.AssignmentId, AssignmentRevision = assignment.Revision,
                OfficerAuthorized = true, Reputation = 5, InitialTasks = new() { [0] = 0, [1108] = 261006 * 256, [1110] = 86, [1115] = 0 },
                VerificationBinding = new() { Kind = "known-nil", Observation = "Explicit capacity fixture nil observation" },
                Calendar = new() { OffsetMinutes = 0, TimeZoneObservation = "Explicit fixed UTC fixture" },
                MissionSlots = Enumerable.Repeat(0, 36).ToList(), TaskObserverMode = WantedTurnInService.ObserverMode,
                TaskAccessCodes = WantedTaskAccess.SupportedIds.ToDictionary(id => id, _ => 0),
                Inventory = new()
                {
                    Version = 1, CompleteSnapshot = true, Width = 3, Height = 1, Grid = [1, 0, -1], MaximumWeight = 101, NextItemIndex = 2,
                    Items = [new() { ItemIndex = 1, Genre = 2, Detail = 0, Particular = 338, Quantity = 1, RawStatus = 1 }]
                }
            }]
        }, _root);
        RetuneToProtectedLimit(store);
        string before = Snapshot(state), file = Path.Combine(path, "business-world.json"); byte[] disk = File.ReadAllBytes(file);
        int saves = 0, draws = 0, calls = 0;
        using var dialogue = new WantedDialogueService(state, catalog, Path.Combine(_root, "Sources"),
            () => { saves++; store.Save(); }, new ManualClock(), (lo, _) => { draws++; return lo; });
        using var turnIn = new WantedTurnInService(state, _root, () => { saves++; store.Save(); }, new ManualClock(),
            (lo, _) => { draws++; return lo; });
        turnIn.ObserveHostForTest = _ => calls++;
        Check(dialogue.State(actorId).State!.CanOpen && turnIn.State(actorId).State!.CanFinish,
            "actual legacy services admit ownership and all ordinary prerequisites before capacity check");
        var open = dialogue.Open(actorId, new()
        {
            AssignmentId = assignment.AssignmentId, TargetGeneration = assignment.TargetGeneration, Revision = assignment.Revision
        });
        Check(!open.ScriptSucceeded && open.Saved && open.Code == "online_snapshot_budget" && open.Dialogue is null,
            "actual legacy wanted Open refuses reserved whole-snapshot space before entry");
        var finish = turnIn.Finish(actorId, new()
        {
            AssignmentId = assignment.AssignmentId, AssignmentRevision = assignment.Revision, Revision = state.WantedTurnIns[actorId].Revision
        });
        Check(!finish.ScriptSucceeded && finish.Saved && finish.Code == "wanted_turnin_snapshot_budget",
            "actual legacy turn-in refuses reserved whole-snapshot space before effect reservation");
        Check(saves == 0 && draws == 0 && calls == 0 && before == Snapshot(state) && disk.SequenceEqual(File.ReadAllBytes(file)),
            "both legacy refusals preserve all revisions, tasks, wallet, inventory and journal without Lua calls, RNG or checkpoints");
    }
}
