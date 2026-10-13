#!/usr/bin/env python3
"""Compile semantic mutants, exercise real raw reads, then restore final module/tests."""
from pathlib import Path
import argparse,json,gzip,hashlib,subprocess,os,fcntl,difflib,shutil,itertools
p=argparse.ArgumentParser();p.add_argument('--root',type=Path,required=True);p.add_argument('--sdk',type=Path,required=True);p.add_argument('--out',type=Path,required=True);p.add_argument('--overlay',type=Path,required=True);p.add_argument('--fixtures',type=Path,required=True);a=p.parse_args();D=Path(__file__).resolve().parent;R=a.root.resolve();O=a.out.resolve();OV=a.overlay.resolve();F=a.fixtures.resolve();SDK=a.sdk.resolve();M=O/'logs/mutants';M.mkdir(parents=True,exist_ok=True)
from fixture_transport import materialize_tree
SOURCE_D=D;D=materialize_tree(D,O/'transport-docs')
if F==SOURCE_D/'independent':F=D/'independent'
base=(OV/'server/GS/InplaceAttributeCallers/Recovered_InplaceAttributeCallers.cs').read_text()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def change_slot(n,fn):
 start=base.index(f'    public static void Recovered_RunSlot{n}(');end=base.find('    /// <summary>',start+1)
 if end<0:end=base.index('    // 0x5ffb94',start)
 block=base[start:end];new=fn(block);assert new!=block
 return base[:start]+new+base[end:]
def defer_all(block):
 loc=block.index('        New_ValidateChecker(checker);');end=block.rindex('    }')
 return block[:loc]+'        Span<byte> original = checker;\n        checker = checker.ToArray();\n        try\n        {\n'+block[loc:end]+'        }\n        finally { checker.CopyTo(original); }\n'+block[end:]
def defer_count(block):
 block=block.replace('value, checker)','value, checker.Slice(0xa8, 0xa4), System.Runtime.InteropServices.MemoryMarshal.Cast<byte, Recovered_RawAttributePair>(checker.Slice(0x1a8,20)), ref count)')
 loc=block.index('        if ((memory.Read32');end=block.rindex('    }')
 return block[:loc]+'        int count = checker[0x1bc];\n        try\n        {\n'+block[loc:end]+'        }\n        finally { checker[0x1bc] = checked((byte)count); }\n'+block[end:]
def packed(block):
 start=block.index('        // Stage 3,');end=block.index('        // Stage 5,');middle=block[start:end]
 middle=middle.replace('memory.Read32(New_Address(owner, 0x6828))','packed')
 return block[:start]+'        uint packed = memory.Read32(New_Address(owner, 0x6828));\n'+middle+block[end:]
mutants=[
 ('deferred_full_copyback',3,change_slot(3,defer_all)),
 ('deferred_count32_copyback',2,change_slot(2,defer_count)),
 ('early_full_capacity',2,change_slot(2,lambda b:b.replace('        ArgumentNullException.ThrowIfNull(memory);','        ArgumentNullException.ThrowIfNull(memory);\n        if (checker[0x1bc] == 5) return;'))),
 ('negative_index_skips_got',1,base.replace('        ulong globalAddress = memory.Read64(0x1e8e4c8);','        if (index < 0) return 0;\n        ulong globalAddress = memory.Read64(0x1e8e4c8);').replace('        if (index < 0) return 0;\n        if (index >=','        if (index >=')),
 ('slot1_qword_uses_scalar',1,change_slot(1,lambda b:b.replace('Recovered_ThreePairAttributeHelper.Recovered_Append(0x0f, value,','Recovered_ScalarPairAttributeHelpers.Recovered_Append531ff6(0x0f, unchecked((uint)value),'))),
 ('slot3_word_reads_dword',3,change_slot(3,lambda b:b.replace('memory.Read16(New_Address(npcAddress, 0x1818))','unchecked((ushort)memory.Read32(New_Address(npcAddress, 0x1818)))'))),
 ('slot4_add_replaced_or',4,change_slot(4,lambda b:b.replace('shifted + Recovered_ReadAttribute32','shifted | Recovered_ReadAttribute32'))),
 ('slot4_skips_group_reread',4,change_slot(4,lambda b:b.replace('            shifted = unchecked(Recovered_ReadAttribute32(memory, npcAddress, 0x9e) << 8);\n            uint value = unchecked(shifted + Recovered_ReadAttribute32(memory, npcAddress, 0x9d));','            uint value = comparison;'))),
 ('slot5_null_owner_early_return',5,change_slot(5,lambda b:b.replace('        uint value, cached;','        if (owner == 0) return;\n        uint value, cached;'))),
 ('slot5_attribute_extra_reread',5,change_slot(5,lambda b:b.replace('                    0x42, value, checker)','                    0x42, Recovered_ReadAttribute32(memory, npcAddress, 0x92), checker)'))),
 ('slot6_packed_snapshot',6,change_slot(6,packed)),
 ('slot6_null_owner_reads_tail',6,change_slot(6,lambda b:b.replace('        if (owner == 0) return;','        if (owner == 0) { _ = Recovered_ReadAttribute32(memory, npcAddress, 0x18a); return; }'))),
]
# Compact probes are an unchanged subset of independent frozen rows, selected before execution.
for slot in range(1,7):
 selected=[];exps=[]
 for prefix in ['source','new_guards']:
  with gzip.open(F/(prefix+'.inputs.jsonl.gz'),'rt') as fi,gzip.open(F/(prefix+'.expected.jsonl.gz'),'rt') as fe:
   for il,el in zip(fi,fe):
    row=json.loads(il)
    if len(row['steps'])!=1 or row['steps'][0]['op']!='slot' or row['steps'][0]['slot']!=slot:continue
    if prefix=='new_guards' and row['category']!='NEW_null_owner_at_stage4_prefix':continue
    if row['category']=='dirty_subsets' and not any(k in row['id'] for k in ['mask00_','mask01_','mask03_','mask07_','maskff_']):continue
    selected.append(il);exps.append(el)
 for kind,lines in [('inputs',selected),('expected',exps)]:
  with (M/f'slot{slot}.{kind}.jsonl.gz').open('wb') as f,gzip.GzipFile(fileobj=f,mode='wb',mtime=0,compresslevel=9) as gz:
   for line in lines:gz.write(line.encode())
results=[];cmd0=['python3',str(D/'reproduce.py'),'--root',str(R),'--formal','--sdk',str(SDK),'--out',str(O),'--overlay',str(OV),'--fixtures',str(F)]
env=dict(os.environ,DOTNET_ROOT=str(SDK),DOTNET_CLI_HOME=str(O/'dotnet-home'),DOTNET_CLI_TELEMETRY_OPTOUT='1',DOTNET_NOLOGO='1',DOTNET_SKIP_FIRST_TIME_EXPERIENCE='1')
try:
 for name,slot,source in mutants:
  src=M/(name+'.cs');src.write_text(source);(M/(name+'.patch')).write_text(''.join(difflib.unified_diff(base.splitlines(True),source.splitlines(True),fromfile='production.cs',tofile=name+'.cs')))
  subprocess.run(cmd0+['--mode','candidate','--mutant',str(src),'--log-name','mutants/'+name+'.compile.json'],check=True)
  shutil.copyfile(O/'GsInplaceCallers.Candidate.dll',M/(name+'.dll'))
  inp=M/f'slot{slot}.inputs.jsonl.gz';actual=M/(name+'.actual.jsonl.gz');cmd=[str(SDK/'dotnet'),str(O/'GsInplaceAttributeCallers.dll'),str(inp),str(actual),sha(inp)]
  with open(Path(os.environ.get('GS_SDK_LOCK_ROOT',str(R)))/'.sdk-owner.lock','a') as lock:
   fcntl.flock(lock,fcntl.LOCK_EX|fcntl.LOCK_NB)
   assert subprocess.run(['pgrep','-x','dotnet'],stdout=subprocess.DEVNULL).returncode!=0
   subprocess.run(cmd,env=env,check=True)
  report=M/(name+'.comparison.json')
  comparison=subprocess.run(['python3',str(D/'compare_actual.py'),str(M/f'slot{slot}.expected.jsonl.gz'),str(actual),'--output',str(report)])
  result=json.loads(report.read_text());assert comparison.returncode==1 and result['mismatchedRows']>0,f'mutant survived {name}'
  results.append({'name':name,'slot':slot,'result':'KILLED','mismatchedRows':result['mismatchedRows'],'firstFailures':result['firstFailures'],'sourceSha256':sha(src),'dllSha256':sha(M/(name+'.dll')),'actualSha256':sha(actual),'inputSha256':sha(inp),'command':cmd})
finally:
 # Restore true source and rerun all old and new tests, not merely the assembly file.
 subprocess.run(cmd0+['--mode','all','--log-name','compile-final.json'],check=True)
(M/'RESULTS.json').write_text(json.dumps({'result':'PASS','compiledSemanticMutants':len(results),'mutants':results},indent=2)+'\n')
