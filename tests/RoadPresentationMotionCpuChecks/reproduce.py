"""Static evidence check; optional csc/input preparation, no subprocess or SDK execution."""
from pathlib import Path
import argparse,json,hashlib,shutil,shlex
P=Path(__file__).resolve().parent
p=argparse.ArgumentParser()
for n in ['sdk','repo','shared','shared-pdb','out']:p.add_argument('--'+n,type=Path)
a=p.parse_args()
for n,r in json.loads((P/'PACKAGE-PINS.json').read_text()).items():
 b=(P/n).read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256']
e=json.loads((P/'EXPECTED.json').read_text());assert json.loads((P/'ACTUAL-REPORT.json').read_text())==e
assert (P/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+x for x in e['checks']]+['PASS road_presentation_state 14']
r=json.loads((P/'ACTUAL-RECEIPT-PROJECTION.json').read_text());assert r['failure'] is None and [s['exit_code'] for s in r['stages']]==[0,0] and r['outer_exit']==0
assert r['guard_post_scans']==[[],[],[]] and r['direct_reaped'] and r['lock_released']
c=r['independent'];assert c['scans']==[[],[],[]] and c['original_pid_start_gone'] and c['flock_acquired_released']
assert r['calls'][-1]['result']['exit_code']==0 and json.loads(''.join(x['result']['output'] for x in r['calls']))['result_sha256']==r['original_result']['sha256']
if a.out:
 assert all([a.sdk,a.repo,a.shared,a.shared_pdb]) and not a.out.exists()
 pins=json.loads((P/'INPUT-IDENTITIES.json').read_text());inputs={}
 for key,v in pins.items():
  path=(a.repo/v['repo_path']) if v['repo_path'] else (a.shared if key=='shared_dll' else a.shared_pdb)
  path=path.resolve();b=path.read_bytes();assert len(b)==v['bytes'] and hashlib.sha256(b).hexdigest()==v['sha256'];inputs[key]=dict(path=str(path),bytes=len(b),sha256=v['sha256'])
 deps=json.loads((P/'DEPENDENCIES.json').read_text());refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163
 for f in refs:assert hashlib.sha256(f.read_bytes()).hexdigest()==deps['framework_refs'][f.name]['sha256']
 o=a.out.resolve();o.mkdir();shutil.copyfile(P/'Program.cs',o/'Program.cs');shutil.copyfile(a.shared,o/'Jianxia2.Shared.dll')
 (o/'INPUTS.json').write_text(json.dumps(inputs,indent=2)+'\n');(o/'RoadPresentationCpu.runtimeconfig.json').write_text(json.dumps(dict(runtimeOptions=dict(tfm='net8.0',framework=dict(name='Microsoft.NETCore.App',version='8.0.34'))))+'\n')
 args=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/deterministic+','/debug:portable','/checksumalgorithm:SHA256','/embed','/out:'+str(o/'RoadPresentationCpu.dll'),'/pdb:'+str(o/'RoadPresentationCpu.pdb')]+['/reference:'+str(f.resolve()) for f in refs+[a.shared]]+[str(o/'Program.cs')]
 rsp=o/'compile.rsp';rsp.write_text('\n'.join('"'+x+'"' for x in args)+'\n');print(shlex.join([str(a.sdk.resolve()/'dotnet'),str(a.sdk.resolve()/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'@'+str(rsp)]));print('Prepared only. Validate newly compiled PE/PDB identity before any separately bounded run.')
else:print('STATIC EVIDENCE VERIFIED; no SDK/native execution')
