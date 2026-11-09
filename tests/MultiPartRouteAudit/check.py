#!/usr/bin/env python3
"""Read-only structural audit, not a compiler or authentication/network test."""
import hashlib,json,pathlib,sys
root=pathlib.Path(sys.argv[1]); candidate=pathlib.Path(sys.argv[2]); report={}; checks=[]
def source(rel):
 p=root/rel; data=p.read_bytes(); text=data.decode('utf-8-sig'); report[rel]={'sha256':hashlib.sha256(data).hexdigest(),'bytes':len(data)}; return text
s=source('server-business/Online/New_ConfiguredManualLevelWorldSave.cs')
h=source('server-business/Online/New_ConfiguredWorldHost.cs')
f=source('server-business/Online/CharacterDirectory/NewOrdinaryCharacterWorldRootFactory.cs')
a=source('server-business/Online/CharacterDirectory/NewOrdinaryCharacterSelectionAuthorization.cs')
t=source('server-business/Online/TrainingEquipment/NewTrainingEquipmentSession.cs')
c=source('server-business/Online/New_ConfiguredManualLevelCombatSession.cs')
j=source('server-business/All31ManualLevelAggregate/store/MapJournal.cs')
def check(name,value):
 assert value,name
 checks.append(name)
check('world_selector_no_schema15', 'multiPartEquipment' not in s and 'schemaVersion=trainingDamage?14:trainingEquipment?13:12' in s)
check('named_careers_policy_still_requires_training_damage', 'if(!trainingDamage||!normalCreation.Named||normalCreation.CreationPolicyId!=' in s)
check('root_factory_explicit_training_damage', 'proximity,trainingDamage:true)' in f and 'trainingEquipment=NewTrainingEquipmentProtocol.Mode' in f)
check('token_auth_binds_only_after_fixed_time_match','CryptographicOperations.FixedTimeEquals' in s and 'if(ok)BindAuthorizedOwner();return ok;' in s)
check('directory_auth_consumes_before_bind','if(!authorization.Consume(this,transport,selectionId,accessToken))return false;BindAuthorizedOwner();' in s)
check('handoff_scope_transport_root_one_use',all(x in a for x in ['consumed||!ReferenceEquals(actual,save)','!ReferenceEquals(actualTransport,transport)','selectionId!=Result.SelectionId','accessToken!=""','Stopwatch.GetElapsedTime(issued)>TimeSpan.FromSeconds(15)','state.AggregateSha256!=rootHash','consumed=true;return true;']))
check('generation_allocated_after_auth','ConnectionGeneration=checked(state.ConnectionGeneration+1)' in s)
check('negotiate_before_authorize_before_worldentry_before_equipment', h.index('bool equipmentNegotiated=')<h.index('manualSave.AuthorizeDirectorySelection')<h.index('INewConfiguredAll31CombatSession? all31=CreateAll31(current);')<h.index('using var equipment=equipmentNegotiated?'))
check('legacy_route_still_schema14','bool equipmentProfile=manualSave?.Aggregate.IsTrainingDamageProfile==true;' in h and 'NewTrainingEquipmentProtocol.Request&&equipment is not null' in h)
check('live_legacy_scope_uses_root_pose_life_generation',all(x in t for x in ['root.ConnectionGeneration!=connection','root.Position.MapEpoch!=p.MapEpoch','l.WorldRevision!=p.Revision','l.AggregateSha256!=root.AggregateSha256']))
check('legacy_unknown_outcome_stops_host','if(equipment.IsFaulted||save.IsFaulted)break;' in h)
codec=(candidate/'shared/New_MultiPartEquipmentProtocol.cs').read_text(); service=(candidate/'server-business/Online/SourceItems/MultiPartEquipmentService.cs').read_text()
check('candidate_no_opcode_or_claim','const ushort' not in codec and 'enum NewMultiPartOperation:byte { Prepare,Confirm,Cancel }' in codec)
check('candidate_service_needs_post_entry_generation', 'connection=root.ConnectionGeneration;' in service and 'root.ConnectionGeneration!=connection' in service)
check('entry_passes_authenticated_generation_to_journal','()=>new(previous.CharacterId,save.ConnectionGeneration,NewConfiguredQuest1201Save.Stored(Current()),OwnerAlive)' in c)
check('entry_commit_persists_generation','connectionGeneration:context.ConnectionGeneration' in j and 'leaseConnectionGeneration=context.ConnectionGeneration;' in j)
check('candidate_absent_from_live_host', 'MultiPartEquipmentService' not in h and 'NewMultiPartEquipmentProtocol' not in h)
print(json.dumps({'kind':'structural-only-not-runtime-verification','checks':checks,'source_files':report},indent=2))
