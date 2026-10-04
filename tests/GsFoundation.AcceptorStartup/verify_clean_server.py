#!/usr/bin/env python3
"""Fresh committed own-code input plus the six reviewed production overlays."""
import argparse,hashlib,json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/acceptor-startup';DOTNET=os.environ.get('DOTNET','dotnet')
OVERLAY=['server/GS/SocketStartup/Recovered_LinuxX64LoopbackListener.cs','server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs','server/GS/SetupSendLinuxX64/GsFoundation.SetupSend.LinuxX64.csproj','server/Jianxia2.Server.csproj','server/GS/SetupSendLinuxX64/Recovered_KG_SocketServerAcceptor.cs','server/GS/SetupSendLinuxX64/NewOwnedEpoll.cs']
def git(target,*args):return subprocess.check_output(['git','-C',str(target),*args])
def main():
 p=argparse.ArgumentParser();p.add_argument('--target',type=Path,required=True);a=p.parse_args();commit=git(a.target,'rev-parse','HEAD').decode().strip()
 folder=ROOT/'runtime/gs-foundation/acceptor-startup'/('clean-server-'+commit[:8]);assert not folder.exists(),'Clean build needs a fresh directory';folder.mkdir(parents=True)
 paths=git(a.target,'ls-tree','-r','--name-only',commit,'--','server','shared').decode().splitlines();paths=[p for p in paths if p.endswith(('.cs','.csproj','.props','.targets')) or p=='server/config/sources.lock.json']
 inputs=[]
 for path in paths:
  data=git(a.target,'show',commit+':'+path);d=folder/path;d.parent.mkdir(parents=True,exist_ok=True);d.write_bytes(data);inputs.append({'path':path,'sha256':hashlib.sha256(data).hexdigest()})
 for path in OVERLAY:
  d=folder/path;d.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(ROOT/path,d)
 query=subprocess.run([DOTNET,'msbuild','server/Jianxia2.Server.csproj','-getItem:Compile','-getProperty:AllowUnsafeBlocks'],cwd=folder,capture_output=True,text=True,timeout=60);assert query.returncode==0,query.stderr;metadata=json.loads(query.stdout)
 compiled=[r['Identity'].replace('\\','/') for r in metadata['Items']['Compile']];excluded=['GS/TransportBuffer/','GS/SetupPayload/','GS/SetupSendLinuxX64/','GS/SocketStartup/']
 assert metadata['Properties']['AllowUnsafeBlocks']=='false';assert not any(p.startswith(d) for p in compiled for d in excluded)
 build=subprocess.run([DOTNET,'build','server/Jianxia2.Server.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=folder,capture_output=True,text=True,timeout=120);out=build.stdout+build.stderr;assert build.returncode==0,out;assert '0 Warning(s)' in out and '0 Error(s)' in out
 dlls=['GsFoundation.TransportBuffer.dll','GsFoundation.SetupPayload.dll','GsFoundation.SetupSend.LinuxX64.dll','GsFoundation.SocketStartup.dll'];output=folder/'server/bin/Release/net8.0';assert all((output/d).is_file() for d in dlls)
 report={'committedSourceBase':commit,'cleanOwnFiles':len(paths),'sourceInventorySha256':hashlib.sha256(json.dumps(inputs,sort_keys=True).encode()).hexdigest(),'overlays':{p:hashlib.sha256((ROOT/p).read_bytes()).hexdigest() for p in OVERLAY},'mainCompileItems':len(compiled),'mainAllowUnsafeBlocks':False,'excludedDirectories':excluded,'dependencyDlls':{p:hashlib.sha256((output/p).read_bytes()).hexdigest() for p in dlls},'warnings':0,'errors':0,'serverStarted':False,'originalExecuted':False,'worldAssetsCopied':False}
 (DOC/'evidence/clean-server-validation.json').write_text(json.dumps(report,indent=2)+'\n');(DOC/'evidence/clean-server-build.txt').write_text(out.replace(str(ROOT),'<stage>'));print('PASS '+json.dumps(report))
if __name__=='__main__':main()
