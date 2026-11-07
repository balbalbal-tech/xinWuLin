using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Source state_fetter Z1/P25; the RNG, resistance assumptions and clock are NEW.
public static class MobileLuohanServerFetterContract
{
    public const string PolicyId="NEW-luohan35-L1-server32-P25-core20-v2";
    public const string Rules="source35-L1-positive-surviving-primary-target28732;"+
        "NEW-server-CSPRNG32-frozen-per-accepted-proposal;SHA256-u32le-rejection100-no-client-serial-roll;"+
        "separate-owner-operation-sequence-target-life-session-binding-not-signature;"+
        "NEW-immunity0-time-reduction0-20-accepted-core-frames;movement-only-nonrefreshing-no-stack;"+
        "no-damage-RNG-consumption-no-child-dispatch;legacy-v1-read-only-no-upgrade-no-cold-live-resume;"+
        "uncommitted-entropy-may-be-discarded-never-published";
    public static string Sha256{get;}=Hash(PolicyId+"|"+Rules);
    private static string Hash(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    public static int Roll(string entropy)
    {
        if(entropy is not{Length:64}||entropy.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))
            throw new ArgumentException("luohan_server_entropy");
        for(int counter=0;counter<128;counter++)
        {
            uint value=BinaryPrimitives.ReadUInt32LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes(
                FormattableString.Invariant($"{PolicyId}|{entropy}|{counter}"))));
            if(value<4294967200u)return (int)(value%100);
        }
        throw new InvalidOperationException("luohan_server_rejection_bound");
    }
    public static string Binding(string entropy,uint owner,string operation,long sequence,long creation,string session,uint uid)
    {
        if(owner==0||operation is not{Length:64}||!operation.All(char.IsAsciiHexDigit)||sequence<1||creation<1||
            session is not{Length:32}||!session.All(char.IsAsciiHexDigit)||uid!=28732)
            throw new ArgumentException("luohan_server_binding");
        return Hash(FormattableString.Invariant($"{PolicyId}|{entropy}|{Roll(entropy)}|{owner}|{operation.ToLowerInvariant()}|{sequence}|{creation}|{session.ToLowerInvariant()}|{uid}"));
    }
}
