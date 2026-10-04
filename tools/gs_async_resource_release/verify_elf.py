#!/usr/bin/env python3
"""Read only pinned original bytes; never load or execute original code."""
import argparse,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
EVIDENCE=ROOT/'docs/gs-foundation/async-resource-release/evidence/source-checks.json'
def reader(path):
 s=importlib.util.spec_from_file_location('elf_reader',path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def require(ok,why):
 if not ok:raise ValueError(why)
def verify(e,r):
 require(r['elfSha256']=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF pin')
 for x in r['regions']:
  b=bytes.fromhex(x['bytes']);require(e.read(int(x['address'],16),len(b))==b,x['meaning'])
 for x in r['functions']:
  require(hashlib.sha256(e.read(int(x['address'],16),x['size'])).hexdigest()==x['sha256'],x['name'])
 for x in r['calls']:
  a=int(x['address'],16);b=e.read(a,5);require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(x['target'],16),'direct call')
 for x in r['aliases']:
  require(sorted({v['symbol'] for v in e.symbols if v['address']==int(x['address'],16)})==x['names'],'allocator aliases')
 require(e.read(0x1c207a0,8)==struct.pack('<Q',0x4aa144),'Async vtable+10 binds Release')
 require(r['vtableRelease']=={'slot':'0x1c207a0','bytes':'44a14a0000000000'},'vtable evidence')
 require(e.read(0x4a39ee,6).hex()=='f00fc101ffc8','atomic decrement returns post count')
 require(e.read(0x4aa163,6).hex()=='837dfc007405','equal-zero cleanup branch only')
 require(e.read(0x4aa17a,5).hex()=='b800000000','source return0 after destruction')
 require(e.read(0x4ab928,2).hex()=='ffd0' and e.read(0x4ab9a7,2).hex()=='ffd0','batch rollback invokes selected Release')
 return {'regions':len(r['regions']),'calls':len(r['calls']),'functions':len(r['functions']),'originalExecuted':False}
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));a=p.parse_args()
 if a.elf is None:p.error('set GS_ELF')
 print(json.dumps(verify(reader(a.reader).Elf(a.elf),json.loads(EVIDENCE.read_text())),sort_keys=True))
if __name__=='__main__':main()
