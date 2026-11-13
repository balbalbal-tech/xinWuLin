"""Prepare offline commands only; never launch or supervise a process."""
from pathlib import Path
import argparse,json,hashlib,copy
T=Path(__file__).resolve().parent
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
def recipe(dotnet,csc,out):
 return [dict(name='fixture-'+stage,argv=[str(dotnet),str(csc),'-noconfig','@'+str(out/'fixture.rsp')]if stage=='csc'else[str(dotnet),str(out/'fixture.dll')],stdout=str(out/('fixture-'+stage+'.stdout.log')),stderr=str(out/('fixture-'+stage+'.stderr.log')),suggested_timeout_seconds=30 if stage=='csc'else 15)for stage in ['csc','run']]
def gate(r,d,c,o):assert r==recipe(d,c,o)
def models():
 d=Path('/sdk/dotnet');c=Path('/sdk/csc.dll');o=Path('/fresh');good=recipe(d,c,o)
 bad=[good[:-1],list(reversed(good))]
 for i,k,v in [(0,'argv',['sh','-c','x']),(1,'argv',[str(d),'/Main.dll']),(0,'suggested_timeout_seconds',90)]:
  x=copy.deepcopy(good);x[i][k]=v;bad.append(x)
 for x in bad:
  try:gate(x,d,c,o)
  except AssertionError:pass
  else:raise AssertionError('wrong recipe accepted')
 return dict(recipe_models=len(bad),commands_executed=False)
def prepare(sdk,out):
 sdk=Path(sdk).resolve();out=Path(out).resolve();assert not out.exists(),'use a fresh output directory'
 tool=json.loads((T/'TOOLCHAIN.json').read_text());b=json.loads((T/'SOURCE-BINDING.json').read_text())
 dotnet=sdk/'dotnet';csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'
 assert sha(dotnet)==tool['dotnet_sha256']and sha(csc)==tool['csc_sha256']
 refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'))
 inventory=[dict(name=p.name,bytes=p.stat().st_size,sha256=sha(p))for p in refs]
 assert len(refs)==163 and hashlib.sha256(json.dumps(inventory,sort_keys=True,separators=(',',':')).encode()).hexdigest()==tool['BCL_ref_inventory_sha256']
 src=[]
 for r in b['compiled_sources']:
  p=T/r['path'];assert p.stat().st_size==r['bytes']and sha(p)==r['sha256'];src.append(p)
 out.mkdir(parents=True);quote=lambda p:'"'+str(p)+'"'
 flags=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/debug:portable','/checksumalgorithm:SHA256']
 lines=flags+['/out:'+quote(out/'fixture.dll'),'/pdb:'+quote(out/'fixture.pdb')]+['/reference:'+quote(p)for p in refs]+['/embed:'+quote(p)for p in src]+[quote(p)for p in src]
 (out/'fixture.rsp').write_text('\n'.join(lines)+'\n')
 (out/'fixture.runtimeconfig.json').write_bytes((T/'runtimeconfig.json').read_bytes())
 result=dict(status='PREPARED_NOT_EXECUTED',commands=recipe(dotnet,csc,out),compare=['python3','-B',str(T/'compare.py'),str(out/'fixture-run.stdout.log')],note='Manual isolated supervision required: compile30/run15/whole90 seconds, GC512MiB. Capture all logs and exit codes. No process launched or supervised here; no full View/native.')
 (out/'COMMANDS.json').write_text(json.dumps(result,indent=2)+'\n');return result
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--sdk',required=True);p.add_argument('--output',required=True);a=p.parse_args();print(json.dumps(prepare(a.sdk,a.output),indent=2))
