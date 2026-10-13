#!/usr/bin/env python3
"""Compiled semantic mutations, each rejected by a named source-derived fixture; never edit production."""
from pathlib import Path
import argparse,fcntl,os,subprocess,gzip,json,hashlib,shutil
ap=argparse.ArgumentParser();ap.add_argument('--root',type=Path,required=True);ap.add_argument('--sdk',type=Path,required=True);ap.add_argument('--out',type=Path,required=True);ap.add_argument('--overlay',type=Path);a=ap.parse_args()
P=Path(__file__).resolve().parent;R=a.root.resolve();O=a.out.resolve();SDK=a.sdk.resolve();OV=a.overlay.resolve() if a.overlay else P.parents[1]
from compat_prepare import dependencies,owned_output,require
require(OV==R and P.parents[1]==R,'current negative entry requires its own same-repository root and overlay')
dependencies(R);O=owned_output(R,a.out)
D=O/'logs/mutants';D.mkdir(parents=True,exist_ok=True);source=OV/'server/GS/CheckerRouting/Recovered_CheckerRoutingSource.cs';original=source.read_text();initial=hashlib.sha256(source.read_bytes()).hexdigest()
DOT=SDK/'dotnet';harness=O/'GsCheckerRouting.dll';reproduce=P/'compat_reproduce.py'
lockRoot=Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R))).resolve()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def pack(p,rows):
 with p.open('wb') as file,gzip.GzipFile(fileobj=file,mode='wb',mtime=0) as z:z.write(('\n'.join(json.dumps(r,separators=(',',':')) for r in rows)+('\n' if rows else '')).encode())
inputs={r['id']:r for r in [json.loads(x) for x in gzip.open(P/'source/source.inputs.jsonl.gz','rt')]}
expected={r['id']:r for r in [json.loads(x) for x in gzip.open(P/'source/source.expected.jsonl.gz','rt')]}
mutants=[]
def replace(name,target,old,new):
 assert original.count(old)==1,(name,original.count(old));mutants.append((name,target,original.replace(old,new)))
replace('mask_accepts_any_flag','whole_flag_00000001','=> memory.Read32(New_Address(npcIdentity, 0x138)) & 0x200u;','=> memory.Read32(New_Address(npcIdentity, 0x138));')
replace('negative_index_skips_got','whole_index_-1','int index = unchecked((int)memory.Read32(New_Address(npcIdentity, 0x13c)));','int index = unchecked((int)memory.Read32(New_Address(npcIdentity, 0x13c))); if (index < 0) return 0;')
replace('pool_count_unsigned','outer_pool_signed_count_-1','if (signedIndex >= count) return 0;','if ((uint)signedIndex >= unchecked((uint)count)) return 0;')
replace('pool_index_zero_rejected','outer_npc_zero_index_is_valid','if (signedIndex < 0) return 0;','if (signedIndex <= 0) return 0;')
replace('slot9_owner_stubbed_null','slot9_all_equal_count0','ulong owner = source.Recovered_ResolveOwner5ffb94(npc);','ulong owner = 0;')
replace('first_owner_nonpositive_gate','self_first_owner178_-1','if (memory.Read32(New_Address(firstOwner, 0x178)) == 0) return;','if (unchecked((int)memory.Read32(New_Address(firstOwner, 0x178))) <= 0) return;')
replace('second_owner_reuses_first','builder_self_count1','ulong secondOwner = Recovered_ResolveOwner5ffb94(npc.Address);','ulong secondOwner = firstOwner;')
replace('first_owner_used_for_link','self_second_resolver_different_owner_and_negative_link','int link = unchecked((int)memory.Read32(New_Address(secondOwner, 0x2fc)));','int link = unchecked((int)memory.Read32(New_Address(firstOwner, 0x2fc)));')
replace('negative_link_skips_sender','self_second_link_-1','_ = boundaries.DirectSender130b20(sender, link, packet, packet.Length);','if (link < 0) return; _ = boundaries.DirectSender130b20(sender, link, packet, packet.Length);')
replace('sender_capture_after_second_owner','builder_self_count1','''        ulong global = memory.Read64(GlobalVariableGot);
        ulong sender = memory.Read64(New_Address(global, 0x130b20));
        ulong secondOwner = Recovered_ResolveOwner5ffb94(npc.Address);''','''        ulong secondOwner = Recovered_ResolveOwner5ffb94(npc.Address);
        ulong global = memory.Read64(GlobalVariableGot);
        ulong sender = memory.Read64(New_Address(global, 0x130b20));''')
replace('globalfunction_precaptured','dispatch34_fresh_globalfunction','ulong globalFunction = memory.Read64(GlobalFunctionGot);','ulong globalFunction = 0x400000UL;')
replace('aoi_budget_wrong','builder_aoi_count1','packet, packet.Length, 100);','packet, packet.Length, 99);')
replace('rawid_changed','builder_rawid_80000000','Recovered_S2C34Encoder.Recovered_EncodePending(rawNpcId, pairs);','Recovered_S2C34Encoder.Recovered_EncodePending(rawNpcId ^ 1u, pairs);')
replace('pair_snapshot_before_rawid','raw_id_read_before_active_pair_copy','uint rawNpcId = memory.Read32(New_Address(npc.Address, 8));','activePairBytes = activePairBytes.ToArray(); uint rawNpcId = memory.Read32(New_Address(npc.Address, 8));')
replace('self_gate_before_packet','self_outer_flag_00000000','uint rawNpcId = memory.Read32(New_Address(npc.Address, 8));','if (route == CheckerDrainRoute.Self && Recovered_ReadPlayerMask4b9eee(npc.Address) == 0) return; uint rawNpcId = memory.Read32(New_Address(npc.Address, 8));')
replace('aoi_applies_self_gate','aoi_ignores_zero_player_flag_and_owner','boundaries.Aoi64844a(netCommandIdentity, npc.Address, packet, packet.Length, 100);','if (Recovered_ReadPlayerMask4b9eee(npc.Address) == 0) return; boundaries.Aoi64844a(netCommandIdentity, npc.Address, packet, packet.Length, 100);')
replace('second_null_owner_early_return','self_second_pool_null_has_no_second_gate','int link = unchecked((int)memory.Read32(New_Address(secondOwner, 0x2fc)));','if (secondOwner == 0) return; int link = unchecked((int)memory.Read32(New_Address(secondOwner, 0x2fc)));')
# Preserves final slot-source algorithm except the forbidden bound-owner snapshot.
s=original.replace('private readonly IRecovered_CheckerRawMemory memory;','private ulong cachedOwner;\n    private readonly IRecovered_CheckerRawMemory memory;',1)
s=s.replace('ulong owner = BinaryPrimitives.ReadUInt64LittleEndian(checker[0x1a0..]);','ulong owner = BinaryPrimitives.ReadUInt64LittleEndian(checker[0x1a0..]); cachedOwner = owner;',1)
anchor='''        ulong owner = BinaryPrimitives.ReadUInt64LittleEndian(checker[0x1a0..]);
        int index = unchecked((int)memory.Read32(New_Address(owner, 0x178)));'''
assert s.count(anchor)==1;s=s.replace(anchor,'''        ulong owner = cachedOwner;
        int index = unchecked((int)memory.Read32(New_Address(owner, 0x178)));''');mutants.append(('bound_owner_snapshot','outer_rereads_bound_owner',s))
results=[]
for name,target,content in mutants:
 mutant=D/(name+'.cs');mutant.write_text(content)
 cmd=['python3',str(reproduce),'--root',str(R),'--sdk',str(SDK),'--out',str(O),'--overlay',str(OV),'--mode','candidate','--mutant',str(mutant),'--log-name',f'mutants/{name}.compile.json']
 build=subprocess.run(cmd,text=True,capture_output=True);(D/(name+'.build.log')).write_text(build.stdout+build.stderr)
 assert build.returncode==0,f'{name}: compile failure is not a semantic kill'
 inp=D/(name+'.input.jsonl.gz');exp=D/(name+'.expected.jsonl.gz');act=D/(name+'.actual.jsonl.gz');pack(inp,[inputs[target]]);pack(exp,[expected[target]])
 with open(lockRoot/'.sdk-owner.lock','a') as lock:
  fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
  assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode!=0,'dotnet already running'
  run=subprocess.run([str(DOT),str(harness),str(inp),str(act),sha(inp)],text=True,capture_output=True)
 (D/(name+'.run.log')).write_text(run.stdout+run.stderr)
 if run.returncode==0:
  comp=subprocess.run(['python3',str(P/'compare_actual.py'),str(exp),str(act),'--output',str(D/(name+'.comparison.json'))],text=True,capture_output=True)
  assert comp.returncode!=0,f'{name}: survived target {target}'
  cr=json.loads((D/(name+'.comparison.json')).read_text());assert cr['differences'][0]['id']==target
  failure='actual source trace/state/packet mismatch'
 else:
  assert any(m in run.stderr for m in ['Input tape mismatch','unconsumed raw read tape']),f'{name}: unexpected infrastructure failure {run.stderr}'
  failure='raw input tape order/consumption mismatch'
 results.append({'name':name,'target':target,'result':'KILLED','mutation_sha256':sha(mutant),'candidate_assembly_sha256':sha(O/'GsFoundation.CheckerRouting.dll'),'build_exit':build.returncode,'run_exit':run.returncode,'failure':failure})
 print('KILLED',name,'target',target,flush=True)
assert sha(source)==initial,'production source mutated'
# Restore the actual production assembly before fixture-integrity negative tests.
subprocess.run(['python3',str(reproduce),'--root',str(R),'--sdk',str(SDK),'--out',str(O),'--overlay',str(OV),'--mode','candidate','--log-name','negative-restored.compile.json'],check=True)
neg=[]
original_input=P/'source/source.inputs.jsonl.gz';expected_hash=sha(original_input)
for name in ['missing','corrupted','empty','duplicate']:
 inp=D/(name+'.input.jsonl.gz')
 if name=='corrupted':b=bytearray(original_input.read_bytes());b[-10]^=1;inp.write_bytes(b)
 elif name=='empty':pack(inp,[])
 elif name=='duplicate':pack(inp,[next(iter(inputs.values()))]*2)
 h=sha(inp) if name in ['empty','duplicate'] else expected_hash
 with open(lockRoot/'.sdk-owner.lock','a') as lock:
  fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
  assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode!=0
  cp=subprocess.run([str(DOT),str(harness),str(inp),str(D/(name+'.actual.jsonl.gz')),h],text=True,capture_output=True)
 (D/(name+'.run.log')).write_text(cp.stdout+cp.stderr)
 signature={'missing':'FileNotFoundException','corrupted':'frozen input hash mismatch','empty':'empty fixture must fail closed','duplicate':'duplicate input id'}[name]
 assert cp.returncode!=0 and signature in cp.stderr,(name,cp.stderr)
 neg.append({'name':name,'result':'REJECTED','exit':cp.returncode,'verified_signature':signature})
summary={'result':'PASS','source_sha256':initial,'compiled_mutants':results,'fixture_fail_closed':neg,'restored_assembly_sha256':sha(O/'GsFoundation.CheckerRouting.dll'),'required_next_step':'full unchanged production compile and all suites after negatives'}
(O/'logs/negative-results.json').write_text(json.dumps(summary,indent=2)+'\n')
print(json.dumps({'result':'PASS','compiled_mutants':len(results),'fixture_fail_closed':len(neg)}),flush=True)
