#!/usr/bin/env python3
"""Static source bytes only, using the existing SHA-pinned read-only ELF reader."""
import argparse, hashlib, importlib.util, json, os
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
READER_SHA='d742da302eae3695b2d3dbce8f097af06dbfa7156f5600080127048384a1b0c4'
ELF_SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
SPANS=[
 (0x4a7662,'bf2a000000','mode0 producer requests payload42'),
 (0x4a7899,'488b004883c018488b00','setup obtains actual data via virtual+18'),
 (0x4a78b4,'488b004883c020488b00','setup obtains reported size via virtual+20'),
 (0x4a78ca,'48836de8028345e402','local data pointer minus2; local total size plus2'),
 (0x4a78d3,'488b45e88b55e4668910','WORD low16 total written to actual data-minus2'),
 (0x4a7917,'488b004883c010488b00','later source common exit selects buffer Release; not invoked by the new header-only operation'),
]
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=ROOT/'tools/gs_network/verify_elf.py');p.add_argument('--record',action='store_true');a=p.parse_args()
 assert a.elf is not None,'provide --elf or GS_ELF'
 assert hashlib.sha256(a.reader.read_bytes()).hexdigest()==READER_SHA
 spec=importlib.util.spec_from_file_location('headroom_pinned_reader',a.reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 elf=m.Elf(a.elf);assert hashlib.sha256(elf.data).hexdigest()==ELF_SHA
 start,end=0x4a77fe,0x4a793c;digest=hashlib.sha256(elf.read(start,end-start)).hexdigest()
 assert digest=='2a3a18ca1bad69f42f53acbb713519cea33ee052a5d3cdb70042ffc96e40ddae'
 for address,encoded,_ in SPANS:
  expected=bytes.fromhex(encoded);actual=elf.read(address,len(expected));assert actual==expected,hex(address)
 print(f'PASS {len(SPANS)} primary byte spans and one full setup-function hash; no original execution')
 if a.record:
  out=ROOT/'docs/gs-foundation/setup-headroom/evidence/source-validation.json';out.parent.mkdir(parents=True,exist_ok=True)
  out.write_text(json.dumps({'elfSha256':ELF_SHA,'readerSha256':READER_SHA,'function':{'start':hex(start),'endExclusive':hex(end),'sha256':digest},'spans':[{'address':hex(v),'bytes':b,'meaning':t} for v,b,t in SPANS],'originalExecuted':False},indent=2)+'\n')
if __name__=='__main__':main()
