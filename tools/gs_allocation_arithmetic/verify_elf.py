#!/usr/bin/env python3
"""Verify the complete inert source body of the unsigned buffer-element count helper."""
import argparse,hashlib,importlib.util,json,os,re,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
PIN='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
FUNCTION_HEX='554889e548897df848817df8ff0100007710b800020000ba0000000048f775f8eb05b801000000c9c3'
# Exact whole body is 41 bytes, including both real branches and shared return.

def build(elf_path,reader_path):
    spec=importlib.util.spec_from_file_location('arithmetic_reader',reader_path);v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v);assert v.PIN==PIN;e=v.Elf(elf_path)
    code=e.read(0x591bf9,0x29);assert code==bytes.fromhex(FUNCTION_HEX),'complete helper bytes'
    doc=json.loads((ROOT/'docs/gs-foundation/allocation-arithmetic/evidence/function.json').read_text());assert doc['entry']==0x591bf9 and doc['endExclusive']==0x591c22
    assert doc['sha256']==hashlib.sha256(code).hexdigest(),'whole-body hash'
    raw=subprocess.check_output(['objdump','-d','--insn-width=16','-M','intel','--start-address=0x591bf9','--stop-address=0x591c22',str(elf_path)],text=True);rows=[]
    for line in raw.splitlines():
        m=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )+)\s*([^ ].*)?',line)
        if m and m[3]:rows.append([int(m[1],16),bytes.fromhex(m[2]).hex(),m[3].split('#')[0].strip()])
    assert rows==doc['instructions'],'instruction operand evidence'
    op={a:text for a,_,text in rows}
    assert op[0x591c01]=='cmp    QWORD PTR [rbp-0x8],0x1ff';assert op[0x591c09].startswith('ja     591c1b')
    assert op[0x591c15]=='div    QWORD PTR [rbp-0x8]';assert op[0x591c0b]=='mov    eax,0x200' and op[0x591c10]=='mov    edx,0x0';assert op[0x591c1b]=='mov    eax,0x1'
    assert all('call' not in text and '[rip' not in text for _,_,text in rows),'pure leaf'
    return json.dumps({'schemaVersion':1,'elfSha256':PIN,'sourceEntry':0x591bf9,'sourceBodyBytes':41,'sourceBodySha256':doc['sha256'],
      'exactEntrySymbols':[x for x in e.symbols if x['address']==0x591bf9 and x['symbol']],
      'argumentWidthBits':64,'unsignedComparison':True,'threshold':511,'smallBranchNumerator':512,'largeBranchResult':1,'zeroSourceBehavior':'x86 unsigned DIV by zero reaches #DE; no source guard',
      'managedZeroBehavior':'NEW managed DivideByZeroException; native fault/signal/ABI not reproduced',
      'sourceEffects':{'objectWrites':False,'globalReadsOrWrites':False,'nativeCalls':False,'allocation':False},
      'provenCallFixtures':[{'elementWidth':12,'result':42},{'elementWidth':20,'result':25}],
      'boundaries':{'storageConstructed':False,'allocatorHooksExecuted':False,'npcComplete':False,'poolReady':False,'nativeOrLuaExecuted':False,'worlddbOrCredentialsRead':False}},indent=2)+'\n'

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,default=os.environ.get('GS_ELF'));p.add_argument('--network-verifier',type=Path,default=os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'));p.add_argument('--write',action='store_true');a=p.parse_args()
    if a.elf is None:p.error('--elf or GS_ELF required')
    out=build(a.elf,a.network_verifier);path=ROOT/'docs/gs-foundation/allocation-arithmetic/evidence/allocation-arithmetic-contract.json'
    if a.write:path.write_text(out)
    else:assert path.read_text()==out,'contract mismatch'
    print('PASS complete 41-byte unsigned arithmetic helper, two branches and explicit zero-divide fault')
if __name__=='__main__':main()
