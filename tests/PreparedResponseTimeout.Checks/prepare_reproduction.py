#!/usr/bin/env python3
"""PREPARE ONLY. Existing pinned inputs only; no download, SDK or fixture execution."""
from pathlib import Path
import argparse,hashlib,json,shutil,runpy
T=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
get=lambda p:json.loads(p.read_text())
def prepare(sdk,shared,out,repo=None):
 runpy.run_path(str(T/'validate_recorded.py'))['check'](repo)
 assert not out.exists(),'fresh output directory required'
 pins=get(T/'controlled/INPUTS.json');b=get(T/'SOURCE-BINDINGS.json')
 sdkpins=[r for r in pins if r['path'].startswith('@SDK@/')]
 assert len(sdkpins)==354
 for r in sdkpins:
  p=sdk/r['path'].removeprefix('@SDK@/');assert p.stat().st_size==r['bytes']and sha(p)==r['sha256']
 for name,digest in [('Jianxia2.Shared.dll','59ecd602a96ff1972c0d760218eaf903f3dc8f5856bcd9c62736efaccf067e83'),('Jianxia2.Shared.pdb','f420878fcf9d6281052b775c1367e7ce7850875eb322c446043970f90f4b78a0')]:
  assert sha(shared/name)==digest,name
 runner=T/'minimal_managed_v3.py';assert sha(runner)=='25177f4a3c9f38583732d2acb28dd7eec0fb6772e6dfe6c4220624e9ce59dad8'
 replacement={'@SDK@':str(sdk),'@WINDOW@':str(out)}
 for r in b['compile_files']:replacement[r['historical_path']]=str((T/r['file']).resolve())
 def resolve(s):
  for a,z in sorted(replacement.items(),key=lambda kv:len(kv[0]),reverse=True):s=s.replace(a,z)
  assert not any(x in s for x in ['@SDK@','@WINDOW@','@SOURCE@']),s
  return s
 out.mkdir()
 for name in ['Jianxia2.Shared.dll','Jianxia2.Shared.pdb']:shutil.copyfile(shared/name,out/name)
 for name in ['before','candidate']:
  shutil.copyfile(T/'fixture.runtimeconfig.json',out/(name+'.runtimeconfig.json'))
  (out/(name+'.rsp')).write_text(resolve((T/(name+'.rsp.template')).read_text()))
 old=get(T/'controlled/PLAN.json')
 env={k:resolve(v)for k,v in old['environment'].items()}
 for key in ['HOME','DOTNET_CLI_HOME','XDG_CONFIG_HOME','XDG_DATA_HOME','XDG_CACHE_HOME','XDG_RUNTIME_DIR','TMPDIR','TMP','TEMP','NUGET_PACKAGES','NUGET_HTTP_CACHE_PATH']:Path(env[key]).mkdir(parents=True,exist_ok=True)
 paths={sdk/r['path'].removeprefix('@SDK@/')for r in sdkpins}
 paths.update((T/r['file']).resolve()for r in b['compile_files'])
 paths.update([runner,out/'Jianxia2.Shared.dll',out/'Jianxia2.Shared.pdb'])
 paths.update(out/(name+suffix)for name in ['before','candidate']for suffix in ['.rsp','.runtimeconfig.json'])
 rows=[dict(path=str(p),bytes=p.stat().st_size,sha256=sha(p))for p in sorted(paths)]
 plan=dict(window_root=str(out),sdk_dotnet=str(sdk/'dotnet'),inputs=rows,commands=[dict(name=c['name'],argv=[resolve(s)for s in c['argv']],timeout_seconds=c['timeout_seconds'])for c in old['commands']],environment=env,expected_outputs=[str(out/(name+ext))for name in ['before','candidate']for ext in ['.dll','.pdb']],whole_timeout_seconds=120,scope='Fresh controlled before-gap4/candidate17 reproduction only. No native/Main/Host/network/Auth/Store/resources. This is not the historical API compile.')
 (out/'PLAN.json').write_text(json.dumps(plan,indent=2)+'\n')
 return dict(status='PREPARED_NOT_RUN',inputs=len(rows),plan=str(out/'PLAN.json'),plan_sha256=sha(out/'PLAN.json'),runner=str(runner),not_original_387_pin_window=True,API_recompile=False)
if __name__=='__main__':
 a=argparse.ArgumentParser();a.add_argument('--sdk',type=Path,required=True);a.add_argument('--shared-dir',type=Path,required=True);a.add_argument('--out',type=Path,required=True);a.add_argument('--repo',type=Path)
 x=a.parse_args();print(json.dumps(prepare(x.sdk.resolve(),x.shared_dir.resolve(),x.out.resolve(),x.repo.resolve()if x.repo else None),sort_keys=True))
