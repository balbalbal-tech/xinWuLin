"""Prepare exact pure-helper compiler inputs only. Never launches processes."""
from pathlib import Path
import json,argparse,hashlib,importlib.util
ROOT=Path(__file__).resolve().parent
def quote(p):
 p=str(p);assert '"'not in p and '\n'not in p and '\r'not in p
 return '"'+p+'"'
def rsp(out,refs,sources):
 assert len(refs)==163 and len(set(map(str,refs)))==163
 assert len(sources)==4 and len(set(map(str,sources)))==4
 flags=['/nologo','/nostdlib+','/target:exe','/langversion:12','/nullable:enable','/warnaserror+','/deterministic+','/debug:portable','/checksumalgorithm:SHA256']
 return '\n'.join(flags+['/out:'+quote(out/'WorldMapPortalIntent.Checks.dll'),'/pdb:'+quote(out/'WorldMapPortalIntent.Checks.pdb')]+['/reference:'+quote(p)for p in refs]+['/embed:'+quote(p)for p in sources]+[quote(p)for p in sources])+'\n'
def models():
 refs=[Path('/offline refs')/str(i)for i in range(163)];sources=[Path('/source files')/str(i)for i in range(4)];out=Path('/new output')
 text=rsp(out,refs,sources);assert text.count('/reference:')==163 and text.count('/embed:')==4 and '"/source files/0"'in text
 bad=[(refs[:-1],sources),(refs+[refs[0]],sources),(refs,sources[:-1]),(refs,[*sources[:3],sources[0]])]
 for rr,ss in bad:
  try:rsp(out,rr,ss)
  except AssertionError:pass
  else:raise AssertionError('bad recipe accepted')
 try:quote('/bad"quote')
 except AssertionError:pass
 else:raise AssertionError('unescaped quote accepted')
 return {'recipe_negative_models':5,'prepared_commands_executed':False}
def prepare(repo,dotnet,out):
 repo=repo.resolve();dotnet=dotnet.resolve();out=out.resolve()
 assert not out.exists(),'Choose a new empty destination'
 assert dotnet.is_file(),'Supply an installed dotnet executable'
 spec=importlib.util.spec_from_file_location('recorded',ROOT/'validate_recorded.py');v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
 v.source_check(repo)
 tc=json.loads((ROOT/'toolchain.json').read_text())
 assert hashlib.sha256((ROOT/'toolchain.json').read_bytes()).hexdigest()=='7d459f9ced0bc41ef24684f91fde07f0e6e8af3b8be3a8ceb73acd301af3d869'
 sdk=dotnet.parent
 for row in [tc['compiler']]+tc['references']:v.check(sdk/row['path'],row)
 refs=[sdk/row['path']for row in tc['references']]
 sources=[ROOT/'GlobalUsings.cs',repo/'client/UI/WorldMapCatalog.cs',repo/'client/UI/WorldMapPortalIntentFeedback.cs',ROOT/'Program.cs']
 out.mkdir(parents=True)
 (out/'projection.rsp').write_text(rsp(out,refs,sources))
 (out/'WorldMapPortalIntent.Checks.runtimeconfig.json').write_bytes((ROOT/'runtimeconfig.json').read_bytes())
 commands=[{'name':'compile','argv':[str(dotnet),str(sdk/tc['compiler']['path']),'-noconfig','@'+str(out/'projection.rsp')],'suggested_timeout_seconds':30,'stdout':str(out/'projection-csc.stdout.log'),'stderr':str(out/'projection-csc.stderr.log')},{'name':'run','argv':[str(dotnet),str(out/'WorldMapPortalIntent.Checks.dll')],'suggested_timeout_seconds':15,'stdout':str(out/'projection-run.stdout.log'),'stderr':str(out/'projection-run.stderr.log')}]
 result={'status':'PREPARED_NOT_EXECUTED','commands':commands,'note':'Run manually under your own timeout/process supervisor and capture the named logs. This script supplies no process supervision. Compare the run log with compare_output.py. Do not run Client/Main/Godot as part of this pure recipe.'}
 (out/'COMMANDS.json').write_text(json.dumps(result,indent=2)+'\n');return result
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo',type=Path,default=ROOT.parents[1]);p.add_argument('--dotnet',type=Path);p.add_argument('--out',type=Path);p.add_argument('--self-test',action='store_true');a=p.parse_args()
 if a.self_test:r=models()
 else:
  assert a.dotnet and a.out,'--dotnet and --out required'
  r=prepare(a.repo,a.dotnet,a.out)
 print(json.dumps(r,ensure_ascii=False,indent=2))
