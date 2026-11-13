"""Verify saved, projected evidence only. No build/runtime, network or live source checks."""
from pathlib import Path
import hashlib,json,copy,re,sys,collections
ROOT=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
load=lambda n:json.loads((ROOT/n).read_text())
HEAD='3d0b64e70b408e7a9dcf52c47544ed9ee8a8e3b9'
TREE='d1d6864c36193ffb68ae9f37e86f71f3c33aff9a'
def validate(build,source,raw,bridges,dependencies,stdout,stderr):
 assert build['fixed_commit']==source['fixed_commit']==raw['fixed_commit']==HEAD
 assert build['fixed_tree']==source['fixed_tree']==TREE
 assert build['production_candidate_files']==source['production_candidate_files']==0
 assert build['compile']['status']=='PASSED'and build['compile']['exit_code']==0
 assert build['compile']['process_group_closed']is True and build['compile']['termination_reason']is None
 assert build['compile']['seconds']==39.184 and build['compile']['csc_seconds']==38.679
 assert build['compile']['diagnostics']==dict(info=12,warnings=0,errors=0)
 assert build['budgets']==dict(csc_seconds=60,whole_seconds=90,managed_GC_heap_bytes=3221225472,log_cap_bytes=8388608,OS_RSS_or_disk_quota=False)
 assert build['not_full_repository_or_resource_build']is True and build['DLL_loaded']is False and build['native_Main_Host_Auth_Store_executed']is False
 assert len(stdout.splitlines())==12 and all(b': info CS9258:'in x for x in stdout.splitlines())and stderr==b''
 for name,b in [('stdout',stdout),('stderr',stderr)]:
  assert build['logs'][name]['public_bytes']==len(b)and build['logs'][name]['public_sha256']==sha(b)
 assert build['logs']['stdout']['source_root_substitutions']==12
 assert source['known_files']==1844 and source['Client_component_cs']==1538 and source['Shared_cs']==302 and source['projects']==4
 assert source['compiler_wrapper_sources']==1 and source['full_source_manifest_included']is False
 assert len(source['publication_steps'])==6 and [x['total_changed_paths']for x in source['publication_steps']]==[33,38,68,2,19,28]
 assert [len(x['production_delta'])for x in source['publication_steps']]==[1,1,3,0,0,1]
 previous='48bd3320c8618d1750d2b0df22069da374cd4103'
 for s in source['publication_steps']:assert s['parent']==previous;previous=s['commit']
 assert previous==HEAD
 changed=[d for s in source['publication_steps']for d in s['production_delta']]
 assert len(changed)==6==len({x['path']for x in changed})
 bound={r['path']:r for r in source['selected_whole_source_identities']}
 assert len(bound)==9
 for r in changed:assert r['after']==bound[r['path']]['git_blob']
 assert len(dependencies['references'])==167==len({x['name']for x in dependencies['references']})
 assert dependencies['sdk']['version']=='8.0.428'and dependencies['sdk']['pinned_files']==361
 assert dependencies['reused_libraries']['original_overall_status']=='FAILED'
 assert dependencies['reused_libraries']['original_stage_exit_codes']==[0,0,0,-6]
 assert dependencies['reused_libraries']['matching_Shared_source_files']==302
 assert len(dependencies['reused_libraries']['artifacts'])==6
 assert len(dependencies['official_package_members'])==2
 assert raw['source_documents']==1539 and raw['generated_documents']==2480 and raw['embedded_documents']==4019
 assert raw['loaded_memory_identity_or_hash']is False and raw['IL_semantics_proven']is False and raw['CLR_or_native_executed']is False
 assert raw['assembly_identity']['mvid']=='758d2c98-be43-487c-96f6-2197a618c648'
 assert raw['assembly_identity']['name']=='Jianxia2.Client'
 assert raw['PE_SHA256']==build['artifacts'][0]['sha256']and raw['PDB_SHA256']==build['artifacts'][1]['sha256']
 assert raw['PE_CodeView']['path']=='@WINDOW@/Jianxia2.Client.pdb'
 methods=raw['selected_method_bindings'];assert len(methods)==20==len({x['method_rid']for x in methods})
 counts=collections.Counter((x['type'],x['method'])for x in methods)
 assert len(counts)==18
 assert sorted(n for n in counts.values())==[1]*16+[2,2]
 assert counts['Jianxia2.Client.UI.ConfiguredWorldMapView','BuildWindow']==2
 assert counts['Jianxia2.Client.UI.ConfiguredWorldMapView','BuildDetail']==2
 for x in methods:
  assert x['RVA']>0 and x['document_rid']>0 and x['source_sha256']==bound[x['repository_path']]['sha256']
  assert re.fullmatch('[0-9a-f]+',x['signature_blob'])
 assert len(raw['selected_documents'])==9
 for x in raw['selected_documents']:
  p=x['repository_path'];assert x['embedded']is True and x['generated']is False and x['sha256']==bound[p]['sha256']and x['bytes']==bound[p]['bytes']
 assert raw['complete_document_list_included']is False
 specs=bridges['method_fragments'];assert len(specs)==11
 for s in specs:
  assert s['declaration']['text'].count('StringName @'+s['method']+' = "'+s['method']+'";')==1
  t=s['dispatch']['text'];assert t.count('if (method == MethodName.@'+s['method']+' && args.Count == '+str(s['arity'])+') {')==1
  assert t.count(s['call'])==1 and 'return true;'in t
  for part in ['declaration','dispatch']:
   d=s[part];b=d['text'].encode();assert d['byte_end']-d['byte_start']==len(b)and d['sha256']==sha(b)
 assert sorted(x['method']for x in specs)==sorted(['BuildWindow','BuildDetail','RefreshPortalIntentNotice','RetireRouteFirstLocation','ResetIndependentSkillSync','ProcessIndependentSkills','RenderCombatTestItems','SetCombatTestItemsBusy','_UnhandledKeyInput','ReadNpc','RefreshNpcReadPendingNotice'])
 assert len(bridges['script_paths'])==2
 for x in bridges['script_paths']:assert '[ScriptPathAttribute("res://'+x['repository_path'][7:]+'")]'in x['fragment']['text']
 assert bridges['ordinary_DTO_bridge_counts']=={'ObserveCombatTestItems':0,'HandleIndependentSkillPacket':0}
 assert bridges['full_generated_sources_included']is False
 return dict(status='SAVED_3D0_INTEGRATION_RECORDS_CONSISTENT',production_candidate_files=0,compile_seconds=39.184,source_documents=1539,embedded_documents=4019,method_bodies=20,bridge_fragments=11,executed_compiler_or_native=False,rebuilt_or_reread_PE_PDB=False,proof_scope='Saved-record consistency only; not an independently repeated build or PE inspection.')
def models(objs,stdout,stderr):
 b,s,r,g,d=objs;bad=[]
 def edit(index,fn):
  x=copy.deepcopy(objs);fn(x[index]);bad.append(x)
 edit(0,lambda x:x['compile'].update(exit_code=1))
 edit(0,lambda x:x.update(DLL_loaded=True))
 edit(0,lambda x:x['compile']['diagnostics'].update(warnings=1))
 edit(0,lambda x:x.update(fixed_commit='0'*40))
 edit(1,lambda x:x.update(known_files=1843))
 edit(1,lambda x:x['publication_steps'][0].update(parent='0'*40))
 edit(1,lambda x:x['selected_whole_source_identities'][0].update(sha256='0'*64))
 edit(2,lambda x:x['selected_method_bindings'].pop())
 edit(2,lambda x:x['selected_method_bindings'][0].update(RVA=0))
 edit(2,lambda x:x.update(embedded_documents=4018))
 edit(2,lambda x:x.update(loaded_memory_identity_or_hash=True))
 edit(3,lambda x:x['ordinary_DTO_bridge_counts'].update(ObserveCombatTestItems=1))
 edit(3,lambda x:x['method_fragments'][0]['dispatch'].update(text='wrong'))
 edit(4,lambda x:x['references'].pop())
 edit(4,lambda x:x['reused_libraries'].update(original_overall_status='PASSED'))
 for x in bad:
  try:validate(*x,stdout,stderr)
  except (AssertionError,KeyError):pass
  else:raise AssertionError('invalid saved record accepted')
 return len(bad)
def run(selftest=False):
 for row in load('PUBLIC-FILES.json'):
  p=ROOT/row['path'];b=p.read_bytes();assert p.resolve().is_relative_to(ROOT)and len(b)==row['bytes']and sha(b)==row['sha256']
 objs=[load('evidence/'+n+'.json')for n in ['build','source','raw','bridges','dependencies']]
 out=(ROOT/'evidence/compiler.stdout.txt').read_bytes();err=(ROOT/'evidence/compiler.stderr.txt').read_bytes()
 result=validate(*objs,out,err)
 if selftest:result['negative_models']=models(objs,out,err)
 return result
if __name__=='__main__':print(json.dumps(run('--selftest'in sys.argv),ensure_ascii=False,sort_keys=True))
