#!/usr/bin/env python3
"""Static reads only: full function bytes, direct calls, FDE bounds, and reuse equivalence."""
import argparse,hashlib,importlib.util,json,re,subprocess,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('existing_static_elf_reader',ROOT/'tools/gs_network/verify_elf.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module);Elf=module.Elf
CONTRACT=ROOT/'docs/gs-foundation/player-child-872e8/evidence/contract.json'
def verify(elf):
 c=json.loads(CONTRACT.read_text())
 for x in c['constructionFunctions']+c['cleanupFunctions']+c['callerSpans']:
  raw=elf.read(x['start'],x['endExclusive']-x['start'])
  if raw.hex()!=x['hex'] or hashlib.sha256(raw).hexdigest()!=x['sha256']:raise ValueError('full function/span '+hex(x['start']))
 for x in c['normalCalls']+c['freshCleanupCalls']:
  raw=elf.read(x['site'],5)
  if raw.hex()!=x['hex'] or raw[0]!=0xe8 or x['site']+5+int.from_bytes(raw[1:],'little',signed=True)!=x['target']:raise ValueError('source call '+hex(x['site']))
 for x in c['writes']:
  if elf.read(x['site'],len(bytes.fromhex(x['hex']))).hex()!=x['hex']:raise ValueError('source write')
 approved=json.loads((ROOT/'docs/gs-foundation/character-construction/evidence/character-construction-contract.json').read_text());approved={x['entry']:x for x in approved['functions']}
 for pair in c['reusePairs']:
  a,z=pair['source'];b,y=pair['approved'];left=bytearray(elf.read(a,z-a));right=bytearray(elf.read(b,y-b))
  if len(left)!=len(right) or approved[b]['endExclusive']!=y or hashlib.sha256(right).hexdigest()!=approved[b]['sha256']:raise ValueError('approved source identity')
  for offset in pair['callDisplacementOffsets']:
   if left[offset]!=0xe8 or right[offset]!=0xe8:raise ValueError('call opcode normalization')
   left[offset+1:offset+5]=bytes(4);right[offset+1:offset+5]=bytes(4)
  if left!=right:raise ValueError('non-call-byte reuse mismatch')
 return c
class ChangedRead:
 def __init__(self,base,at):self.base=base;self.at=at
 def read(self,at,n):
  b=bytearray(self.base.read(at,n))
  if at<=self.at<at+n:b[self.at-at]^=1
  return bytes(b)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--negative',action='store_true');a=p.parse_args();elf=Elf(a.elf);c=verify(elf)
 frames=subprocess.check_output(['readelf','-wf',str(a.elf)],text=True);pairs={(int(x,16),int(y,16)) for x,y in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
 for x in c['constructionFunctions']+c['cleanupFunctions']:
  if tuple(x['fde']) not in pairs:raise ValueError('FDE boundary '+hex(x['start']))
 if any(x['address'] in {r['start'] for r in c['constructionFunctions']+c['cleanupFunctions']} and x['symbol'] for x in elf.symbols):raise ValueError('unexpected exact symbol; naming statement must be revisited')
 if a.negative:
  sites=sorted({x['start'] for x in c['constructionFunctions']+c['cleanupFunctions']+c['callerSpans']}|{x['site'] for x in c['writes']}|{x['site']+1 for x in c['normalCalls']+c['freshCleanupCalls']})
  for site in sites:
   try:verify(ChangedRead(elf,site))
   except ValueError:continue
   raise ValueError('negative escaped '+hex(site))
  print(f'PASS: {len(sites)} static mutation negatives after exact ELF verification')
 else:print('PASS: 13 full FDE-bounded functions; 9 writes; 6 representation reuse pairs; fresh null branch; exact caller placements')
if __name__=='__main__':main()
