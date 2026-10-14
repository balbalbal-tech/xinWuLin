from pathlib import Path
import subprocess,json,hashlib,os
r=Path(__file__).resolve().parent
p=r/'source/server/GS/PlayerTaskSetter/Recovered_PlayerTaskSetter.cs';original=p.read_bytes()
mutations=[
 ('equal-fast-return','memory.Write32(Slot(task,key),unchecked((uint)requested));','if(old==requested)return 1;\n        memory.Write32(Slot(task,key),unchecked((uint)requested));','same-value write still stores missions and native sync'),
 ('cached-mismatch-access','int freshAllowed=AccessCode7ed06c(configuration.GetConfiguration7e6cd4(),key);','int freshAllowed=allowed;','mismatch second fresh configuration diagnostic exact order return0'),
 ('skip-last-slot','for(int slot=0;slot<=35;slot++)','for(int slot=0;slot<35;slot++)','all 36 mission slots dispatched in source order'),
 ('cache-mission-current','int current=Signed32(Slot(task,key));','int current=requested;','mission callback mutations feed later current but preserve requested event packet'),
 ('cache-mission-record','if(Signed32(address)<=0)return 0;\n        return Signed32(address);','int cached=Signed32(address);\n        if(cached<=0)return 0;\n        return cached;','positive mission record is freshly read twice'),
 ('owner-after-center','ulong capturedOwner=Owner(task); // 7e6429, before center getter\n            ulong center=events.GetCenterD6d65a();','ulong center=events.GetCenterD6d65a();\n            ulong capturedOwner=Owner(task);','event owner capture before center getter'),
 ('sync-gate-before-link','if(Owner(task)!=0&&Signed32(checked(Owner(task)+0x2fc))>=0&&needSync!=0)','if(needSync!=0&&Owner(task)!=0&&Signed32(checked(Owner(task)+0x2fc))>=0)','needSync0 does not reorder or omit link owner loads'),
 ('recipient-before-sender','ulong capturedSender=memory.Read64(checked(Global()+0x130b20));\n            int recipient=Signed32(checked(Owner(task)+0x2fc));','int recipient=Signed32(checked(Owner(task)+0x2fc));\n            ulong capturedSender=memory.Read64(checked(Global()+0x130b20));','sender captured before final owner and unguarded signed link'),
 ('event-fresh-slot','events.DispatchD6d774(center,capturedOwner,ChangeFormat,ChangeEvent,key,old,requested);','events.DispatchD6d774(center,capturedOwner,ChangeFormat,ChangeEvent,key,old,Signed32(Slot(task,key)));','mission callback mutations feed later current but preserve requested event packet'),
 ('packet-fresh-slot','BinaryPrimitives.WriteInt32LittleEndian(packet[5..9],requested);','BinaryPrimitives.WriteInt32LittleEndian(packet[5..9],Signed32(Slot(task,key)));','mission callback mutations feed later current but preserve requested event packet'),
 ('reorder-current-after-collection','int current=Signed32(Slot(task,key)); // before object+0x10 accessor\n                ulong collection=Collection4f246c(mission);','ulong collection=Collection4f246c(mission);\n                int current=Signed32(Slot(task,key));','current capture precedes checked collection accessor'),
 ('guard-cached-owner','if(Owner(task)!=0&&Signed32(checked(Owner(task)+0x2fc))>=0&&needSync!=0)','ulong cachedOwner=Owner(task);\n        if(cachedOwner!=0&&Signed32(checked(cachedOwner+0x2fc))>=0&&needSync!=0)','send guard null and link use distinct owner reads'),
]
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(r/'dotnet-home'),NUGET_PACKAGES=str(r/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
d='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet'
results=[]
try:
 for name,before,after,failure in mutations:
  text=original.decode();assert text.count(before)==1,(name,text.count(before));p.write_text(text.replace(before,after))
  with (r/f'logs/negative-{name}-build.log').open('w') as f:
   build=subprocess.run([d,'build','source/tests/GsPlayerTaskSetter/GsPlayerTaskSetter.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  assert build==0,(name,'build failed')
  dll=r/'source/tests/GsPlayerTaskSetter/bin/Debug/net8.0/GsPlayerTaskSetter.dll'
  module=dll.parent/'GsFoundation.PlayerTaskSetter.dll'
  with (r/f'logs/negative-{name}-run.log').open('w') as f:
   code=subprocess.run([d,str(dll)],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code!=0 and f'FAIL {failure}:' in log,(name,code,log)
  results.append({'mutation':name,'buildExit':build,'runExit':code,'expectedFailure':failure,'sourceSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'testDllSha256':hashlib.sha256(dll.read_bytes()).hexdigest(),'mutatedModuleDllSha256':hashlib.sha256(module.read_bytes()).hexdigest()})
  print('KILLED',name,flush=True)
finally:p.write_bytes(original)
(r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print('killed',len(results),'mutations; original source restored')
