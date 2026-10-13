#!/usr/bin/env python3
"""Additional explicit ring-wrap and actual field-order semantic negatives."""
import datetime,fcntl,gzip,hashlib,json,os,pathlib,resource,subprocess
HERE=pathlib.Path(__file__).resolve().parent;C=pathlib.Path(os.environ['GS_VERIFICATION_OUTPUT']).resolve();V=pathlib.Path(os.environ['GS_NEGATIVE_STAGING']).resolve();ROOT=pathlib.Path(os.environ['GS_SDK_LOCK_ROOT']).resolve();SDK=pathlib.Path(os.environ['DOTNET']).resolve()
assert V!=HERE.parents[1] and (V/'.slot7-negative-staging').is_file()
S=V/'server/GS/Slot7RelationCaller/Recovered_Slot7RelationCaller.cs';PROJ=V/'tests/GsSlot7RelationCaller/GsSlot7RelationCaller.csproj';DLL=V/'runtime/gs-foundation/slot7-caller/bin/tests/Release/net8.0/GsSlot7RelationCaller.dll'
LOG=C/'logs/order-wrap-negatives';LOG.mkdir(exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB);assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1
(ROOT/'.sdk-owner').write_text('gs-slot7 order/wrap negatives '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy();env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT7_SOURCE_DIRECTORY=str(HERE/'source'),SLOT7_ACTUAL_RESULTS=str(LOG/'unexpected-success.json'))
original=S.read_text();mutants=[];rows=[]
def change(name,before,after):
 assert original.count(before)==1,name
 mutants.append((name,original.replace(before,after)))
change('pair-loss-of-ring-wrap','return (high << 16) + low;','return checked((high << 16) + low);')
change('hash-loss-of-sum-wrap','uint sum = hash + (uint)((sbyte)name[i] * (i + 1));','uint sum = checked(hash + unchecked((uint)((sbyte)name[i] * (i + 1))));')
change('hash-loss-of-multiply-wrap','hash = 0u - 17u * sum;','hash = checked(0u - 17u * sum);')
change('caller-precommits-future-entries','entry.CachedRaw32 = value; observer?.Observe("write_cache", index, value);','foreach (var later in checker.Entries.Skip(index)) later.CachedRaw32 = value; observer?.Observe("write_cache", index, value);')
change('override-key-truncated16','state.Overrides.TryGetValue(key, out Recovered_RelationOverride? row)','state.Overrides.TryGetValue(unchecked((ushort)key), out Recovered_RelationOverride? row)')
change('record-read-right-before-left','''        uint a = store.Records[left.Value].KeyField0c;
        observer?.Observe("read_record_key", left.Value, a);
        uint b = store.Records[right.Value].KeyField0c;
        observer?.Observe("read_record_key", right.Value, b);''','''        uint b = store.Records[right.Value].KeyField0c;
        observer?.Observe("read_record_key", right.Value, b);
        uint a = store.Records[left.Value].KeyField0c;
        observer?.Observe("read_record_key", left.Value, a);''')
change('sender-read-before-owner-gate','Recovered_RelationOwner? owner = route.ReadOwner1a0();','_ = route.ReadSender130b20(); Recovered_RelationOwner? owner = route.ReadOwner1a0();')
change('vector-finish-read-once','int index = 0; observer?.Observe("read_vector_begin", index);','int finishSnapshot = checker.Entries.Count; int index = 0; observer?.Observe("read_vector_begin", index);')
name,s=mutants.pop();mutants.append((name,s.replace('int finish = checker.Entries.Count;','int finish = finishSnapshot;')))
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,environment=None):
 p=subprocess.run(args,env=environment or env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,preexec_fn=lambda:resource.setrlimit(resource.RLIMIT_CORE,(0,0)))
 (LOG/(name+'.log')).write_text(p.stdout);return p
try:
 for name,s in mutants:
  S.write_text(s);b=run(build,name+'-build');assert b.returncode==0,(name,b.stdout)
  t=run([str(SDK),str(DLL)],name+'-test');assert t.returncode!=0,(name,'survived')
  rows.append({'name':name,'kind':'compiled-semantic-mutation','build_exit':0,'test_exit':t.returncode,'first_failure':t.stdout.splitlines()[0][:1000],'mutated_sha256':hashlib.sha256(s.encode()).hexdigest()});print('REJECTED',name,flush=True)
 S.write_text(original);b=run(build,'restored-build');assert b.returncode==0,b.stdout
 finalenv=env.copy();finalenv['SLOT7_ACTUAL_RESULTS']=str(C/'logs/actual-slot7-results.json');t=run([str(SDK),str(DLL)],'restored-test',finalenv);assert t.returncode==0,t.stdout
 actual=C/'logs/actual-slot7-results.json';actual.with_suffix('.json.gz').write_bytes(gzip.compress(actual.read_bytes(),compresslevel=9,mtime=0))
 (C/'logs/order-wrap-negative-results.json').write_text(json.dumps({'result':'PASS','semantic_mutations':len(mutants),'all_mutants_compiled':True,'restored_sha256':hashlib.sha256(S.read_bytes()).hexdigest(),'final_test':t.stdout.strip(),'results':rows},indent=2)+'\n');print(t.stdout.strip())
finally:
 S.write_text(original);(ROOT/'.sdk-owner').write_text('released by gs-slot7 order/wrap negatives at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
