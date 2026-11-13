"""Prepare portable offline fixture commands only. Never launch a process."""
from pathlib import Path
import argparse,json,hashlib
T=Path(__file__).resolve().parent
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def recipe(dotnet,csc,out):
 return [dict(name=g+'-'+stage,argv=[str(dotnet),str(csc),'-noconfig','@'+str(out/(g+'.rsp'))]if stage=='csc'else[str(dotnet),str(out/(g+'.dll'))],stdout=str(out/(g+'-'+stage+'.stdout.log')),stderr=str(out/(g+'-'+stage+'.stderr.log')),suggested_timeout_seconds=30 if stage=='csc'else 15)for g in ['baseline','candidate']for stage in ['csc','run']]
def recipe_gate(rows,dotnet,csc,out):assert rows==recipe(dotnet,csc,out)
def models():
 import copy
 d=Path('/sdk/dotnet');c=Path('/sdk/csc.dll');o=Path('/fresh')
 good=recipe(d,c,o);recipe_gate(good,d,c,o);bad=[good[:-1],list(reversed(good))]
 for i,k,v in [(0,'argv',['sh','-c','x']),(1,'argv',[str(d),'/Main.dll']),(2,'suggested_timeout_seconds',90)]:
  x=copy.deepcopy(good);x[i][k]=v;bad.append(x)
 for x in bad:
  try:recipe_gate(x,d,c,o)
  except AssertionError:pass
  else:raise AssertionError('wrong recipe accepted')
 return dict(recipe_models=len(bad),commands_executed=False)
def prepare(sdk,out,repo):
 sdk=Path(sdk).resolve();out=Path(out).resolve();repo=Path(repo).resolve()
 assert not out.exists(),'use a fresh output directory'
 b=json.loads((T/'SOURCE-BINDING.json').read_text());tool=json.loads((T/'TOOLCHAIN.json').read_text())
 dotnet=sdk/'dotnet';csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'
 assert sha(dotnet)==tool['dotnet_sha256']and sha(csc)==tool['csc_sha256']
 refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'))
 inventory=[dict(name=p.name,bytes=p.stat().st_size,sha256=sha(p))for p in refs]
 assert len(refs)==163 and hashlib.sha256(json.dumps(inventory,sort_keys=True,separators=(',',':')).encode()).hexdigest()==tool['BCL_ref_inventory_sha256']
 paths={}
 for r in b['sources']:
  p=repo/r['path']if r['location']=='repo'else T/r['path']
  assert p.stat().st_size==r['bytes']and sha(p)==r['sha256'],str(p);paths[r['key']]=p
 out.mkdir(parents=True)
 for group,keys in b['managed_inputs'].items():
  src=[paths[k]for k in keys];quote=lambda p:'"'+str(p)+'"'
  flags=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/debug:portable','/checksumalgorithm:SHA256']
  lines=flags+['/out:'+quote(out/(group+'.dll')),'/pdb:'+quote(out/(group+'.pdb'))]+['/reference:'+quote(p)for p in refs]+['/embed:'+quote(p)for p in src]+[quote(p)for p in src]
  (out/(group+'.rsp')).write_text('\n'.join(lines)+'\n')
  (out/(group+'.runtimeconfig.json')).write_bytes((T/'runtimeconfig.json').read_bytes())
 result=dict(status='PREPARED_NOT_EXECUTED',commands=recipe(dotnet,csc,out),comparisons=[['python3','-B',str(T/'compare.py'),str(out/'baseline-run.stdout.log'),str(out/'candidate-run.stdout.log')]],API_reproduction_included=False,note='Execute manually under your own process supervisor with isolated HOME/XDG/TMP, GC512MiB and120s whole. Capture both streams and exit codes; require empty compiler logs/run stderr and exact matrices. This script does not supervise or execute. Recorded PE hashes identify the historical build, not relocated output. No Main/native.')
 (out/'COMMANDS.json').write_text(json.dumps(result,indent=2)+'\n');return result
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--sdk',required=True);p.add_argument('--output',required=True);p.add_argument('--repo',default=str(T.parents[1]));a=p.parse_args()
 print(json.dumps(prepare(a.sdk,a.output,a.repo),indent=2))
