"""Validate inputs and print portable commands. Never starts an SDK or runtime."""
import argparse,hashlib,json,shlex
from pathlib import Path
P=Path(__file__).resolve().parent

def verify(repo=None,shared=None):
 expected=json.loads((P/'EXPECTED.json').read_text());report=json.loads((P/'ACTUAL-REPORT.json').read_text());metrics=json.loads((P/'ACTUAL-METRICS.json').read_text());identity=json.loads((P/'SOURCE-IDENTITY.json').read_text())
 assert report['checks']==expected['checks'] and report['negatives']==expected['negatives'] and len(report['samples'])==9
 assert (P/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+n for n in expected['checks']]+['PASS MAP168 CPU FOUR CORE ENTRY9 ONLY']
 for row in metrics['actual_logs']:
  b=(P/('ACTUAL-COMPILE.log' if row['name']=='compile.log' else 'ACTUAL-RUN.log')).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256']
 record=next(r for r in metrics['artifacts'] if r['name']=='report.json');assert hashlib.sha256((P/'ACTUAL-REPORT.json').read_bytes()).hexdigest()==record['sha256']
 for row in identity['sources']:
  file=(repo/row['path']) if repo else P/Path(row['path']).name
  if repo or row['path'].startswith('tests/'):
   b=file.read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],str(file)
 if repo:
  manifest=json.loads((P/'INPUTS.json').read_text())
  for row in manifest['cores']+manifest['textures']+[manifest['configuration']]:
   b=(repo/row['repo_path']).read_bytes();assert len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],row['repo_path']
 if shared:assert hashlib.sha256(shared.read_bytes()).hexdigest()==identity['shared_sha256']

def commands(repo,sdk,shared,out):
 verify(repo,shared);assert not out.exists(),'use a fresh output directory'
 refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163
 argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','-nostdlib+','-target:exe','-langversion:12','-nullable:enable','-deterministic+','-debug:portable','-out:'+str(out/'Map168JointCpu.dll'),'-pdb:'+str(out/'Map168JointCpu.pdb')]+['-r:'+str(p) for p in [*refs,shared]]+[str(P/'GlobalUsings.cs'),str(P/'Program.cs'),str(repo/'client/World/SourceGroundSampler.cs')]
 run=[str(sdk/'dotnet'),'exec','--runtimeconfig',str(out/'Map168JointCpu.runtimeconfig.json'),str(out/'Map168JointCpu.dll'),str(repo),str(P/'INPUTS.json'),str(out/'report.json')]
 return dict(compile_command=shlex.join(argv),run_command=shlex.join(run),runtimeconfig={'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'},'rollForward':'Disable'}},copy_shared_to=str(out/'Jianxia2.Shared.dll'),warning='Preparation only. Create private counted output/HOME/TMP/XDG_RUNTIME_DIR and supply an approved bounded supervisor; this script executes nothing.')
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--sdk',type=Path);a.add_argument('--shared',type=Path);a.add_argument('--out',type=Path);n=a.parse_args();verify(n.repo,n.shared)
 if n.sdk:
  assert n.repo and n.shared and n.out;print(json.dumps(commands(n.repo.resolve(),n.sdk.resolve(),n.shared.resolve(),n.out.resolve()),indent=2))
 else:print('STATIC PACKAGE VERIFIED; no SDK/runtime started')
