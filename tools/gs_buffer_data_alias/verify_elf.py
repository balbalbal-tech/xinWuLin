#!/usr/bin/env python3
"""Data-only GetData/GetSize/ownership evidence; no input code is loaded."""
import argparse, importlib.util, json, os, struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PROOFS={
 0x4a39fe:'554889e548897df8488b45f8488b4020c9c3',
 0x4a3a10:'554889e548897df8488b45f88b401cc9c3',
 0x4a3a22:'554889e548897df8b808000000c9c3',
 0x4a2e7d:'83c030',
 0x4a2ea3:'4883c030',
 0x4a3b22:'48c7401001000000',
 0x4a3b31:'895018',
 0x4a3b3b:'89501c',
 0x4a3b46:'48895020',
 0x4aa3c0:'48894258',
 0x4aa3e0:'4883c020',
 0x4aa3f2:'ffd0',
 0x4aa3f8:'894260',
 0x4aa406:'4883c018',
 0x4aa418:'ffd0',
 0x4aa421:'48895068',
 0x4aa4c5:'742b',
 0x4aa4e4:'ffd0',
 0x4aa4ea:'48c7405800000000',
 0x4aa4f6:'c7406000000000',
 0x4aa501:'48c7406800000000'}
def load(path):
 s=importlib.util.spec_from_file_location('reader',path);m=importlib.util.module_from_spec(s);s.loader.exec_module(m);return m
def verify(e):
 for a,h in PROOFS.items():
  if e.read(a,len(bytes.fromhex(h))).hex()!=h:raise ValueError('primary instruction '+hex(a))
 for offset,target in [(0x10,0x4a2dc2),(0x18,0x4a39fe),(0x20,0x4a3a10),(0x28,0x4a3a22)]:
  if struct.unpack('<Q',e.read(0x1c20550+offset,8))[0]!=target:raise ValueError('KG_Buffer actual virtual slot')
 s=e.named('_ZTV9KG_Buffer')
 if (s['address'],s['size'])!=(0x1c20540,136):raise ValueError('KG_Buffer identity')
 return dict(instructionRegions=len(PROOFS),virtualSlots=4,originalGsExecuted=False)
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));a=p.parse_args()
 if a.elf is None:p.error('set GS_ELF')
 print(json.dumps(verify(load(a.reader).Elf(a.elf)),sort_keys=True))
if __name__=='__main__':main()
