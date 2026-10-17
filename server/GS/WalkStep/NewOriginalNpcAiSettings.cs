using System.Security.Cryptography;
using Recovered.GS.Configuration;
namespace Jianxia2.Server.GS.WalkStep;

/// <summary>NEW canonical read-only projection of four original global fields.
/// Produced from exact original bytes through the recovered INI integer reader.
/// Only the separate unpublished native-pair factory accepts this capability.</summary>
public sealed class NewOriginalNpcAiSettings
{
    public const string RawSha256="2e48b8e8f66621dba050fa58997152b8e51d2ea578051b6833af0ecde0c947de";
    public int ChaseTime126F88 { get; }
    public int GiveUpChaseTime126F90 { get; }
    public int EscapeTime126F94 { get; }
    public int BeFightTimes126F98 { get; }
    private NewOriginalNpcAiSettings(int chase,int giveUp,int escape,int beFight)
    {ChaseTime126F88=chase;GiveUpChaseTime126F90=giveUp;EscapeTime126F94=escape;BeFightTimes126F98=beFight;}
    private static readonly Lazy<NewOriginalNpcAiSettings> original=new(Load);
    public static NewOriginalNpcAiSettings FromOriginal()=>original.Value;
    internal static bool IsCanonical(NewOriginalNpcAiSettings settings)=>ReferenceEquals(settings,original.Value);
    private static NewOriginalNpcAiSettings Load()
    {
        using var stream=typeof(NewOriginalNpcAiSettings).Assembly.GetManifestResourceStream("OriginalNpcAiSettings.ini")
            ??throw new InvalidOperationException("Original NPC settings resource missing.");
        using var buffer=new MemoryStream();stream.CopyTo(buffer);var raw=buffer.ToArray();
        if(raw.Length!=517||Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()!=RawSha256)
            throw new InvalidOperationException("Original NPC settings bytes differ.");
        var ini=new KIniFile(raw);
        int Read(ReadOnlySpan<byte> key)
        {
            //4c84e5/4c8563/4c85a2/4c85e1: MoveRule virtual+50, default0.
            var value=ini.Recovered_GetInteger("MoveRule"u8,key,0);
            if(value.Status!=1)throw new InvalidOperationException("Original MoveRule key missing.");
            return value.Value;
        }
        var result=new NewOriginalNpcAiSettings(Read("ChaseTime"u8),Read("GiveUpChaseTime"u8),Read("EscapeTime"u8),Read("BeFightTimes"u8));
        if(result.ChaseTime126F88!=15||result.GiveUpChaseTime126F90!=10||result.EscapeTime126F94!=3||result.BeFightTimes126F98!=6)
            throw new InvalidOperationException("Pinned MoveRule values differ.");
        return result;
    }
}
