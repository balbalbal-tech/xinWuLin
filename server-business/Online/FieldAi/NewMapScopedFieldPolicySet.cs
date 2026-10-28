using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// NEW source association is not an original AI assignment, level, or damage formula.
internal sealed record NewMapScopedFieldAttackReference(uint DisplaySpellId,uint SourceLevelRecordId,string AnimationKey,string SourceAnimation);
internal sealed record NewMapScopedFieldSourceBinding(uint PrototypeId,uint ModelId,string Resource,uint SourceAiScriptId,int RawChant,int RawChannel,int RawCast,int RawCleanup,NewMapScopedFieldAttackReference? Attack,bool OriginalAnimationClosureAvailable);
internal sealed record NewMapScopedFieldAttackRule(
 [property:JsonRequired] double ContactRange,[property:JsonRequired] int WindupMilliseconds,
 [property:JsonRequired] int RecoveryMilliseconds,[property:JsonRequired] int CooldownMilliseconds);
internal sealed record NewMapScopedFieldPrototypeRule(
 [property:JsonRequired] uint PrototypeId,[property:JsonRequired] uint SourceModelId,
 [property:JsonRequired] string MotionKind,[property:JsonRequired] string PresentationKind,
 [property:JsonRequired] double MovementSpeed,[property:JsonRequired] double LeashRange,
 [property:JsonRequired] NewMapScopedFieldAttackRule? Attack);
// Owned server descriptor. A future wire projection must not be accepted as this identity.
internal sealed record NewMapScopedFieldActor(uint EntityId,uint PrototypeId,uint SourceModelId,double SourceX,double SourceZ,bool SourceRespawn,string MotionKind,string PresentationKind,NewMapScopedFieldAttackReference? Attack);
internal sealed record NewMapScopedFieldPolicySelection(MonsterRow Identity,NewMapScopedFieldPrototypeRule Rule,NewMapScopedFieldSourceBinding Source,NewMapScopedFieldActor Presentation);
// One fully source-closed member of a bundle; no standalone network constructor.
internal sealed class NewMapScopedFieldPolicySet
{
 internal const string Profile="NEW-map93-full-roster-field-policy-v4",Mode="NEW-map93-full-roster-field-presentation-v4";
 internal const int MaximumActors=XinWuLin.All31Combat.PrototypeRuntimePolicy.MapScopedMaximumEntities;
 internal bool Enabled{get;}internal uint MapId{get;}internal string Identity{get;}
 internal IReadOnlyDictionary<uint,NewMapScopedFieldPolicySelection> Actors{get;}
 internal int DynamicActors=>Actors.Values.Count(x=>x.Rule.MotionKind=="NEW-Chase");
 internal int StaticActors=>Actors.Count-DynamicActors;
 internal NewMapScopedFieldPolicySet(bool enabled,uint mapId,Dictionary<uint,NewMapScopedFieldPolicySelection> actors,IReadOnlyCollection<NewMapScopedFieldPrototypeRule> rules)
 {
  Enabled=enabled;MapId=mapId;Actors=new ReadOnlyDictionary<uint,NewMapScopedFieldPolicySelection>(new Dictionary<uint,NewMapScopedFieldPolicySelection>(actors));
  Identity=Hash(new{Version=4,Profile,Mode,MapId=mapId,MaximumActors,Rules=rules.OrderBy(x=>x.PrototypeId),Actors=Actors.Values.OrderBy(x=>x.Identity.EntityId).Select(x=>new{x.Identity,x.Source,x.Presentation})});
 }
 internal NewMapScopedFieldPolicySelection? Select(MonsterRow actualRegistryIdentity)=>Enabled&&actualRegistryIdentity is not null&&Actors.TryGetValue(actualRegistryIdentity.EntityId,out var s)&&ReferenceEquals(s.Identity,actualRegistryIdentity)?s:null;
 internal static string Hash(object value)=>Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value,NewMapScopedFieldPolicyBundle.Json))).ToLowerInvariant();
}
