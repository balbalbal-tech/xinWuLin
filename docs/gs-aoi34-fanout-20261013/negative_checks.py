#!/usr/bin/env python3
"""Compile real source mutants, demand behavioral failures, and restore baseline PE."""
from pathlib import Path
import argparse,hashlib,json,subprocess,fcntl,os
P=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--overlay',type=Path,default=P.parents[1]);a=ap.parse_args()
R=a.root.resolve();S=a.sdk.resolve();O=a.out.resolve();OV=a.overlay.resolve();prod=OV/'server/GS/Aoi34Fanout/Recovered_Aoi34Fanout.cs';src=prod.read_text();L=O/'logs'
mutants=[
 ('lose_self_exception','if (eligible || receiverNpc == sourceNpc)','if (eligible)','self exception changed'),
 ('no_budget_consumption','--remaining;','remaining -= 0;','filters budget'),
 ('early_stop_neighbors','for (int k = 0; k < 8; ++k)','if (remaining <= 0) return;\n        for (int k = 0; k < 8; ++k)','neighbor second head missing'),
 ('reject_pool_index_zero','if (index < 0) return 0;','if (index <= 0) return 0;','NEW_UNMAPPED_READ'),
 ('collapse_repeated_next_loads','ulong next = memory.Read64(New_Address(node, 8));','ulong next = memory.Read64(New_Address(node, 8));',None),
 ('ignore_nonnull_modifier','if (method != 0) throw new New_Aoi34DomainException("NEW_NON_NULL_MODIFIER34");','','missing rejection NEW_NON_NULL_MODIFIER34'),
 ('stale_gate_link','int sendLink = unchecked((int)memory.Read32(New_Address(player, 0x2fc)));','int sendLink = link;','link or original signed length'),
 ('copy_packet_per_recipient','sender.DirectSender130b20(capturedSender, sendLink, packet, length)','sender.DirectSender130b20(capturedSender, sendLink, packet.ToArray(), length)','sender must borrow original array'),
 ('read_null_adjustment','ulong method = memory.Read64(New_Address(globalFunction, Modifier34MethodOffset));','ulong method = memory.Read64(New_Address(globalFunction, Modifier34MethodOffset));\n                _ = memory.Read64(New_Address(globalFunction, Modifier34MethodOffset + 8));','NEW_UNMAPPED_READ'),
 ('wrong_sender_field','New_Address(global, 0x130b20)','New_Address(global, 0x130b28)','NEW_UNMAPPED_READ'),
]
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def build(mutant=None):
 cmd=['python3',str(P/'reproduce.py'),'--root',str(R),'--sdk',str(S),'--out',str(O),'--overlay',str(OV),'--mode','candidate']
 if mutant:cmd+=['--mutant',str(mutant)]
 return subprocess.run(cmd,text=True,capture_output=True)
def run():
 with open(R/'.sdk-owner.lock','a') as lock:
  fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
  assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode!=0
  env=dict(os.environ,DOTNET_ROOT=str(S),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1')
  return subprocess.run([str(S/'dotnet'),str(O/'GsAoi34Fanout.dll'),'--self-test'],text=True,capture_output=True,env=env)
results=[];temp=O/'mutant.cs'
try:
 for name,old,new,needle in mutants:
  assert old in src,name
  mutated=src.replace(old,new)
  if name=='collapse_repeated_next_loads':
   oldbody='''        if (memory.Read64(New_Address(node, 8)) == 0) return 0;
        ulong next = memory.Read64(New_Address(node, 8));
        if (memory.Read64(New_Address(next, 8)) == 0) return 0;
        return memory.Read64(New_Address(node, 8));'''
   newbody='''        ulong next = memory.Read64(New_Address(node, 8));
        if (next == 0 || memory.Read64(New_Address(next, 8)) == 0) return 0;
        return next;'''
   assert oldbody in src;mutated=src.replace(oldbody,newbody);needle='empty raw read count'
  temp.write_text(mutated);c=build(temp)
  assert c.returncode==0,'Mutant compile/infra failure is NOT a kill: '+name+'\n'+c.stdout+c.stderr
  cp=run();assert cp.returncode!=0 and needle in cp.stdout+cp.stderr,'Mutant survived or unexpected failure: '+name+'\n'+cp.stdout+cp.stderr
  results.append({'mutant':name,'source_sha256':sha(temp),'pe_sha256':sha(O/'GsFoundation.Aoi34Fanout.dll'),'compile_exit':c.returncode,'behavior_exit':cp.returncode,'required_failure':needle,'status':'KILLED_BY_BEHAVIORAL_ASSERTION'})
  print('KILLED',name,flush=True)
finally:
 restore=build();assert restore.returncode==0,'baseline restore failed\n'+restore.stdout+restore.stderr
 cp=run();assert cp.returncode==0,'baseline after mutants failed\n'+cp.stdout+cp.stderr
 temp.unlink(missing_ok=True)
(L/'negative-checks.json').write_text(json.dumps({'status':'PASS','count':len(results),'baseline_source_sha256':sha(prod),'restored_baseline_pe_sha256':sha(O/'GsFoundation.Aoi34Fanout.dll'),'mutants':results},indent=2)+'\n')
print('PASS',len(results),'compiled mutants killed; baseline recompiled and 19 focused cases repassed')
