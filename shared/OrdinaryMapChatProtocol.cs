using System.Text;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW ephemeral ordinary same-map chat, not original GS chat or gameplay state.
public static class OrdinaryMapChatOp
{
    public const ushort Send=2470, Reply=2471, Line=2472;
}
public sealed record OrdinaryMapChatScope(
    [property:JsonRequired] uint CharacterId, [property:JsonRequired] int CharacterGeneration, [property:JsonRequired] string MovementSession,
    [property:JsonRequired] int GsMap, [property:JsonRequired] int ClientMap, [property:JsonRequired] string MapEpoch);
public sealed record OrdinaryMapChatSend : Versioned
{
    [JsonRequired] public OrdinaryMapChatScope Scope { get; init; } = null!;
    [JsonRequired] public long ClientSequence { get; init; }
    [JsonRequired] public string Text { get; init; } = "";
}
public sealed record OrdinaryMapChatReply : Versioned
{
    [JsonRequired] public OrdinaryMapChatScope Scope { get; init; } = null!;
    [JsonRequired] public long ClientSequence { get; init; }
    [JsonRequired] public bool Accepted { get; init; }
    [JsonRequired] public string Code { get; init; } = "";
    [JsonRequired] public long MessageSequence { get; init; }
}
public sealed record OrdinaryMapChatLine : Versioned
{
    [JsonRequired] public OrdinaryMapChatScope RecipientScope { get; init; } = null!;
    [JsonRequired] public long MessageSequence { get; init; }
    [JsonRequired] public long UnixMs { get; init; }
    [JsonRequired] public uint SenderCharacterId { get; init; }
    [JsonRequired] public int SenderGeneration { get; init; }
    [JsonRequired] public string SenderName { get; init; } = "";
    [JsonRequired] public string Text { get; init; } = "";
}
public static class OrdinaryMapChatBoundary
{
    public const int RequestBytes=4096, LineBytes=4096, TextScalars=160, TextBytes=640,
        HistoryLines=100, HistoryBytes=65536, CharacterBuckets=4096;
    public static bool ScopeValid(OrdinaryMapChatScope? s)=>s is not null&&s.CharacterId>0&&s.CharacterGeneration>0&&
        Hex(s.MovementSession,32)&&((s.GsMap==100&&s.ClientMap==10025)||(s.GsMap==204&&s.ClientMap==10007))&&
        (s.MapEpoch=="initial"||Hex(s.MapEpoch,64));
    private static bool Hex(string? s,int length)=>s is not null&&s.Length==length&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    public static bool TextValid(string? text)
    {
        if(string.IsNullOrEmpty(text)||text.Length>TextScalars*2)return false;
        int count=0,bytes=0;bool visible=false;
        ReadOnlySpan<char> remaining=text.AsSpan();
        while(!remaining.IsEmpty)
        {
            if(Rune.DecodeFromUtf16(remaining,out var rune,out int consumed)!=System.Buffers.OperationStatus.Done)return false;
            int v=rune.Value;
            if(v<=0x1f||v is >=0x7f and <=0x9f||v is 0x2028 or 0x2029||v is >=0x202a and <=0x202e||v is >=0x2066 and <=0x2069)return false;
            if(++count>TextScalars||(bytes+=rune.Utf8SequenceLength)>TextBytes)return false;
            visible|=!Rune.IsWhiteSpace(rune);remaining=remaining[consumed..];
        }
        return visible;
    }
}
