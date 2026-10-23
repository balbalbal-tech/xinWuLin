using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;
using System.Text.Json;

internal static class OwnerGoalCases
{
    internal static int Run()
    {
        int checks=0;
        void Check(bool condition,string name) { checks++;if(!condition)throw new Exception("owner goal: "+name); }
        var hero=ObjGuid.Create(37,11,9);
        var scope=new SourceOwnerMotionScope(Guid.Parse("acb1d61c-b254-4ad1-a82e-349c82a00ffc"),hero.Raw,123,1,9);
        using var json=JsonDocument.Parse("""{"kind":"unity-native-navmesh-v16","vertices":[0,0,100,0,100,100,0,100],"polygons":[{"vertices":[0,1,2,3]}],"portals":[]}""");
        var navigation=NavigationMesh.FromJson(json.RootElement);
        MobileRepeatedPathState New()
        {
            var state=new MobileRepeatedPathState(hero,new(10,0,10),new(0,0,1));
            state.SetNavigation(navigation);state.InstallSourceOwnerMotion(scope);
            state.Install(new(9,17,4));state.DrainActions();state.AcknowledgmentQueued();return state;
        }
        SourceOwnerMotionTerminal Terminal(ulong operation,double x,SourceOwnerTerminalReason reason=SourceOwnerTerminalReason.WalkCommandCompletedCauseUnknown) => new(scope,operation,reason,new(x,10),7,91);
        SourceOwnerMotionCommand Command(MobileRepeatedPathState state) => state.DrainActions().Single(x=>x.OwnerCommand is not null).OwnerCommand!;
        var s=New();
        Check(s.SourceOwnerGoalIdentity is null&&s.SourceOwnerGoalEnded&&s.SourceOwnerGoalSettled,"initial accepted idle, not an invented click receipt");
        var op=s.TryWalk(new(14,0,10))!;var goal=s.SourceOwnerGoalIdentity;var first=Command(s);
        Check(first.Kind==SourceOwnerMotionKind.Start&&first.Operation==1,"start has scoped command");
        for(int i=0;i<5;i++)s.Advance(op,.125);
        Check(s.ReachedOperation==op&&!s.SourceOwnerGoalEnded&&!s.SourceOwnerGoalSettled,"predicted arrival is not terminal");
        Check(s.DrainActions().Count==0,"predicted arrival never sends raw stop");
        Check(s.ApplySourceOwnerTerminal(Terminal(1,12)),"first segment accepted");
        Check(ReferenceEquals(goal,s.SourceOwnerGoalIdentity)&&!s.SourceOwnerGoalEnded,"same goal spans next segment");
        Check(Command(s).Operation==2,"next segment distinct command");
        Check(!s.ApplySourceOwnerTerminal(Terminal(1,12))&&!s.SourceOwnerGoalEnded,"late old segment cannot settle");
        Check(s.ApplySourceOwnerTerminal(Terminal(2,14))&&s.SourceOwnerGoalSettled,"final matching authority settles");

        s=New();s.TryWalk(new(18,0,10));Command(s);var old=s.SourceOwnerGoalIdentity;
        s.TryWalk(new(16,0,10));goal=s.SourceOwnerGoalIdentity;
        Check(!ReferenceEquals(old,goal)&&s.DrainActions().Count==0,"replacement pending owns new goal without duplicate start");
        s.ApplySourceOwnerTerminal(Terminal(1,12));Check(Command(s).Operation==2&&!s.SourceOwnerGoalEnded,"replacement proceeds after first terminal");
        s.ApplySourceOwnerTerminal(Terminal(2,14));Check(Command(s).Operation==3&&ReferenceEquals(goal,s.SourceOwnerGoalIdentity),"replacement retains token through segments");
        s.ApplySourceOwnerTerminal(Terminal(3,16));Check(s.SourceOwnerGoalSettled,"replacement own final terminal");

        s=New();s.TryWalk(new(18,0,10));Command(s);s.TryWalk(new(12,0,10));goal=s.SourceOwnerGoalIdentity;
        s.ApplySourceOwnerTerminal(Terminal(1,12));
        Check(s.SourceOwnerGoalEnded&&!s.SourceOwnerGoalSettled&&s.DrainActions().Count==0,"same-position replacement remains a documented safe cancellation, not zero-length completion");
        s.TryWalk(new(12,0,10));Check(!ReferenceEquals(goal,s.SourceOwnerGoalIdentity)&&!s.SourceOwnerGoalEnded,"reclick zero target starts fresh goal");
        Check(Command(s).Operation==2,"zero target has its own command");s.ApplySourceOwnerTerminal(Terminal(2,12));Check(s.SourceOwnerGoalSettled,"zero goal waits its own terminal");

        s=New();s.TryWalk(new(18,0,10));Command(s);s.RequestStop();goal=s.SourceOwnerGoalIdentity;
        Check(Command(s).Kind==SourceOwnerMotionKind.Stop,"explicit stop envelope");
        s.ApplySourceOwnerTerminal(Terminal(1,12));Check(s.SourceOwnerGoalEnded&&!s.SourceOwnerGoalSettled,"natural old start does not settle newer stop");
        s=New();s.TryWalk(new(18,0,10));Command(s);s.RequestStop();Command(s);
        s.ApplySourceOwnerTerminal(Terminal(1,11,SourceOwnerTerminalReason.ExplicitStopCommandConsumed));Check(s.SourceOwnerGoalSettled,"matching explicit stop settles");
        s=New();s.TryWalk(new(18,0,10));Command(s);s.RequestStop();Command(s);s.TryWalk(new(16,0,10));goal=s.SourceOwnerGoalIdentity;
        s.ApplySourceOwnerTerminal(Terminal(1,11,SourceOwnerTerminalReason.ExplicitStopCommandConsumed));Check(!s.SourceOwnerGoalEnded&&ReferenceEquals(goal,s.SourceOwnerGoalIdentity)&&Command(s).Operation==2,"old stop receipt starts but never settles new click");

        s=New();s.TryWalk(new(18,0,10));Command(s);goal=s.SourceOwnerGoalIdentity;
        Check(!s.ApplySourceOwnerTerminal(Terminal(1,12) with {Scope=scope with {Selection=2}})&&!s.SourceOwnerGoalEnded&&ReferenceEquals(goal,s.SourceOwnerGoalIdentity),"wrong scope unchanged");
        s.ApplySourceOwnerTerminal(Terminal(1,10));Check(s.SourceOwnerGoalSettled&&s.Motion.Position.X==10,"same-goal collision terminates but does not prove distance arrival");
        s=New();s.TryWalk(new(18,0,10));Command(s);s.TryWalk(new(16,0,10));s.ApplySourceOwnerTerminal(Terminal(1,10));Check(!s.SourceOwnerGoalEnded&&!s.SourceOwnerGoalSettled&&Command(s).Operation==2,"collision permits a new explicit replacement command, never old ACK success");
        s.ApplySourceOwnerTerminal(Terminal(2,10));Check(s.SourceOwnerGoalEnded&&s.SourceOwnerGoalSettled&&s.DrainActions().Count==0,"replacement collision ends after one independent attempt; distance still rejects arrival");
        s=New();s.TryWalk(new(18,0,10));Command(s);s.Retire();Check(s.SourceOwnerGoalIdentity is null&&!s.SourceOwnerGoalSettled&&!s.ApplySourceOwnerTerminal(Terminal(1,12)),"retirement fences late terminal");
        s=New();s.TryWalk(new(18,0,10));Command(s);s.StopForDeath();Check(s.SourceOwnerGoalIdentity is null&&!s.SourceOwnerGoalSettled&&s.TryWalk(new(12,0,10)) is null&&!s.ApplySourceOwnerTerminal(Terminal(1,12)),"death never revives owner goal");
        return checks;
    }
}
