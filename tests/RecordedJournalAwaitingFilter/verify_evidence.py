"""Read-only public evidence check, not a C# rerun or runtime attestation."""
from pathlib import Path
import json,hashlib,re,ast
T=Path(__file__).resolve().parent;R=T.parents[1]
get=lambda p:json.loads(p.read_bytes());sha=lambda b:hashlib.sha256(b).hexdigest()
a=get(T/'evidence/controlled.json');k=get(T/'evidence/known-client.json');b=get(T/'evidence/source-binding.json')
def check(x):
 data=(R/x['path']).read_bytes();assert len(data)==x['bytes'] and sha(data)==x['sha256'],x['path'];return data
assert a['status']=='PASSED_CONTROLLED_MANAGED_FACADE' and a['groups']==8 and len(a['source_files'])==9
for x in a['source_files']:check(x)
for x in b['production_identities']:check(x)
assert a['fixed_ref']==k['fixed_ref']==b['fixed_ref']=='ffe1a91db3f04ca39851a3eb9355c8dc447a3d0a'
assert b['production_paths']==['client/UI/NewRecordedQuestJournalView.cs','client/Business/NewRecordedQuestJournalFilter.cs']
t=(R/b['production_paths'][0]).read_text()
for old,new in reversed(b['replacements']):
 assert t.count(new)==1,(old,new);t=t.replace(new,old)
raw=t.encode();assert sha(raw)==b['original_view_sha256']
assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==b['original_view_blob']
for x in b['unchanged_dependency_blobs']:
 data=(R/x['published_test_path']).read_bytes()
 assert hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()==x['git_blob']
assert [s['name'] for s in a['commands']]==['compile','journal'] and [s['name'] for s in k['commands']]==['client_compile_only']
for rec in [a,k]:
 assert rec['historical_89156']=='UNKNOWN_AFTER_ENVIRONMENT_LOSS' and rec['seconds']<90
 for s in rec['commands']:assert s['exit_code']==0 and s['process_group_closed'] and s['termination_reason'] is None
 for x in rec['logs']:check(x)
logs={x['stage']+'.'+x['stream']:check(x) for x in a['logs']}
assert logs['journal.stdout']==('\n'.join(a['expected_lines'])+'\n').encode()
assert len(a['expected_lines'])==9 and all(l.startswith('CHECK ') for l in a['expected_lines'][:8]) and a['expected_lines'][-1].startswith('PASS 8 ')
assert len(logs['compile.stdout'])==129 and logs['compile.stderr']==logs['journal.stderr']==b''
assert k['status']=='KNOWNCLIENT_COMPILE_ONLY_PASSED' and k['NPC27_included_in_fixed_compile'] is False
assert k['NPC27_subsequently_published_commit']=='bea033fd5296442228c780242c9843719cb26394' and not k['current_main_compile_equivalence_claim']
assert (k['known_official_files'],k['candidate_known_files'],k['known_client_sources'],k['global_usings'],k['references'],k['pinned_inputs'],k['generated_sources'])==(1836,1837,1531,1,167,2320,2480)
kl={x['stream']:check(x) for x in k['logs']};assert not kl['stderr']
assert len(re.findall(rb'\binfo CS9258:',kl['stdout']))==12 and not re.search(rb'\b(?:warning|error) [A-Z]+\d+:',kl['stdout'])
assert k['diagnostics']=={'info_count':12,'info_codes':['CS9258'],'warnings':0,'errors':0}
assert len(k['generated_evidence'])==2
generated=[check(x).decode() for x in k['generated_evidence']]
assert generated[0].count('if (name == PropertyName.@filterMode)')==2 and '@hideCompleted' not in generated[0]
assert all('NewRecordedQuestJournalFilterMode' in t and '@filterMode' in t for t in generated)
for name in ['prepare.py','verify_evidence.py']:
 tree=ast.parse((T/name).read_text());assert not any(isinstance(n,(ast.Import,ast.ImportFrom)) and any(a.name.split('.')[0] in ['subprocess','os','socket'] for a in n.names) for n in ast.walk(tree))
for p in [*T.rglob('*.json'),*T.rglob('*.log'),*T.rglob('*.md')]:assert (b'/' + b'workspace/') not in p.read_bytes(),str(p)
print(json.dumps({'status':'PUBLIC_EVIDENCE_CONSISTENT','source_files':9,'controlled_groups':8,'production_files':2,'knownClient':'compile-only','no_runtime_executed_by_reader':True},sort_keys=True))
