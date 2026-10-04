#!/usr/bin/env python3
"""Build committed own C# sources plus reviewed deltas; do not run server Program."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-clock-linux-x64';DOTNET=os.environ.get('DOTNET','dotnet')
COMMIT='5f57162dd6e56dcc9af276fb341c61e7194b3366'
def git(repo,*args):return subprocess.check_output(['git','-C',str(repo),*args])
def main():
 parser=argparse.ArgumentParser();parser.add_argument('--target',type=Path,required=True);args=parser.parse_args()
 folder=ROOT/('runtime/gs-foundation/setup-clock-linux-x64/clean-server-'+COMMIT[:8]);assert not folder.exists(),'Use a new empty clean-server directory'
 folder.mkdir(parents=True)
 paths=git(args.target,'ls-tree','-r','--name-only',COMMIT,'--','server','shared').decode().splitlines()
 selected=[p for p in paths if p.endswith(('.cs','.csproj','.props','.targets')) or p=='server/config/sources.lock.json']
 assert selected and 'server/Jianxia2.Server.csproj' in selected
 inputs=[]
 for p in selected:
  data=git(args.target,'show',COMMIT+':'+p);dest=folder/p;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(data);inputs.append({'path':p,'sha256':hashlib.sha256(data).hexdigest()})
 overlay=[r['path'] for r in json.loads((DOC/'exact-delta.json').read_text())['changes']]
 overlay += [str(p.relative_to(ROOT)) for p in (ROOT/'server/GS/SetupSendLinuxX64').glob('*') if p.suffix in ('.cs','.csproj')]
 for p in overlay:
  dest=folder/p;dest.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/p,dest)
 query=subprocess.run([DOTNET,'msbuild','server/Jianxia2.Server.csproj','-getItem:Compile','-getProperty:AllowUnsafeBlocks'],cwd=folder,capture_output=True,text=True,timeout=60);assert query.returncode==0,query.stdout+query.stderr
 metadata=json.loads(query.stdout);compile_paths=[x['Identity'].replace('\\','/') for x in metadata['Items']['Compile']]
 assert metadata['Properties']['AllowUnsafeBlocks'].lower()=='false'
 excluded=['GS/TransportBuffer/','GS/SetupPayload/','GS/SetupSendLinuxX64/']
 assert not any(p.startswith(prefix) for p in compile_paths for prefix in excluded)
 build=subprocess.run([DOTNET,'build','server/Jianxia2.Server.csproj','-c','Release','-p:UseSharedCompilation=false','-m:1'],cwd=folder,capture_output=True,text=True,timeout=120)
 text=build.stdout+build.stderr;assert build.returncode==0,text;assert '0 Warning(s)' in text and '0 Error(s)' in text
 dlls=['GsFoundation.TransportBuffer.dll','GsFoundation.SetupPayload.dll','GsFoundation.SetupSend.LinuxX64.dll']
 output=folder/'server/bin/Release/net8.0';assert all((output/p).is_file() for p in dlls)
 artifact={'committedSourceBase':COMMIT,'cleanOwnSourceFiles':len(selected),'sourceInventorySha256':hashlib.sha256(json.dumps(inputs,sort_keys=True).encode()).hexdigest(),
  'overlays':{p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in overlay},'mainAllowUnsafeBlocks':False,'mainCompileItems':len(compile_paths),'excludedDirectories':excluded,
  'mainCompileExcludesAllThree':True,'dependencyDlls':{p:hashlib.sha256((output/p).read_bytes()).hexdigest() for p in dlls},'warnings':0,'errors':0,
  'serverProgramStarted':False,'originalCodeExecuted':False,'worldDatabaseOrAssetsCopied':False,'command':'dotnet build server/Jianxia2.Server.csproj -c Release -p:UseSharedCompilation=false -m:1'}
 evidence=DOC/'evidence';(evidence/'clean-server-validation.json').write_text(json.dumps(artifact,indent=2)+'\n')
 (evidence/'clean-server-build.txt').write_text(text.replace(str(ROOT),'<stage>').replace(str(ROOT.parents[2]),'<workspace>'))
 print(f'PASS default clean server0warnings/0errors; {len(compile_paths)} main compile items exclude all3 directories; all3 transitive DLLs present; server not started')
if __name__=='__main__':main()
