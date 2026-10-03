namespace Jianxia2.Server.GS.Actors;

/// <summary>
/// Six raw int32 words copied by 0x5aca52. Field names preserve slot offsets because
/// complete command/operand meanings are unrestored. This value has no authority,
/// admission, execution, player identity or network decoding attached to it.
/// </summary>
public readonly record struct Recovered_RawNpcCommand(
    int KindAt0x00, int OperandAt0x04, int OperandAt0x08,
    int OperandAt0x0c, int OperandAt0x10, int OperandAt0x14);

/// <summary>NEW local-storage result. StoredLocally is never gameplay acceptance.</summary>
public enum Recovered_RawCommandStoreResult
{
    StoredLocally,
    Full
}
