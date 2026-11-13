"""Prepare only; no process runner. Select an independently recorded fixture."""
from pathlib import Path
import argparse,json,hashlib,runpy,copy
T=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def recipe(dotnet,csc,out):
 return [dict(name=g+'-'+stage,argv=[str(dotnet),str(csc),'-noconfig','@'+str(out/(g+'.rsp'))]if stage=='csc'else[str(dotnet),str(out/(g+'.dll'))],stdout=str(out/(g+'-'+stage+'.stdout.log')),stderr=str(out/(g+'-'+stage+'.stderr.log')),suggested_timeout_seconds=30 if stage=='csc'else 15)for g in ['baseline','candidate']for stage in ['csc','run']]
def models():
 d=Path('/sdk/dotnet');c=Path('/sdk/csc.dll');o=Path('/fresh');good=recipe(d,c,o);bad=[good[:-1],list(reversed(good))]
 for i,k,v in [(0,'argv',['sh','-c','x']),(1,'argv',[str(d),'/Main.dll']),(2,'suggested_timeout_seconds',90)]:
  x=copy.deepcopy(good);x[i][k]=v;bad.append(x)
 for x in bad:assert x!=recipe(d,c,o)
 return dict(recipe_models=5,commands_executed=False)
def prepare(sdk,out,repo,suite):
 assert suite in ['owner16','self9'];sdk=Path(sdk).resolve();out=Path(out).resolve();repo=Path(repo).resolve()
 assert not out.exists(),'use a fresh directory'
 runpy.run_path(str(T/'validate_recorded.py'))['run'](repo)
 tool=json.loads((T/'TOOLCHAIN.json').read_text());dotnet=sdk/'dotnet';csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'
 assert sha(dotnet)==tool['dotnet_sha256']and sha(csc)==tool['csc_sha256']
 refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'))
 inventory=[dict(name=p.name,bytes=p.stat().st_size,sha256=sha(p))for p in refs]
 assert len(refs)==163 and hashlib.sha256(json.dumps(inventory,sort_keys=True,separators=(',',':')).encode()).hexdigest()==tool['BCL_ref_inventory_sha256']
 if suite=='owner16':
  b=json.loads((T/'SOURCE-BINDING.json').read_text());inputs=b['managed_inputs']
 else:inputs=json.loads((T/'INTEGRATED-SOURCE-BINDING.json').read_text())['self_managed_inputs']
 out.mkdir(parents=True)
 for group,keys in inputs.items():
  src=[T/k for k in keys];quote=lambda p:'"'+str(p)+'"'
  assert all(p.is_file()for p in src)
  flags=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/debug:portable','/checksumalgorithm:SHA256']
  lines=flags+['/out:'+quote(out/(group+'.dll')),'/pdb:'+quote(out/(group+'.pdb'))]+['/reference:'+quote(p)for p in refs]+['/embed:'+quote(p)for p in src]+[quote(p)for p in src]
  (out/(group+'.rsp')).write_text('\n'.join(lines)+'\n');(out/(group+'.runtimeconfig.json')).write_bytes((T/'runtimeconfig.json').read_bytes())
 compare=T/('compare.py'if suite=='owner16'else 'self9/compare.py')
 result=dict(status='PREPARED_NOT_EXECUTED',suite=suite,commands=recipe(dotnet,csc,out),comparison=['python3','-B',str(compare),str(out/'baseline-run.stdout.log'),str(out/'candidate-run.stdout.log')],API_reproduction_included=False,native=False,note='Execute manually under a bounded supervisor with isolated HOME/XDG/TMP,GC512MiB,120s whole. Capture both streams/exits; require exact matrices. This prepare-only recipe was not itself executed.')
 (out/'COMMANDS.json').write_text(json.dumps(result,indent=2)+'\n');return result
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--sdk',required=True);p.add_argument('--output',required=True);p.add_argument('--repo',default=str(T.parents[1]));p.add_argument('--suite',choices=['owner16','self9'],required=True);a=p.parse_args();print(json.dumps(prepare(a.sdk,a.output,a.repo,a.suite),indent=2))
