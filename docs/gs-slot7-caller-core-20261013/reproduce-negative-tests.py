#!/usr/bin/env python3
"""Compile-valid semantic mutations in explicit disposable staging; production is never edited."""
import datetime,fcntl,gzip,hashlib,json,os,pathlib,resource,subprocess
HERE=pathlib.Path(__file__).resolve().parent
C=pathlib.Path(os.environ['GS_VERIFICATION_OUTPUT']).resolve();V=pathlib.Path(os.environ['GS_NEGATIVE_STAGING']).resolve()
ROOT=pathlib.Path(os.environ['GS_SDK_LOCK_ROOT']).resolve();SDK=pathlib.Path(os.environ['DOTNET']).resolve()
assert V != HERE.parents[1] and (V/'.slot7-negative-staging').is_file(),'Disposable staging marker required'
S=V/'server/GS/Slot7RelationCaller/Recovered_Slot7RelationCaller.cs'
PROJ=V/'tests/GsSlot7RelationCaller/GsSlot7RelationCaller.csproj';DLL=V/'runtime/gs-foundation/slot7-caller/bin/tests/Release/net8.0/GsSlot7RelationCaller.dll'
LOG=C/'logs/negative-tests';LOG.mkdir(parents=True,exist_ok=True)
lock=(ROOT/'.sdk-owner.lock').open('w');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
assert subprocess.run(['pgrep','-x','dotnet'],capture_output=True).returncode==1,'existing dotnet process'
(ROOT/'.sdk-owner').write_text('gs-slot7-caller semantic negatives '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
env=os.environ.copy();env.update(DOTNET_ROOT=str(SDK.parent),DOTNET_CLI_HOME=str(C/'dotnet-home'),DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1',DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE='true',MSBUILDDISABLENODEREUSE='1',SLOT7_SOURCE_DIRECTORY=str(HERE/'source'),SLOT7_ACTUAL_RESULTS=str(LOG/'unexpected-success.json'))
original=S.read_text();rows=[];mutants=[]
def change(name,before,after,count=1):
 assert original.count(before)==count,(name,original.count(before),count)
 mutants.append((name,original.replace(before,after)))
change('hash-unsigned-byte','(sbyte)name[i]','(byte)name[i]')
change('hash-signed-threshold','sum >= 0x8000000bu','(int)sum >= (int)0x8000000bu')
change('hash-omit-reduction','if (sum >= 0x8000000bu) sum -= 0x8000000bu;','// mutation: no threshold subtraction')
change('hash-wrong-multiply','hash = 0u - 17u * sum;','hash = 0u - 16u * sum;')
change('hash-missing-xor','return hash ^ 0x12345678u;','return hash;')
change('hash-continues-after-nul','i < length; i++','i < name.Length; i++')
change('hash-casefold','(sbyte)name[i]','(sbyte)(name[i] is >= 97 and <= 122 ? name[i] - 32 : name[i])')
change('pair-unsigned-sort','(int)left < (int)right','left < right')
change('pair-masks-both-low16','return (high << 16) + low;','return ((high & 0xffffu) << 16) + (low & 0xffffu);')
change('pair-or-instead-of-add','return (high << 16) + low;','return (high << 16) | low;')
change('pair-keeps-left-right-order','return (high << 16) + low;','return (left << 16) + right;')
change('names-keyed-by-wire-hash','return Convert.ToHexString(input[..nul]);','return Recovered_Slot7RelationCaller.HashNameBytes(input).ToString("x8");')
change('names-casefold','return Convert.ToHexString(input[..nul]);','return Convert.ToHexString(input[..nul].ToArray().Select(b => b is >= 97 and <= 122 ? (byte)(b - 32) : b).ToArray());')
change('pool-omits-negative-gate','if (index < 0) { observer?.Observe("pool_negative_index"); return null; }','// mutation: no negative index return')
change('pool-inclusive-upper-bound','if (index >= limit)','if (index > limit)')
change('pool-unsigned-limit','if (index >= limit)','if (unchecked((uint)index) >= unchecked((uint)limit))')
change('record-field-equality-as-identity','if (left == right) {','if (left == right || store.Records[left.Value].KeyField0c == store.Records[right.Value].KeyField0c) {')
change('same-identity-returns-one','observer?.Observe("same_record", 4); return 4;','observer?.Observe("same_record", 4); return 1;')
change('same-identity-still-evaluates','if (left == right) { observer?.Observe("same_record", 4); return 4; }','// mutation: same record proceeds to override lookup')
change('expiry-equal-still-active','active = expiry > clock;','active = expiry >= clock;')
change('expiry-unsigned64','active = expiry > clock;','active = unchecked((ulong)expiry) > unchecked((ulong)clock);')
change('expiry-zero-still-reads-clock','bool active = expiry == 0;','bool active = false;')
change('expiry-omits-reread','expiry = row.Expiry10; observer?.Observe("reread_expiry", expiry);','observer?.Observe("reread_expiry", expiry);')
change('expiry-not-erased','state.Overrides.Remove(key); observer?.Observe("erase_override", key);','observer?.Observe("erase_override", key);')
change('erase-after-fallback','state.Overrides.Remove(key); observer?.Observe("erase_override", key);','observer?.Observe("erase_override", key);')
name,mutated=mutants.pop();mutated=mutated.replace('observer?.Observe("read_record_default", left.Value, fallback); return fallback;','state.Overrides.Remove(key); observer?.Observe("read_record_default", left.Value, fallback); return fallback;');mutants.append((name,mutated))
change('fallback-from-right','store.Records[left.Value].DefaultRelation78','store.Records[right.Value].DefaultRelation78')
change('insert-unrelated-override','uint key = PairKey(a, b); observer?.Observe("lookup_override", key);','uint key = PairKey(a, b); state.Overrides.TryAdd(0xfeedfaceu, new(33, 0)); observer?.Observe("lookup_override", key);')
change('caller-missing-record-is-zero','if (value == 0) { value = 1;','if (value == 0 && left is not null && right is not null) { value = 1;')
change('caller-zero-relation-not-normalized','if (value == 0) { value = 1;','if (value == 0 && (left is null || right is null)) { value = 1;')
change('caller-negative-relation-clamped','if (value == 0) { value = 1;','if (unchecked((int)value) <= 0) { value = 1;')
change('caller-negative-cache-still-lookup','if (unchecked((int)cached) >= 0)','if (true)')
change('caller-left-miss-short-circuits-right','ulong? right = ResolveRecordByName(store, entry.RightName.Span, observer);','ulong? right = left is null ? null : ResolveRecordByName(store, entry.RightName.Span, observer);')
change('caller-low16-cache-compare','if (cached != value)','if (unchecked((ushort)cached) != unchecked((ushort)value))')
change('caller-equal-cache-skips-evaluator','uint value = left is not null && right is not null ? EvaluateRelation(store, relation, left, right, observer) : 0;','uint value = cached == 2 ? 2u : left is not null && right is not null ? EvaluateRelation(store, relation, left, right, observer) : 0;')
change('caller-five-packet-limit','if (index == finish) break;','if (index == finish || index >= 5) break;')
change('caller-send-zero-rolls-back','observer?.Observe("sender_normal_return", returnCode);','if (returnCode == 0) entry.CachedRaw32 = cached; observer?.Observe("sender_normal_return", returnCode);')
change('caller-send-zero-stops-loop','observer?.Observe("sender_normal_return", returnCode);','observer?.Observe("sender_normal_return", returnCode); if (returnCode == 0) return;')
change('caller-cache-commit-after-send','entry.CachedRaw32 = value; observer?.Observe("write_cache", index, value);','observer?.Observe("write_cache", index, value);')
name,mutated=mutants.pop();mutated=mutated.replace('int returnCode = sender!(link, packet);','int returnCode = sender!(link, packet); entry.CachedRaw32 = value;');mutants.append((name,mutated))
change('caller-left-right-hash-swapped','uint leftHash = HashNameBytes(entry.LeftName.Span);','uint leftHash = HashNameBytes(entry.RightName.Span);')
name,mutated=mutants.pop();mutated=mutated.replace('uint rightHash = HashNameBytes(entry.RightName.Span);','uint rightHash = HashNameBytes(entry.LeftName.Span);');mutants.append((name,mutated))
change('caller-stale-packet-cache','uint current = entry.CachedRaw32;','uint current = value;')
change('caller-cached-route-sender','sender = route.ReadSender130b20(); observer?.Observe("read_sender_send", sender is not null);','observer?.Observe("read_sender_send", sender is not null);')
change('caller-cached-route-owner','owner = route.ReadOwner1a0(); observer?.Observe("read_owner_send", owner is not null);','observer?.Observe("read_owner_send", owner is not null);')
change('caller-writes-pending','entry.CachedRaw32 = value; observer?.Observe("write_cache", index, value);','checker.PendingCount++; entry.CachedRaw32 = value; observer?.Observe("write_cache", index, value);')
change('caller-advances-slot','observer?.Observe("return_slot");','checker.Slot++; observer?.Observe("return_slot");')
change('packet-padded14','public const int PacketLength = 13;','public const int PacketLength = 14;')
change('packet-big-endian','BinaryPrimitives.WriteUInt32LittleEndian','BinaryPrimitives.WriteUInt32BigEndian',6)
change('entry-swaps-name-storage','left = New_CopyName64(leftName); right = New_CopyName64(rightName);','left = New_CopyName64(rightName); right = New_CopyName64(leftName);')
change('encoder-truncates-relation','packet.AsSpan(9, 4), relationRaw32','packet.AsSpan(9, 4), relationRaw32 & 0xffffu')
build=[str(SDK),'build',str(PROJ),'--configuration','Release','--no-restore','-p:UseSharedCompilation=false','-p:BuildInParallel=false','-p:MSBuildEnableWorkloadResolver=false','-m:1']
def run(args,name,environment=None):
 p=subprocess.run(args,env=environment or env,text=True,stdout=subprocess.PIPE,stderr=subprocess.STDOUT,preexec_fn=lambda:resource.setrlimit(resource.RLIMIT_CORE,(0,0)))
 (LOG/(name+'.log')).write_text(p.stdout);return p
try:
 for name,changed in mutants:
  S.write_text(changed);compiled=run(build,name+'-build');assert compiled.returncode==0,(name,'did not compile',compiled.stdout)
  checked=run([str(SDK),str(DLL)],name+'-test');assert checked.returncode!=0,(name,'survived')
  rows.append({'name':name,'kind':'compiled-semantic-mutation','target':str(S.relative_to(V)),'build_exit':0,'test_exit':checked.returncode,'first_failure':checked.stdout.splitlines()[0][:1000],'mutated_sha256':hashlib.sha256(changed.encode()).hexdigest()});print('REJECTED',name,flush=True)
 S.write_text(original);compiled=run(build,'restored-build');assert compiled.returncode==0,compiled.stdout
 finalenv=env.copy();finalenv['SLOT7_ACTUAL_RESULTS']=str(C/'logs/actual-slot7-results.json')
 checked=run([str(SDK),str(DLL)],'restored-final-test',finalenv);assert checked.returncode==0,checked.stdout;print(checked.stdout.strip(),flush=True)
 actual=C/'logs/actual-slot7-results.json';actual.with_suffix('.json.gz').write_bytes(gzip.compress(actual.read_bytes(),compresslevel=9,mtime=0))
 (C/'logs/negative-test-results.json').write_text(json.dumps({'result':'PASS','semantic_mutations':len(mutants),'all_mutants_compiled':True,'restored_sha256':hashlib.sha256(S.read_bytes()).hexdigest(),'final_test':checked.stdout.strip(),'results':rows},indent=2)+'\n')
finally:
 S.write_text(original)
 (ROOT/'.sdk-owner').write_text('released by gs-slot7-caller negatives at '+datetime.datetime.now(datetime.timezone.utc).isoformat()+'\n')
