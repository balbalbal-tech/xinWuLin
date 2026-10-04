#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,re
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];EVIDENCE=ROOT/'docs/gs-foundation/player-construction-prefix37/evidence'
spec=importlib.util.spec_from_file_location('gs_static_reader',ROOT/'tools/gs_network/verify_elf.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);Elf=module.Elf
class ChangedRead:
 def __init__(self,base,site):self.base=base;self.site=site
 def read(self,a,n):
  b=bytearray(self.base.read(a,n))
  if a<=self.site<a+n:b[self.site-a]^=1
  return bytes(b)
def verify(elf):
 c=json.loads((EVIDENCE/'contract.json').read_text());old=json.loads((ROOT/'docs/gs-foundation/player-construction-prefix/evidence/prefix-contract.json').read_text());prior=json.loads((ROOT/'docs/gs-foundation/player-construction-prefix34/evidence/contract.json').read_text())
 for x in c['spans']+old['spans']+prior['spans']:
  raw=elf.read(x['start'],x['endExclusive']-x['start'])
  if hashlib.sha256(raw).hexdigest()!=x['sha256']:raise ValueError('source span '+hex(x['start']))
 for x in c['calls']+[c['nextCall']]:
  raw=elf.read(x['site'],5)
  if raw[0]!=0xe8 or x['site']+5+int.from_bytes(raw[1:],'little',signed=True)!=x['target']:raise ValueError('call '+hex(x['site']))
 for x in old['witnesses']:
  if elf.read(x['site'],len(bytes.fromhex(x['hex']))).hex()!=x['hex']:raise ValueError('retained witness')
 if c['calls'][:34]!=prior['calls'] or c['calls'][34]!=prior['nextCall'] or c['representedExtents'][:34]!=prior['representedExtents'] or c['calls'][:33]!=old['calls']:raise ValueError('historical first33/34 facts drift')
 source=(ROOT/'server/GS/PlayerConstructionPrefix/PlayerPrefixSourceFacts.cs').read_text();rows=[tuple(int(x,0) for x in m) for m in re.findall(r'new\((\d+),(0x[0-9a-f]+),(0x[0-9a-f]+),(0x[0-9a-f]+),(\d+)\)',source)]
 if len(rows)!=37:raise ValueError('fixed37 source inventory')
 for i,x in enumerate(c['calls']):
  if rows[i]!=(i,x['site'],x['target'],x['thisOffset'],c['representedExtents'][i]):raise ValueError('actual facts mapping '+str(i))
 return c
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--negative',action='store_true');a=p.parse_args();elf=Elf(a.elf);c=verify(elf)
 if a.negative:
  sites=[x['site']+1 for x in c['calls']+[c['nextCall']]]+[0x4d903a,0x4d907c,0x4d9287,0x4d9299,0x4d92ab,0x4d92bd,0x4d92cf]
  for site in sites:
   try:verify(ChangedRead(elf,site))
   except ValueError:continue
   raise ValueError('mutation survived '+hex(site))
  print('PASS:',len(sites),'static negative cases; exact baseline ELF pinned')
 else:print('PASS: fixed37 span699B; immutable first33/34 facts retained; same-self witness and next4d92d8 verified')
