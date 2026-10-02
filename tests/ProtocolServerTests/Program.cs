using System.Diagnostics;

var tests=new (string Name,Func<Task> Run)[]{
    ("codec framing, fragmentation and boundaries",CodecTests.Framing),
    ("source-derived legacy primitive and preview goldens",CodecTests.Legacy),
    ("TCP malformed input, versioning and peer isolation",NetworkTests.ProtocolRobustness),
    ("accounts, sessions, ownership and restart persistence",NetworkTests.AccountsSessionsPersistence),
    ("authoritative movement, fanout and chat",NetworkTests.MovementChat),
    ("combat, inventory, loot, quest and progression persistence",GameplayTests.CombatLootQuest),
    ("monster damage, potion atomicity, death and revive",GameplayTests.DamageItemsDeathRevive),
    ("navigation destination and swept-path collision",GameplayTests.Navigation),
    ("concurrent loot and cross-account inventory ownership",AdditionalTests.ConcurrentLootOwnership),
    ("authentication, capacity, flood and null request limits",AdditionalTests.LimitsAndNulls),
    ("actual converted source-map navigation",AdditionalTests.ConvertedSourceMap),
    ("automatic routing around an impassable direct path",PathSafetyTests.ForcedDetour),
    ("spawn safety and timed revive protection",PathSafetyTests.SpawnSafetyReviveProtection),
    ("mounting, authoritative ride speed, combat and persistence",MountTests.MountMovementCombatPersistence),
    ("phase2 friends, parties and private chat",SocialTests.FriendsPartyPrivateChat),
    ("phase2 bilateral trade conservation and persistence",SocialTests.BilateralTradeConservation),
    ("phase2 multi-map isolation and persistence",WorldPhase2Tests.MultiMapIsolationAndPersistence),
    ("phase2 29 source maps and full snapshot capacity",WorldPhase2Tests.RealCatalogAndSnapshotCapacity),
    ("phase2 trade asset changes, range and disconnect",TradeFailureTests.OfferedAssetsInvalidateAndDisconnect),
    ("phase2 consumed offers and death cancellation",TradeFailureTests.ConsumedOfferAndDeathCancellation),
    ("phase2 trade capacity and gold overflow rollback",TradeFailureTests.CapacityAndGoldOverflowRollback),
    ("phase2 real-clock invitation and trade timeouts",TradeFailureTests.RealInvitationAndTradeTimeouts),
    ("phase2 economy shop forge skills and durable receipts",EconomyTests.ShopForgeSkillsAndDurableReceipts),
    ("phase2 economy capacity and arithmetic overflow",EconomyTests.EconomyCapacityAndOverflow),
    ("phase2 economy map commission and training progression",EconomyTests.HuntQuestProgression),
    ("phase2 private party dungeon waves isolation and restart",DungeonTests.PrivatePartyWavesIsolationAndRestart),
    ("phase2 dungeon reward rollback and network bind guard",DungeonTests.RewardCapacityRollbackAndListenGuard),
    ("phase2 appearance whitelist and private-safe public actions",PublicPresentationTests.AppearanceWhitelistAndPublicActions),
    ("phase2 character lifecycle archive restore and preservation",LifecycleTests.ArchiveRestoreOwnershipAndPersistence),
    ("phase2 character lifecycle archived history capacity",LifecycleTests.ArchivedHistoryCapacity),
};
if(args.Contains("--skip-timeouts"))tests=tests.Where(x=>!x.Name.Contains("real-clock")).ToArray();
if(args.Length>=2&&args[0]=="--only")tests=tests.Where(x=>x.Name.Contains(args[1],StringComparison.OrdinalIgnoreCase)).ToArray();
int failed=0;var total=Stopwatch.StartNew();foreach(var test in tests){var sw=Stopwatch.StartNew();try{await test.Run();Console.WriteLine($"PASS {test.Name} ({sw.ElapsedMilliseconds} ms)");}catch(Exception e){failed++;Console.WriteLine($"FAIL {test.Name}: {e.GetType().Name}: {e.Message}");Console.WriteLine(e.StackTrace);}}
Console.WriteLine($"RESULT {tests.Length-failed}/{tests.Length} scenarios, {Check.Assertions} assertions, {total.Elapsed.TotalSeconds:F2}s");return failed==0?0:1;
