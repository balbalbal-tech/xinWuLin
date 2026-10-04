#!/usr/bin/env python3
import argparse,copy,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('v',Path(__file__).with_name('verify_elf.py'));v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();actual=v.build(a.elf);frozen=json.loads((v.E/'specified-contract.json').read_text());v.b.require(frozen==actual,'exact frozen/source reproduction');count=0

def reject(f):
 global count
 d=copy.deepcopy(frozen);f(d)
 try:v.b.require(d==actual,'metadata contradicts freshly derived bytes')
 except ValueError:count+=1;return
 raise ValueError('corrupt metadata accepted')
for field,val in [('capacity',513),('logicalDataLimit',512),('rangeLeftDataLimit',8),('positiveOnly',False),('inclusiveRange',False),('firstHyphen',False),('commaSkipsEmpty',False),('newKeyDefaultValue',-1),('mapNativeBodyImplemented',True),('inherited40ByteNodeAccountingIsNotMomentumNativeNodeSize',False)]:reject(lambda d,f=field,x=val:d['world'].__setitem__(f,x))
for field,val in [('maxRules',257),('maxUniqueIds',65536),('maxRangeLength',65536),('maxMapWriteAttempts',999999),('maxRangeEnd',2147483647)]:reject(lambda d,f=field,x=val:d['newBounds'].__setitem__(f,x))
for field,val in [('nativeReleaseImplemented',True),('nativeFlagWritten',True),('wholeNativeLoaderCompleted',True)]:reject(lambda d,f=field,x=val:d['originalResourceAndFlagBoundary'].__setitem__(f,x))
reject(lambda d:d['specifiedOrder'].__setitem__('append',0xa8db7f));reject(lambda d:d['specifiedOrder']['fallbackFirstStores'].reverse());reject(lambda d:d['specifiedOrder']['pairCalls'].reverse());reject(lambda d:d['vector'].__setitem__('recordBytes',48));reject(lambda d:d['vector']['normalPublication'].reverse());reject(lambda d:d['sourceGlobals'][1].__setitem__('size',48))
fs={f['begin']:{x[0]:(x[1],x[2]) for x in f['instructions']} for f in actual['functions']}
for site,op in [(0xa940e0,'mov    edx,0x14'),(0xa940f6,'add    rax,0x14'),(0xa94114,'mov    edx,0xc')]:
 bad=copy.deepcopy(fs[0xa940d0]);bad[site]=(bad[site][0],op)
 try:v.b.analyze({0xa940d0:bad},0xa940d0,{i:0xa5 for i in range(56)})
 except ValueError:count+=1
 else:raise ValueError('mutated temporary constructor accepted')
for poison in [1,17,127,128,165,255]:
 result,memory=v.b.analyze({0xa940d0:fs[0xa940d0]},0xa940d0,{i:poison for i in range(56)});v.b.require(len(result['writes'])==3 and all(memory[i]==0 for i in range(56)),'actual poison cleared')
print(f'PASS: {count} static negatives (24 source-derived contract integrity +3 instruction-effect mutations) /6 incoming patterns')
