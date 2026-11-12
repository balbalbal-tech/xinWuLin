"""Static evidence verification; optional preparation only, no subprocess."""
from pathlib import Path
import argparse,json,hashlib,shutil,shlex
P=Path(__file__).resolve().parent
p=argparse.ArgumentParser()
for n in ['sdk','shared','shared-pdb','out']:p.add_argument('--'+n,type=Path)
a=p.parse_args()
def verify(path,r):
 b=path.read_bytes();assert len(b)==r['bytes'] and hashlib.sha256(b).hexdigest()==r['sha256']
for n,r in json.loads((P/'PACKAGE-PINS.json').read_text()).items():verify(P/n,r)
e=json.loads((P/'EXPECTED.json').read_text());assert json.loads((P/'ACTUAL-REPORT.json').read_text())==e
assert len(e['labels'])==7 and len(e['errors'])==1
assert (P/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+x for x in e['labels']]+['PASS ordinary_revision_handoff 7 1']
r=json.loads((P/'ACTUAL-RECEIPT-PROJECTION.json').read_text());assert r['failure'] is None and [s['exit_code'] for s in r['stages']]==[0,0] and r['outer_exit']==0
assert r['guard_post_scans']==[[],[],[]] and r['direct_reaped'] and r['lock_released']
c=r['independent'];assert c['scans']==[[],[],[]] and c['original_pid_start_gone'] and c['flock_acquired_released']
assert r['calls'][-1]['result']['exit_code']==0 and json.loads(''.join(x['result']['output'] for x in r['calls']))['result_sha256']==r['original_result']['sha256']
assert json.loads(r['outer_stdout'])['result_sha256']==r['original_result']['sha256']
if a.out:
 assert a.sdk and a.shared and a.shared_pdb and not a.out.exists()
 deps=json.loads((P/'DEPENDENCIES.json').read_text());verify(a.shared,deps['shared']);verify(a.shared_pdb,deps['shared_pdb'])
 refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert {f.name for f in refs}==set(deps['framework_refs']) and len(refs)==163
 for f in refs:verify(f,deps['framework_refs'][f.name])
 o=a.out.resolve();o.mkdir();sources=['Program.cs','NewOrdinaryMotionWireClient.cs']
 for n in sources:shutil.copyfile(P/n,o/n)
 shutil.copyfile(a.shared,o/'Jianxia2.Shared.dll')
 (o/'OrdinaryRevisionCpu.runtimeconfig.json').write_text(json.dumps(dict(runtimeOptions=dict(tfm='net8.0',framework=dict(name='Microsoft.NETCore.App',version='8.0.34'))))+'\n')
 args=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/deterministic+','/debug:portable','/checksumalgorithm:SHA256','/embed','/out:'+str(o/'OrdinaryRevisionCpu.dll'),'/pdb:'+str(o/'OrdinaryRevisionCpu.pdb')]+['/reference:'+str(f.resolve()) for f in refs+[a.shared]]+[str(o/n) for n in sources]
 rsp=o/'compile.rsp';rsp.write_text('\n'.join('"'+x+'"' for x in args)+'\n');print(shlex.join([str(a.sdk.resolve()/'dotnet'),str(a.sdk.resolve()/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'@'+str(rsp)]));print('Preparation only. New raw PE/PDB validation and bounded run required; historical supervision is not reproduced.')
else:print('STATIC EVIDENCE VERIFIED; no SDK/native execution')
