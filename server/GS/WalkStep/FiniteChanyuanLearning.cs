namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class FiniteWalkAuthority
{
    internal sealed class ChanyuanLearningPreparation
    {
        internal readonly FiniteWalkAuthority Authority;
        internal readonly object Root,Binding,Metric,Data;
        internal readonly long Revision,QueueVersion;
        internal readonly ulong WorldRevision;
        internal bool Applied;
        internal ChanyuanLearningPreparation(FiniteWalkAuthority a)
        {
            Authority=a;Root=a.heldRoot!;Binding=a.metricSpatial!;Metric=a.metric!;Data=a.state.Data;
            Revision=a.revision;QueueVersion=a.state.Queue.MutationVersion;WorldRevision=a.metricWorldRevision;
        }
    }
    internal ChanyuanLearningPreparation PrepareChanyuanLearning(long expectedRootRevision)
    {
        lock(state.Gate)
        {
            RequireMetricManaBoundary();
            if(revision!=expectedRootRevision||!IsMetricSpatialTransferReady())
                throw new InvalidOperationException("chanyuan_learning_current_idle_root");
            _=checked(revision+1);return new(this);
        }
    }
    internal void ValidateChanyuanLearning(ChanyuanLearningPreparation p)
    {
        lock(state.Gate)
        {
            ArgumentNullException.ThrowIfNull(p);RequireMetricManaBoundary();
            if(p.Applied||!ReferenceEquals(p.Authority,this)||!ReferenceEquals(p.Root,heldRoot)||
                !ReferenceEquals(p.Binding,metricSpatial)||!ReferenceEquals(p.Metric,metric)||!ReferenceEquals(p.Data,state.Data)||
                p.Revision!=revision||p.QueueVersion!=state.Queue.MutationVersion||p.WorldRevision!=metricWorldRevision||
                !IsMetricSpatialTransferReady())
                throw new InvalidOperationException("chanyuan_learning_preparation_stale");
        }
    }
    internal void ApplyChanyuanLearning(ChanyuanLearningPreparation p)
    {
        lock(state.Gate)
        {
            ValidateChanyuanLearning(p);
            // The learned flag is the durable NEW Store receipt, not a guessed
            // original attribute slot. Consume exactly one live owner revision.
            revision++;p.Applied=true;
        }
    }
}
public sealed partial class NewMobileRuntimeRegistry
{
    public sealed class ChanyuanLearningPreparation
    {
        internal readonly NewMobileRuntimeRegistry Registry;
        internal readonly NewMobileRuntimeHandle Handle;
        internal readonly object Entry,Connection;
        internal readonly FiniteWalkAuthority.ChanyuanLearningPreparation Inner;
        internal ChanyuanLearningPreparation(NewMobileRuntimeRegistry registry,NewMobileRuntimeHandle handle,
            object entry,object connection,FiniteWalkAuthority.ChanyuanLearningPreparation inner)
        {Registry=registry;Handle=handle;Entry=entry;Connection=connection;Inner=inner;}
        public long RootRevision=>Inner.Revision;
    }
    public ChanyuanLearningPreparation PrepareChanyuanLearning(NewMobileRuntimeHandle handle,long rootRevision)
    {
        lock(gate)
        {
            var e=Resolve(handle);
            var connection=e.Player.ConnectionRegistration??throw new InvalidOperationException("chanyuan_learning_connection_missing");
            return new(this,handle,e,connection,e.Authority.PrepareChanyuanLearning(rootRevision));
        }
    }
    private Entry RequireChanyuanLearningPreparation(ChanyuanLearningPreparation p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if(!ReferenceEquals(p.Registry,this))throw new InvalidOperationException("chanyuan_learning_foreign_registry");
        var e=Resolve(p.Handle);
        if(!ReferenceEquals(e,p.Entry)||!ReferenceEquals(e.Player.ConnectionRegistration,p.Connection))
            throw new InvalidOperationException("chanyuan_learning_retired_connection");
        e.Authority.ValidateChanyuanLearning(p.Inner);return e;
    }
    public void ValidateChanyuanLearning(ChanyuanLearningPreparation p)
    {lock(gate){_=RequireChanyuanLearningPreparation(p);}}
    public void ApplyChanyuanLearning(ChanyuanLearningPreparation p)
    {lock(gate){RequireChanyuanLearningPreparation(p).Authority.ApplyChanyuanLearning(p.Inner);}}
}
