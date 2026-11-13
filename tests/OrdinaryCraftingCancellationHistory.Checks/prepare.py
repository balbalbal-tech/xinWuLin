
"""Prepare exact source copies/RSP/command data only. Never launches SDK or subprocesses."""
from pathlib import Path
import argparse,hashlib,json,shutil
R=Path(__file__).resolve().parent
get=lambda p:json.loads(p.read_text())
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,x):assert p.is_file()and p.stat().st_size==x['bytes']and sha(p)==x['sha256'],str(p)
def prepare(repo,sdk,output=None,check_only=False,toolchain_pins=None):
 repo=Path(repo).resolve();sdk=Path(sdk).resolve();c=get(R/'CONTRACT.json');b=get(R/'SOURCE-BINDINGS.json')
 for x in c['source_order']+b['dependencies']:check(repo/x['repository_path'],x)
 check(R/'before/GameUi.OrdinaryCrafting.cs',b['before'])
 s=b['versioned_span'];check(repo/s['repository_path'],s);span=(repo/s['repository_path']).read_bytes()[s['start_byte']:s['end_byte']]
 assert hashlib.sha256(span).hexdigest()==s['span_sha256']
 assert (repo/'tests/OrdinaryCraftingEligibilityHint.Checks/Versioned.cs').read_bytes()==s['prefix'].encode()+span+s['suffix'].encode()
 pins=Path(toolchain_pins).resolve()if toolchain_pins else repo/c['toolchain_dependency']['repository_path']
 check(pins,c['toolchain_dependency']);tools=get(pins);assert len(tools)==361
 for x in tools:check(sdk/x['relative'],x)
 refs=[sdk/x['relative']for x in tools if '/ref/net8.0/'in x['relative']and x['relative'].endswith('.dll')]
 assert len(refs)==163 and len(c['source_order'])==10
 if check_only:return dict(status='INPUTS_MATCH_ONLY',sources_per_variant=10,references=163,toolchain_files=361,executed=False)
 assert output,'--output required';out=Path(output).resolve()
 assert not out.exists()and not out.is_relative_to(repo)and not out.is_relative_to(R),'fresh separate output required'
 out.mkdir(parents=True)
 common=[]
 for x in c['source_order'][1:]:
  p=out/'source'/x['prepared_name'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/x['repository_path'],p);common.append(p)
 for mode in ['before','candidate']:
  p=out/'oracle'/(mode+'.json');p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/c['oracles'][mode]['repository_path'],p)
 commands=[]
 for mode in ['before','candidate']:
  p=out/mode/'GameUi.OrdinaryCrafting.cs';p.parent.mkdir(parents=True,exist_ok=True)
  shutil.copyfile(R/'before/GameUi.OrdinaryCrafting.cs'if mode=='before'else repo/b['production_path'],p)
  sources=[p]+common
  lines=c['compiler_flags']+['-out:"'+str(out/(mode+'.dll'))+'"','-pdb:"'+str(out/(mode+'.pdb'))+'"']
  lines+=['-r:"'+str(p)+'"'for p in refs]+['"'+str(p)+'"'for p in sources]
  (out/(mode+'.rsp')).write_text('\n'.join(lines)+'\n')
  (out/(mode+'.runtimeconfig.json')).write_text(json.dumps(c['runtimeconfig'],indent=2)+'\n')
  commands.extend([dict(name=mode+'-csc',argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/(mode+'.rsp'))],timeout_seconds=30),
   dict(name=mode+'-run',argv=[str(sdk/'dotnet'),str(out/(mode+'.dll')),mode,str(out/(mode+'.json')),str(out/'before.json')if mode=='candidate'else'-',str(out/'oracle/before.json'),str(out/'oracle/candidate.json')],timeout_seconds=10 if mode=='before'else 15)])
 (out/'PREPARED.json').write_text(json.dumps(dict(status='PREPARED_NOT_EXECUTED',commands=commands,whole_timeout_seconds=100,gc_heap_bytes=536870912,
 per_stage_log_cap_bytes=8388608,scope=c['result_scope'],warning='Data only. A separate bounded runner must isolate writable homes and enforce timeouts/log limits/process-group cleanup. This recipe supplies no runtime isolation or execution.'),indent=2)+'\n')
 return dict(status='PREPARED_NOT_EXECUTED',sources_per_variant=10,references=163,executed=False)
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--repo',required=True);p.add_argument('--sdk',required=True);p.add_argument('--output');p.add_argument('--toolchain-pins');p.add_argument('--check-inputs-only',action='store_true');a=p.parse_args()
 print(json.dumps(prepare(a.repo,a.sdk,a.output,a.check_inputs_only,a.toolchain_pins),indent=2))
