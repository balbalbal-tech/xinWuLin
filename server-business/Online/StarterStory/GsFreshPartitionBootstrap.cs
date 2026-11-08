using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;
namespace Jianxia2.BusinessHost.StarterStory;

// Independent, unadmitted fresh-partition codec. Not registered with any Store,
// profile, session or protocol. Deliberately cannot decode nonzero progress.
public sealed class GsFreshPartitionBootstrap
{
 public const string Namespace="GsStarterFreshUnadmitted";
 public const string LayoutSourceSha256="5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026";
 public string CharacterId{get;}
 public int Generation{get;}
 public string RootPolicySha256{get;}
 public string SourceIdentitySha256{get;}
 public ImmutableSortedDictionary<int,int> Variables{get;}
 public long Revision=>0;
 public long EarnedExperience=>0;
 public bool ExecutionEnabled=>false;
 private GsFreshPartitionBootstrap(string character,int generation,string policy,string source)
 {
  CharacterId=character;Generation=generation;RootPolicySha256=policy;SourceIdentitySha256=source;
  // Original head lines20–38: four 10-word active/aux blocks, forty 31-bit
  // completion words. 3359 and3378 are bounded starter-source counters.
  // Explicit NEW fresh zero policy, not an import or native runtime-state claim.
  Variables=Enumerable.Range(2968,80).Concat(new[]{3359,3378}).ToImmutableSortedDictionary(x=>x,_=>0);
 }
 public static GsFreshPartitionBootstrap CreateFresh(string character,int generation,string rootPolicy,ReadOnlySpan<byte> layoutSource,StarterPendantRewardContract male,StarterPendantRewardContract female)
 {
  if(!EquipmentLocationPlanner.Identity(character)||generation<=0||!EquipmentLocationPlanner.Identity(rootPolicy))throw Bad("binding");
  if(layoutSource.Length!=56090||Hash(layoutSource)!=LayoutSourceSha256||male is null||female is null||male.TaskId!=266||female.TaskId!=267||male.Item.IdentitySha256!=female.Item.IdentitySha256)throw Bad("source");
  var source=Hash(JsonSerializer.SerializeToUtf8Bytes(new{Version=1,LayoutSourceSha256,Male=male.IdentitySha256,Female=female.IdentitySha256,Fresh="82-explicit-zero-words",Execution="disabled"}));
  return new(character,generation,rootPolicy,source);
 }
 public byte[] Encode()=>JsonSerializer.SerializeToUtf8Bytes(new{Namespace,Version=1,CharacterId,Generation,RootPolicySha256,SourceIdentitySha256,Revision,EarnedExperience,ExecutionEnabled,Variables});
 // There is exactly one supported state per trusted fresh binding. Exact byte
 // equality intentionally rejects missing/extra/duplicate fields, alternate JSON
 // spellings, progress, receipts and all cross-owner/profile source substitutions.
 // The expected value must come from CreateFresh, not a client-deserialized object.
 public static GsFreshPartitionBootstrap Decode(ReadOnlySpan<byte> bytes,GsFreshPartitionBootstrap expected)
 {
  ArgumentNullException.ThrowIfNull(expected);
  if(bytes.Length>8192||!bytes.SequenceEqual(expected.Encode()))throw Bad("noncanonical_or_nonfresh");
  return expected;
 }
 static string Hash(ReadOnlySpan<byte> bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static InvalidDataException Bad(string reason)=>new("gs_fresh_partition_"+reason);
}
