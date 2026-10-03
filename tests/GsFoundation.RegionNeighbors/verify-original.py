#!/usr/bin/env python3
"""Static source widths/branches plus independent neighbor-index integer oracle."""
import argparse
import hashlib
import json
import struct
from pathlib import Path


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True)
    p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/region-neighbors/evidence';passed=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        passed.append(label)
    data=a.elf.read_bytes();check(len(data)==26589960 and hashlib.sha256(data).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','exact original ELF')
    ph=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54);segments=[struct.unpack_from('<IIQQQQQQ',data,ph+i*size)for i in range(count)]
    def read(at,n):
        for kind,flags,offset,virtual,physical,filesz,memsz,align in segments:
            if kind==1 and virtual<=at and at+n<=virtual+filesz:return data[offset+at-virtual:offset+at-virtual+n]
        raise AssertionError('unmapped address')
    for row in json.loads((e/'elf-witness.json').read_text())['ranges']:
        b=bytes.fromhex(row['hex']);check(len(b)==row['length']and hashlib.sha256(b).hexdigest()==row['sha256']and read(int(row['address'],16),len(b))==b,'original range '+row['label'])
    for site,hexbytes,label in [
        (0x6daabf,'c745c400000000','slot starts0'),(0x6daaec,'4883c250','packed array base arithmetic'),
        (0x6daaf0,'8b449008','packed DWORD load'),(0x6daafd,'8b402c','explicit world left'),
        (0x6dab02,'6629c1','column subtraction16'),(0x6dab07,'668945c8','column retained16'),
        (0x6dab34,'c1e810','logical high16 extraction'),(0x6dab40,'8b4030','explicit world top'),
        (0x6dab45,'6629c1','row subtraction16'),(0x6dab4a,'668945ca','row retained16'),
        (0x6dab4e,'66837dc800','column signed zero comparison16'),(0x6dab53,'782b','column JS rejection'),
        (0x6dab55,'66837dca00','row signed zero comparison16'),(0x6dab5a,'7824','row JS rejection'),
        (0x6dab5c,'0fbf55c8','column sign extension'),(0x6dab67,'8b4020','explicit width32'),
        (0x6dab6a,'39c27d12','column signed JGE width rejection'),(0x6dab6e,'0fbf55ca','row sign extension'),
        (0x6dab79,'8b4024','explicit height32'),(0x6dab7c,'39c27c2f','row signed JL height accepted'),
        (0x6daba1,'4883c248','index array base arithmetic'),(0x6daba5,'c7449008ffffffff','rejected DWORD minus1'),
        (0x6dabaf,'0fbf55ca','accepted signed row'),(0x6dabbd,'0fafd0','multiply32'),
        (0x6dabc0,'0fbf45c8','accepted signed column'),(0x6dabc4,'8d0402','add32'),
        (0x6dabf0,'89448a08','accepted DWORD store'),(0x6dabf4,'8345c401','slot increment1'),
        (0x6dabf8,'837dc407','inclusive slot bound7'),(0x6dabfc,'0f9ec0','signed LE loop bound'),
        (0x6dac01,'0f85c4feffff','backedge to6daacb')]:
        b=bytes.fromhex(hexbytes);check(read(site,len(b))==b,label)
    for site,target in [(0x6daa19,0xf55fa3),(0x6daa6f,0x6cde00),(0x6daa9b,0x6cdd74)]:
        b=read(site,5);check(b[0]==0xe8 and site+5+struct.unpack_from('<i',b,1)[0]==target,f'caller order boundary{site:x}->{target:x}')
    source_count=len(passed)
    for row in json.loads((e/'dependency-baseline.json').read_text())['files']:
        check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()==row['sha256'],'unchanged dependency/regression '+row['path'])
    dependency_count=len(passed)-source_count
    row=json.loads((e/'changed-file-baseline.json').read_text())
    check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()in(row['beforeSha256'],row['afterSha256']),'recognized source base revision')
    current=(repo/row['path']).read_text();check(hashlib.sha256(current.encode()).hexdigest()==row['afterSha256'],'exact additive source revision')
    # Mechanically remove this function group's additions and recover the exact published before hash.
    start=current.index('    /// <summary>Finite original loop6daacb..6dac01.')
    end=current.index('    private static uint PackLow16',start);previous=current[:start]+current[end:]
    start=previous.index('/// <summary>NEW bounded-loop result, not a native function return')
    end=previous.index('/// <summary>Actual owned fresh region state',start);previous=previous[:start]+previous[end:]
    previous=previous.replace('ArrayIndexAssignmentWrite, NeighborIndexAssignmentWrite','ArrayIndexAssignmentWrite')
    check(hashlib.sha256(previous.encode()).hexdigest()==row['beforeSha256'],'exact previous method bodies retained')
    vectors=json.loads((a.output.parent/'neighbor-vectors.json').read_text())
    def s16(x):return (x+32768)%65536-32768
    def s32(x):return (x+2**31)%2**32-2**31
    for i,v in enumerate(vectors):
        expected=[]
        for packed in v['packed']:
            dx=s16((packed&65535)-v['left']);dy=s16((packed>>16)-v['top'])
            expected.append(-1 if dx<0 or dy<0 or dx>=v['width']or dy>=v['height']else s32(dy*v['width']+dx))
        check(expected==v['indices'],'independent8slot vector '+str(i))
    result=dict(status='PASS',checks=len(passed),originalElfChecks=source_count,unchangedDependenciesAndRegressions=dependency_count,revisionChecks=3,independentVectors=len(vectors),originalGsExecuted=False,passed=passed)
    a.output.write_text(json.dumps(result,indent=2)+'\n');print(f'REGION_NEIGHBORS_ORIGINAL_PASS checks={len(passed)} source={source_count} dependencies={dependency_count} vectors={len(vectors)}')


if __name__=='__main__':main()
