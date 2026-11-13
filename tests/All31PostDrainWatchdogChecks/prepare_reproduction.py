#!/usr/bin/env python3
"""PREPARE ONLY: verify supplied existing inputs and create a fresh local csc/managed plan.
Never installs/downloads/launches a compiler, fixture, server or engine.
"""
from pathlib import Path
import argparse,hashlib,json,shutil,runpy
T=Path(__file__).resolve().parent
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
get=lambda p:json.loads(p.read_text())
def prepare(sdk,shared,out,repo=None):
 runpy.run_path(str(T/'validate_recorded.py'))['check'](repo)
 assert not out.exists(),'choose a fresh output directory'
 pins=get(T/'INPUTS-RECORDED.json');source=get(T/'SOURCE-BINDINGS.json')
 sdk_pins=[x for x in pins if x['path'].startswith('@SDK@/')]
 for x in sdk_pins:
  f=sdk/x['path'].removeprefix('@SDK@/')
  assert f.stat().st_size==x['bytes']and h(f)==x['sha256'],f
 for name,expected in [('Jianxia2.Shared.dll','59ecd602a96ff1972c0d760218eaf903f3dc8f5856bcd9c62736efaccf067e83'),('Jianxia2.Shared.pdb','f420878fcf9d6281052b775c1367e7ce7850875eb322c446043970f90f4b78a0')]:
  assert h(shared/name)==expected,name
 runner=T/'minimal_managed_v3.py'
 assert h(runner)=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 out.mkdir()
 for name in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb']:shutil.copyfile(shared/name,out/name)
 shutil.copyfile(T/'watchdog.runtimeconfig.json',out/'watchdog.runtimeconfig.json')
 replacements={'@SDK@':str(sdk),'@WINDOW@':str(out)}
 for x in source['compile_sources']:replacements[x['historical_path']]=str(T/x['file'])
 def resolve(s):
  for a,z in sorted(replacements.items(),key=lambda kv:len(kv[0]),reverse=True):s=s.replace(a,z)
  assert not any(t in s for t in ['@SDK@','@WINDOW@','@SOURCE@']),s
  return s
 (out/'watchdog.rsp').write_text(resolve((T/'watchdog.rsp.template').read_text()))
 old=get(T/'PLAN-RECORDED.json')
 env={k:resolve(v)for k,v in old['environment'].items()}
 for k in ['HOME','DOTNET_CLI_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR','TMPDIR','TMP','TEMP','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH']:Path(env[k]).mkdir(parents=True,exist_ok=True)
 paths={sdk/x['path'].removeprefix('@SDK@/')for x in sdk_pins}
 paths.update(T/x['file']for x in source['compile_sources'])
 paths.update([runner,out/'watchdog.rsp',out/'watchdog.runtimeconfig.json',out/'Jianxia2.Shared.dll',out/'Jianxia2.Shared.pdb'])
 row=lambda f:dict(path=str(f),bytes=f.stat().st_size,sha256=h(f))
 plan=dict(window_root=str(out),sdk_dotnet=str(sdk/'dotnet'),inputs=[row(f)for f in sorted(paths)],commands=[dict(name=x['name'],argv=[resolve(s)for s in x['argv']],timeout_seconds=x['timeout_seconds'])for x in old['commands']],environment=env,expected_outputs=[str(out/'watchdog.dll'),str(out/'watchdog.pdb')],whole_timeout_seconds=90,scope='Fresh reproduction of six controlled processing-tick cases. No native/Host/network. Rebuilt artifact identity will differ with source paths.')
 (out/'PLAN.json').write_text(json.dumps(plan,indent=2)+'\n')
 return dict(status='PREPARED_NOT_RUN',plan=str(out/'PLAN.json'),plan_sha256=h(out/'PLAN.json'),runner=str(runner),inputs=len(paths),not_original_381_pin_window=True)
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--sdk',type=Path,required=True);a.add_argument('--shared-dir',type=Path,required=True);a.add_argument('--out',type=Path,required=True);a.add_argument('--repo',type=Path)
 x=a.parse_args();print(json.dumps(prepare(x.sdk.resolve(),x.shared_dir.resolve(),x.out.resolve(),x.repo.resolve()if x.repo else None),sort_keys=True))
