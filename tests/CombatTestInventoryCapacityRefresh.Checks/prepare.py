"""Prepare inputs/commands only. Does not invoke dotnet, install or download."""
from pathlib import Path
import argparse,json,hashlib,shutil,sys
sys.path.insert(0,str(Path(__file__).resolve().parent))
import verify_saved
h=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def prepare(repo,sdk,out):
 verify_saved.run(repo,True);root=Path(__file__).resolve().parent
 c=verify_saved.read('contract.json');s=verify_saved.read('source-binding.json')
 refs=[sdk/x['path']for x in c['reference_pins']]
 for p,x in zip(refs,c['reference_pins']):assert p.is_file()and p.stat().st_size==x['bytes']and h(p)==x['sha256'],p
 for x in c['tool_pins']:
  p=sdk/x['path'];assert p.is_file()and p.stat().st_size==x['bytes']and h(p)==x['sha256'],p
 assert not out.exists(),'new empty destination required'
 out.mkdir(parents=True)
 for name in ['Checks.cs','UiBoundary.cs','PeripheralDtoBoundary.cs','SharedFragments.cs','Program.cs','GlobalUsings.cs','before-Observe.cs','candidate-Observe.cs']:
  shutil.copyfile(root/name,out/name)
 whole=[]
 for x in s['whole']:
  p=out/'production'/x['repository_path'];p.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(repo/x['repository_path'],p);whole.append(p)
 commands=[]
 for variant in ['before','candidate']:
  sources=[out/(variant+'-Observe.cs')]+whole+[out/n for n in ['SharedFragments.cs','PeripheralDtoBoundary.cs','UiBoundary.cs','Checks.cs','Program.cs','GlobalUsings.cs']]
  flags=c['flags']+(['-define:BEFORE']if variant=='before'else[])+['-out:"'+str(out/(variant+'.dll'))+'"','-pdb:"'+str(out/(variant+'.pdb'))+'"']
  lines=flags+['-r:"'+str(x)+'"'for x in refs]+['"'+str(x)+'"'for x in sources]
  (out/(variant+'.rsp')).write_text('\n'.join(lines)+'\n')
  (out/(variant+'.runtimeconfig.json')).write_text(json.dumps(c['runtimeconfig'],indent=2)+'\n')
  commands.extend([{'argv':[str(sdk/'dotnet'),str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'),'-noconfig','@'+str(out/(variant+'.rsp'))],'timeout_seconds':30},
   {'argv':[str(sdk/'dotnet'),str(out/(variant+'.dll')),str(out/(variant+'-result.json'))],'timeout_seconds':10 if variant=='before'else 15}])
 (out/'commands.json').write_text(json.dumps({'prepare_only':True,'commands':commands,'whole_timeout_seconds':100,'environment':{'DOTNET_GCHeapHardLimit':'20000000','DOTNET_CLI_TELEMETRY_OPTOUT':'1'},'runtime_executed':False},indent=2)+'\n')
 return {'prepared_only':True,'source_files_per_variant':11,'references':len(refs),'commands_recorded':4,'runtime_executed':False}
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,required=True);p.add_argument('--sdk',type=Path,required=True);p.add_argument('--out',type=Path,required=True);a=p.parse_args();print(json.dumps(prepare(a.repo.resolve(),a.sdk.resolve(),a.out.resolve()),indent=2))
