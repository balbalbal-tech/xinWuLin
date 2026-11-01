namespace Jianxia2.Shared.ConfiguredWorld;

// NEW component-level DTOs. There is deliberately no network opcode or Join token here.
// A trusted coordinator must still bind responses to its transport/request/owner lease.
public static class NewOrdinaryCharacterDirectoryContract
{
 public const int Version=1;
 public const string CareersV2CreationPolicyId="NEW-ordinary-fresh-careers-1-2-3-v2";
 public const string Mode="NEW-ordinary-named-character-directory-v1";
 public const string NamePolicyId="NEW-ordinary-named-character-v1";
 public const string NotFound="NotFound",Pending="Pending",Committed="Committed";
}
public sealed record NewCharacterDirectoryRow(string SlotId,string CharacterId,string Name,int Career,string NamePolicyId);
public sealed record NewCharacterDirectoryListing(string DirectoryId,long Revision,NewCharacterDirectoryRow[] Rows,int Version=NewOrdinaryCharacterDirectoryContract.Version);
// Committed Revision identifies the immutable creation receipt, not the newest list.
// Pending/NotFound Revision is the observed current directory revision.
// NotFound is NOT proof that a previously sent mutation can never arrive.
public sealed record NewCharacterCreationOutcome(string State,string DirectoryId,long Revision,Guid OperationId,NewCharacterDirectoryRow? Character,int Version=NewOrdinaryCharacterDirectoryContract.Version);
// Exact requested list scope, not authorization. Success requires a later server-owned
// gameplay handoff; no serializable selection capability is defined by this component.
public sealed record NewCharacterSelectionIntent(string DirectoryId,long Revision,string SlotId);
