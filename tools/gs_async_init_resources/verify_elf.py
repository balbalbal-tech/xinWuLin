#!/usr/bin/env python3
"""Pinned data-only Init/UnInit resource-order evidence."""
import argparse,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
EVIDENCE=ROOT/'docs/gs-foundation/async-init-resources/evidence/source-checks.json'
def load(path):
 s=importlib.util.spec_from_file_location('reader',path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def require(ok,why):
 if not ok:raise ValueError(why)
def verify(e,r):
 require(r['elfSha256']=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF identity')
 for x in r['regions']:
  a=int(x['address'],16);b=bytes.fromhex(x['bytes']);require(e.read(a,len(b))==b,x['meaning'])
 for x in r['functions']:
  a=int(x['address'],16);require(hashlib.sha256(e.read(a,x['size'])).hexdigest()==x['sha256'],'whole '+x['name'])
 for x in r['calls']:
  a=int(x['address'],16);b=e.read(a,5);require(b[0]==0xe8 and a+5+struct.unpack('<i',b[1:])[0]==int(x['target'],16),'call '+x['address'])
 for x in r['symbols']:
  actual=e.relocations[int(x['got'],16)];require(actual['symbol']==x['name'] and actual['address']==int(x['address'],16),'symbol binding')
 require(e.read(0x4a7012,23).hex()=='8b45fc89c280ce088b45ecbe0400000089c7b800000000','unconditional flags OR and second fcntl preparation')
 require(e.read(0x4aa49c,3).hex()=='895028' and e.read(0x4aa4a3,10).hex()=='c7809800000000000000','late fd/+98 stores')
 require(e.read(0x4aa4c5,2).hex()=='742b' and e.read(0x4aa599,2).hex()=='742b','conditional actual buffer release/null stores')
 return dict(regions=len(r['regions']),functions=len(r['functions']),calls=len(r['calls']),symbols=len(r['symbols']),originalGsExecuted=False)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));a=p.parse_args()
 if a.elf is None:p.error('set GS_ELF')
 print(json.dumps(verify(load(a.reader).Elf(a.elf),json.loads(EVIDENCE.read_text())),sort_keys=True))
if __name__=='__main__':main()
