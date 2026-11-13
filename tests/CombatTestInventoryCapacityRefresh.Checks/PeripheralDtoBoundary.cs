namespace Jianxia2.Shared;
// Opaque, never-created peripheral DTOs required to compile the unchanged whole
// CombatTestProtocol.cs. The tested State/Item/Action records and gate are real source.
// No wire codec, deployment admission, combat state, world sync or server logic is tested.
public sealed record CombatTestEquipmentDirectoryRequest;
public sealed record CombatTestWorldSyncRequest;
public sealed record CombatTestBagMoveRequest;
public sealed record CombatTestEquipmentBagDropRequest;
public sealed record CombatTestEquipmentDirectoryPage;
public sealed record CombatTestCombatSnapshot;
public sealed record CombatTestWorldSyncReply;
