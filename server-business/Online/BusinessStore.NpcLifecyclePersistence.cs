using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed partial class OnlineState
{
 [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]public MobileNpcLifecycleDomainV1? NpcLifecycleDomain{get;set;}
}
internal static class NpcLifecyclePersistence
{
 // Local NPC lifecycle storage mode. Global OnlineState.Version remains1.
 // 261 rejects this existing required Mode even after unknown fields are stripped.
 internal const string Mode="gs-business-lua55-online-npc-lifecycle-v1";
 internal static void Open(OnlineState state,MobileNpcLifecycleDomainV1? expected,bool existing)
 {
  if(expected is not null)OrdinaryGsLifecycleDomains.Current.Require(expected);
  if(!existing&&expected is not null){state.Mode=Mode;state.NpcLifecycleDomain=expected;}
  Validate(state);RequireExpected(state,expected);
 }
 internal static void Validate(OnlineState state)
 {
  if(state.Mode==BusinessStore.Mode){if(state.NpcLifecycleDomain is not null)throw new InvalidDataException("npc_lifecycle_header_in_legacy_mode");return;}
  if(state.Mode!=Mode||state.NpcLifecycleDomain is not {} domain)throw new InvalidDataException("npc_lifecycle_save_mode_or_header");
  OrdinaryGsLifecycleDomains.Current.Require(domain);
 }
 internal static void RequireExpected(OnlineState state,MobileNpcLifecycleDomainV1? expected)
 {
  Validate(state);
  if(state.NpcLifecycleDomain!=expected)throw new InvalidDataException("npc_lifecycle_fresh_or_matching_save_required");
 }
}
internal sealed partial class BusinessStore
{
 private readonly MobileNpcLifecycleDomainV1? openedNpcLifecycleDomain;
 internal MobileNpcLifecycleDomainV1? MobileBasicNpcLifecycleDomain=>openedNpcLifecycleDomain;
}
