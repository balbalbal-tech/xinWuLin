#!/usr/bin/env python3
"""Pinned GS bytes and installed host headers; no original execution."""
import argparse,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];EVIDENCE=ROOT/'docs/gs-foundation/epoll-registration/evidence/source-checks.json'
def reader(path):
 s=importlib.util.spec_from_file_location('reader',path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def require(ok,why):
 if not ok:raise ValueError(why)
def verify(e,r):
 require(r['elfSha256']=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF pin')
 for x in r['regions']:
  b=bytes.fromhex(x['bytes']);require(e.read(int(x['address'],16),len(b))==b,x['meaning'])
 for x in r['calls']:
  a=int(x['address'],16);b=e.read(a,5);require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(x['target'],16),'direct call')
 for x in r['functions']:require(hashlib.sha256(e.read(int(x['address'],16),x['size'])).hexdigest()==x['sha256'],x['name'])
 require(e.read(0x4ab66c,7).hex()=='c7459001000080','actual source mask')
 require(e.read(0x4ab677,4).hex()=='48894594','packed pointer source store')
 require(e.read(0x4ab688,5).hex()=='be01000000','ADD not DEL')
 require(e.read(0x4ab697,6).hex()=='837dcc007867','source signed failure condition')
 require(e.read(0x4ab6fe,5).hex()=='e97cfeffff','setup failure retries accept')
 return {'regions':len(r['regions']),'calls':len(r['calls']),'functions':len(r['functions']),'originalExecuted':False}
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));a=p.parse_args()
 if a.elf is None:p.error('set GS_ELF')
 r=json.loads(EVIDENCE.read_text());require(hashlib.sha256(a.reader.read_bytes()).hexdigest()==r['readerSha256'],'reader pin')
 for h in r['headers']:require(hashlib.sha256(Path(h['path']).read_bytes()).hexdigest()==h['sha256'],'installed header pin')
 print(json.dumps(verify(reader(a.reader).Elf(a.elf),r),sort_keys=True))
if __name__=='__main__':main()
