using Jianxia2.MobileMetric;
namespace Jianxia2.Server.GS.WalkStep;

// A NEW typed bridge for the existing successful, notification-permitted source
// callback. It retains the callback snapshot separately from later publication.
public sealed class New_OrdinarySuccessfulCommand
{
    private New_OrdinarySuccessfulCommand(long acceptedFrame,object rootLifetime,int kind,NewMobileMetricSnapshot sourceSnapshot)
    {AcceptedFrame=acceptedFrame;RootLifetime=rootLifetime;CommandKind=kind;SourceSnapshot=sourceSnapshot;}
    public long AcceptedFrame {get;}
    public object RootLifetime {get;}
    public int CommandKind {get;}
    public NewMobileMetricSnapshot SourceSnapshot {get;}
    // Called only inside the existing actual command-established callback.
    internal static New_OrdinarySuccessfulCommand Capture(long frame,object root,int kind,NewMobileMetricSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(root);ArgumentNullException.ThrowIfNull(snapshot);
        if(frame<=0||kind is not(1 or 2)||!snapshot.State.Lifetime.IsValid||snapshot.State.Moving!=(kind==2))
            throw new InvalidOperationException("ordinary_successful_command_callback_identity");
        return new(frame,root,kind,snapshot);
    }
    public bool MatchesPublication(long frame,object expectedRoot,MetricLifetime expectedLifetime,int publicationKind,NewMobileMetricSnapshot published)
    {
        ArgumentNullException.ThrowIfNull(expectedRoot);ArgumentNullException.ThrowIfNull(published);
        return AcceptedFrame==frame&&ReferenceEquals(RootLifetime,expectedRoot)&&CommandKind==publicationKind&&
            SourceSnapshot.State.Lifetime==expectedLifetime&&published.State.Lifetime==expectedLifetime&&
            published.State.Moving==(publicationKind==2);
    }
}

// Snapshot is the unchanged existing public view after source-point sync.
// SuccessfulCommand may describe a different same-frame event: e.g. a command2
// callback followed by arrival217. Such an event must not authorize that217.
public sealed record New_OrdinaryWalkNotification(int CommandKind,NewMobileMetricSnapshot Snapshot,
    New_OrdinarySuccessfulCommand? SuccessfulCommand);
