using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using System.Text.Json;

internal static class OwnerCreationCases
{
    internal static int Run()
    {
        int checks = 0;
        void Check(bool condition, string name) { checks++; if (!condition) throw new Exception("owner creation: " + name); }
        var hero = ObjGuid.Create(37, 11, 9);
        var scope = new SourceOwnerMotionScope(Guid.Parse("acb1d61c-b254-4ad1-a82e-349c82a00ffc"), hero.Raw, 123, 1, 9);
        using var json = JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,100,0,100,100,0,100],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}""");
        var navigation = NavigationMesh.FromJson(json.RootElement);
        MobileRepeatedPathState New(SourceOwnerMotionScope identity)
        {
            var s = new MobileRepeatedPathState(hero, new(10, 0, 10), new(0, 0, 1));
            s.SetNavigation(navigation); s.InstallSourceOwnerMotion(identity);
            s.Install(new(9, 17, 4)); s.DrainActions(); s.AcknowledgmentQueued(); return s;
        }
        SourceOwnerMotionCommand Command(MobileRepeatedPathState s) => s.DrainActions().Single(a => a.OwnerCommand is not null).OwnerCommand!;
        SourceOwnerMotionTerminal End(SourceOwnerMotionScope identity, ulong operation, double x) => new(identity, operation,
            SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown, new(x, 10), 7, 91);

        // Operation numbers deliberately collide after recreation. Every scope component,
        // not just serial or selection, must prevent old collision receipts consuming B/C.
        var staleScopes = new[] {
            scope with { Lease = Guid.Parse("c7790e45-3203-49f3-a33f-fb5415d6f75c") },
            scope with { Hero = ObjGuid.Create(38, 11, 9).Raw },
            scope with { Instance = 124 }, scope with { Selection = 2 }, scope with { SpeedEpoch = 10 }
        };
        foreach (var stale in staleScopes)
        {
            var s = New(scope); var a = s.TryWalk(new(18, 0, 10))!; Command(s);
            s.TryWalk(new(16, 0, 10)); s.TryWalk(new(14, 0, 10));
            var goal = s.SourceOwnerGoalIdentity; var motion = s.Motion;
            Check(!s.ApplySourceOwnerTerminal(End(stale, 1, 10)), "each stale scope component rejects colliding operation 1");
            Check(ReferenceEquals(goal, s.SourceOwnerGoalIdentity) && ReferenceEquals(a, s.ActiveOperation) && s.Motion == motion &&
                !s.SourceOwnerGoalEnded && !s.SourceOwnerGoalSettled && s.DrainActions().Count == 0, "rejected receipt preserves newest pending goal and writer");
            Check(s.ApplySourceOwnerTerminal(End(scope, 1, 10)), "current A collision admitted");
            var second = Command(s); var b = s.ActiveOperation;
            Check(second.Operation == 2 && ReferenceEquals(goal, s.SourceOwnerGoalIdentity), "latest C survives A collision without adopting old goal");
            // A local completion callback can arrive after its command terminal and a
            // replacement command. It must not move, finish or emit a stop for C.
            motion = s.Motion; s.Advance(a, .125);
            Check(!s.TryComplete(a) && s.Motion == motion && ReferenceEquals(b, s.ActiveOperation) &&
                s.DrainActions().Count == 0, "old prediction callback cannot affect replacement");
            Check(s.ApplySourceOwnerTerminal(End(scope, 2, 12)) && Command(s).Operation == 3, "C continues after own successful segment");
            Check(s.ApplySourceOwnerTerminal(End(scope, 3, 14)) && s.SourceOwnerGoalSettled &&
                s.Motion.Position.X == 14 && s.DrainActions().Count == 0, "latest C wins; superseded B endpoint 16 never resumes");
        }

        // A new predictor with identical hero and operation number is separated by
        // selection. Old callbacks retain their old predictor/operation identities.
        foreach (bool death in new[] { false, true })
        {
            var old = New(scope); var oldOperation = old.TryWalk(new(18, 0, 10))!; Command(old);
            old.TryWalk(new(16, 0, 10));
            if (death) old.StopForDeath(); else old.Retire();
            var currentScope = scope with { Selection = 2 };
            var current = New(currentScope); var currentOperation = current.TryWalk(new(14, 0, 10))!;
            Check(Command(current).Operation == 1, "recreated sequence starts at 1, not hidden by distinct serials");
            old.Advance(oldOperation, .125);
            Check(!old.TryComplete(oldOperation) && !old.ApplySourceOwnerTerminal(End(scope, 1, 12)) &&
                old.DrainActions().Count == 0 && old.SourceOwnerGoalIdentity is null, "retired/dead source cannot revive pending destination");
            var goal = current.SourceOwnerGoalIdentity; var before = current.Motion;
            current.Advance(oldOperation, .125);
            Check(!current.TryComplete(oldOperation) && !current.ApplySourceOwnerTerminal(End(scope, 1, 12)) &&
                current.Motion == before && ReferenceEquals(currentOperation, current.ActiveOperation) &&
                ReferenceEquals(goal, current.SourceOwnerGoalIdentity) && current.DrainActions().Count == 0,
                "old callbacks and old same-serial terminal cannot settle new creation");
            Check(current.ApplySourceOwnerTerminal(End(currentScope, 1, 12)) && Command(current).Operation == 2,
                "new creation remains usable after stale messages");
            Check(current.ApplySourceOwnerTerminal(End(currentScope, 2, 14)) && current.SourceOwnerGoalSettled,
                "only matching new creation completes goal");
        }
        return checks;
    }
}
