#!/usr/bin/env python3
"""Build name-associated source-origin evidence, never automatic NPC contact bindings."""
import argparse,collections,gzip,hashlib,importlib.util,json,pathlib

def main():
 p=argparse.ArgumentParser();p.add_argument('--monster-root',type=pathlib.Path,required=True);p.add_argument('--monster-verifier',type=pathlib.Path,required=True);p.add_argument('--task-provenance',type=pathlib.Path,required=True);p.add_argument('--unlinked-file',type=pathlib.Path,required=True);p.add_argument('--unlinked-receipt',type=pathlib.Path,required=True);p.add_argument('--unlinked-verifier',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
 spec=importlib.util.spec_from_file_location('monster_verify',a.monster_verifier);v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
 proof=v.import_configuration(a.monster_root)
 manifest_bytes=(a.monster_root/'manifest.json').read_bytes();manifest=json.loads(manifest_bytes);tasks=v.load(a.task_provenance);names=collections.defaultdict(list);blocked=[]
 if tasks['sourceRevisionSha1']!=manifest['sourceRevisionSha1']:raise ValueError('source_revision_mismatch')
 for f in manifest['files']:
  if not f['path'].startswith('placements-'):continue
  for m in v.load(a.monster_root/f['path'])['maps']:
   if m.get('status')=='BLOCKED_STRICT_SOURCE_PARSE':blocked.append({'sourceGsMapId':m['sourceGsMapId'],'reason':m['reason']});continue
   for region in m['regions']:
    for npc in region['fixedNpcs']:
     names[npc['displayName']].append({'mapKey':manifest['sourceRevisionSha1']+':'+str(m['sourceGsMapId']),'sourceGsMapId':m['sourceGsMapId'],'sourceLinkStatus':'STRICT_SOURCE_MAP_IMPORTED',**npc})
 spec=importlib.util.spec_from_file_location('unlinked_verify',a.unlinked_verifier);u=importlib.util.module_from_spec(spec);spec.loader.exec_module(u)
 unlinked_proof=u.verify(a.monster_root,a.unlinked_file,a.unlinked_receipt);unlinked=v.load(a.unlinked_file)
 if unlinked['sourceRevisionSha1']!=manifest['sourceRevisionSha1']:raise ValueError('unlinked_revision_mismatch')
 for m in unlinked['maps']:
  for npc in m['fixedRecords']:
   names[npc['displayName']].append({'mapKey':m['sourceMapKey'],'sourceGsMapId':m['sourceGsMapId'],'sourceLinkStatus':'UNLINKED_SOURCE_RECORDS','mapBlocker':m['originalBlocker'],**npc})
 origins=[n['originKey'] for rows in names.values() for n in rows]
 if len(origins)!=len(set(origins)) or len(origins)!=proof['fixedRecords']+unlinked_proof['fixedRecords']:raise ValueError('combined_fixed_origins')
 out=[];matched=0
 for t in tasks['tasks']:
  endpoints={}
  for phase,contact in t['contacts'].items():
   candidates=sorted(names.get(contact['rawNpcName'],[]),key=lambda n:(n['sourceGsMapId'],n['originKey']));reasons=['name_association_only','source_script_dispatch_not_proved','explicit_contact_selection_required']
   if not candidates:reasons.append('no_fixed_source_name_candidate_in_imported_maps')
   elif len(candidates)>1:reasons.append('ambiguous_multiple_source_origins')
   else:matched+=1
   if any(n['sourceLinkStatus']=='UNLINKED_SOURCE_RECORDS' for n in candidates):reasons.append('contains_unlinked_source_map_candidates')
   endpoints[phase]={'rawNpcName':contact['rawNpcName'],'sourceContact':None,'candidates':candidates,'blockedReasons':reasons,'automaticBindingAllowed':False}
  out.append({'taskId':t['taskId'],'sourceLine':t['sourceLine'],'contacts':endpoints})
 document={'schemaVersion':1,'classification':'source-task-contact-candidates-not-admission','sourceRevisionSha1':manifest['sourceRevisionSha1'],'monsterManifestSha256':hashlib.sha256(manifest_bytes).hexdigest(),'taskProvenanceGzipSha256':hashlib.sha256(a.task_provenance.read_bytes()).hexdigest(),'placementCoverage':proof,'unlinkedPlacementCoverage':unlinked_proof,'unlinkedReceiptSha256':hashlib.sha256(a.unlinked_receipt.read_bytes()).hexdigest(),'combinedFixedSourceRecords':len(origins),'blockedMaps':blocked,'tasks':out,'runtimeAdmissionChanged':False}
 a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_bytes(gzip.compress((json.dumps(document,ensure_ascii=False,separators=(',',':'))+'\n').encode(),mtime=0));print(json.dumps({'tasks':len(out),'singleCandidateEndpointsNotBound':matched,'blockedMaps':len(blocked),'bytes':a.output.stat().st_size}))
if __name__=='__main__':main()
