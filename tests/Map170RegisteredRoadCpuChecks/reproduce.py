import argparse,json,hashlib,math,shlex
from pathlib import Path
P=Path(__file__).resolve().parent

def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 a=argparse.ArgumentParser();a.add_argument('--repo',type=Path);a.add_argument('--sdk',type=Path);a.add_argument('--shared',type=Path);a.add_argument('--out',type=Path);a=a.parse_args()
 e=json.loads((P/'EXPECTED.json').read_text());r=json.loads((P/'ACTUAL-REPORT.json').read_text());v=json.loads((P/'ACTUAL-VALIDATION.json').read_text());s=json.loads((P/'SOURCE-IDENTITY.json').read_text());inputs=json.loads((P/'INPUTS.json').read_text())
 assert r['checks']==e['checks'] and r['negatives']==e['negatives'] and len(r['checks'])==15 and len(r['negatives'])==9
 assert (P/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+x for x in e['checks']]+['PASS MAP170 ROAD CPU FINITE CATALOG NEGATIVES ONLY']
 assert set(r['entry'])=={'X','Y','Z','IsFinite'} and r['entry']['IsFinite'] is True and all(type(r['entry'][k]) in (int,float) and math.isfinite(r['entry'][k]) for k in ('X','Y','Z'))
 assert digest(P/'ACTUAL-REPORT.json')==v['report_sha256'] and digest(P/'ACTUAL-RUN.log')==v['run_log_sha256']
 assert v['original_guard_exit']==v['original_outer_exit']==1 and v['actual_compile_exit']==v['actual_cpu_exit']==0 and v['old_window_all_green'] is False
 for x in s['test_sources']:assert digest(P/Path(x['path']).name)==x['sha256']
 if any((a.repo,a.sdk,a.shared,a.out)):
  assert all((a.repo,a.sdk,a.shared,a.out)) and not a.out.exists()
  for x in s['production']+s['production_shared_files']:assert digest(a.repo/x['path'])==x['sha256']
  assert digest(a.shared)==s['actual_shared_sha256'], 'Supply the pinned Shared build; a different rebuild needs its own validation identity'
  for x in inputs.values():
   f=(a.repo/x['path']).resolve();assert f.stat().st_size==x['bytes'] and digest(f)==x['sha256'];x['path']=str(f)
  a.out.mkdir();a.out=a.out.resolve();(a.out/'inputs.json').write_text(json.dumps(inputs,indent=2)+'\n')
  refs=sorted((a.sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'));assert len(refs)==163
  import shutil
  shutil.copyfile(a.shared,a.out/'Jianxia2.Shared.dll');(a.out/'Map170RoadCpu.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'},'rollForward':'Disable'}}))
  compile=[str(a.sdk.resolve()/'dotnet'),str(a.sdk.resolve()/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','-nostdlib+','-target:exe','-langversion:12','-nullable:enable','-deterministic+','-debug:portable','-out:'+str(a.out/'Map170RoadCpu.dll'),'-pdb:'+str(a.out/'Map170RoadCpu.pdb'),*['-r:'+str(p.resolve()) for p in refs],'-r:'+str(a.shared.resolve()),str(P/'Program.cs'),str(P/'GlobalUsings.cs'),str((a.repo/s['production'][0]['path']).resolve())]
  run=[str(a.sdk.resolve()/'dotnet'),'exec','--runtimeconfig',str(a.out/'Map170RoadCpu.runtimeconfig.json'),str(a.out/'Map170RoadCpu.dll'),str(a.out/'inputs.json'),str(a.out/'report.json')]
  (a.out/'COMMANDS.json').write_text(json.dumps(dict(compile=shlex.join(compile),run_only_after_compile_success=shlex.join(run)),indent=2)+'\n')
 print('STATIC_EVIDENCE_VERIFIED; no compiler or CPU test executed')
if __name__=='__main__':main()
