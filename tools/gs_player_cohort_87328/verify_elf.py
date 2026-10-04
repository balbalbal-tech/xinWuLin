#!/usr/bin/env python3
import argparse,hashlib,importlib.util,json,re,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];CONTRACT=ROOT/'docs/gs-foundation/player-cohort-87328/evidence/contract.json'
s=importlib.util.spec_from_file_location('existing_elf_reader',ROOT/'tools/gs_network/verify_elf.py');module=importlib.util.module_from_spec(s);s.loader.exec_module(module);Elf=module.Elf
class ChangedRead:
 def __init__(self,base,site):self.base=base;self.site=site;self.relocations=base.relocations
 def read(self,a,n):
  b=bytearray(self.base.read(a,n))
  if a<=self.site<a+n:b[self.site-a]^=1
  return bytes(b)
def verify(elf):
 c=json.loads(CONTRACT.read_text())
 for x in c['functions']+c['callerSpans']:
  raw=elf.read(x['start'],x['endExclusive']-x['start'])
  if raw.hex()!=x['hex'] or hashlib.sha256(raw).hexdigest()!=x['sha256']:raise ValueError('full span '+hex(x['start']))
 calls=c['sourceCalls']+c['sourceCleanupCalls']+[x for member in c['members'] for k in ['normalCalls','freshCleanupCalls'] for x in member[k]]
 for x in calls:
  raw=elf.read(x['site'],5)
  if raw[0]!=0xe8 or x['site']+5+int.from_bytes(raw[1:],'little',signed=True)!=x['target']:raise ValueError('actual call target')
 for x in c['reusePairs']:
  a,z=x['source'];b,y=x['approved'];left=bytearray(elf.read(a,z-a));right=bytearray(elf.read(b,y-b))
  for offset in x['relativeCallOffsets']:
   if left[offset]!=0xe8 or right[offset]!=0xe8:raise ValueError('reuse call opcode')
   left[offset+1:offset+5]=bytes(4);right[offset+1:offset+5]=bytes(4)
  if left!=right:raise ValueError('header source reuse mismatch')
 proof=c['antiPluginTypeProof'];reloc=elf.relocations[proof['got']]
 if reloc!=proof['relocation'] or reloc['symbol']!='_ZTV11KAntiPlugin' or reloc['address']+16!=proof['addressPoint']:raise ValueError('exact KAntiPlugin identity')
 if elf.read(proof['vtable']['address'],proof['vtable']['size']).hex()!=proof['vtableBytes']:raise ValueError('vtable bytes')
 if int.from_bytes(elf.read(proof['vtable']['address']+8,8),'little')!=proof['typeInfo']['address'] or int.from_bytes(elf.read(proof['typeInfo']['address']+8,8),'little')!=proof['typeName']['address']:raise ValueError('RTTI pointers')
 if elf.read(proof['typeName']['address'],proof['typeName']['size']).hex()!=proof['typeNameBytes']:raise ValueError('type name bytes')
 for x in c['functionIdentities']:
  if elf.relocations[x['got']]!={k:v for k,v in x.items() if k!='got'}:raise ValueError('actual creator identity')
 return c
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);p.add_argument('--negative',action='store_true');a=p.parse_args();elf=Elf(a.elf);c=verify(elf)
 frames=subprocess.check_output(['readelf','-wf',str(a.elf)],text=True);bounds={(int(x,16),int(y,16)) for x,y in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
 for x in c['functions']:
  if (x['start'],x['endExclusive']) not in bounds:raise ValueError('exact FDE bound')
 if a.negative:
  sites=sorted({x['start'] for x in c['functions']+c['callerSpans']}|{x['site'] for m in c['members'] for k in ['writes','cleanupWrites'] for x in m[k]}|{x['site']+1 for x in c['sourceCalls']+c['sourceCleanupCalls']}|{c['antiPluginTypeProof']['vtable']['address'],c['antiPluginTypeProof']['typeName']['address']})
  for site in sites:
   try:verify(ChangedRead(elf,site))
   except ValueError:continue
   raise ValueError('static mutation escaped '+hex(site))
  print('PASS:',len(sites),'static mutation negatives after original ELF identity verification')
 else:print('PASS:19 full FDE functions;3 actual ctor/fresh-cleanup closures;6 header reuse pairs; exact vtable/creator identities')
