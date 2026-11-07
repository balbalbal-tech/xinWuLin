using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// NEW finite movement-only experiment. Raw state_fetter Z1/P25 is source data,
// not a recovered GS probability, resistance formula, state ID or clock unit.
public static class MobileLuohanFetterContract
{
    public const string PolicyId="NEW-luohan35-L1-move-only-hash25-core20-v1";
    public const int DurationAcceptedCoreFrames=20;
    public const string Rules="NEW-sha256-independent-domain-no-damage-RNG-draw;first-u32le-mod100-lt25;"+
        "source35-L1-first-positive-surviving-impact-target28732;NEW-immunity0-time-reduction0;"+
        "same-creation-20-accepted-core-frames-nonrefreshing-no-stack;movement-only-not-attack;"+
        "existing-slow-clock-unmodified;stop-real-FIFO-before-next-core;scope-exit-death-expiry-retire;"+
        "nullable-new-acceptance-plan-old-casts-no-effect-no-cold-resume";
    public static string Sha256{get;}=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(PolicyId+"|"+Rules))).ToLowerInvariant();
    public static bool Eligible(int? skill,int? level,int ordinal,uint uid,long damage,long hpAfter)=>
        skill==35&&level==1&&ordinal==1&&uid==28732&&damage>0&&hpAfter>0;
    // Deterministic independent experiment, not statistical proof of 25% outcomes.
    // Uses only frozen accepted facts; re-evaluation never advances any RNG ledger.
    public static int Draw(string operation,long sequence,long creation)
    {
        if(operation is null||operation.Length!=64||!operation.All(char.IsAsciiHexDigit)||sequence<1||creation<1)
            throw new ArgumentException("luohan_fetter_accepted_identity");
        var bytes=SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"{PolicyId}|{operation.ToLowerInvariant()}|{sequence}|{creation}")));
        return (int)(BinaryPrimitives.ReadUInt32LittleEndian(bytes)%100);
    }
}

public sealed class MobileLuohanFetterWindow
{
    private object? creation;
    private long start;
    public bool IsActive(object expected,long frame)=>ReferenceEquals(creation,expected)&&frame>=start&&
        frame-start<MobileLuohanFetterContract.DurationAcceptedCoreFrames;
    public bool TryStart(object expected,long frame)
    {
        ArgumentNullException.ThrowIfNull(expected);
        if(frame<0||IsActive(expected,frame))return false;
        creation=expected;start=frame;return true;
    }
    public void Retire(object expected){if(ReferenceEquals(creation,expected))creation=null;}
}
