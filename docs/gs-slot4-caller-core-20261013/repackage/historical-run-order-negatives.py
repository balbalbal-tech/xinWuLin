#!/usr/bin/env python3
"""Supplement: true two-sided read-order exchanges (not duplicate-index mutations)."""
from pathlib import Path
import datetime,fcntl,hashlib,json,os,subprocess
C=Path(__file__).resolve().parent; ROOT=C.parent; V=C/'verification-tree'
SDK=ROOT/'recovered-toolchain-20261012/dotnet-8.0.425/dotnet'
S=V/'server/GS/Slot4AttributeCaller/Recovered_Slot4AttributeCaller.cs'
PROJ=V/'tests/GsSlot4AttributeCaller/GsSlot4AttributeCaller.csproj'
DLL=V/'runtime/gs-foundation/slot4-caller/bin/tests/Release/net8.0/GsSlot4AttributeCaller.dll'
LOG=C/'logs/negative-tests'; original=S.read_text(); rows=[]
lock=(ROOT/'.sdk-owner.lock').open('w');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1
(ROOT/'.sdk-owner').write_text('gs-slot4 true-order negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy();env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT4_ORACLE_DIRECTORY=str(C/'overlay/docs/gs-slot4-caller-core-20261013/source/oracle'));env.pop('SLOT4_ACTUAL_RESULTS',None)
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,settings=env):
 p=subprocess.run(args,env=settings,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT)
 (LOG/(name+'.log')).write_text(p.stdout);return p
try:
 for name,a,b in [('true-composite-read-order-swap','ReadAttribute32(0x9e)','ReadAttribute32(0x9d)'),('true-tail-read-order-swap','ReadAttribute32(0x1b)','ReadAttribute32(0x1a)')]:
  assert a in original and b in original
  changed=original.replace(a,'SLOT4_TEMP_INDEX').replace(b,a).replace('SLOT4_TEMP_INDEX',b)
  S.write_text(changed);compiled=run(build,name+'-build');assert compiled.returncode==0,compiled.stdout
  tested=run([str(SDK),str(DLL)],name+'-test');assert tested.returncode!=0,('survived',name)
  rows.append({'name':name,'kind':'compiled-true-two-sided-index-exchange','build_exit':compiled.returncode,'test_exit':tested.returncode,'first_failure':tested.stdout.splitlines()[0],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()})
  print('REJECTED',name,flush=True)
 S.write_text(original);compiled=run(build,'order-restored-build');assert compiled.returncode==0,compiled.stdout
 settings=env.copy();settings['SLOT4_ACTUAL_RESULTS']=str(C/'logs/actual-slot4-results.json')
 tested=run([str(SDK),str(DLL)],'order-restored-final-test',settings);assert tested.returncode==0,tested.stdout
 assert S.read_text()==original
 (C/'logs/order-negative-test-results.json').write_text(json.dumps({'result':'PASS','semantic_mutations':2,'all_mutants_compiled':True,'source_restored_sha256':hashlib.sha256(S.read_bytes()).hexdigest(),'final_test':tested.stdout.strip(),'results':rows},indent=2)+'\n')
 print(tested.stdout.strip(),flush=True)
finally:
 S.write_text(original)
 (ROOT/'.sdk-owner').write_text('released by gs-slot4 true-order negative tests '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
