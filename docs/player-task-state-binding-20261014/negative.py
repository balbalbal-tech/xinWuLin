from pathlib import Path
import subprocess,json,hashlib,os
r=Path(__file__).resolve().parent
p=r/'source/server/GS/PlayerTaskStateBinding/Recovered_PlayerTaskStateBinding.cs';original=p.read_bytes()
mutations=[
 ('eager-owner-bind','Region.Write64(0x40808,0); // constructor helper, not reset','Region.Write64(0x40808,Address-PlayerTaskOffset); // incorrect eager owner','constructor does not eagerly bind enclosing Player'),
 ('reset-owner','// +40802/+40803 untouched; owner +40808 untouched.','Region.Write64(0x40808,0); // incorrect reset owner','reset clears poisoned payload but preserves bound owner and padding'),
 ('skip-repeated-flag','state.WriteFlag00(); // 7e6120 repeats the reset write','// mutation: omitted repeated flag write','task constructor initializes exact data auxiliary flags and owner'),
 ('initialize-padding','// +40802/+40803 untouched; owner +40808 untouched.','Region.Write8(0x40802,0);Region.Write8(0x40803,0); // incorrect padding initialization','padding remains unknown and never falls through to external zero'),
 ('config-reset-zero','Region.Fill(0,RepresentedExtent,0xff);','Region.Fill(0,RepresentedExtent,0);','observed null open leavesFF and returns0 without release'),
 ('skip-load-reset','        Recovered_ResetAt7e70b4();\n        New_LoadPhase','        // mutation omitted load reset\n        New_LoadPhase','factory observesFF before open and unavailable acquisition remains a failure'),
 ('skip-last-row','for(int row=3;row<=height;row=checked(row+1))','for(int row=3;row<height;row=checked(row+1))','rows begin at3 include height and height is captured once'),
 ('reject-default-key-zero','if(key<0||key>65535)continue;','if(key<=0||key>65535)continue;','missing TaskId writes default0 and accepted missing AccessCode writes0'),
 ('wrong-access-stride','int entry=checked(key*8);','int entry=checked(key*4);','inclusive valid TaskId bounds and signed access DWORDs'),
 ('skip-client-read','_=table.GetNamedInteger(row,"ClientModify",0,ref value,1);','// mutation skipped observable ClientModify read','all five named reads retain exact order defaults and flag'),
 ('client-drives-clear','_=table.GetNamedInteger(row,"ClearFlag",0,ref value,1);','int ignoredClear=0;_=table.GetNamedInteger(row,"ClearFlag",0,ref ignoredClear,1);','ClientModify call result is overwritten and does not set bits'),
 ('skip-release','try{table.Release();}','try{ /* mutation skipped release */ }','rows begin at3 include height and height is captured once'),
 ('swallow-double-failure','throw new AggregateException("NEW task table cleanup double fault.",primaryFailure,cleanupFailure);','throw new AggregateException(cleanupFailure);','exception-path release runs once and failure is not swallowed'),
 ('allow-faulted-provider','if(New_LoadPhase is not (New_TaskConfigurationLoadPhase.CompletedWithoutTable or New_TaskConfigurationLoadPhase.CompletedWithTable))','if(New_LoadPhase==New_TaskConfigurationLoadPhase.ConstructedOnly)','failed reload revokes prior NEW provider readiness without rolling back prefix'),
 ('loader-success-return','return 0; // source accumulator stays zero on every normal path','return 1; // incorrect success reinterpretation','normal loader return remains0 with populated table'),
 ('clone-shared-write','else region.Write32(checked((int)(address-region.Address)),value);','else { /* mutation loses writes instead of shared storage */ }','two adapters share exact writable task and configuration objects'),
]
env=os.environ.copy();env.update(DOTNET_CLI_HOME=str(r/'dotnet-home'),NUGET_PACKAGES=str(r/'nuget-packages'),MSBUILDDISABLENODEREUSE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
d='/tmp/jianxia-toolchain-20261014/dotnet-8.0.425/dotnet';results=[]
try:
 for name,before,after,failure in mutations:
  source=original.decode();assert source.count(before)==1,(name,source.count(before));p.write_text(source.replace(before,after))
  with (r/f'logs/negative-{name}-build.log').open('w') as f:
   build=subprocess.run([d,'build','source/tests/GsPlayerTaskStateBinding/GsPlayerTaskStateBinding.csproj','-c','Debug','--configfile','source/NuGet.Config','-m:1','-nr:false','-p:UseSharedCompilation=false'],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  assert build==0,(name,'build failed')
  dll=r/'source/tests/GsPlayerTaskStateBinding/bin/Debug/net8.0/GsPlayerTaskStateBinding.dll';module=dll.parent/'GsFoundation.PlayerTaskStateBinding.dll'
  with (r/f'logs/negative-{name}-run.log').open('w') as f:
   code=subprocess.run([d,str(dll)],cwd=r,env=env,stdout=f,stderr=subprocess.STDOUT).returncode
  log=(r/f'logs/negative-{name}-run.log').read_text();assert code!=0 and f'FAIL {failure}:' in log,(name,code,log)
  results.append({'mutation':name,'buildExit':build,'runExit':code,'expectedFailure':failure,'sourceSha256':hashlib.sha256(p.read_bytes()).hexdigest(),'testDllSha256':hashlib.sha256(dll.read_bytes()).hexdigest(),'mutatedModuleDllSha256':hashlib.sha256(module.read_bytes()).hexdigest()})
  print('KILLED',name,flush=True)
finally:p.write_bytes(original)
(r/'logs/negatives.json').write_text(json.dumps(results,indent=2)+'\n');print('killed',len(results),'mutations; original source restored')
