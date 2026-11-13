"""Prepare new sources/RSP/runtimeconfig/commands only; never execute or download."""
from pathlib import Path
import argparse,json,hashlib,shutil,sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
import verify_saved
R=Path(__file__).resolve().parent
def prepare(repo,sdk,out):
 verify_saved.run(repo,True)
 c=verify_saved.read('contract.json');b=verify_saved.read('source-binding.json')
 refs=[sdk/x['path']for x in c['reference_pins']]
 for path,row in zip(refs,c['reference_pins']):verify_saved.check(path,row)
 for row in c['tool_pins']:verify_saved.check(sdk/row['path'],row)
 assert not out.exists(),'new destination required'
 out.mkdir(parents=True)
 source={x['repository_path']:(repo/x['repository_path']).read_bytes()for x in b['whole_sources']}
 for x in b['compile_sources']:
  name=x['relative'];target=out/name;target.parent.mkdir(parents=True,exist_ok=True)
  if (R/name).is_file():shutil.copyfile(R/name,target)
  elif name=='GlobalUsings.cs':shutil.copyfile(repo/b['published_helper']['repository_path'],target)
  elif name in b['compiled_fragments']:
   wrap=b['compiled_fragments'][name]
   target.write_bytes(wrap['prefix'].encode()+b''.join(source[s['repository_path']][s['current_start']:s['current_end']]for s in b['spans']if s['target']==name)+wrap['suffix'].encode())
  else:
   assert name.startswith('production/shared/')
   shutil.copyfile(repo/name.removeprefix('production/'),target)
  verify_saved.check(target,x)
 lines=c['flags']+['-out:"'+str(out/'Fixture.dll')+'"','-pdb:"'+str(out/'Fixture.pdb')+'"']+['-r:"'+str(x)+'"'for x in refs]+['"'+str(out/x['relative'])+'"'for x in b['compile_sources']]
 (out/'fixture.rsp').write_text('\n'.join(lines)+'\n')
 (out/'Fixture.runtimeconfig.json').write_text(json.dumps(c['runtimeconfig'],indent=2)+'\n')
 commands=[dict(argv=[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/'fixture.rsp')],timeout_seconds=30),dict(argv=[str(sdk/'dotnet'),str(out/'Fixture.dll'),str(out/'result.json')],timeout_seconds=15)]
 (out/'commands.json').write_text(json.dumps(dict(prepare_only=True,runtime_executed=False,commands=commands,whole_timeout_seconds=60,gc_heap_limit_bytes=536870912,per_stage_log_cap_bytes=8388608,requires_separate_isolated_runner=True),indent=2)+'\n')
 return dict(prepared_only=True,source_files=10,references=163,commands_recorded=2,runtime_executed=False)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,required=True);p.add_argument('--sdk',type=Path,required=True);p.add_argument('--out',type=Path,required=True);a=p.parse_args()
 print(json.dumps(prepare(a.repo.resolve(),a.sdk.resolve(),a.out.resolve()),indent=2))
