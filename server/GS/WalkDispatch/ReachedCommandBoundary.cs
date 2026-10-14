using Jianxia2.Server.GS.MobileRegionSampling;

namespace Jianxia2.Server.GS.WalkDispatch;

/// <summary>NEW unforgeable outside trusted owner assemblies. Issued only after the real
/// held-root prefix. Never a caller-provided bool, source-ID string or boundary evidence.</summary>
internal sealed class ReachedCommandBoundary
{
    private readonly object owner,root,invocation;
    private readonly WalkState state;
    private readonly AcceptedCoreFrame frame;
    private bool consumed;
    internal ReachedCommandBoundary(object owner,object root,object invocation,WalkState state,AcceptedCoreFrame frame,uint sourceFrame)
    { this.owner=owner;this.root=root;this.invocation=invocation;this.state=state;this.frame=frame;SourceFrame=sourceFrame; }
    internal uint SourceFrame { get; }
    internal bool Matches(object owner,object root,object invocation,WalkState state,AcceptedCoreFrame frame)
        => !consumed && ReferenceEquals(this.owner,owner) && ReferenceEquals(this.root,root) &&
            ReferenceEquals(this.invocation,invocation) && ReferenceEquals(this.state,state) && ReferenceEquals(this.frame,frame);
    internal void Consume(object expectedOwner,WalkState expectedState,AcceptedCoreFrame expectedFrame)
    {
        if(consumed || !ReferenceEquals(owner,expectedOwner) || !ReferenceEquals(state,expectedState) ||
            !ReferenceEquals(frame,expectedFrame) || !System.Threading.Monitor.IsEntered(state.Gate))
            throw new InvalidOperationException("Command-boundary token is foreign, stale or already consumed.");
        consumed=true;
    }
}
