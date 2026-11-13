#!/usr/bin/env python3
"""Prepare only: validates existing inputs and writes a fresh bounded plan. No downloads or execution."""
from pathlib import Path
import argparse,hashlib,json,runpy,shutil
T=Path(__file__).resolve().parent
get=lambda p:json.loads(p.read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def prepare(sdk,shared,out,repo):
 runpy.run_path(str(T/'validate_recorded.py'))['check'](repo)
 assert not out.exists(),'fresh directory required'
 old=get(T/'history/PLAN.json');b=get(T/'SOURCE-BINDINGS.json')
 sdkpins=[x for x in old['inputs']if x['path'].startswith('@SDK@/')]
 assert len(sdkpins)==354
 for row in sdkpins:
  p=sdk/row['path'][6:];assert p.stat().st_size==row['bytes'] and sha(p)==row['sha256']
 for name,expected in [('Jianxia2.Shared.dll','59ecd602a96ff1972c0d760218eaf903f3dc8f5856bcd9c62736efaccf067e83'),('Jianxia2.Shared.pdb','f420878fcf9d6281052b775c1367e7ce7850875eb322c446043970f90f4b78a0')]:
  assert sha(shared/name)==expected,name
 runner=T/'minimal_managed_v3.py';assert sha(runner)=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 def resolve(value):
  for a,z in [('@SDK@',str(sdk)),('@WINDOW@',str(out)),('@SOURCE@',str(T))]:value=value.replace(a,z)
  assert not any(x in value for x in ['@SDK@','@WINDOW@','@SOURCE@'])
  return value
 out.mkdir()
 for name in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb']:shutil.copyfile(shared/name,out/name)
 shutil.copyfile(T/'fixture.runtimeconfig.json',out/'stop-cast.runtimeconfig.json')
 (out/'stop-cast.rsp').write_text(resolve((T/'fixture.rsp.template').read_text()))
 env={k:resolve(v)for k,v in old['environment'].items()}
 for k in ['HOME','DOTNET_CLI_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR','TMPDIR','TMP','TEMP','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH']:Path(env[k]).mkdir(parents=True,exist_ok=True)
 paths={sdk/x['path'][6:]for x in sdkpins}|{(T/x['file']).resolve()for x in b['compile_files']}
 paths.update([runner.resolve(),out/'Jianxia2.Shared.dll',out/'Jianxia2.Shared.pdb',out/'stop-cast.rsp',out/'stop-cast.runtimeconfig.json'])
 rows=[dict(path=str(p),bytes=p.stat().st_size,sha256=sha(p))for p in sorted(paths)]
 assert len(rows)==374
 plan=dict(window_root=str(out),sdk_dotnet=str(sdk/'dotnet'),inputs=rows,
  commands=[dict(name=c['name'],argv=[resolve(v)for v in c['argv']],timeout_seconds=c['timeout_seconds'])for c in old['commands']],
  environment=env,expected_outputs=[str(out/'stop-cast.dll'),str(out/'stop-cast.pdb')],whole_timeout_seconds=90,
  scope='Fresh controlled ordinary Stop/cast reproduction only. 3 groups/15 behavior assertions+18 DTO checks; explicit facades. No production/Host/native/Main/network/Auth/Store/resources.')
 (out/'PLAN.json').write_text(json.dumps(plan,indent=2)+'\n')
 return dict(status='PREPARED_NOT_RUN',inputs=374,original_window=False,plan=str(out/'PLAN.json'),plan_sha256=sha(out/'PLAN.json'))
if __name__=='__main__':
 p=argparse.ArgumentParser()
 for name in ['sdk','shared-dir','out','repo']:p.add_argument('--'+name,type=Path,required=True)
 x=p.parse_args();print(json.dumps(prepare(x.sdk.resolve(),x.shared_dir.resolve(),x.out.resolve(),x.repo.resolve()),sort_keys=True))
