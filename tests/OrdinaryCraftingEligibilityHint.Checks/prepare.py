"""Prepare exact managed inputs/commands only. Never invoke a subprocess or SDK."""
from pathlib import Path
import argparse,hashlib,json,shutil
R=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def check(p,x):assert p.is_file()and p.stat().st_size==x['bytes']and sha(p)==x['sha256'],str(p)
def prepare(repo,sdk,output,check_only=False,toolchain_pins=None):
 repo=Path(repo).resolve();sdk=Path(sdk).resolve();c=json.loads((R/'CONTRACT.json').read_text());b=json.loads((R/'SOURCE-BINDINGS.json').read_text())
 for x in b['managed_repository_inputs']:check(repo/x['repository_path'],x)
 for x in c['fixture_sources']:check(R/x['relative'],x)
 check(R/'before/GameUi.OrdinaryCrafting.cs',b['before'])
 s=b['versioned_span'];whole=(repo/s['repository_path']).read_bytes();span=whole[s['start_byte']:s['end_byte']]
 assert hashlib.sha256(span).hexdigest()==s['span_sha256']and (R/'Versioned.cs').read_bytes()==s['prefix'].encode()+span+s['suffix'].encode()
 pins=Path(toolchain_pins).resolve()if toolchain_pins else repo/c['toolchain_dependency']['repository_path']
 check(pins,c['toolchain_dependency']);tools=json.loads(pins.read_text());assert len(tools)==361
 for x in tools:check(sdk/x['relative'],x)
 if check_only:return dict(status='INPUTS_MATCH_ONLY',managed_sources=9,toolchain_files=361,executed=False)
 assert output is not None,'--output required';out=Path(output).resolve()
 assert not out.exists()and not out.is_relative_to(repo)and not out.is_relative_to(R),'fresh separate output required'
 out.mkdir(parents=True);common=[]
 for x in c['fixture_sources']:
  p=out/x['relative'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(R/x['relative'],p);common.append(p)
 for rel in ['shared/OrdinaryCraftingProtocol.cs','client/Business/OrdinaryCraftingQueue.cs']:
  p=out/'source'/rel;p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/rel,p);common.append(p)
 refs=[sdk/x['relative']for x in tools if '/ref/net8.0/'in x['relative']and x['relative'].endswith('.dll')]
 assert len(refs)==163 and len(common)==8
 commands=[]
 for mode in ['before','candidate']:
  p=out/mode/'GameUi.OrdinaryCrafting.cs';p.parent.mkdir(parents=True,exist_ok=True)
  shutil.copyfile(R/'before/GameUi.OrdinaryCrafting.cs'if mode=='before'else repo/'client/UI/GameUi.OrdinaryCrafting.cs',p)
  sources=[p]+common[-2:]+common[:-2]
  flags=c['compiler_flags']+['-out:"'+str(out/(mode+'.dll'))+'"','-pdb:"'+str(out/(mode+'.pdb'))+'"']
  (out/(mode+'.rsp')).write_text('\n'.join(flags+['-r:"'+str(p)+'"'for p in refs]+['"'+str(p)+'"'for p in sources])+'\n')
  (out/(mode+'.runtimeconfig.json')).write_text(json.dumps(c['runtimeconfig'],indent=2)+'\n')
  commands.extend([dict(name=mode+'-csc',argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/(mode+'.rsp'))],timeout_seconds=30),
   dict(name=mode+'-run',argv=[str(sdk/'dotnet'),str(out/(mode+'.dll')),mode,str(out/(mode+'.json')),str(out/'before.json')if mode=='candidate'else'-'],timeout_seconds=10 if mode=='before'else 15)])
 record=dict(status='PREPARED_NOT_EXECUTED',commands=commands,whole_timeout_seconds=100,gc_heap_bytes=536870912,per_stage_log_cap_bytes=8388608,
  scope=c['result_scope'],warning='Commands are data only. A separate bounded runner must isolate writable homes and enforce timeout, log and process-group cleanup. This script provides no runtime isolation or execution.')
 (out/'PREPARED.json').write_text(json.dumps(record,indent=2)+'\n')
 return dict(status='PREPARED_NOT_EXECUTED',sources_per_variant=9,references=163,executed=False)
if __name__=='__main__':
 a=argparse.ArgumentParser(description=__doc__);a.add_argument('--repo',required=True);a.add_argument('--sdk',required=True);a.add_argument('--output');a.add_argument('--toolchain-pins');a.add_argument('--check-inputs-only',action='store_true');x=a.parse_args()
 print(json.dumps(prepare(x.repo,x.sdk,x.output,x.check_inputs_only,x.toolchain_pins),indent=2))
