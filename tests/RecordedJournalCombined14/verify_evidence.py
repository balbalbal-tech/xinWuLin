from pathlib import Path
import json,hashlib,re,ast
T=Path(__file__).resolve().parent;R=T.parents[1]
get=lambda p:json.loads(p.read_bytes());sha=lambda b:hashlib.sha256(b).hexdigest()
a=get(T/'evidence/controlled.json');k=get(T/'evidence/api-compile.json');b=get(T/'evidence/source-binding.json');r=get(T/'evidence/consumer-reconciliation.json')
def check(x):
 d=(R/x['path']).read_bytes();assert len(d)==x['bytes'] and sha(d)==x['sha256'],x['path'];return d
assert a['status']=='PASSED_CONTROLLED_COMBINED_FACADE' and a['groups']==14 and len(a['source_files'])==9
for x in a['source_files']:check(x)
assert a['fixed_dependency_ref']==b['fixed_dependency_ref']=='db8584b2fc6b8f5dca9004b35c61d86536125c71'
assert k['fixed_source_base']=='2c2812df9bf76f7223501eedb24ed5546d9828be'
assert not b['whole_final_candidate_in_main_at_preparation'] and len(b['candidate_files'])==3 and len(b['production_payload'])==2
for x in b['candidate_files']:
 check(x);assert x['path'].startswith('tests/RecordedJournalCombined14/candidate/')
 assert x in a['source_files']
assert b['publication_base']=='3df8c26aaf66b467c7da7d78c3eea54b2af4ee6f'
assert [x['path'] for x in b['production_payload']]==['client/UI/NewRecordedQuestJournalView.cs','client/Business/NewRecordedQuestJournalPresentation.cs']
for x in b['production_payload']:
 check(x);assert check(x)==check(next(y for y in b['candidate_files'] if y['path'].endswith('/candidate/'+x['path'])))
v=(R/b['production_payload'][0]['path']).read_text();old,new=b['view_replacement'];assert v.count(new)==1
p=(R/b['production_payload'][1]['path']).read_text();needle=b['presentation_addition_after']+b['presentation_addition'];assert p.count(needle)==1
for text,x in zip([v.replace(new,old),p.replace(needle,b['presentation_addition_after'])],b['production_before'],strict=True):
 data=text.encode();assert len(data)==x['bytes'] and sha(data)==x['sha256']
 assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==x['git_blob']
f=b['published_filter_dependency'];assert not f['included_as_production_update']
assert next(x for x in b['candidate_files'] if x['path'].endswith('/candidate/'+f['path']))['sha256']==f['sha256']
for rec in [a,k]:
 assert rec['historical_89156']=='UNKNOWN_AFTER_ENVIRONMENT_LOSS' and rec['seconds']<90
 for s in rec['commands']:assert s['exit_code']==0 and s['process_group_closed'] and s['termination_reason'] is None
 for x in rec['logs']:check(x)
logs={x['stage']+'.'+x['stream']:check(x) for x in a['logs']}
assert logs['journal.stdout']==('\n'.join(a['expected_lines'])+'\n').encode()
assert len(a['expected_lines'])==15 and all(l.startswith('CHECK ') for l in a['expected_lines'][:14])
assert a['expected_lines'][-1].startswith('PASS 14 ') and len(logs['journal.stdout'])==849
assert len(logs['compile.stdout'])==129 and logs['compile.stderr']==logs['journal.stderr']==b''
assert k['status']=='API_COMPILE_ONLY_PASSED_WITH_RECONCILED_CONSUMER' and not k['main_or_native_executed']
assert (k['base_files'],k['candidate_files'],k['known_client_sources'],k['global_usings'],k['references'],k['pins'],k['generated_files'])==(1839,1840,1534,1,167,2363,2480)
assert len(k['generator_roles'])==8 and sum(k['generator_roles'].values())==2480 and k['generator_roles']['Godot.SourceGenerators.ScriptRegistrarGenerator']==0
assert sum(v>0 for v in k['generator_roles'].values())==7
kl={x['stream']:check(x) for x in k['logs']};assert not kl['stderr']
assert len(re.findall(rb'\binfo CS9258:',kl['stdout']))==12 and not re.search(rb'\b(?:warning|error) [A-Z]+\d+:',kl['stdout'])
g={x['role']:check(x).decode() for x in k['generated_evidence']}
assert g['properties'].count('if (name == PropertyName.@filterMode)')==2 and '@hideCompleted' not in g['properties']
assert 'NewRecordedQuestJournalFilterMode' in g['serialization'] and '@filterMode' in g['serialization']
assert '[ScriptPathAttribute("res://UI/NewRecordedQuestJournalView.cs")]' in g['path']
assert r['original_status']=='FAILED' and r['corrected_status']=='PASSED_READONLY_RECONCILIATION'
assert r['original_frozen_consumer_unchanged'] and not r['new_SDK_execution_for_correction']
assert not r['Main_ScriptPath_generated'] and r['ScriptPath_role_files']==389 and r['ScriptPath_role_byte_equal_to_donor'] and len(r['Main_other_bridges'])==5
assert not k['Main_ScriptPath_generated'] and not k['equivalent_current_main_runtime_claim']
for name in ['prepare.py','verify_evidence.py']:
 tree=ast.parse((T/name).read_text());assert not any(isinstance(n,(ast.Import,ast.ImportFrom)) and any(a.name.split('.')[0] in ['subprocess','os','socket'] for a in n.names) for n in ast.walk(tree))
for p in [*T.rglob('*.json'),*T.rglob('*.log'),*T.rglob('*.md')]:assert (b'/' + b'workspace/') not in p.read_bytes()
print(json.dumps({'status':'PUBLIC_PROJECTION_CONSISTENT','sources':9,'combined_groups':14,'API_compile_only':True,'candidate_source_files':3,'production_updates':2,'no_runtime_executed_by_reader':True},sort_keys=True))
