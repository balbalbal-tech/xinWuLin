using System.Buffers.Binary;
namespace Jianxia2.Server.GS.WalkStep;

internal sealed partial class Recovered_PlayerScriptMenuStorage
{
    // E37DC4: empty callback writes only current count. Saved records, cursor,
    // current script ID and callback bytes are deliberately retained.
    internal void ClearCurrentTalkCallbackAtE37dc4()
        =>BinaryPrimitives.WriteUInt32LittleEndian(records.AsSpan(4,4),0);
}
