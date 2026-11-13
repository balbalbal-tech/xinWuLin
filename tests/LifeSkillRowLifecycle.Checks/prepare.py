#!/usr/bin/env python3
"""Prepare response/config files only. Does not launch any process or download."""
from pathlib import Path
import argparse,hashlib,json,base64
HERE=Path(__file__).resolve().parent
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def check(root,rows):
 for e in rows:
  p=root/e['path'];assert p.is_file()and p.stat().st_size==e['bytes']and digest(p)==e['sha256'],str(p)
def main():
 a=argparse.ArgumentParser();a.add_argument('--mode',choices=['tab','fence','pool','api'],required=True)
 for key in ['repo','sdk','out','libraries']:a.add_argument('--'+key,type=Path,required=True)
 a.add_argument('--nuget',type=Path);x=a.parse_args()
 repo=x.repo.resolve();sdk=x.sdk.resolve();out=x.out.resolve();libs=x.libraries.resolve()
 assert not out.exists(),'output must be new'
 for p in [repo,sdk,out,libs,HERE]+([x.nuget.resolve()]if x.nuget else []):
  assert not any(c in str(p)for c in ['"','\n','\r']),'unsupported path character'
 t=json.loads((HERE/'toolchain.json').read_text());b=json.loads((HERE/'source-binding.json').read_text())
 check(sdk,t['sdk_files']);check(HERE,b['package_sources']);check(repo,b['repo_sources'])
 refs=[sdk/e['path']for e in t['sdk_files']if '/ref/net8.0/'in e['path']and e['path'].endswith('.dll')]
 assert len(refs)==163
 dotnet=str(sdk/'dotnet');csc=str(sdk/'sdk/8.0.428/Roslyn/bincore/csc.dll')
 pending={};commands=[];shared=None;directories=[]
 if x.mode!='api':
  check(libs,[e for e in t['fixed_libraries']if e['path']=='Jianxia2.Shared.dll']);shared=(libs/'Jianxia2.Shared.dll').read_bytes()
  stage=json.loads((HERE/'stage-bindings.json').read_text())[x.mode]
  for mode,title,cs_seconds,run_seconds in [('baseline','Baseline',30,10),('candidate','Candidate',30,15)]:
   sources=[]
   for e in stage[mode+'_sources']:
    root=repo if e['root']=='repo'else HERE;check(root,[e]);sources.append(root/e['path'])
   options=list(t['managed_options'])+(['-define:CANDIDATE']if mode=='candidate'else [])
   lines=options+['-out:"'+str(out/(title+'.dll'))+'"','-pdb:"'+str(out/(title+'.pdb'))+'"']
   lines+=['-r:"'+str(p)+'"'for p in refs+[out/'Jianxia2.Shared.dll']]
   lines+=['"'+str(p)+'"'for p in sources]
   pending[mode+'.rsp']='\n'.join(lines)+'\n'
   pending[title+'.runtimeconfig.json']=json.dumps({'runtimeOptions':{'tfm':'net8.0','framework':{'name':'Microsoft.NETCore.App','version':'8.0.34'},'rollForward':'Disable'}},indent=2)+'\n'
   commands.extend([dict(name=mode+'-csc',argv=[dotnet,csc,'-noconfig','@'+str(out/(mode+'.rsp'))],timeout_seconds=cs_seconds),dict(name=mode+'-run',argv=[dotnet,str(out/(title+'.dll')),mode,str(out/(mode+'-result.json'))],timeout_seconds=run_seconds)])
  whole=100;gc='20000000'
 else:
  assert x.nuget,'API preparation requires existing --nuget'
  nuget=x.nuget.resolve();check(nuget,t['nuget_files']);check(libs,t['fixed_libraries'])
  inputs=json.loads((HERE/'compile-inputs.json').read_text());check(repo,inputs);assert len(inputs)==1534
  allrefs=refs+[libs/e['path']for e in t['fixed_libraries']if e['path'].endswith('.dll')]+[nuget/t['GodotSharp_relative']];assert len(allrefs)==167
  lines=list(t['api_options'])+['-out:"'+str(out/'Jianxia2.Client.dll')+'"','-pdb:"'+str(out/'Jianxia2.Client.pdb')+'"']+['-reference:"'+str(p)+'"'for p in allrefs]
  lines+=['-analyzer:"'+str(nuget/t['generator_relative'])+'"','-analyzerconfig:"'+str(out/'compiler.globalconfig')+'"','-generatedfilesout:"'+str(out/'generated')+'"']
  lines+=['"'+str(repo/e['path'])+'"'for e in inputs]+['"'+str(HERE/'ApiGlobalUsings.cs')+'"']
  pending['client.rsp']='\n'.join(lines)+'\n';project=str(repo/'client')+'/'
  pending['compiler.globalconfig']='\n'.join(['is_global = true','build_property.GodotProjectDir = '+project,'build_property.GodotProjectDirBase64 = '+base64.b64encode(project.encode()).decode(),'build_property.GodotSourceGenerators = enabled','build_property.GodotDisabledSourceGenerators = ','build_property.IsGodotToolsProject = false'])+'\n'
  commands=[dict(name='client_compile_only',argv=[dotnet,csc,'-noconfig','@'+str(out/'client.rsp')],timeout_seconds=60)]
  directories=t['prepared_generator_directories'];whole=90;gc='80000000'
 out.mkdir(parents=True)
 if shared is not None:(out/'Jianxia2.Shared.dll').write_bytes(shared)
 for d in directories:(out/d).mkdir(parents=True)
 for name,text in pending.items():(out/name).write_text(text)
 recipe=dict(status='PREPARED_NOT_EXECUTED',mode=x.mode,cwd=str(out),commands=commands,whole_timeout_seconds=whole,GC_heap_setting=gc,log_cap_bytes=8*1024*1024,notes='Preparation only. Execute only under separate supervision providing isolated HOME/TMP, deadlines, bounded logs and child-process-group cleanup. GC is not an RSS quota. API DLL must not be executed by this recipe.')
 (out/'PREPARED.json').write_text(json.dumps(recipe,indent=2)+'\n')
 print(json.dumps({'status':'PREPARED_NOT_EXECUTED','mode':x.mode,'commands_listed':len(commands),'executed':False}))
if __name__=='__main__':main()
