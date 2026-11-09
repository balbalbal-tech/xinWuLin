using XinWuLin.NewQuest1201;
namespace XinWuLin.All31ManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
 // A read-only authority for independent journals. Never accepts caller-provided
 // snapshots or filesystem paths. Walk backwards from this live store's pinned
 // committed tip, then decode the selected root using its original policies.
 public CombatQuestSnapshot ReadCommittedHistoricalRoot(AggregateLease owner,
  CombatQuestSnapshot expected,long revision,string aggregateSha256)
 {
  lock(gate)
  {
   RequireLease(owner);CheckExpected(expected);
   if(revision<0||revision>current.StoreRevision||!Hash(aggregateSha256))throw Conflict("history_read_scope");
   string required=commitHash;CommitRecord? selected=null;
   for(long i=current.StoreRevision;i>=revision;i--)
   {
    byte[] raw=ReadFile(root,CommitName(i),4096);var record=Parse<CommitRecord>(raw);
    if(Codec.Hash(raw)!=required||record.Sequence!=i||record.SchemaVersion!=marker.SchemaVersion||record.Profile!=marker.Profile||record.DurabilityContract!=marker.DurabilityContract||record.PolicySha256!=policy.Sha256||!Hash(record.AggregateSha256)||record.AggregateFile!="state-"+record.AggregateSha256+".json"||!Hash(record.PreviousCommitSha256))throw Conflict("history_read_committed_chain");
    if(i==0&&(required!=marker.GenesisCommitSha256||record.PreviousCommitSha256!=ZeroHash))throw Conflict("history_read_genesis_anchor");
    required=record.PreviousCommitSha256;selected=record;
   }
   if(selected!.AggregateSha256!=aggregateSha256)throw Conflict("history_read_root_identity");
   byte[] bytes=ReadFile(root,selected.AggregateFile,MaximumAggregateBytes);
   if(Codec.Hash(bytes)!=aggregateSha256)throw Conflict("history_read_payload_identity");
   return DecodeAggregate(bytes,marker,selected,policy,registry,root,prototypePolicy:prototypePolicy,genericDeployment:genericDeployment,mapPolicies:mapPolicies);
  }
 }
}
