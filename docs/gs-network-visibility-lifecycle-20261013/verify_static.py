#!/usr/bin/env python3
"""Read-only static GS evidence validation; never executes or loads the input ELF.

The small arithmetic probes validate consequences of the recovered local branches,
not a substitute runtime and not an interoperability/packet-capture test.
"""
import argparse,hashlib,json,struct
from pathlib import Path

def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);args=p.parse_args()
 root=Path(__file__).resolve().parent
 m=json.loads((root/'manifest.json').read_text())
 b=args.elf.read_bytes();assert hashlib.sha256(b).hexdigest()==m['source']['elfSha256'],'Wrong ELF'
 assert b[:6]==b'\x7fELF\x02\x01'
 off=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54)
 def read(a,l):
  for i in range(n):
   t,fl,o,v,pa,fs,ms,al=struct.unpack_from('<IIQQQQQQ',b,off+i*size)
   if t==1 and v<=a and a+l<=v+fs:return b[o+a-v:o+a-v+l]
  raise AssertionError(f'Unmapped VA {a:#x}')
 for f in m['functions']:
  a,z=int(f['start'],16),int(f['endExclusive'],16)
  assert hashlib.sha256(read(a,z-a)).hexdigest()==f['sha256'],f['label']
 for a,x in m['byteWitnesses'].items():
  x=bytes.fromhex(x);assert read(int(a,16),len(x))==x,a
 for a,target in m['directCalls'].items():
  a=int(a,16);x=read(a,5);assert x[0]==0xe8
  assert a+5+struct.unpack_from('<i',x,1)[0]==int(target,16),hex(a)
 for a,target in m['directBranches'].items():
  a=int(a,16);x=read(a,6)
  if x[0]==0xe9:r=a+5+struct.unpack_from('<i',x,1)[0]
  elif x[0]==0x0f:r=a+6+struct.unpack_from('<i',x,2)[0]
  else:assert 0x70<=x[0]<=0x7f;r=a+2+struct.unpack_from('<b',x,1)[0]
  assert r==int(target,16),hex(a)
 # Positive direct-xref witnesses; does not claim exhaustive indirect-call coverage.
 xrefs=json.loads((root/'direct-xrefs.json').read_text())
 for target,entries in xrefs.items():
  for entry in entries:
   a=int(entry['site'],16);x=read(a,5)
   assert x[0]==0xe8 and a+5+struct.unpack_from('<i',x,1)[0]==int(target,16)
 # Relative jump-table evidence for internal command13.
 table=0x138760c
 assert table+struct.unpack('<i',read(table+13*4,4))[0]==0x5abdee
 # Stable-list arithmetic only. No claim when list membership changes mid-cycle.
 for n in [1,2,9,100]:
  chosen=[t//2 if t&1 else None for t in range(2*n)]
  assert [x for x in chosen if x is not None]==list(range(n))
  assert all(chosen.count(i)==1 for i in range(n))
 # Held activity vs cooldown: leave last holder at 18; drain over 18 region updates.
 def add(c):return 19 if c<=18 else c+1
 def drop(c):return c-1 if c>18 else c
 def tick(c):return c-1 if 0<c<=18 else c
 assert add(0)==19 and add(7)==19 and add(19)==20
 assert drop(20)==19 and tick(19)==19 and drop(19)==18
 v=18
 for _ in range(18):v=tick(v)
 assert v==0 and tick(v)==0
 # Shared budget counts visits, including recipients filtered before callback.
 budget=100;sent=[]
 for i in range(101):
  if budget<=0:break
  if i!=0:sent.append(i)
  budget-=1
 assert len(sent)==99 and sent[-1]==99 and 100 not in sent
 # Local receiver gate: self passes this predicate even if other two terms fail.
 for valid_conn in [False,True]:
  for flag4 in [False,True]:
   for is_self in [False,True]:
    gate=(valid_conn and not flag4) or is_self
    if is_self:assert gate
    elif not valid_conn or flag4:assert not gate
 print(f"PASS: ELF identity; {len(m['functions'])} function hashes; {len(m['byteWitnesses'])} instruction witnesses; {len(m['directCalls'])} call edges; {len(m['directBranches'])} branch targets; stable-list/activity/budget arithmetic. Static only.")
if __name__=='__main__':main()
