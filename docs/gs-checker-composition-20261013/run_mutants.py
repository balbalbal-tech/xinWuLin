#!/usr/bin/env python3
"""Compile real composition mutants, run input-only probe, require semantic mismatch.
No static source grep or fabricated actual result counts as a mutant kill.
"""
from pathlib import Path
import argparse,json,gzip,hashlib,subprocess,os,fcntl,shutil
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--overlay',type=Path,default=P.parents[1]);a=ap.parse_args()
R=a.root.resolve();O=a.out.resolve();OV=a.overlay.resolve();SDK=a.sdk.resolve();M=O/'logs/mutants';M.mkdir(parents=True,exist_ok=True);F=P/'oracle-root/gs-checker-composition-oracle-20261013'
from fixture_transport import materialize_tree,dependency_transports
P=materialize_tree(P,O/'transport-docs');F=P/'oracle-root/gs-checker-composition-oracle-20261013'
base=(OV/'server/GS/CheckerComposition/Recovered_CheckerComposition.cs').read_text();mutants={}
def add(name,old,new,case='all10_six_cycles_pending0'):
 assert base.count(old)==1,(name,'anchor count',base.count(old));mutants[name]=(base.replace(old,new),case)
for i in range(10):
 if i==8:continue
 line=next(l.strip() for l in base.splitlines() if l.strip().startswith(f'case {i}:'))
 add(f'slot{i}_empty',line,f'case {i}: break;')
add('slot8_drops_pending','case 8: break;','case 8: liveChecker[0x1bc]=0; break;','slot8_drains_existing_pending5')
add('advance_before_direct88','case 7: Recovered_BoundSlot7RelationCaller','case 7: System.Buffers.Binary.BinaryPrimitives.WriteInt32LittleEndian(liveChecker[0xa0..],8); Recovered_BoundSlot7RelationCaller')
add('slot7_no_boundary_send','boundaries.DirectSender130b20(capturedSender, link, packet, packet.Length);','0;')
add('slot7_wrong_sender_identity','boundaries.DirectSender130b20(capturedSender, link, packet, packet.Length);','boundaries.DirectSender130b20(capturedSender+1, link, packet, packet.Length);')
add('slot7_captured_singleton_sender','ulong capturedSender = memory.Read64(checked(global + 0x130b20UL));','ulong capturedSender = 0x900001UL;')
add('full_reset_noop','=> Recovered_CheckerDataReset.Recovered_ResetDataState(checker.Span, ownerToken);','{ }','full_reset_preserves_all_stale_pairs_and_arena')
add('notify_noop','public void Notify0e() => Recovered_CheckerDataReset.Recovered_ResetNotify0eCache(checker.Span);','public void Notify0e() { }','full_partial_resets_same_arena_multi_cycle')
add('full_reset_clears_arena','=> Recovered_CheckerDataReset.Recovered_ResetDataState(checker.Span, ownerToken);','{ Recovered_CheckerDataReset.Recovered_ResetDataState(checker.Span, ownerToken); for(ulong p=RelationBinding.Arena.BeginToken;p<RelationBinding.Arena.CapacityEndToken;p+=132) RelationBinding.Arena.EntryAt(p).Span.Clear(); }','full_reset_preserves_all_stale_pairs_and_arena')
add('deferred_full448_copyback','public CheckerTickOutcome RunOnce() => drain.Recovered_RunOnce(checker.Span);','public CheckerTickOutcome RunOnce() { byte[] temporary=checker.ToArray(); var result=drain.Recovered_RunOnce(temporary); temporary.CopyTo(checker.Span); return result; }')
add('relation_state_not_shared','this.records = records; this.relation = relation; this.observer = observer;','this.records = records; this.relation = new Recovered_RelationState { ClockSigned64=relation.ClockSigned64 }; foreach(var row in relation.Overrides) this.relation.Overrides.Add(row.Key,new Recovered_RelationOverride(row.Value.Value08,row.Value.Expiry10)); this.observer = observer;','two_checkers_shared_expiry_arena_False')
ids={c for _,c in mutants.values()};inputs={};expect={}
for kind,dst in [('inputs',inputs),('expected',expect)]:
 with gzip.open(F/f'source.{kind}.jsonl.gz','rt') as f:
  for l in f:
   x=json.loads(l)
   if x['id'] in ids:dst[x['id']]=x
assert inputs.keys()==expect.keys()==ids
paths={}
for i,id in enumerate(sorted(ids)):
 for name,rows in [('inputs',inputs),('expected',expect)]:
  path=M/f'probe{i}.{name}.jsonl.gz'
  with path.open('wb') as f,gzip.GzipFile(fileobj=f,mode='wb',mtime=0) as z:z.write((json.dumps(rows[id],separators=(',',':'))+'\n').encode())
  paths[id,name]=path
results=[];env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
cmd=['python3',str(P/'reproduce.py'),'--root',str(R),'--formal','--sdk',str(SDK),'--out',str(O),'--overlay',str(OV),'--mode','candidate']
try:
 for name,(source,id) in mutants.items():
  mutant=M/(name+'.cs');mutant.write_text(source)
  cp=subprocess.run(cmd+['--mutant',str(mutant),'--log-name','mutants/'+name+'.compile.json'],text=True,capture_output=True)
  (M/(name+'.compile.log')).write_text(cp.stdout+cp.stderr);assert cp.returncode==0,(name,'MUST compile')
  shutil.copyfile(O/'GsFoundation.CheckerComposition.dll',M/(name+'.dll'))
  shutil.copyfile(O/'GsFoundation.CheckerComposition.rsp',M/(name+'.rsp'))
  inp=paths[id,'inputs'];actual=M/(name+'.actual.jsonl.gz')
  lock=open(Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R)))/'.sdk-owner.lock','a');fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
  assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode!=0
  cp=subprocess.run([str(SDK/'dotnet'),str(O/'GsCheckerComposition.dll'),str(inp),str(actual),hashlib.sha256(inp.read_bytes()).hexdigest()],env=env,text=True,capture_output=True)
  fcntl.flock(lock,fcntl.LOCK_UN);lock.close();(M/(name+'.actual.log')).write_text(cp.stdout+cp.stderr)
  assert cp.returncode==0,(name,'probe must emit real trace, not fail process')
  comp=M/(name+'.comparison.json');cp=subprocess.run(['python3',str(P/'compare_exact.py'),str(paths[id,'expected']),str(actual),'--output',str(comp)],text=True,capture_output=True)
  assert cp.returncode!=0,(name,'SURVIVED');r=json.loads(comp.read_text());assert r['result']=='FAIL'
  results.append({'name':name,'case':id,'compiled':True,'actualExitedNormally':True,'result':'KILLED_BY_EXACT_TRACE','difference':r['error'],'sourceSha256':hashlib.sha256(mutant.read_bytes()).hexdigest(),'compiledPeSha256':hashlib.sha256((O/'GsFoundation.CheckerComposition.dll').read_bytes()).hexdigest(),'actualSha256':hashlib.sha256(actual.read_bytes()).hexdigest()});print('KILLED',name,r['error'],flush=True)
finally:
 cp=subprocess.run(cmd+['--log-name','restore-after-mutants.compile.json'],text=True,capture_output=True);(M/'restore.log').write_text(cp.stdout+cp.stderr);assert cp.returncode==0,'genuine production restore failed'
(M/'RESULT.json').write_text(json.dumps({'result':'PASS','compiled_mutants':len(results),'results':results},indent=2)+'\n')
