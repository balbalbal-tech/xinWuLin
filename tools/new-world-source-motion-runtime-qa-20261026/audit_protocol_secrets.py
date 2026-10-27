#!/usr/bin/env python3
"""Fail closed on newly introduced unclassified string wire fields before runtime capture."""
import argparse,hashlib,json,re
from pathlib import Path
from capability_redaction import bearer_key,bearer_collection_key
PUBLIC={
 'PolicyId':'public NEW policy identifier',
 'SourceQuestRowSha256':'source quest canonical digest',
 'QuestInstance':'public task instance audit id',
 'ExplorationEvent':'public committed exploration audit id',
 'SubmissionEvent':'public committed submission audit id',
 'EventId':'public committed event audit id',
 'Notice':'explicit NEW replacement warning text',
 'ButtonText':'explicit confirmation UI label',
 'SourceTargetSha256':'pinned target source digest',
 'HashDomain':'public digest domain identifier',
 'Role':'public source entity role',
 'SourceTable':'public source table identity',
 'Kind':'response versus progress envelope discriminator',
 'Mode':'public isolated profile identifier',
 'CapabilityAction':'allowed operation name, not the bearer capability',
 'CombatInstanceId':'audit instance identity, not an authentication grant',
 'RegistrySha256':'source registry digest',
 'SnapshotSha256':'health content digest',
 'Code':'server outcome status',
 'CombatCheckpoint':'committed combat digest',
 'Action':'requested operation name, not capability',
 'Phase':'server task lifecycle state',
 'AggregateSha256':'committed aggregate digest',
 'ReceiptSha256':'public durable receipt digest',
 'CheckpointSha256':'committed state digest',
 'MutationSha256':'public mutation digest',
 'CharacterId':'authenticated subject identifier, not authentication token',
 'PolicySha256':'pinned public policy digest',
 'SourceQuestSha256':'pinned public source row digest',
 'SourceRecordSha256':'pinned public source identity digest',
 'SourceNpcRecordSha256':'pinned public NPC source identity digest',
 'ReceiptId':'public immutable transaction receipt identity',
 'DeathId':'public server death audit identity, not kill authority',
 'DeathReceiptId':'public server death audit identity, not kill authority',
}
def audit(path):
 text=path.read_text();rows=[];unknown=[]
 for record,body in re.findall(r'public sealed record\s+(\w+)\s*\((.*?)\);',text,re.S):
  for type_,name in re.findall(r'\b((?:string|Guid)(?:\[\])?\??)\s+(\w+)\s*(?:[=,]|$)',body):
   if bearer_key(name) or bearer_collection_key(name):kind='bearer_redacted'
   elif name in PUBLIC:kind='public_audit_or_enum'
   else:kind='UNCLASSIFIED';unknown.append(record+'.'+name)
   rows.append({'record':record,'type':type_,'field':name,'classification':kind,'meaning':PUBLIC.get(name,'ephemeral bearer, value not persisted')})
 assert rows,'no_record_string_fields_parsed'
 assert not unknown,'new_wire_strings_require_review:'+','.join(unknown)
 return {'status':'PASS_ALL_WIRE_STRING_FIELDS_CLASSIFIED','sourceSha256':hashlib.sha256(path.read_bytes()).hexdigest(),'fields':rows,'engineStarted':False,'listenersStarted':False}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('protocol',type=Path);a=p.parse_args();print(json.dumps(audit(a.protocol),indent=2))
