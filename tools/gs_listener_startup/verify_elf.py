#!/usr/bin/env python3
"""Read-only primary GS listener/setup witness verification; never execute the input."""
import argparse,hashlib,importlib.util,json,os,struct
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
EVIDENCE=ROOT/'docs/gs-foundation/listener-startup/evidence/source-checks.json'
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'

def load_reader(path):
    spec=importlib.util.spec_from_file_location('listener_static_elf',path);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m);return m

def verify(elf,report):
    def need(condition,why):
        if not condition:raise ValueError(why)
    need(report['elfSha256']==PIN,'evidence source identity')
    for row in report['instructions']:
        address=int(row['address'],16);code=bytes.fromhex(row['bytes']);need(elf.read(address,len(code))==code,'instruction '+row['address'])
    for row in report['calls']:
        address=int(row['address'],16);target=int(row['target'],16);code=elf.read(address,5)
        need(code[0]==0xe8 and address+5+struct.unpack('<i',code[1:])[0]==target,'call '+row['address'])
    for row in report['verifiedImportBindings']:
        address=int(row['plt'],16);got=int(row['got'],16);code=elf.read(address,6)
        need(code[:2]==bytes.fromhex('ff25') and address+6+struct.unpack('<i',code[2:])[0]==got,'PLT '+row['symbol'])
        binding=elf.relocations[got];need(binding['symbol']==row['symbol'] and binding['type']==7,'import '+row['symbol'])
    for row in report['boundedFunctions']:
        a,b=int(row['start'],16),int(row['endExclusive'],16)
        need(hashlib.sha256(elf.read(a,b-a)).hexdigest()==row['sha256'],'function '+row['start'])
    return dict(instructions=len(report['instructions']),calls=len(report['calls']),imports=len(report['verifiedImportBindings']),functions=len(report['boundedFunctions']),elfSha256=PIN,NativeExecuted=False)

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--reader',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    print(json.dumps(verify(load_reader(a.reader).Elf(a.elf),json.loads(EVIDENCE.read_text())),sort_keys=True))
if __name__=='__main__':main()
