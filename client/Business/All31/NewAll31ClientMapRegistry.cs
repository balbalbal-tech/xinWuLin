using System.Collections.ObjectModel;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.Client.Business;
public sealed record NewAll31ClientPrototypeRuntimeRule(uint PrototypeId,uint ModelId,double MaximumLeash);
public sealed class NewAll31ClientMapRegistry
{
 public uint MapId{get;}public uint RuntimeMapId=>1000000+MapId;
 public string SubsetSha256{get;}
 public string? RuntimePrototypePolicyId{get;private set;}
 public IReadOnlyDictionary<uint,MonsterRow> Candidates{get;}
 public IReadOnlyDictionary<uint,MonsterRow> ReadOnly{get;}
 private static readonly Dictionary<uint,string> Subsets=new(){
{1,"b79dd105198e67d8c8d14f775c77d341a39f1a5ac91f2f388e9da910837ab623"},
{2,"407f63d461017aab7a6459c3418b44204ed3e143ec4529e07e471ae14c158c4c"},
{3,"c4ae238d94e3939e0295afc8dea48acf438beb864d8dda1961b763f052266229"},
{4,"ab887bbf21034412fb71cf1bf3f343771b6e12ae977ee3bb58c781c1cef6061d"},
{5,"c942ad62ea091aa355bab9fae96cda6dc4197f7679fbb565913a4e2643294bb6"},
{7,"b0a4e8cc872048f9312992ca7caca6cd180a4e114ab45e0ceec571d0cb3ffa77"},
{8,"bde3dc16a1368563087074cee7d8a813279304d614776e2976439e8a5749751b"},
{9,"445fe7a1f9edb479ee996f04940874603bb126fcec265363059e97abedd83371"},
{12,"cebc79615cba2095e81c275d1aadac2a51b57a3d424bd20f5df20289b30cca71"},
{14,"6470f55ac95465b00b38c0d866f99bb4f7aa00ce13447a03f1d88ec15a696284"},
{22,"5db41b754d99d7b38687aa138c3afe7c508b99e5236662926b1946247406ca80"},
{25,"bce6d664e0b939560eae444d5071588259ca6491677617dcdab65cdf081ddc0f"},
{27,"7ccee96ed195d930e8c3d3a8cd2b061c473c9d178cba57e87fdda029f5a8a72b"},
{29,"0f72920552e984f901c640a5ca636099e1608fd1776360a8acfa8d8522c77205"},
{33,"9c1a3c28e3f39713e5349e7e4ab64ac96def432ca59a16051f08a66d4c86a25d"},
{34,"b5d113746054a425a6777b6cc25041cc05d8bcfb837f0fe2202632592b2865ef"},
{35,"a75d302008919e463d6f47252f71b698a5d66c7256bbeb2d67c0bf505c80578c"},
{36,"99a4b8dfb0a85ca88149938df7a177c45528017aecd44a11c38b900335b3293a"},
{37,"bf68abce40a340771eddc5d6167dc78066c5212e4feefef551e3df353b83cc44"},
{38,"bed0e70c7c1001ee1bf890bacbc372ead4948225a7e8200fa6102b2d46ded669"},
{39,"0b454d6ee89f2af7f6f73d22cbbe89f6d20b106c43229a780a40319cceaacbaf"},
{41,"5b79b61d9f0c2294e6cf2929b5ff7ed12b982f1eb532d2d2e1b0096f2172241a"},
{67,"060609dc6a46ba7b5e280079752406c0fa1630eff634a5dcd7fb0d7f00a49ebf"},
{71,"99d08b97d5f0868313769100e4d7308f3693c034917b133adb5ac554286f0d8f"},
{86,"f1b599e0771240a1cc62b48403af6d8552ee0bc20267ddbe34aadbead470cf02"},
{93,"2b0836ea1505fb6659aab2786a8c69dc01ec6f7feaa67e71d69bf9593cf121e3"},
{105,"20faeeb62175aebbfe198bf72fd7814352485447b4ecbd9c56ecbc53d7310f53"},
{107,"2c59b5a54b582af2de009f19f15d82e67e244afdfd4ddcd41035d15060459245"},
{134,"4b4882942c857b112ac4f6ec64a3ab3a4afea41b1a91b8ebbeb19f3d6c8cd724"},
{168,"6c3ae771d805bb4d6ced733e18acacdc80afa4ea1853e947f4afc7ff7dc6c9f5"},
{170,"bff8941b3a3e331272672aea2ea08a7192b984feda27b3bc32649e05dbd0ddbc"}};
 public NewAll31ClientMapRegistry(All31Registry registry,uint mapId)
 {
  MapId=mapId;if(!Subsets.TryGetValue(mapId,out var hash))throw new InvalidDataException("all31_client_unknown_map");SubsetSha256=hash;
  var rows=registry.ForMap(mapId);Candidates=new ReadOnlyDictionary<uint,MonsterRow>(rows.Where(r=>r.SourceJoinCombat&&!r.SourceUndead).ToDictionary(r=>r.EntityId));ReadOnly=new ReadOnlyDictionary<uint,MonsterRow>(rows.Where(r=>!r.SourceJoinCombat||r.SourceUndead).ToDictionary(r=>r.EntityId));
  if(Candidates.Count>930)throw new InvalidDataException("all31_client_target_budget");
 }
 // Separate, explicit display admission for the fresh-only runtime-hit Host profile.
 // Hash ALL original map rows (164 on map3); the 40 Wulai AI pilot is a different selection.
 // This is a semantic policy/source binding, not a preset resource-file hash gate.
 public static NewAll31ClientMapRegistry ForFieldPilot(All31Registry registry,uint mapId,string mode)
 {
  ArgumentNullException.ThrowIfNull(registry);
  if(mapId!=3||mode!=Jianxia2.Shared.ConfiguredWorld.NewConfiguredFieldAiProtocol.Mode)throw new InvalidDataException("field_client_registry_explicit_map3_mode");
  const string PolicyId="NEW-map3-source-identity-runtime-hit-v1";
  var semantic=new{RegistrySha256=All31Registry.FileSha256,PolicyId,MapId=mapId,SourceRows=registry.ForMap(mapId).OrderBy(x=>x.EntityId).ToArray()};
  string subset=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(semantic))).ToLowerInvariant();
  return new(registry,mapId,subset);
 }
 // Separate generic-v2 source/allow-set identity. Never downgrade to the v1 40-actor runtime policy.
 // Shape/order mirrors actual Core PrototypeRuntimePolicy; acceptance must compare its real DLL in tests.
 public static NewAll31ClientMapRegistry ForConfiguredField(All31Registry registry,uint mapId,string mode,string sourcePolicyIdentity,IReadOnlyCollection<NewAll31ClientPrototypeRuntimeRule> rules)
 {
  ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(rules);
  if(mapId!=3||mode!=Jianxia2.Shared.ConfiguredWorld.NewConfiguredFieldPresentationV2.Mode||!Jianxia2.Shared.ConfiguredWorld.NewConfiguredFieldPresentationV2.Hex(sourcePolicyIdentity,64))throw new InvalidDataException("field_v2_registry_explicit_source_policy");
  var owned=rules.ToArray();if(owned.Length is <1 or >16||owned.Any(r=>r is null)||owned.Select(r=>r.PrototypeId).Distinct().Count()!=owned.Length)throw new InvalidDataException("field_v2_registry_rules");var allowed=new Dictionary<uint,MonsterRow>();
  foreach(var rule in owned)
  {
   if(rule.PrototypeId==0||rule.ModelId==0||!double.IsFinite(rule.MaximumLeash)||rule.MaximumLeash is <2 or >12)throw new InvalidDataException("field_v2_registry_rule_budget");
   var rows=registry.ForMap(3).Where(x=>x.PrototypeId==rule.PrototypeId&&x.ModelId==rule.ModelId&&x.MapId==3&&x.RuntimeMapId==1000003&&x.SourceMapType==1&&x.Role=="Monster"&&x.SourceTable=="creature_spawn"&&x.SourceJoinCombat&&!x.SourceUndead&&!x.Placeholder).ToArray();if(rows.Length==0)throw new InvalidDataException("field_v2_registry_empty_rule");foreach(var row in rows)allowed.Add(row.EntityId,row);
  }
  if(allowed.Count is <1 or >96)throw new InvalidDataException("field_v2_registry_entity_budget");
  static string Hash<T>(T value)=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(value))).ToLowerInvariant();
  const string Family="NEW-map3-canonical-prototype-runtime-hit-v2";
  string identity=Hash(new{Version=2,Family,MapId=3u,SourcePolicyIdentity=sourcePolicyIdentity,Rules=owned.OrderBy(r=>r.PrototypeId).ToArray(),AllowedSourceRows=allowed.Values.OrderBy(r=>r.EntityId).ToArray()});string PolicyId=Family+":"+identity;
  string subset=Hash(new{RegistrySha256=All31Registry.FileSha256,PolicyId,MapId=mapId,SourceRows=registry.ForMap(mapId).OrderBy(x=>x.EntityId).ToArray()});return new(registry,mapId,subset){RuntimePrototypePolicyId=PolicyId};
 }
 // Explicit full-roster-v3 display factory. The validated canonical classifier determines
 // 156 dynamic / 8 static; the combat/health candidate set remains all original 164.
 internal static NewAll31ClientMapRegistry ForFullRosterFieldV3(All31Registry registry,string mode,FieldAi.NewFieldV3PolicySet policy)
 {
  if(mode!=Jianxia2.Shared.ConfiguredWorld.NewConfiguredFieldPresentationV3.Mode)throw new InvalidDataException("field_v3_registry_explicit_mode");
  var identity=FieldAi.NewFieldV3ClientMapIdentity.Create(registry,policy);
  return new(registry,3,identity.SubsetSha256){RuntimePrototypePolicyId=identity.PolicyId};
 }
 internal static NewAll31ClientMapRegistry ForMapScopedFieldV4(All31Registry registry,string mode,FieldAi.NewMapScopedFieldPolicySet policy)
 {
  if(mode!=Jianxia2.Shared.ConfiguredWorld.NewConfiguredMapScopedFieldPresentation.Mode)throw new InvalidDataException("field_map_scoped_registry_explicit_mode");
  var identity=FieldAi.NewFieldMapScopedClientMapIdentity.Create(registry,policy);
  return new(registry,policy.MapId,identity.SubsetSha256){RuntimePrototypePolicyId=identity.PolicyId};
 }
 private NewAll31ClientMapRegistry(All31Registry registry,uint mapId,string fieldSubset):this(registry,mapId){SubsetSha256=fieldSubset;}
 public string ReadOnlyReason(uint id)=>ReadOnly.TryGetValue(id,out var row)?(row.SourceUndead?"来源标记不死：当前NEW模式只读，不生成HP或击杀":"来源标记不可参战：当前NEW模式只读，不生成HP或击杀"):"当前地图没有此可攻击来源实体";
}
