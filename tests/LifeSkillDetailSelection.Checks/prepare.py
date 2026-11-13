#!/usr/bin/env python3
"""Prepare response files only. Never starts dotnet, Godot, builds or downloads."""
from pathlib import Path
import argparse,hashlib,json,base64
HERE=Path(__file__).resolve().parent
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def check(root,rows):
 for e in rows:
  p=root/e['path'];assert p.is_file() and p.stat().st_size==e['bytes'] and digest(p)==e['sha256'],str(p)
def main():
 a=argparse.ArgumentParser();a.add_argument('--mode',choices=['managed','api'],required=True)
 a.add_argument('--repo',type=Path,required=True);a.add_argument('--sdk',type=Path,required=True);a.add_argument('--out',type=Path,required=True)
 a.add_argument('--nuget',type=Path);a.add_argument('--libraries',type=Path)
 x=a.parse_args();repo=x.repo.resolve();sdk=x.sdk.resolve();out=x.out.resolve()
 assert not out.exists(),'output must be new'
 for p in [repo,sdk,out,HERE]+[p.resolve() for p in [x.nuget,x.libraries] if p]:
  assert not any(c in str(p) for c in ['"', '\n','\r']),'unsupported path character'
 t=json.loads((HERE/'toolchain.json').read_text());binding=json.loads((HERE/'source-binding.json').read_text())
 check(sdk,t['sdk_files']);check(HERE,binding['package_sources']);check(repo,binding['repo_sources'])
 refs=[sdk/e['path'] for e in t['sdk_files'] if '/ref/net8.0/' in e['path'] and e['path'].endswith('.dll')]
 assert len(refs)==163
 dotnet=str(sdk/'dotnet');csc=str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll')
 pending={};commands=[]
 if x.mode=='managed':
  assert x.libraries,'managed mode needs existing --libraries for the pinned Shared DTO assembly'
  libs=x.libraries.resolve();shared_rows=[e for e in t['fixed_libraries']if e['path']=='Jianxia2.Shared.dll'];check(libs,shared_rows);shared_bytes=(libs/'Jianxia2.Shared.dll').read_bytes()
  common=[repo/'client/Business/LifeSkillJournal.cs']+[HERE/n for n in ['GodotApi.cs','UiBoundary.cs','Checks.cs','Program.cs','GlobalUsings.cs']]
  for mode,title,seconds,runseconds in [('baseline','Baseline',30,10),('candidate','Candidate',30,15)]:
   source=HERE/'before/GameUi.LifeSkillJournal.cs' if mode=='baseline' else repo/'client/UI/GameUi.LifeSkillJournal.cs'
   options=list(t['managed_options'])+(['-define:CANDIDATE']if mode=='candidate' else [])
   lines=options+['-out:"'+str(out/(title+'.dll'))+'"','-pdb:"'+str(out/(title+'.pdb'))+'"']+['-r:"'+str(p)+'"'for p in refs+[out/'Jianxia2.Shared.dll']]+['"'+str(p)+'"'for p in [source]+common]
   pending[mode+'.rsp']='\n'.join(lines)+'\n'
   pending[title+'.runtimeconfig.json']=json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'},'rollForward':'Disable'}},indent=2)+'\n'
   commands.extend([dict(name=mode+'-csc',argv=[dotnet,csc,'-noconfig','@'+str(out/(mode+'.rsp'))],timeout_seconds=seconds),dict(name=mode+'-run',argv=[dotnet,str(out/(title+'.dll')),mode,str(out/(mode+'-result.json'))],timeout_seconds=runseconds)])
  directories=[];whole=100;gc='20000000'
 else:
  assert x.nuget and x.libraries,'api mode needs existing --nuget and --libraries'
  nuget=x.nuget.resolve();libs=x.libraries.resolve();check(nuget,t['nuget_files']);check(libs,t['fixed_libraries'])
  inputs=json.loads((HERE/'compile-inputs.json').read_text());check(repo,inputs)
  assert len(inputs)==1533
  allrefs=refs+[libs/e['path'] for e in t['fixed_libraries'] if e['path'].endswith('.dll')]+[nuget/t['GodotSharp_relative']]
  assert len(allrefs)==167
  lines=list(t['api_options'])+['-out:"'+str(out/'Jianxia2.Client.dll')+'"','-pdb:"'+str(out/'Jianxia2.Client.pdb')+'"']+['-reference:"'+str(p)+'"'for p in allrefs]
  lines+=['-analyzer:"'+str(nuget/t['generator_relative'])+'"','-analyzerconfig:"'+str(out/'compiler.globalconfig')+'"','-generatedfilesout:"'+str(out/'generated')+'"']
  lines+=['"'+str(repo/e['path'])+'"'for e in inputs]+['"'+str(HERE/'ApiGlobalUsings.cs')+'"']
  pending['client.rsp']='\n'.join(lines)+'\n'
  project=str(repo/'client')+'/'
  pending['compiler.globalconfig']='\n'.join(['is_global = true','build_property.GodotProjectDir = '+project,'build_property.GodotProjectDirBase64 = '+base64.b64encode(project.encode()).decode(),'build_property.GodotSourceGenerators = enabled','build_property.GodotDisabledSourceGenerators = ','build_property.IsGodotToolsProject = false'])+'\n'
  commands=[dict(name='client_compile_only',argv=[dotnet,csc,'-noconfig','@'+str(out/'client.rsp')],timeout_seconds=60)]
  directories=t['prepared_generator_directories'];whole=90;gc='80000000'
 out.mkdir(parents=True)
 if x.mode=='managed':(out/'Jianxia2.Shared.dll').write_bytes(shared_bytes)
 for d in directories:(out/d).mkdir(parents=True)
 for name,text in pending.items():(out/name).write_text(text)
 recipe=dict(status='PREPARED_NOT_EXECUTED',mode=x.mode,cwd=str(out),commands=commands,whole_timeout_seconds=whole,GC_heap_setting=gc,log_cap_bytes=8*1024*1024,output_DLL_executed=False,notes='Commands require a separate controlled execution with replacement HOME/TMP, deadlines, bounded logs and child-process-group cleanup. GC setting is not an RSS quota.')
 (out/'PREPARED.json').write_text(json.dumps(recipe,indent=2)+'\n')
 print(json.dumps({'status':'PREPARED_NOT_EXECUTED','mode':x.mode,'response_files':len(pending),'commands_listed':len(commands),'executed':False}))
if __name__=='__main__':main()
