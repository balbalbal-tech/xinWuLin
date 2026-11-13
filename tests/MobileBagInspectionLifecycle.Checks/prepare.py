"""Prepare portable compile/run inputs only. This script never starts a process."""
from pathlib import Path
import argparse,hashlib,json,shutil
R=Path(__file__).resolve().parent
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,row):
 assert p.is_file() and p.stat().st_size==row['bytes'] and sha(p)==row['sha256'],str(p)
def prepare(repo,sdk,output,check_only=False):
 repo=Path(repo).resolve();sdk=Path(sdk).resolve()
 bindings=json.loads((R/'SOURCE-BINDINGS.json').read_text());contract=json.loads((R/'CONTRACT.json').read_text())
 for row in bindings['whole_sources']:check(repo/row['repository_path'],row)
 for row in json.loads((R/'TOOLCHAIN-PINS.json').read_text()):check(sdk/row['relative'],row)
 for row in bindings['slices']:
  span=(repo/row['repository_path']).read_bytes()[row['start_byte']:row['end_byte']]
  assert len(span)==row['bytes'] and hashlib.sha256(span).hexdigest()==row['sha256']
  text=(R/row['target']).read_bytes()
  if row['mode']=='wrapped':assert text==row['prefix'].encode()+span+row['suffix'].encode()
  else:assert text.count(span)==1
 for row in contract['fixture_sources']:check(R/row['relative'],row)
 if check_only:return dict(status='INPUTS_MATCH_ONLY',source_files=len(bindings['whole_sources']),toolchain_files=361,executed=False)
 assert output is not None,'--output is required unless --check-inputs-only'
 out=Path(output).resolve();assert not out.exists(),'fresh output directory required'
 assert not out.is_relative_to(repo) and not out.is_relative_to(R),'use a separate output directory'
 out.mkdir(parents=True)
 sources=[]
 for rel in contract['whole_compiled_sources']:
  p=out/'source'/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/rel,p);sources.append(p)
 for row in contract['fixture_sources']:
  p=out/row['relative'];shutil.copyfile(R/row['relative'],p);sources.append(p)
 refs=[sdk/row['relative']for row in json.loads((R/'TOOLCHAIN-PINS.json').read_text())if '/ref/net8.0/'in row['relative'] and row['relative'].endswith('.dll')]
 assert len(sources)==10 and len(refs)==163
 flags=['-nologo','-nostdlib+','-nullable:enable','-langversion:12','-deterministic+','-debug:portable','-optimize+','-warnaserror+','-fullpaths','-target:exe','-out:"'+str(out/'Fixture.dll')+'"','-pdb:"'+str(out/'Fixture.pdb')+'"']
 (out/'fixture.rsp').write_text('\n'.join(flags+['-r:"'+str(p)+'"'for p in refs]+['"'+str(p)+'"'for p in sources])+'\n')
 (out/'Fixture.runtimeconfig.json').write_text(json.dumps(contract['runtimeconfig'],indent=2)+'\n')
 commands=[dict(name='fixture-csc',argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/'fixture.rsp')],timeout_seconds=30),dict(name='fixture-run',argv=[str(sdk/'dotnet'),str(out/'Fixture.dll'),str(out/'result.json')],timeout_seconds=15)]
 record=dict(status='PREPARED_NOT_EXECUTED',commands=commands,whole_timeout_seconds=60,gc_heap_bytes=536870912,per_stage_log_cap_bytes=8388608,scope=contract['scope'],source_inputs=[dict(path=str(p),bytes=p.stat().st_size,sha256=sha(p))for p in sources],warning='Commands are data only. Use a separate bounded execution harness with isolated writable homes, timeout/log limits and process-group cleanup. This script supplies no runtime isolation and does not execute them.')
 (out/'PREPARED.json').write_text(json.dumps(record,indent=2)+'\n')
 return dict(status='PREPARED_NOT_EXECUTED',sources=len(sources),references=len(refs),executed=False)
if __name__=='__main__':
 a=argparse.ArgumentParser(description=__doc__);a.add_argument('--repo',required=True);a.add_argument('--sdk',required=True);a.add_argument('--output');a.add_argument('--check-inputs-only',action='store_true');x=a.parse_args()
 print(json.dumps(prepare(x.repo,x.sdk,x.output,x.check_inputs_only),indent=2))
