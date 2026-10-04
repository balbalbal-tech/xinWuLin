#!/usr/bin/env python3
import argparse,copy,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('v',Path(__file__).with_name('verify_elf.py'));v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();actual=v.build(a.elf);frozen=json.loads((v.E/'general-contract.json').read_text());v.b.require(actual==frozen,'complete source reproduction');count=0

def reject(f):
 global count
 d=copy.deepcopy(actual);f(d)
 try:v.b.require(d==actual,'modified contract mismatch')
 except ValueError:count+=1;return
 raise ValueError('negative accepted')
for i in range(8):reject(lambda d,i=i:d['generalQueries'][i].__setitem__('firstOffset',d['generalQueries'][i]['firstOffset']+4))
for i in range(6):reject(lambda d,i=i:d['generalQueries'][i].__setitem__('secondOffset',i*4))
reject(lambda d:d['generalQueries'].reverse())
reject(lambda d:d['generalQueries'][6].__setitem__('defaultValue',360))
reject(lambda d:d['constructor']['proof']['writes'][1].__setitem__('width',20))
reject(lambda d:d['constructor'].__setitem__('extent',60))
reject(lambda d:d['originalGlobal'].__setitem__('address',0x367a960))
reject(lambda d:d['zeroFill'].__setitem__('nativeRuntimeObserved',True))
reject(lambda d:d['staticGlobalBinding'].__setitem__('completeGlobalInitializerImplemented',True))
reject(lambda d:d.__setitem__('wholePlayerGapClosed',True))
reject(lambda d:d.__setitem__('momentumFlagWritten',True))
# Independently perturb real constructor instructions before bounded symbolic analysis.
fs={f['entry']:{row[0]:(row[1],row[2]) for row in f['instructions']} for f in actual['functions']}
for site,op in [(0xa940e0,'mov    edx,0x14'),(0xa940f6,'add    rax,0x14'),(0xa94114,'mov    edx,0xc')]:
 bad=copy.deepcopy(fs);bad[0xa940d0][site]=(bad[0xa940d0][site][0],op)
 try:v.b.analyze({0xa940d0:bad[0xa940d0]},0xa940d0,{i:0xa5 for i in range(56)})
 except ValueError:count+=1
 else:raise ValueError('constructor mutation accepted')
# Vary physical incoming values; successful source writes cover every actual byte.
for poison in [1,17,127,128,165,255]:
 proof,memory=v.b.analyze({0xa940d0:fs[0xa940d0]},0xa940d0,{i:poison for i in range(56)});v.b.require(all(memory[i]==0 for i in range(56)) and len(proof['writes'])==3,'incoming poison not actually cleared')
print(f'PASS: {count} static negatives / 6 incoming patterns; exact constructor and ordered General operands')
