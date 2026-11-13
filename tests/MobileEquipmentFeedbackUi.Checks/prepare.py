
"""Prepare sources and command data only. Never executes SDK or subprocesses."""
from pathlib import Path
import argparse,hashlib,json,shutil
R=Path(__file__).resolve().parent
get=lambda p:json.loads(p.read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,x):assert p.is_file()and p.stat().st_size==x['bytes']and sha(p)==x['sha256'],str(p)
def prepare(repo,sdk,output=None,check_only=False,toolchain_pins=None):
 repo=Path(repo).resolve();sdk=Path(sdk).resolve();c=get(R/'CONTRACT.json');b=get(R/'SOURCE-BINDINGS.json')
 for x in c['source_order']:
  p=(repo/x['repository_path'])if 'repository_path'in x else R/x['relative'];check(p,x)
 pins=Path(toolchain_pins).resolve()if toolchain_pins else repo/c['toolchain_dependency']['repository_path']
 check(pins,c['toolchain_dependency']);tools=get(pins);assert len(tools)==361
 for x in tools:check(sdk/x['relative'],x)
 refs=[sdk/x['relative']for x in tools if '/ref/net8.0/'in x['relative']and x['relative'].endswith('.dll')];assert len(refs)==163
 if check_only:return dict(status='INPUTS_MATCH_ONLY',sources=8,toolchain_files=361,references=163,executed=False)
 assert output,'--output required';out=Path(output).resolve()
 assert not out.exists()and not out.is_relative_to(repo)and not out.is_relative_to(R),'fresh separate output required'
 out.mkdir(parents=True);sources=[]
 for x in c['source_order']:
  src=repo/x['repository_path']if 'repository_path'in x else R/x['relative']
  dst=out/'source'/x['prepared_name'];dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(src,dst);sources.append(dst)
 lines=c['flags']+['-out:"'+str(out/'Fixture.dll')+'"','-pdb:"'+str(out/'Fixture.pdb')+'"']
 lines+=['-r:"'+str(p)+'"'for p in refs]+['"'+str(p)+'"'for p in sources]
 (out/'fixture.rsp').write_text('\n'.join(lines)+'\n')
 (out/'Fixture.runtimeconfig.json').write_text(json.dumps(c['runtimeconfig'],indent=2)+'\n')
 commands=[dict(name='fixture-csc',argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/'fixture.rsp')],timeout_seconds=30),
 dict(name='fixture-run',argv=[str(sdk/'dotnet'),str(out/'Fixture.dll'),str(out/'result.json')],timeout_seconds=15)]
 (out/'PREPARED.json').write_text(json.dumps(dict(status='PREPARED_NOT_EXECUTED',commands=commands,whole_timeout_seconds=60,gc_heap_bytes=536870912,
 per_stage_log_cap_bytes=8388608,scope=c['scope'],warning='Data only. A separate bounded executor must isolate writable homes and enforce timeout/log/process-group cleanup; this recipe provides no execution or isolation.'),indent=2)+'\n')
 return dict(status='PREPARED_NOT_EXECUTED',sources=8,references=163,executed=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo',required=True);p.add_argument('--sdk',required=True);p.add_argument('--output');p.add_argument('--check-inputs-only',action='store_true');p.add_argument('--toolchain-pins');a=p.parse_args()
 print(json.dumps(prepare(a.repo,a.sdk,a.output,a.check_inputs_only,a.toolchain_pins),indent=2))
