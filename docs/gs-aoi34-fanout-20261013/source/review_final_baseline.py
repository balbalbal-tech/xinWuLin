#!/usr/bin/env python3
"""Read-only final candidate identity review. Does not invoke SDK or execute a PE."""
from pathlib import Path
import argparse,hashlib,json,sys,subprocess
sys.dont_write_bytecode=True
H=Path(__file__).resolve().parent;sys.path.insert(0,str(H/'review'));import pe_metadata
ap=argparse.ArgumentParser();ap.add_argument('--candidate',type=Path,required=True);a=ap.parse_args();c=a.candidate.resolve();build=c/'local-build';logs=build/'logs'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
expected_source='04f9ede592b11867239b5ec2553911e5946304f9022e1ae2f248dbfa3a60de54';prod=c/'overlay/server/GS/Aoi34Fanout/Recovered_Aoi34Fanout.cs';assert sha(prod)==expected_source
assert sha(c/'overlay/tests/GsAoi34Fanout/Program.cs')=='01b1e93f97e53369291882b9f0e0b74d71f69fa9f38defc4e81b1c71eb2ea2a8'
assert sha(c/'overlay/tests/GsAoi34Fanout/NewGuardTests.cs')=='1e0145829d19017c76c14c27b15b2776271c23be7d6e2b8b0f64886d03f2ee94'
k=pe_metadata.read(build/'GsFoundation.Aoi34Fanout.dll');t=pe_metadata.read(build/'GsAoi34Fanout.dll');raw=pe_metadata.read(build/'GsFoundation.InplaceAttributeCallers.dll');route=pe_metadata.read(build/'GsFoundation.CheckerRouting.dll')
rawname='Jianxia2.Server.GS.InplaceAttributeCallers.IRecovered_CheckerRawMemory';sendname='Jianxia2.Server.GS.CheckerRouting.IExternal_CheckerRoutingBoundaries';core='Jianxia2.Server.GS.Aoi34Fanout.Recovered_Aoi34Fanout'
def defined(x,name):return any(z['name']==name for z in x['type_defs'])
def owner(x,name):
 z=next(z for z in x['type_refs'].values() if z['name']==name);assert z['scope_table']==35;return x['assembly_refs'][z['scope_row']]
assert defined(raw,rawname) and all(not defined(x,rawname) for x in [k,t,route]);assert owner(k,rawname)=='GsFoundation.InplaceAttributeCallers';assert owner(k,sendname)=='GsFoundation.CheckerRouting';assert owner(t,core)=='GsFoundation.Aoi34Fanout'
run=next(x for x in t['methods'] if x['type']=='Program' and x['name']=='Run');assert any(x['target']==core+'::Recovered_FanoutConstructedNpc64844a' for x in run['calls'])
assert k['sha256']=='f87e1c9709bef5bc1adbaeaba6b966b1ca0b97dd279859c4655d35360ffc2a25';assert t['sha256']=='7de5a802a5125c4c04502e769077b7ece50fb812339d3bb54c554b01216d73a5'
identity=json.loads((logs/'assembly-identity.json').read_text())
for x in identity:assert sha(build/Path(x['path']).name)==x['sha256']
neg=json.loads((logs/'negative-checks.json').read_text());assert neg['count']==10 and neg['baseline_source_sha256']==expected_source and neg['restored_baseline_pe_sha256']==k['sha256'];assert len(neg['mutants'])==10
for x in neg['mutants']:assert x['compile_exit']==0 and x['behavior_exit']!=0 and x['status']=='KILLED_BY_BEHAVIORAL_ASSERTION' and x['required_failure']
focused=(logs/'new-guards.stdout.log').read_text();assert sum(x.startswith('PASS ') for x in focused.splitlines())==20;assert 'PASS 19 NEW/domain and raw-arena focused cases' in focused
assert sha(logs/'actual.json')=='febdad31c6097bc63453b52c23e33432bd6dbdb8da61dfd364fc99f36e2a5b45'
comparison=json.loads(subprocess.check_output([sys.executable,str(H/'compare_actual.py'),str(logs/'actual.json')],text=True));assert comparison['status']=='PASS'
print(json.dumps({'status':'PASS_FINAL_SOURCE_PE_IDENTITY','independent_cases':comparison['case_count'],'independent_raw_events':comparison['total_expected_events'],'independent_sends':comparison['total_expected_sends'],'production_sha256':expected_source,'kernel_pe_sha256':k['sha256'],'harness_pe_sha256':t['sha256'],'actual_sha256':sha(logs/'actual.json'),'raw_interface_single_owner':owner(k,rawname),'sender_interface_owner':owner(k,sendname),'harness_real_production_call':True,'focused_cases_reported_and_source_reviewed':19,'compiled_mutants_reported_and_script_reviewed':10,'reviewer_reran_sdk':False,'original_gs_executed_or_emulated':False,'standard_csproj_msbuild':'NOT_VERIFIED','scope':'Default-null modifier34, declared constructor owner, constructed KNpc and synchronous sender boundary; not arbitrary mutable table/Host/socket/client bridge'},indent=2))
