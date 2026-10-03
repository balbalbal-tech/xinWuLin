#!/usr/bin/env python3
"""Static decoded-ELF and unchanged-regression checks; independent Python arithmetic oracle."""
import argparse
import hashlib
import json
import struct
from pathlib import Path


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf',type=Path,required=True)
    p.add_argument('--foundation-repo',type=Path,required=True)
    p.add_argument('--output',type=Path,required=True)
    a=p.parse_args();repo=Path(__file__).resolve().parents[2]
    evidence=repo/'docs/gs-foundation/region-placement/evidence';passed=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        passed.append(label)
    data=a.elf.read_bytes()
    check(len(data)==26589960 and hashlib.sha256(data).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','exact original ELF')
    ph=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54)
    segments=[struct.unpack_from('<IIQQQQQQ',data,ph+i*size)for i in range(count)]
    def read(at,n):
        for kind,flags,offset,virtual,physical,filesz,memsz,align in segments:
            if kind==1 and virtual<=at and at+n<=virtual+filesz:return data[offset+at-virtual:offset+at-virtual+n]
        raise AssertionError('unmapped address')
    for row in json.loads((evidence/'elf-witness.json').read_text())['ranges']:
        blob=bytes.fromhex(row['hex'])
        check(len(blob)==row['length'] and hashlib.sha256(blob).hexdigest()==row['sha256'] and read(int(row['address'],16),len(blob))==blob,'original range '+row['label'])
    for site,offset in [(0x6cde22,4),(0x6cde31,0x168),(0x6cde43,0x16c),
                        (0x6cde60,0x148),(0x6cde80,0x14c),(0x6cde9d,0x150),(0x6cdebd,0x154),
                        (0x6cdeda,0x158),(0x6cdefa,0x15c),(0x6cdf17,0x160),(0x6cdf37,0x164)]:
        blob=bytes.fromhex('895004') if offset==4 else b'\x89\x90'+struct.pack('<I',offset)
        check(read(site,len(blob))==blob,'DWORD store '+hex(offset)+' at'+hex(site))
    for site,blob,label in [(0x6cde11,'0fb7d0','low16 X zero-extended'),(0x6cde17,'c1e010','Y packed shift32'),
                           (0x6cde2a,'c1e209','origin X shift9 width32'),(0x6cde3c,'c1e20a','origin Y shift10 width32'),
                           (0x6cde52,'83c001','north Y add32'),(0x6cde69,'83e801','west X subtract32'),
                           (0x6cdeaf,'83e801','south Y subtract32'),(0x6cdee3,'83c001','east X add32'),
                           (0x6cdf3d,'b801000000c9c3','unconditional source return1'),
                           (0x6daa28,'0faf45bc','width times row32'),(0x6daa2c,'0345b8','plus column32'),
                           (0x6daa3e,'0355bc','top plus row32'),(0x6daa4b,'0345b8','left plus column32'),
                           (0x6daa5c,'4863c9','signed index extension64'),(0x6daa5f,'4869c9881f0000','signed index times8072'),
                           (0x6daabd,'8902','independent index DWORD store'),
                           (0x6daa7b,'7442','reset and index only after assignment nonzero'),
                           (0x6dab02,'6629c1','neighbor column delta width16'),(0x6dab45,'6629c1','neighbor row delta width16'),
                           (0x6dab5c,'0fbf55c8','neighbor delta sign extension'),(0x6daba5,'c7449008ffffffff','out-of-range neighbor DWORD minus1'),
                           (0x6dabf0,'89448a08','in-range neighbor DWORD index store')]:
        b=bytes.fromhex(blob);check(read(site,len(b))==b,label)
    for site,target in [(0x6daa19,0xf55fa3),(0x6daa6f,0x6cde00),(0x6daa9b,0x6cdd74),
                        (0x6dac80,0xf55fa3),(0x6dacdc,0x6cdf44),(0x6dad33,0x6db5c2)]:
        b=read(site,5);check(b[0]==0xe8 and site+5+struct.unpack_from('<i',b,1)[0]==target,f'original boundary call{site:x}->{target:x}')
    check(read(0x6da861,3)==bytes.fromhex('89502c')and read(0x6da86e,3)==bytes.fromhex('895030'),'rect first second values stored as left top')
    check(read(0x6da887,3)==bytes.fromhex('895020')and read(0x6da8a0,3)==bytes.fromhex('895024'),'rect inclusive width height fields')
    check(read(0x13cfab3,5)==b'MAIN\0'and read(0x13cfab8,5)==b'rect\0','actual rect getter strings')
    source_count=len(passed)
    for row in json.loads((evidence/'dependency-baseline.json').read_text())['files']:
        check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()==row['sha256'],'unchanged dependency/regression '+row['path'])
    dependency_count=len(passed)-source_count
    for row in json.loads((evidence/'changed-file-baseline.json').read_text())['files']:
        check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()in(row['beforeSha256'],row['afterSha256']),'recognized before/after revision '+row['path'])
        check(hashlib.sha256((repo/row['path']).read_bytes()).hexdigest()==row['afterSha256'],'exact additive revision '+row['path'])
    vectors=json.loads((a.output.parent/'placement-vectors.json').read_text())
    def u32(x):return x&0xffffffff
    def i32(x):return (x+2**31)%2**32-2**31
    def pack(x,y):return (x&65535)|((y&65535)<<16)
    def words(x,y):
        result={4:pack(x,y),0x168:u32(x*512),0x16c:u32(y*1024)}
        for i,(dx,dy)in enumerate([(0,1),(-1,1),(-1,0),(-1,-1),(0,-1),(1,-1),(1,0),(1,1)]):result[0x148+i*4]=pack(x+dx,y+dy)
        return result
    for i,row in enumerate(vectors):
        if row['kind']=='words':
            check({p['offset']:p['value']for p in row['words']}==words(row['x'],row['y']),'independent assignment vector '+str(i))
        elif row['kind']=='slot':
            width,left,top,column,region_row=row['input'];index=i32(width*region_row+column)
            check(row['x']==i32(left+column)and row['y']==i32(top+region_row)and row['index']==index and row['displacement']==index*8072,'independent caller vector '+str(i))
        else:
            values=bytearray(8072);kinds=bytearray(8072)
            def put(at,value,kind):
                values[at:at+4]=struct.pack('<I',u32(value));kinds[at:at+4]=bytes([kind])*4
            put(0,-1,2);put(4,-1,2);kinds[8:0x128]=b'\x03'*0x120
            for start,size in [(0x128,0x20),(0x970,0x1f84-0x970)]:
                kinds[start:start+size]=b'\x02'*size
            for at,value in words(row['x'],row['y']).items():put(at,value,6)
            if row['kind']=='sequence':
                kinds[0x1170:0x1f70]=b'\x04'*(0x1f70-0x1170);put(0x1f7c,0,4);put(0,row['index'],7)
            output=bytearray()
            for kind,value in zip(kinds,values):output.extend([kind,value])
            check(hashlib.sha256(output).hexdigest()==row['hash'],'independent whole state vector '+str(i))
    result=dict(status='PASS',checks=len(passed),originalElfChecks=source_count,unchangedDependenciesAndRegressions=dependency_count,revisionChecks=4,independentVectors=len(vectors),originalGsExecuted=False,passed=passed)
    a.output.write_text(json.dumps(result,indent=2)+'\n')
    print(f'REGION_PLACEMENT_ORIGINAL_PASS checks={len(passed)} source={source_count} dependencies={dependency_count} vectors={len(vectors)}')


if __name__=='__main__':main()
