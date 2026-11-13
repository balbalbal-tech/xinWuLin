#!/usr/bin/env python3
"""Read-only public evidence checks. Does not compile or execute the fixture."""
from pathlib import Path
import hashlib,json
R=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
contract=json.loads((R/'source-contract.json').read_bytes())
actual=json.loads((R/'evidence/actual.json').read_bytes())
for x in contract['fixture_files']:
 b=(R/x['path']).read_bytes();assert sha(b)==x['sha256'] and len(b)==x['bytes'],x['path']
assert len([x for x in contract['fixture_files'] if x['path'].endswith('.cs')])==9
program=(R/'fixtures/Program.cs').read_text()
labels=actual['expected_lines']
assert len(labels)==11 and len([x for x in labels if x.startswith('CHECK ')])==8 and len([x for x in labels if x.startswith('FENCE ')])==2
assert labels[-1]=='PASS 8 controlled no-catalog Accept-prefix core groups; 2 scope fences; not catalog integration or Main execution'
for line in labels[:8]:assert program.count('Check("'+line.removeprefix('CHECK ')+'");')==1
run=(R/'evidence/core.stdout.log').read_bytes()
compile=(R/'evidence/compile.stdout.log').read_bytes()
assert run.decode().splitlines()==labels
for name,b in [('core_stdout',run),('compile_stdout',compile)]:
 row=actual['logs'][name];assert len(b)==row['bytes'] and sha(b)==row['sha256']
assert len(run)==644 and len(compile)==129
assert 'warning CS' not in compile.decode() and 'error CS' not in compile.decode()
assert actual['statuses']=={'compile_exit':0,'core_exit':0,'tool_terminal_exit':0,'runner':'PASSED'}
assert actual['scope']['core_groups_passed']==8 and actual['scope']['negative_fences_passed']==2
for k in ['real_catalog','JSON_roundtrip','Main_execution','fullClient_compilation','engine_execution','real_transport','real_UI_generation_total']:
 assert actual['scope'][k] is False,k
assert actual['scope']['reconstructed_catalog12']=='BLOCKED_NOT_RUN'
assert actual['scope']['earlier_interrupted_fullclient']=='UNKNOWN_NOT_USED'
assert actual['scope']['cross_exec_original_process_identity_verified'] is False
state=(R/'fixtures/New_ConfiguredNpcReadClientState.cs').read_text()
assert 'if(Expire()||Pending is not{} request||value.RequestId!=request.RequestId||value.MapEpoch!=position.MapEpoch)return false;' in state
slice=(R/'fixtures/MainAcceptEntrySlice.cs').read_text()
a=slice.index('    private void AcceptNpc(');z=slice.index('        ContinuationCalls++;',a)
prefix=slice[a:z]
assert len(prefix)==600 and sha(prefix.encode())==contract['main_entry_prefix_sha256']
assert prefix.count('npcClient.Accept(')==1
root=R.parents[1]
main=root/contract['main_repo_path']
if main.exists():
 text=main.read_text();a=text.index('    private void AcceptNpc(');z=text.index('        worldMap.Close();',a)
 assert text[a:z]==prefix,'current Main entry differs from tested source slice'
for x in contract['whole_production_source_snapshots']:
 p=root/x['repo_path']
 if p.exists():assert sha(p.read_bytes())==x['sha256'],x['repo_path']
assert sha((R/'production.diff').read_bytes())==contract['production_diff_sha256']
assert actual['source_contract_sha256']==sha((R/'source-contract.json').read_bytes())
assert actual['artifacts']['dll']['sha256']=='33d5c835d7b3d101663b97472966d4d14631c778a1a2d0dcada02df0f08ffdfa'
assert actual['artifacts']['pdb']['sha256']=='707bf4a85a7db36152a3011a96ba7bbbd2cc35f9a5bd656d1083c59a44a400ef'
print(json.dumps({'status':'RECORDED_CORE_EVIDENCE_VERIFIED','core_groups':8,'negative_fences':2,'fixture_sources':9,'real_catalog':False,'Main_execution':False,'fullClient_compilation':False},sort_keys=True))
