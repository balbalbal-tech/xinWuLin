#!/usr/bin/env python3
"""Read-only cross-catalog configuration completeness, not runtime acceptance."""
import argparse,hashlib,importlib.util,json,pathlib,subprocess,sys,tempfile
sys.dont_write_bytecode=True
_reader_cache=tempfile.TemporaryDirectory(prefix="configuration-readers-")
sys.pycache_prefix=_reader_cache.name

def digest(b):return hashlib.sha256(b).hexdigest()
def require(ok,reason):
 if not ok:raise ValueError(reason)
def main():
 p=argparse.ArgumentParser();p.add_argument('--root',type=pathlib.Path,required=True);p.add_argument('--dotnet',required=True);p.add_argument('--probe',required=True);p.add_argument('--map-verifier',required=True);p.add_argument('--map-definitions',required=True);p.add_argument('--map-binding-index',required=True);p.add_argument('--include-items',action='store_true');p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args();root=a.root.resolve()
 def unique(pairs):
  result={}
  for k,value in pairs:
   require(k not in result,'duplicate_json_property:'+k);result[k]=value
  return result
 lock=json.loads(pathlib.Path(__file__).with_name('inputs.lock.json').read_text(),object_pairs_hook=unique);require(lock['schemaVersion']==1,'lock_schema');seen_paths=set()
 for entry in lock['files']+(lock['optionalItemFiles'] if a.include_items else []):
  relative=pathlib.PurePosixPath(entry['path']);require(not relative.is_absolute() and '..' not in relative.parts and str(relative)==entry['path'] and str(relative) not in seen_paths,'lock_path_or_duplicate');seen_paths.add(str(relative))
  f=root/relative;require(f.is_file() and not f.is_symlink() and f.stat().st_size==entry['bytes'],'missing_or_wrong_size:'+str(relative));require(digest(f.read_bytes())==entry['sha256'],'pin:'+str(relative))
 spec=importlib.util.spec_from_file_location('monster_verify',root/'tools/source-monster-authoring/verify_configuration.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
 # Map verifier reconstructs exactly from source definitions and explicit bindings, rather than trusting counts.
 subprocess.run([a.dotnet,a.map_verifier,'verify',a.map_definitions,a.map_binding_index,str(root/'config/source-map-authoring/maps.v1.json.gz')],check=True,capture_output=True,text=True)
 monster_root=root/'config/source-monster-authoring';monsters=v.import_configuration(monster_root)
 spec=importlib.util.spec_from_file_location('unlinked_verify',root/'tools/source-monster-unlinked/verify_unlinked.py');u=importlib.util.module_from_spec(spec);spec.loader.exec_module(u)
 unlinked_file=root/'config/source-monster-unlinked/unlinked-components.v1.json.gz';unlinked=u.verify(monster_root,unlinked_file,root/'config/source-monster-unlinked/unlinked-components.v1.receipt.json')
 # Authenticate the original task files before the C# reader compares every decoded row/cell.
 pins=v.load(root/'tools/source-task-configuration/source-pins.json')
 for pin in pins['taskFiles']:
  path=root/'server-business/Online/StarterStory/Resources/original'/pin['path'];data=path.read_bytes()
  require(len(data)==pin['bytes'] and digest(data)==pin['sha256'],'task_source_pin')
  require(hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==pin['gitBlob'],'task_source_git_blob')
 with tempfile.TemporaryDirectory(prefix='config-completeness-') as temporary:
  probe=pathlib.Path(temporary)/'probe.json';npc_manifest=root/'config/source-npc-presentation/manifest.json'
  subprocess.run([a.dotnet,a.probe,str(root),digest(npc_manifest.read_bytes()),lock['skillDecodedSha256'],str(probe)]+(['--include-items'] if a.include_items else []),check=True,capture_output=True,text=True);summary=v.load(probe)
 revision=lock['sourceRevisionSha1'];maps=v.load(root/'config/source-map-authoring/maps.v1.json.gz');map_ids={}
 require(maps['sourceRevisionSha1']==revision and not maps['runtimeActivation'],'map_revision_or_activation')
 for m in maps['maps']:
  i=m['sourceGsMapId'];require(type(i)is int and i>0 and i not in map_ids and m['key']==revision+':'+str(i) and not m['runtimeActivation'],'map_key');map_ids[i]=m
 require(summary['npc']['source']['RevisionSha1']==revision and pins['sourceRevision']==revision,'cross_source_revision')
 require(summary['skill']['source']['commit']==revision,'skill_source_revision')
 npc_ids=set(summary['npc']['sourceRowIds']);require(len(npc_ids)==summary['npc']['imported'],'npc_duplicate_source_id')
 manifest=v.load(monster_root/'manifest.json');require(manifest['sourceRevisionSha1']==revision,'monster_revision');template_ids=set();placements={};fixed={};dyn=anchors=0
 def collect(m,rows,is_unlinked=False):
  require(m['sourceGsMapId'] in map_ids and m['sourceRevisionSha1']==revision,'placement_map_join')
  for n in rows:
   require(all(key in npc_ids for key in n['template']['candidateTemplateKeys']),'placement_npc_join')
   require(n['originKey'] not in fixed,'duplicate_combined_fixed_origin');fixed[n['originKey']]=(m['sourceGsMapId'],n,is_unlinked)
 for entry in manifest['files']:
  doc=v.load(monster_root/entry['path'])
  if entry['path'].startswith('templates-'):
   for t in doc['templates']:require(t['templateKey'] not in template_ids,'duplicate_template');template_ids.add(t['templateKey'])
  if entry['path'].startswith('placements-'):
   for m in doc['maps']:
    i=m['sourceGsMapId'];require(i not in placements and i in map_ids,'duplicate_or_unknown_placement_map');placements[i]=m
    if m.get('status')=='BLOCKED_STRICT_SOURCE_PARSE':continue
    collect(m,[n for r in m['regions'] for n in r['fixedNpcs']])
 require(template_ids==npc_ids,'monster_npc_template_set_mismatch');require(set(placements)==set(map_ids),'map_catalog_set_mismatch')
 extra=v.load(unlinked_file)
 for m in extra['maps']:collect(m,m['fixedRecords'],True)
 contacts=v.load(root/'config/source-task-authoring/contact-candidates.v1.json.gz');require(contacts['sourceRevisionSha1']==revision and not contacts['runtimeAdmissionChanged'],'task_contact_scope')
 task_ids=set(summary['task']['sourceIds']);seen_tasks=set();occurrences=0
 task_rows=v.load(root/'server-business/Online/StarterStory/Resources/source-task-configuration.v1.json.gz')['tables']['main'];task_by_id={t['id']:t for t in task_rows};require(len(task_by_id)==len(task_rows),'duplicate_task_main_id')
 for task in contacts['tasks']:
  require(task['taskId'] in task_ids and task['taskId'] not in seen_tasks,'task_contact_id');seen_tasks.add(task['taskId'])
  require(task['sourceLine']==task_by_id[task['taskId']]['line'],'task_contact_source_line');require(set(task['contacts'])=={'accept','finish'},'task_contact_phases')
  for phase,e in task['contacts'].items():
   require(e['rawNpcName']==task_by_id[task['taskId']]['cells'][3 if phase=='accept' else 4],'task_contact_source_name');seen_origins=set()
   require(e['sourceContact'] is None and e['automaticBindingAllowed'] is False,'unexpected_contact_admission')
   for c in e['candidates']:
    require(c['originKey'] in fixed and c['originKey'] not in seen_origins,'missing_or_duplicate_contact_origin');seen_origins.add(c['originKey']);mid,n,is_unlinked=fixed[c['originKey']]
    require(c['sourceGsMapId']==mid and c['mapKey']==revision+':'+str(mid),'contact_map_join')
    require(all(c[k]==val for k,val in n.items()),'contact_source_row_drift');require(c['displayName']==e['rawNpcName'],'contact_name_evidence');require(c['sourceLinkStatus']==('UNLINKED_SOURCE_RECORDS' if is_unlinked else 'STRICT_SOURCE_MAP_IMPORTED'),'contact_link_status');occurrences+=1
 require(seen_tasks==task_ids and len(fixed)==contacts['combinedFixedSourceRecords'],'contact_coverage')
 skill_ids=summary['skill']['sourceIds'];require(len(skill_ids)==len(set(skill_ids)) and all(type(i)is int and i>0 for i in skill_ids),'skill_source_ids')
 if a.include_items:require(summary['items']['sourceRevisionSha1']==revision,'item_source_revision')
 report={'schemaVersion':1,'status':'configuration-integrity-complete-not-runtime-acceptance','sourceRevisionSha1':revision,'catalogs':{
  'maps':{'imported':len(map_ids),'unknownClientAssociations':maps['blockedUnknownClientBindings'],'blockedRuntimeMaps':len(map_ids),'runtimeAdmissionGranted':False},
  'npc':{k:v for k,v in summary['npc'].items() if k not in ('sourceRowIds','source')},
  'monster':{'importedMaps':len(placements),'strictMaps':len(placements)-unlinked['unlinkedMaps'],'unlinkedBlockedMaps':unlinked['unlinkedMaps'],'dynamicRecords':monsters['dynamicRecords']+unlinked['dynamicRecords'],'nativeCandidateAnchors':monsters['nativeCandidateAnchors']+unlinked['nativeCandidateAnchors'],'fixedRecords':len(fixed),'runtimeAdmissionGranted':False},
  'task':{**{k:v for k,v in summary['task'].items() if k!='sourceIds'},'contactCandidateOccurrences':occurrences,'explicitContactsAdmitted':0},
  'skill':{k:v for k,v in summary['skill'].items() if k not in ('sourceIds','source')}},'crossReferences':'exact revision/map IDs, template row IDs, fixed origin records and task IDs verified; unresolved semantics retained','optionalItems':summary['items'] if a.include_items else 'not-requested-not-checked','functionalTestsRun':False}
 a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps(report,ensure_ascii=False))
if __name__=='__main__':main()
