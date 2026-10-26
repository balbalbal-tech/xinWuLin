using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

// Only the actual production pure policy is executed with synthetic DTO inputs.
// No facade, network, UI, server, inventory application, or save is instantiated.
var names=new List<string>();
void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);names.Add(name);}
const long issued=2_000_000_000_000,expires=issued+60_000;
const string token="contact-one",newToken="contact-two";
var rows=new[]{new MobileWeaponSupplyStatus{Ordinal=1,Type=1001,CanClaim=true},
    new MobileWeaponSupplyStatus{Ordinal=2,Type=1010,Claimed=true,WireGuid=123,BagSlot=9}};
var initial=new MobileIronSpearState{RequestId="fixture-open",CharacterId=7,Generation=2,
    MovementSession="fixture-scope",PositionRevision=31,PreviewRevision=12,SpearRevision=0,
    Enabled=true,Saved=true,Claimed=false,CanClaim=true,ContactToken=token,ContactExpiresUnixMs=expires,
    SupplyCatalogVersion=1,SupplyRevision=4,Supplies=rows};
byte[] input=WireJson.Encode(initial);
MobileIronSpearState? Expire(MobileIronSpearState? state,bool pending,long now)=>MobileIronSpearContactLifetime.Expire(state,pending,now);
bool Current(MobileIronSpearState? state,string? candidate,long now)=>MobileIronSpearContactLifetime.HasCurrentContact(state,candidate,now);
Check(Expire(null,false,expires) is null,"null_snapshot_not_invented");
Check(!Current(null,token,issued),"null_snapshot_cannot_submit_claim");
Check(ReferenceEquals(initial,Expire(initial,false,issued)),"issued_contact_keeps_snapshot_identity");
Check(ReferenceEquals(initial,Expire(initial,false,expires-1)),"59999ms_contact_preserved");
Check(Current(initial,token,expires-1),"59999ms_exact_token_can_pass_contact_gate");
Check(!Current(initial,newToken,expires-1),"different_token_rejected_even_before_expiry");
Check(!Current(initial,null,expires-1),"missing_request_token_rejected");
Check(!Current(initial,"",expires-1),"empty_request_token_rejected");
Check(!Current(initial,token,expires),"60000ms_claim_gate_closed_at_exact_boundary");
Check(!Current(initial,token,expires+1),"60001ms_claim_gate_closed");
var revoked=Expire(initial,false,expires)!;
Check(!ReferenceEquals(initial,revoked),"expiry_produces_distinct_revoked_presentation");
Check(initial.CanClaim&&initial.ContactToken.Length>0&&initial.Supplies![0].CanClaim,"source_fixture_had_old_button_capability_fields");
Check(!revoked.CanClaim&&revoked.ContactToken.Length==0&&revoked.ContactExpiresUnixMs==0,"expired_spear_button_capability_fields_revoked");
Check(revoked.Supplies!.All(row=>!row.CanClaim),"expired_catalog_buttons_revoked");
Check(revoked.Supplies!.Count==rows.Length,"catalog_rows_not_removed");
Check(revoked.Supplies![0].Type==rows[0].Type&&revoked.Supplies[0].Ordinal==rows[0].Ordinal,"unclaimed_row_identity_preserved");
Check(ReferenceEquals(revoked.Supplies![1],rows[1]),"already_disabled_claimed_row_identity_preserved");
Check(revoked.Supplies![1].Claimed&&revoked.Supplies[1].WireGuid==123&&revoked.Supplies[1].BagSlot==9,"claimed_inventory_record_preserved");
Check(revoked.SpearRevision==initial.SpearRevision&&revoked.PreviewRevision==initial.PreviewRevision&&revoked.SupplyRevision==initial.SupplyRevision,"all_ownership_revisions_preserved");
Check(revoked.CharacterId==initial.CharacterId&&revoked.Generation==initial.Generation&&revoked.MovementSession==initial.MovementSession&&revoked.PositionRevision==initial.PositionRevision,"all_owner_fields_preserved");
Check(revoked.RequestId==initial.RequestId&&revoked.Enabled==initial.Enabled&&revoked.Saved==initial.Saved&&revoked.Code==initial.Code,"receipt_status_not_changed_to_failure_or_success");
var restored=revoked with{CanClaim=initial.CanClaim,ContactToken=initial.ContactToken,ContactExpiresUnixMs=initial.ContactExpiresUnixMs,Supplies=initial.Supplies};
Check(input.SequenceEqual(WireJson.Encode(restored)),"only_permitted_contact_fields_change");
Check(input.SequenceEqual(WireJson.Encode(initial))&&rows[0].CanClaim,"input_and_nested_rows_not_mutated");
Check(ReferenceEquals(revoked,Expire(revoked,false,expires+1)),"repeated_tick_is_identity_stable");
Check(ReferenceEquals(revoked,Expire(revoked,false,issued)),"clock_rollback_does_not_rearm_revoked_token");
Check(!Current(revoked,token,issued),"revoked_token_rejected_after_clock_rollback");
Check(!Current(Expire(initial,false,expires),token,expires),"second_submit_tick_blocks_preconstructed_old_token");
Check(ReferenceEquals(initial,Expire(initial,true,expires+30_000)),"inflight_old_contact_preserved_for_correlated_receipt");
Check(!Current(initial,token,expires+30_000),"pending_preservation_does_not_extend_contact_submission_authority");
var reopened=initial with{RequestId="fixture-new-open",ContactToken=newToken,ContactExpiresUnixMs=expires+60_000};
Check(ReferenceEquals(reopened,Expire(reopened,false,expires+1)),"new_open_input_uses_new_expiry");
Check(Current(reopened,newToken,expires+1),"new_open_exact_token_passes_contact_gate");
Check(!Current(reopened,token,expires+1),"old_token_not_valid_after_reopen");
Check(!Current(reopened,newToken,expires+60_000),"new_open_still_has_finite_boundary");
var confirmed=initial with{RequestId="fixture-confirmed-claim",ContactToken="",ContactExpiresUnixMs=0,CanClaim=false,
    Claimed=true,WireGuid=0x40000007,BagSlot=3,SpearRevision=1,PreviewRevision=13};
Check(ReferenceEquals(confirmed,Expire(confirmed,false,expires+90_000)),"late_confirmed_claim_input_is_not_retired_or_cleared");
Check(confirmed.Claimed&&confirmed.WireGuid==0x40000007&&confirmed.BagSlot==3,"confirmed_claim_history_survives_old_contact_expiry");
var noContact=initial with{ContactToken="",ContactExpiresUnixMs=0,CanClaim=false,Supplies=null};
Check(ReferenceEquals(noContact,Expire(noContact,false,expires)),"no_contact_read_state_preserved_for_state_open_flow");
Check(!Current(noContact,"",issued),"no_contact_read_state_cannot_authorize_claim");
var legacy=initial with{SupplyCatalogVersion=0,SupplyRevision=0,Supplies=null};
Check(Expire(legacy,false,expires) is{Supplies:null,CanClaim:false,SupplyCatalogVersion:0},"legacy_single_spear_null_catalog_preserved");
var claimed=initial with{Claimed=true,CanClaim=false,WireGuid=0x40000007,BagSlot=-1,SpearRevision=8};
var claimedRevoked=Expire(claimed,false,expires)!;
Check(claimedRevoked.Claimed&&claimedRevoked.WireGuid==claimed.WireGuid&&claimedRevoked.BagSlot==-1&&claimedRevoked.SpearRevision==8,"equipped_confirmed_spear_record_not_removed");
Check(!claimedRevoked.Supplies!.Any(row=>row.CanClaim),"other_catalog_claims_expire_even_when_spear_owned");
Check(!Current(initial with{ContactExpiresUnixMs=0},token,issued),"zero_expiry_not_authorized");
Check(Expire(initial with{ContactExpiresUnixMs=0},false,issued) is{ContactToken:"",CanClaim:false},"zero_expiry_revoked_fail_closed");
Check(Current(initial with{ContactExpiresUnixMs=long.MaxValue},token,long.MaxValue-1),"large_timestamps_no_add_subtract_overflow");
Check(!Current(initial with{ContactExpiresUnixMs=long.MaxValue},token,long.MaxValue),"long_max_exact_boundary_closed");
Check(!Current(initial with{ContactExpiresUnixMs=issued+17},token,issued+17),"uses_server_expiry_not_local_hardcoded_sixty_seconds");
Console.WriteLine(JsonSerializer.Serialize(new{status="MOBILE_WEAPON_CONTACT_LIFETIME_PURE_PASS",checks=names.Count,names,
    sharedAssemblySha256=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(typeof(MobileIronSpearState).Assembly.Location))).ToLowerInvariant(),
    actualFacadeExecuted=false,uiExecuted=false,networkStarted=false,hostStarted=false,grantExecuted=false,saveExecuted=false}));
