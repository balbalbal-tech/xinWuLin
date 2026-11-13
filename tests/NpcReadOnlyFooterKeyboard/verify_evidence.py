"""Read-only projection/identity consumer. No compiler, runtime or native launch."""
from pathlib import Path
import json,hashlib,re,ast,runpy
T=Path(__file__).resolve().parent;R=T.parents[1]
get=lambda p:json.loads(p.read_bytes());sha=lambda b:hashlib.sha256(b).hexdigest()
def check(x):
 d=(R/x['path']).read_bytes();assert len(d)==x['bytes'] and sha(d)==x['sha256'],x['path'];return d
a=get(T/'evidence/controlled.json');k=get(T/'evidence/api-compile.json');b=get(T/'evidence/source-binding.json');c=get(T/'evidence/consumer-reconciliation.json');legacy=get(T/'evidence/legacy-reader-audit.json')
assert a['status']=='PASSED_CONTROLLED_MANAGED_FACADE' and a['groups']==8 and len(a['source_files'])==9
for x in a['source_files']:check(x)
assert b['publication_base']==k['fixed_source_base']=='4a58e6a3d03f4e07eba09ee023925611363aeff3'
assert b['managed_source_fixed_ref']=='3df8c26aaf66b467c7da7d78c3eea54b2af4ee6f'
assert len(b['production_payload'])==2 and sorted(x['path'] for x in b['production_payload'])==sorted(b['replacements'])
for x in b['production_payload']:
 text=check(x).decode()
 for before,after in reversed(b['replacements'][x['path']]):
  assert text.count(after)==1
  text=text.replace(after,before,1)
 before=next(y for y in b['production_before'] if y['path']==x['path']);raw=text.encode()
 assert len(raw)==before['bytes'] and sha(raw)==before['sha256']
 assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==before['git_blob']
 assert x in a['source_files']
assert check(b['constant_provenance']).decode().splitlines(keepends=True)[11]==b['constant_line']
constant=check(next(x for x in a['source_files'] if x['path'].endswith('/TalkFamilyLimitSlice.cs'))).decode()
assert b['constant_line'] in constant
view=check(next(x for x in b['production_payload'] if x['path'].endswith('/NewConfiguredNpcReadView.cs'))).decode()
keyboard=check(next(x for x in b['production_payload'] if x['path'].endswith('.Keyboard.cs'))).decode()
assert 'bool Current()=>_model.CanClose(generation)&&!_model.Pending&&entry.Current();' in view
assert 'button.Pressed+=()=>{if(button.Disabled||!Current())return;button.Disabled=true;entry.Open();};' in view
assert 'NewNpcTestInventoryRead" or "NewNpcTestCharacterRead' in keyboard and '!x.Button.IsQueuedForDeletion()' in keyboard
assert 'Key.Enter' not in keyboard and 'Key.Space' not in keyboard
for r in [a,k]:
 assert r['historical_89156']=='UNKNOWN_AFTER_ENVIRONMENT_LOSS' and r['seconds']<=90
 for stage in r['commands']:assert stage['exit_code']==0 and stage['process_group_closed'] and stage['termination_reason'] is None
 for x in r['logs']:check(x)
 assert r['artifacts'][0]['bytes']>0 and r['artifacts'][1]['bytes']>0 and all(len(x['sha256'])==64 for x in r['artifacts'])
logs={x['stage']+'.'+x['stream']:check(x) for x in a['logs']}
assert len(logs['compile.stdout'])==129 and logs['compile.stderr']==logs['footer.stderr']==b''
assert logs['footer.stdout']==('\n'.join(a['expected_lines'])+'\n').encode() and len(logs['footer.stdout'])==580
assert len(a['expected_lines'])==9 and all(x.startswith('CHECK ') for x in a['expected_lines'][:8]) and a['expected_lines'][-1].startswith('PASS 8 ')
assert not a['native_Enter_Space_dispatch_executed'] and not a['Main_or_network_executed']
assert k['status']=='API_COMPILE_ONLY_PASSED_WITH_RECONCILED_CONSUMER'
assert (k['base_files'],k['final_known_files'],k['known_client_sources'],k['global_usings'],k['references'],k['pins'],k['generated_files'])==(1841,1841,1535,1,167,4497,2480)
assert sum(k['generator_roles'].values())==2480 and len(k['generator_roles'])==8 and k['generator_roles']['Godot.SourceGenerators.ScriptRegistrarGenerator']==0
kl={x['stream']:check(x) for x in k['logs']};assert kl['stderr']==b''
assert len(re.findall(rb'\binfo CS9258:',kl['stdout']))==12 and not re.search(rb'\b(?:warning|error) [A-Z]+\d+:',kl['stdout'])
assert not k['produced_DLL_or_native_or_Main_executed'] and not k['resource_complete_MSBuild_claim']
g={x['role']:check(x).decode() for x in k['generated_evidence']}
gate=runpy.run_path(str(T/'bridge_gate.py'));gate['footer_bridge'](g['methods'],g['path'])
assert 'ConvertTo<global::Godot.Button>' in g['properties'] and 'PropertyName.@_keyboardClose' in g['properties']
m=g['methods'];path=g['path']
bad=[
 (m.replace('MethodName.@RefreshTestEntryAvailability && args.Count == 0','MethodName.@RefreshTestEntryAvailability && args.Count == 1'),path),
 (m.replace('var callRet = @RefreshTestEntryAvailability();','var callRet = @Other();'),path),
 (m.replace('@SetPending(global::Godot.NativeInterop.VariantUtils.ConvertTo<bool>(args[0]));','@Other();'),path),
 (m,path.replace('res://UI/NewConfiguredNpcReadView.cs','res://Other.cs')),
 (m+'\nFixtureRebuild',path),
 (m.replace('CreateFrom<bool>(callRet);','CreateFrom<int>(callRet);'),path),
 (m.replace('CreateFrom<bool>(callRet);','CreateFrom<bool>(wrongVariable);'),path),
 (m.replace('CreateFrom<bool>(callRet);\n            return true;','CreateFrom<bool>(callRet);\n            return false;'),path),
 (m.replace('var callRet = @RefreshTestEntryAvailability();','var callRet = @RefreshTestEntryAvailability();\n            var duplicate = @RefreshTestEntryAvailability();'),path),
 (m.replace('MethodName.@RefreshTestEntryAvailability, returnVal: new(type: (global::Godot.Variant.Type)1,','MethodName.@RefreshTestEntryAvailability, returnVal: new(type: (global::Godot.Variant.Type)0,'),path)
]
for text,pth in bad:
 try:gate['footer_bridge'](text,pth)
 except AssertionError:pass
 else:raise AssertionError('bad bridge accepted')
assert c['original_status']=='FAILED_READER_ASSUMPTION' and c['corrected_status']=='PASSED_READONLY_RECONCILIATION' and c['original_frozen_files_unchanged'] and not c['SDK_rerun']
assert c['negative_bridge_cases']==10 and c['config_negative_cases']==4
assert k['script_path_role_byte_equal_to_donor'] and k['script_path_role_files']==389 and not k['Main_ScriptPath_generated']
assert legacy['scope_tree_count']==12 and legacy['code_search_incomplete'] and legacy['migration_files']==[]
assert legacy['generic_NewTestShortcut_focus_exclusion_preserved'] and legacy['both_partial_compile_includes_already_present']
for name in ['prepare.py','verify_evidence.py','bridge_gate.py']:
 tree=ast.parse((T/name).read_text())
 assert not any(isinstance(n,(ast.Import,ast.ImportFrom)) and any(a.name.split('.')[0] in ['subprocess','os','socket'] for a in n.names) for n in ast.walk(tree))
for file in [*T.rglob('*.json'),*T.rglob('*.md'),*T.rglob('*.log')]:
 assert (b'/' + b'workspace/') not in file.read_bytes(),str(file)
print(json.dumps({'status':'PUBLIC_FOOTER_PROJECTION_CONSISTENT','production_files':2,'controlled_groups':8,'sources':9,'API_compile_only':True,'reader_bridge_negatives':10,'no_runtime_executed_by_reader':True,'legacy_migration_files':0},sort_keys=True))
