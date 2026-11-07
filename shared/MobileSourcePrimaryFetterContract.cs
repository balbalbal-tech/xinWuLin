using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Shared;

// Source36/39 L1 Z1/P25/P20; NEW server-owned entropy, frame clock and immunity policy.
public static class MobileSourcePrimaryFetterContract
{
 public const int DurationAcceptedCoreFrames=MobileLuohanFetterContract.DurationAcceptedCoreFrames;
 public static int Probability(int skill)=>skill switch{36=>25,39=>20,_=>throw new ArgumentOutOfRangeException(nameof(skill))};
 public static string PolicyId(int skill)=>FormattableString.Invariant($"NEW-source{skill}-L1-primary-server32-P{Probability(skill)}-core20-v2");
 public static string Rules(int skill)=>FormattableString.Invariant($"source{skill}-L1-state_fetter-Z1-P{Probability(skill)}-positive-surviving-primary-target28732;")+
  "NEW-server-CSPRNG32-bytes-per-accepted-proposal-frozen;SHA256-rejection-sample100-no-client-serial-input-to-roll;"+
  "separate-binding-owner-lowercase-hex-operation-sequence-target-session-creation;no-damage-RNG-draw;NEW-immunity0-time-reduction0;"+
  "same-creation-20-accepted-core-frames;shared35-family-nonrefreshing-no-stack;movement-only-not-attack;"+
  "slow-clock-unmodified;stop-real-FIFO;scope-exit-death-expiry-retire;no-retroactive-plan-no-cold-resume;"+
  "no-child-or-missile-dispatch;uncommitted-entropy-may-be-discarded-never-published";
 public static string Sha256(int skill)=>Hash(PolicyId(skill)+"|"+Rules(skill));
 private static string Hash(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
 private static bool Hex(string? value,int n)=>value?.Length==n&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static bool Eligible(int? skill,int? level,int ordinal,uint uid,long damage,long hpAfter)=>skill is 36 or 39&&level==1&&ordinal==1&&uid==28732&&damage>0&&hpAfter>0;
 // Roll is a function of server entropy ONLY (and skill policy). Changing serial/operation cannot change this roll.
 public static int Roll(int skill,string entropy)
 {
  if(!Hex(entropy,64))throw new ArgumentException("source_primary_fetter_entropy");
  string domain=PolicyId(skill);
  for(int counter=0;counter<128;counter++)
  {
   uint n=BinaryPrimitives.ReadUInt32LittleEndian(SHA256.HashData(Encoding.UTF8.GetBytes(FormattableString.Invariant($"{domain}|{entropy}|{counter}"))));
   if(n<4294967200u)return (int)(n%100); // Exact rejection bound, not biased uint modulo100.
  }
  throw new InvalidOperationException("source_primary_fetter_rejection_bound");
 }
 public static string Binding(int skill,string entropy,uint character,string operation,long sequence,long creation,string session,uint uid)
 {
  if(character==0||operation is not{Length:64}||!operation.All(char.IsAsciiHexDigit)||sequence<1||creation<1||session is not{Length:32}||!session.All(char.IsAsciiHexDigit)||uid!=28732)throw new ArgumentException("source_primary_fetter_binding");
  return Hash(FormattableString.Invariant($"{PolicyId(skill)}|{entropy}|{Roll(skill,entropy)}|{character}|{operation.ToLowerInvariant()}|{sequence}|{creation}|{session.ToLowerInvariant()}|{uid}"));
 }
}
