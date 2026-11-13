"""Prepare offline commands only. Never launches a process or changes the repository."""
from pathlib import Path
import argparse,json,hashlib
T=Path(__file__).resolve().parent
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def prepare(sdk,out):
 sdk=Path(sdk).resolve();out=Path(out).resolve()
 assert not out.exists(),'choose a fresh output directory'
 binding=json.loads((T/'SOURCE-BINDING.json').read_text())
 tool=json.loads((T/'TOOLCHAIN.json').read_text())
 dotnet=sdk/'dotnet';csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'
 assert sha(dotnet)==tool['dotnet_sha256']and sha(csc)==tool['csc_sha256']
 refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'))
 inventory=[dict(name=p.name,bytes=p.stat().st_size,sha256=sha(p))for p in refs]
 digest=hashlib.sha256(json.dumps(inventory,sort_keys=True,separators=(',',':')).encode()).hexdigest()
 assert len(refs)==163 and digest==tool['BCL_ref_inventory_sha256']
 repo=T.parents[1]
 source_lists={}
 for variant,rows in binding['controlled_sources'].items():
  paths=[]
  for row in rows:
   p=repo/row['path'];assert p.stat().st_size==row['bytes']and sha(p)==row['sha256'],str(p);paths.append(p)
  source_lists[variant]=paths
 out.mkdir(parents=True)
 commands=[]
 for name in ['baseline','candidate']:
  paths=source_lists[name]
  flags=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/debug:portable','/checksumalgorithm:SHA256']
  lines=flags+['/out:"'+str(out/(name+'.dll'))+'"','/pdb:"'+str(out/(name+'.pdb'))+'"']+['/reference:"'+str(r)+'"'for r in refs]+['/embed:"'+str(p)+'"'for p in paths]+['"'+str(p)+'"'for p in paths]
  rsp=out/(name+'.rsp');rsp.write_text('\n'.join(lines)+'\n')
  (out/(name+'.runtimeconfig.json')).write_bytes((T/'runtimeconfig.json').read_bytes())
  commands.extend([dict(name=name+'-csc',argv=[str(dotnet),str(csc),'-noconfig','@'+str(rsp)],stdout=name+'-csc.stdout.log',stderr=name+'-csc.stderr.log'),dict(name=name+'-run',argv=[str(dotnet),str(out/(name+'.dll'))],stdout=name+'-run.stdout.log',stderr=name+'-run.stderr.log')])
 instructions=dict(status='PREPARED_NOT_EXECUTED',commands=commands,comparison=['python3','-B',str(T/'fixture/compare_runs.py'),str(out/'baseline-run.stdout.log'),str(out/'candidate-run.stdout.log')],note='Run commands manually with isolated HOME/XDG/TMP and explicit time/resource supervision. This recipe does not execute or supervise them. The recorded controlled compiles emitted one CS9258 info each, so their original empty-compiler-log gate failed. A future run is new evidence, not the recorded result.')
 (out/'COMMANDS.json').write_text(json.dumps(instructions,indent=2)+'\n')
 return instructions
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--sdk',required=True);p.add_argument('--output',required=True);a=p.parse_args()
 print(json.dumps(prepare(a.sdk,a.output),indent=2))
