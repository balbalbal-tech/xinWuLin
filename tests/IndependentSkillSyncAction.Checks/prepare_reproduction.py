"""Prepare only: no download, subprocess, compiler, fixture, network, or Host execution."""
from pathlib import Path
import argparse,json,hashlib,shutil,runpy
T=Path(__file__).resolve().parent
get=lambda p:json.loads(p.read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def main(sdk,shared,out,repo):
 sdk=sdk.resolve();shared=shared.resolve();out=out.resolve();repo=repo.resolve()
 assert not out.exists(),'fresh output directory required'
 runpy.run_path(str(T/'validate_recorded.py'))['check'](repo,False)
 pins=get(T/'INPUTS.json');b=get(T/'SOURCE-BINDINGS.json');e=get(T/'EXPECTED.json');r=get(T/'RECORDED.json')
 sdkrows=[x for x in pins if x['path'].startswith('@SDK@/')];assert len(sdkrows)==354
 for x in sdkrows:
  p=sdk/x['path'][len('@SDK@/'):];assert p.stat().st_size==x['bytes']and sha(p)==x['sha256']
 for name,k in [('Jianxia2.Shared.dll','shared_dll'),('Jianxia2.Shared.pdb','shared_pdb')]:
  p=shared/name;x=r['dependency_history'][k];assert p.stat().st_size==x['bytes']and sha(p)==x['sha256']
 sources={}
 for x in b['compile_files']:
  p=T/x['file']if'file'in x else repo/x['repo_path']
  assert p.stat().st_size==x['bytes']and sha(p)==x['sha256']
  sources[x['historical_path']]=p
 refs=sorted(sdk/x['path'][len('@SDK@/'):]for x in sdkrows if'/packs/'in x['path']);assert len(refs)==163
 out.mkdir(parents=True)
 for name in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb']:shutil.copyfile(shared/name,out/name)
 shutil.copyfile(T/'fixture.runtimeconfig.json',out/'checks.runtimeconfig.json')
 env={k:v.replace('@SDK@',str(sdk)).replace('@WINDOW@',str(out))for k,v in get(T/'PLAN.json')['environment'].items()}
 assert not any('@'in v for v in env.values())
 for key in ['HOME','DOTNET_CLI_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR','TMPDIR','TMP','TEMP','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH']:Path(env[key]).mkdir(parents=True,exist_ok=True)
 ss=[sources['@SOURCE@/'+x]for x in e['sources']];assert len(ss)==9
 lines=['-nologo','-nostdlib+','-langversion:12.0','-nullable:enable','-deterministic+','-debug:portable','-optimize-','-target:exe','-out:"'+str(out/'checks.dll')+'"','-pdb:"'+str(out/'checks.pdb')+'"']
 lines+=['-r:"'+str(p)+'"'for p in refs]+['-r:"'+str(out/'Jianxia2.Shared.dll')+'"']+['-embed:"'+str(p)+'"'for p in ss]+['"'+str(p)+'"'for p in ss]
 (out/'checks.rsp').write_text('\n'.join(lines)+'\n')
 commands=[dict(name='compile',argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/'checks.rsp')],timeout_seconds=30),dict(name='checks',argv=[str(sdk/'dotnet'),str(out/'checks.dll')],timeout_seconds=15)]
 outputs=[str(out/'checks.dll'),str(out/'checks.pdb')]
 paths={sdk/x['path'][len('@SDK@/'):]for x in sdkrows}|set(ss)|{T/'minimal_managed_v3.py'}|{out/n for n in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb','checks.runtimeconfig.json','checks.rsp']}
 rows=[dict(path=str(p),bytes=p.stat().st_size,sha256=sha(p))for p in sorted(paths)]
 plan=dict(window_root=str(out),sdk_dotnet=str(sdk/'dotnet'),inputs=rows,commands=commands,environment=env,expected_outputs=outputs,whole_timeout_seconds=90)
 (out/'PLAN.json').write_text(json.dumps(plan,indent=2)+'\n')
 assert all(not Path(p).exists()for p in outputs)and not(out/'MANAGED-RECEIPT.json').exists()
 print(json.dumps(dict(status='PREPARED_NOT_RUN',inputs=len(rows),original_window=False,original_pins=383,plan_sha256=sha(out/'PLAN.json'),runner_sha256=sha(T/'minimal_managed_v3.py'),execution='NOT_RUN'),sort_keys=True))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--sdk',type=Path,required=True);p.add_argument('--shared-dir',type=Path,required=True);p.add_argument('--out',type=Path,required=True);p.add_argument('--repo',type=Path,required=True);a=p.parse_args();main(a.sdk,a.shared_dir,a.out,a.repo)
