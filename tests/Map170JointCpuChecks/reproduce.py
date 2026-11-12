import argparse,json,hashlib,shlex,shutil
from pathlib import Path
P=Path(__file__).resolve().parent
def h(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--sdk',type=Path);a.add_argument('--shared',type=Path);a.add_argument('--out',type=Path);a=a.parse_args();m=json.loads((P/'ACTUAL-METRICS.json').read_text());e=json.loads((P/'EXPECTED.json').read_text());r=json.loads((P/'ACTUAL-REPORT.json').read_text());s=json.loads((P/'SOURCE-IDENTITY.json').read_text());i=json.loads((P/'INPUTS.json').read_text())
 for n,v in m['actual_files'].items():assert (P/n).stat().st_size==v['bytes'] and h(P/n)==v['sha256']
 assert r['checks']==e['checks'] and r['negatives']==e['negatives'] and len(r['checks'])==12 and len(r['negatives'])==6 and len(r['samples'])==9
 assert (P/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+n for n in e['checks']]+['PASS MAP170 CPU FOUR CORE ENTRY9 ONLY']
 assert r['ShapeCount']==1 and r['SurfaceCount']==319 and all(r[k] is False for k in ('catalogCompiled','mapLoaded','serverNegotiationTested'))
 for v in s['sources']:
  if v['path'].startswith('tests/'):assert h(P/Path(v['path']).name)==v['sha256']
 if any([a.repo,a.sdk,a.shared,a.out]):
  assert all([a.repo,a.sdk,a.shared,a.out]) and not a.out.exists() and h(a.shared)==s['shared_sha256']
  for v in s['sources']:assert h(a.repo/v['path'])==v['sha256']
  for v in i['cores']+i['textures']+[i['configuration']]:
   p=(a.repo/v['repo_path']).resolve();assert p.is_relative_to(a.repo.resolve()) and not p.is_symlink() and p.stat().st_size==v['bytes'] and h(p)==v['sha256'];v['local_path']=str(p)
  refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163;a.out.mkdir();o=a.out.resolve();(o/'INPUTS.json').write_text(json.dumps(i));shutil.copyfile(a.shared,o/'Jianxia2.Shared.dll');(o/'Map170JointCpu.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'},'rollForward':'Disable'}}))
  c=[str(a.sdk.resolve()/'dotnet'),str(a.sdk.resolve()/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','-nostdlib+','-target:exe','-langversion:12','-nullable:enable','-deterministic+','-debug:portable','-out:'+str(o/'Map170JointCpu.dll'),'-pdb:'+str(o/'Map170JointCpu.pdb'),*['-r:'+str(p.resolve()) for p in refs],'-r:'+str(a.shared.resolve()),str(P/'GlobalUsings.cs'),str(P/'Program.cs'),str((a.repo/'client/World/SourceGroundSampler.cs').resolve())];run=[str(a.sdk.resolve()/'dotnet'),'exec','--runtimeconfig',str(o/'Map170JointCpu.runtimeconfig.json'),str(o/'Map170JointCpu.dll'),str(o/'INPUTS.json'),str(o/'report.json')];(o/'COMMANDS.json').write_text(json.dumps(dict(compile=shlex.join(c),run_only_after_compile_success=shlex.join(run)),indent=2))
 print('STATIC_EVIDENCE_VERIFIED; no compiler/runtime executed')
if __name__=='__main__':main()
