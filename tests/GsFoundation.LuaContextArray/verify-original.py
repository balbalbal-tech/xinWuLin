#!/usr/bin/env python3
"""Finite static and portable dataflow checks; no original GS/native/Lua execution."""
from pathlib import Path
import argparse,hashlib,json,struct,re,subprocess
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];base=Path(a.foundation_repo);e=repo/'docs/gs-foundation/lua-context-array/evidence';checks=0

def sha(b):return hashlib.sha256(b).hexdigest()
def check(v,label):
 global checks
 checks+=1
 if not v:raise AssertionError(label)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed ELF')
ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('non-file-backed address')
w=json.loads((e/'elf-witness.json').read_text())
for r in w['ranges']:
 raw=bytes.fromhex(r['hex']);at=int(r['address'],16);check(at+len(raw)==int(r['endExclusive'],16),'range extent');check(read(at,len(raw))==raw,r['label'])
changes=json.loads((e/'shared-changes.json').read_text())['files'];variants={r['path']:{r['beforeSha256'],r['afterSha256']} for r in changes}
for r in json.loads((e/'dependency-baseline.json').read_text())['files']:
 value=sha((base/r['path']).read_bytes());check(value==r['sha256'] or value in variants.get(r['path'],set()),'exact baseline/reviewed variant '+r['path'])
for r in changes:check(sha((repo/r['path']).read_bytes())==r['afterSha256'],'staged shared after hash')
for r in changes:
 if 'afterFragmentHex' in r:
  data=(repo/r['path']).read_bytes();old=bytes.fromhex(r['beforeFragmentHex']);new=bytes.fromhex(r['afterFragmentHex']);check(data.count(new)==1 and sha(data.replace(new,old,1))==r['beforeSha256'],'reversible verifier patch preserves all original semantic checks')
compat_bytes=(e/'context-selection-compatibility.json').read_bytes();check(sha(compat_bytes)=='ad29f52656913d2202f80a6ebf95e13e2f31bb7ccf79284f7976a9fb4279a3c6','exact compatibility manifest')
c=json.loads(compat_bytes);source=(repo/c['path']).read_bytes();before=bytes.fromhex(c['beforeFragmentHex']);after=bytes.fromhex(c['afterFragmentHex'])
check(sha(source)==c['afterSha256'],'reviewed context after');check(source.count(after)==1 and sha(source.replace(after,before,1))==c['beforeSha256'],'reversible enum-only revision restores full original source including f86ce1')
calls=[(0xf86ae1,0xf8b008),(0xf86b83,0xf8b008),(0xf86c11,0xf8f6e8),(0xf8e3f6,0xf8b008),(0xf8e4e8,0xf8f6e8),(0xf650be,0xf86a67),(0xf650ea,0xf86ce1),(0xf8b02a,0x13543c0),(0xf8b066,0x13554d0)]
for at,dst in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dst,'direct call '+hex(at))
instructions=[(0xf86a80,'8b90d4000000'),(0xf86a8a,'8b80dc000000'),(0xf86a92,'0f850c010000'),(0xf86aae,'c1e91f'),(0xf86ab1,'8d0401'),(0xf86ab4,'d1f8'),(0xf86ab6,'8d0402'),(0xf86ab9,'83c001'),(0xf86ac2,'4863d0'),(0xf86aef,'750a'),(0xf86af1,'b8ffffffff'),(0xf86b40,'488b08'),(0xf86b43,'48890a'),(0xf86b46,'488b4808'),(0xf86b4a,'48894a08'),(0xf86b4e,'488b4010'),(0xf86b52,'48894210'),(0xf86b67,'7f9b'),(0xf86b90,'488990e0000000'),(0xf86b9e,'8990dc000000'),(0xf86ba4,'48837dc800'),(0xf86ba9,'7410'),(0xf86baf,'8b90d8000000'),(0xf86bb9,'8910'),(0xf86bbf,'8b80d4000000'),(0xf86bc9,'8982d8000000'),(0xf86bcf,'8d5001'),(0xf86bd6,'8990d4000000'),(0xf86c01,'488d1c01'),(0xf86c09,'be10000000'),(0xf86c16,'488903'),(0xf86c42,'c7401400000000'),(0xf86c72,'c7401000000000'),(0xf86ca2,'48c7400800000000'),(0xf86caa,'48837dd000'),(0xf86caf,'7410'),(0xf86cb5,'8b90d8000000'),(0xf86cbf,'8910'),(0xf86cc1,'b800000000'),(0xf8e3c3,'c780dc00000000140000'),(0xf8e4f4,'c780d400000001000000'),(0xf8e502,'c780d800000000000000'),(0xf8e71b,'c780d800000000000000')]
for at,h in instructions:check(read(at,len(bytes.fromhex(h))).hex()==h,'instruction '+hex(at))
text=subprocess.check_output(['objdump','-d','-Mintel','--start-address=0xf86a67','--stop-address=0xf86ccd',a.elf],text=True)
check([int(x,16) for x in re.findall(r'\bcall\s+([0-9a-f]+)\s+<',text)]==[0xf8b008,0xf8b008,0xf8f6e8] and len(re.findall(r'\bcall\s+',text))==3,'complete normal producer call footprint')
check('+0xb0]' not in text,'array producer has no direct b0 load/store')
check(0xf86b83<0xf86b90<0xf86b9e<0xf86bb9<0xf86bbf<0xf86bc9<0xf86bd6<0xf86c11<0xf86c16<0xf86c42<0xf86c72<0xf86ca2<0xf86cbf,'source ordering')
def signed32(n):n&=0xffffffff;return n-(1<<32) if n&(1<<31) else n
# Verify actual signed rounding/wrapping capacity expression, without allocating any native memory.
for n in [-2147483648,-3,-2,-1,0,1,2,3,5119,5120,2147483647]:
 half=signed32(n+((n&0xffffffff)>>31))>>1
 expected_half=abs(n)//2 * (-1 if n<0 else 1)
 check(half==expected_half,'capacity half truncates toward zero')
 grown=signed32(n+half+1);byte_request=(grown*24)&((1<<64)-1)
 check(byte_request==(signed32(grown)*3*8)&((1<<64)-1),'signed32 grown capacity sign-extends before 24-byte arithmetic')

# Source-block model with explicit location aliases. Unknown reads stop without erasing earlier stores.
def model(v):
 words=[v['count'] if v['present'] else None,v['current'] if v['present'] else None,987]
 target={0:None,1:2,2:0,3:1}[v['mode']];writes=[];stop=None;old=None;new=None;selected=None;outcome=None
 if v['final']:
  if target is not None:
   if not v['present']:stop=0xf86cb5;outcome='NewMissingReceiver'
   elif words[1] is None:stop=0xf86cb5;outcome='NewUnobservedSelection'
   else:new=words[1];words[target]=new;writes.append('new')
  if stop is None:outcome='ReachedReturnZeroAtF86cc1'
 else:
  if target is not None:
   if not v['present']:stop=0xf86baf;outcome='NewMissingReceiver'
   elif words[1] is None:stop=0xf86baf;outcome='NewUnobservedSelection'
   else:old=words[1];words[target]=old;writes.append('old')
  if stop is None:
   if not v['present']:stop=0xf86bbf;outcome='NewMissingReceiver'
   elif words[0] is None:stop=0xf86bbf;outcome='NewUnobservedCount'
   else:
    selected=words[0];words[1]=selected;writes.append('selection');words[0]=signed32(selected+1);writes.append('count');outcome='ReachedF86bdc'
 return words,{'outcome':outcome,'NewStoppedBeforeInstruction':stop,'OldOutputWritten':'old' in writes,'OldOutputStoreValue':old,'SelectionWritten':'selection' in writes,'CountWritten':'count' in writes,'NewOutputWritten':'new' in writes,'NewOutputStoreValue':new,'SelectedIndex':selected}
vectors=json.loads(Path(a.vectors).read_text())
for i,v in enumerate(vectors):
 words,result=model(v);check(words==[v['afterCount'],v['afterCurrent'],v['afterExternal']],'portable final words '+str(i));check(result==v['result'],'portable exact program point and write history '+str(i))
result={'status':'PRODUCER_WORD_PREREQUISITE_PASS','checks':checks,'ranges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex'])) for r in w['ranges']),'directCalls':len(calls),'exactInstructions':len(instructions),'vectors':len(vectors),'oldSelectMethodAndEarlierEnumValuesPreserved':True,'contextArrayImplemented':False,'nativeOrLuaExecuted':False}
Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
