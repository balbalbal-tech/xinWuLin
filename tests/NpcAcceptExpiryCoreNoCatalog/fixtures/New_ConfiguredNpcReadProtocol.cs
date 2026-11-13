namespace Jianxia2.Shared.ConfiguredWorld;

// NEW local-profile read-only protocol, not recovered Unity or GS opcodes.
// Reading a source row never authorizes a task transition, script, reward or NPC function.
public static class NewConfiguredNpcReadProtocol
{
    public const ushort Open=63008,Read=63009,Result=63010;
    public const int Version=1,ChoicesPerPage=24,LinesPerPage=8,MaximumLineCharacters=1000;
    public const double ContactDistance=2,MenuSeconds=30;
    public const string SourceOption="--configured-world-npc-source";
    public const string Profile="NEW-configured-world-npc-readonly-source-v1";
}
public sealed record NewConfiguredNpcReadRequest(long RequestId,long MapEpoch,long Revision,uint ClientMapId,
    uint EntityId,uint SourceSpawnId,uint PrototypeId,long Generation,string MenuToken="",string ChoiceKey="",int Page=0);
public sealed record NewConfiguredNpcReadChoice(string Key,string Label,string Kind);
public sealed record NewConfiguredNpcReadResult(int Version,string SourceSha256,long RequestId,long MapEpoch,long Revision,
    uint ClientMapId,uint EntityId,uint SourceSpawnId,uint PrototypeId,long Generation,string MenuToken,int ExpiresAfterSeconds,
    string NpcName,string SourceRecordSha256,string Kind,string ChoiceKey,string Title,string[] Lines,NewConfiguredNpcReadChoice[] Choices,
    int Page,int Pages,bool ExecutionEnabled=false,string ExecutionStatus="unsupported-read-only");
