"""Prepare only. No download, subprocess, SDK or fixture execution."""
from pathlib import Path
import argparse,json,hashlib,shutil,runpy
T=Path(__file__).resolve().parent
get=lambda p:json.loads(p.read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def main(sdk,shared,out,repo):
 sdk=sdk.resolve();shared=shared.resolve();out=out.resolve();repo=repo.resolve()
 assert not out.exists(),'fresh output directory required'
 runpy.run_path(str(T/'validate_recorded.py'))['check'](repo,False)
 pins=get(T/'controlled/INPUTS.json');b=get(T/'SOURCE-BINDINGS.json');e=get(T/'EXPECTED.json');r=get(T/'RECORDED.json')
 expected_sdk=[x for x in pins if x['path'].startswith('@SDK@/')]
 assert len(expected_sdk)==354
 for x in expected_sdk:
  p=sdk/x['path'][len('@SDK@/'):];assert p.stat().st_size==x['bytes']and sha(p)==x['sha256']
 dep=r['dependency_history']
 for name,expected in [('Jianxia2.Shared.dll',dep['shared_dll']),('Jianxia2.Shared.pdb',dep['shared_pdb'])]:
  p=shared/name;assert p.stat().st_size==expected['bytes']and sha(p)==expected['sha256']
 sources={}
 for x in b['compile_files']:
  p=T/x['file']if 'file'in x else repo/x['repo_path']
  assert p.stat().st_size==x['bytes']and sha(p)==x['sha256']
  sources[x['historical_path']]=p
 refs=sorted(sdk/x['path'][len('@SDK@/'):]for x in expected_sdk if '/packs/'in x['path']);assert len(refs)==163
 out.mkdir(parents=True)
 for name in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb']:shutil.copyfile(shared/name,out/name)
 for mode in ['before','candidate']:shutil.copyfile(T/'fixture.runtimeconfig.json',out/(mode+'.runtimeconfig.json'))
 env=get(T/'controlled/PLAN.json')['environment']
 env={k:v.replace('@SDK@',str(sdk)).replace('@WINDOW@',str(out))for k,v in env.items()}
 assert not any('@'in v for v in env.values())
 for key in ['HOME','DOTNET_CLI_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR','TMPDIR','TMP','TEMP','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH']:Path(env[key]).mkdir(parents=True,exist_ok=True)
 commands=[];outputs=[];all_sources=set()
 for mode in ['before','candidate']:
  ss=[sources['@SOURCE@/'+x]for x in e[mode]];assert len(ss)==8;all_sources.update(ss)
  lines=['-nologo','-nostdlib+','-langversion:12.0','-nullable:enable','-deterministic+','-debug:portable','-optimize-','-target:exe','-out:"'+str(out/(mode+'.dll'))+'"','-pdb:"'+str(out/(mode+'.pdb'))+'"']
  lines+=['-r:"'+str(p)+'"'for p in refs]+['-r:"'+str(out/'Jianxia2.Shared.dll')+'"']+['-embed:"'+str(p)+'"'for p in ss]+['"'+str(p)+'"'for p in ss]
  (out/(mode+'.rsp')).write_text('\n'.join(lines)+'\n')
  commands +=[dict(name=mode+'_compile',argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/(mode+'.rsp'))],timeout_seconds=30),dict(name=mode+'_checks',argv=[str(sdk/'dotnet'),str(out/(mode+'.dll'))]+(['before']if mode=='before'else[]),timeout_seconds=15)]
  outputs +=[str(out/(mode+'.dll')),str(out/(mode+'.pdb'))]
 paths={sdk/x['path'][len('@SDK@/'):]for x in expected_sdk}|all_sources|{T/'minimal_managed_v3.py'}|{out/n for n in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb','before.runtimeconfig.json','candidate.runtimeconfig.json','before.rsp','candidate.rsp']}
 rows=[dict(path=str(p),bytes=p.stat().st_size,sha256=sha(p))for p in sorted(paths)]
 plan=dict(window_root=str(out),sdk_dotnet=str(sdk/'dotnet'),inputs=rows,commands=commands,environment=env,expected_outputs=outputs,whole_timeout_seconds=120)
 (out/'PLAN.json').write_text(json.dumps(plan,indent=2)+'\n')
 assert all(not Path(p).exists()for p in outputs)and not(out/'MANAGED-RECEIPT.json').exists()
 result=dict(status='PREPARED_NOT_RUN',inputs=len(rows),original_window=False,original_pins=392,plan_sha256=sha(out/'PLAN.json'),runner_sha256=sha(T/'minimal_managed_v3.py'),API_recompile=False,execution='NOT_RUN')
 print(json.dumps(result,sort_keys=True))
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--sdk',type=Path,required=True);p.add_argument('--shared-dir',type=Path,required=True);p.add_argument('--out',type=Path,required=True);p.add_argument('--repo',type=Path,required=True);a=p.parse_args();main(a.sdk,a.shared_dir,a.out,a.repo)
