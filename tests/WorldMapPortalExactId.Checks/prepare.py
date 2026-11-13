"""Prepare commands only; no process launch, runner or network access."""
from pathlib import Path
import argparse,json,hashlib
T=Path(__file__).resolve().parent
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def prepare(sdk,out,repo):
 sdk=Path(sdk).resolve();out=Path(out).resolve();repo=Path(repo).resolve();local=T.parents[1]
 assert not out.exists(),'use a fresh output directory'
 b=json.loads((T/'SOURCE-BINDING.json').read_text());tool=json.loads((T/'TOOLCHAIN.json').read_text())
 dotnet=sdk/'dotnet';csc=sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll'
 assert sha(dotnet)==tool['dotnet_sha256'] and sha(csc)==tool['csc_sha256']
 refs=sorted((sdk/'packs/Microsoft.NETCore.App.Ref/8.0.34/ref/net8.0').glob('*.dll'))
 inventory=[dict(name=p.name,bytes=p.stat().st_size,sha256=sha(p))for p in refs]
 assert len(refs)==163 and hashlib.sha256(json.dumps(inventory,sort_keys=True,separators=(',',':')).encode()).hexdigest()==tool['BCL_ref_inventory_sha256']
 paths={}
 for r in b['sources']:
  p=repo/r['path']if r['path'].startswith('client/')else local/r['path']
  assert p.stat().st_size==r['bytes'] and sha(p)==r['sha256'],str(p)
  paths[r['path']]=p
 out.mkdir(parents=True);commands=[];comparisons=[]
 for group,variants in b['controlled_sources'].items():
  folder=out/group;folder.mkdir()
  for variant,keys in variants.items():
   src=[paths[k]for k in keys]
   flags=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/debug:portable','/checksumalgorithm:SHA256']
   quote=lambda p:'"'+str(p)+'"'
   lines=flags+['/out:'+quote(folder/(variant+'.dll')),'/pdb:'+quote(folder/(variant+'.pdb'))]+['/reference:'+quote(p)for p in refs]+['/embed:'+quote(p)for p in src]+[quote(p)for p in src]
   rsp=folder/(variant+'.rsp');rsp.write_text('\n'.join(lines)+'\n')
   (folder/(variant+'.runtimeconfig.json')).write_bytes((T/'runtimeconfig.json').read_bytes())
   commands.extend([dict(name=group+'-'+variant+'-csc',argv=[str(dotnet),str(csc),'-noconfig','@'+str(rsp)],stdout=str(folder/(variant+'-csc.stdout.log')),stderr=str(folder/(variant+'-csc.stderr.log')),suggested_timeout_seconds=30),dict(name=group+'-'+variant+'-run',argv=[str(dotnet),str(folder/(variant+'.dll'))],stdout=str(folder/(variant+'-run.stdout.log')),stderr=str(folder/(variant+'-run.stderr.log')),suggested_timeout_seconds=15)])
  comparisons.append(['python3','-B',str(T/'fixture'/group/'compare_runs.py'),str(folder/'baseline-run.stdout.log'),str(folder/'candidate-run.stdout.log')])
 result=dict(status='PREPARED_NOT_EXECUTED',commands=commands,comparisons=comparisons,API_compilation_replayed=False,note='Manually execute each separate four-stage fixture with isolated HOME/XDG/TMP, GC 512 MiB and whole timeout 120 seconds using your own process supervisor. Record exit codes and capture both streams. Require empty compiler logs/run stderr and exact expected matrices. This file does not execute or supervise commands. Do not run Main/native. Recorded PE hashes are historical identities, not expected hashes after relocation.')
 (out/'COMMANDS.json').write_text(json.dumps(result,indent=2)+'\n');return result
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--sdk',required=True);p.add_argument('--output',required=True);p.add_argument('--repo',default=str(T.parents[1]));a=p.parse_args()
 print(json.dumps(prepare(a.sdk,a.output,a.repo),indent=2))
