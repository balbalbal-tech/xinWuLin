#!/usr/bin/env python3
"""Read-only ELF witnesses and independent integer layout oracle; never executes original code."""
import argparse, hashlib, json, struct
from pathlib import Path


def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf',type=Path,required=True);p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/region-array-layout/evidence';passed=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        passed.append(label)
    data=a.elf.read_bytes()
    check(len(data)==26589960 and hashlib.sha256(data).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF')
    ph=struct.unpack_from('<Q',data,32)[0];size,n=struct.unpack_from('<HH',data,54)
    segs=[struct.unpack_from('<IIQQQQQQ',data,ph+i*size)for i in range(n)]
    def read(at,length):
        for t,f,o,v,pa,fs,ms,al in segs:
            if t==1 and v<=at and at+length<=v+fs:return data[o+at-v:o+at-v+length]
        raise AssertionError('unmapped witness')
    witness=json.loads((e/'elf-witness.json').read_text())
    for row in witness['ranges']+witness['strings']:
        b=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(b))==b,'original bytes '+row['label'])
    for at,target in [(0x6da6c5,0x44bfb8),(0x6da925,0x1355000),(0x6da949,0x6cdbfc),
                      (0x6da997,0x6e4574),(0x6da9b0,0x13543c0),(0x6da9be,0x44b828),
                      (0x6da9f2,0x44bfb8),(0x6daa19,0xf55fa3),(0x6daa6f,0x6cde00),
                      (0x6daa9b,0x6cdd74),(0x6dacdc,0x6cdf44)]:
        b=read(at,5);check(b[0]==0xe8 and at+5+struct.unpack_from('<i',b,1)[0]==target,f'exact call {at:x}->{target:x}')
    for at,target in [(0x6da6b6,0x13cfa79),(0x6da9e3,0x13cfabd),(0x6dac4d,0x13cfabd)]:
        b=read(at,7);check(b[:2]==b'\x48\x8d'and at+7+struct.unpack_from('<i',b,3)[0]==target,f'format literal reference {at:x}')
    for at,hexbytes,label in [
        (0x6da620,'488d8d40ffffff','List getter destination rbp-c0'),(0x6da635,'41b950000000','List getter capacity80'),
        (0x6da6a8,'488d9540ffffff','wor formatter same stem'),(0x6da9d5,'488d9540ffffff','prefix formatter same stem'),
        (0x6da85a,'488b8588fdffff89502c','left world+2c store'),(0x6da867,'488b8588fdffff895030','top world+30 store'),
        (0x6da879,'29c189c88d5001','width right-left+1 signed32'),(0x6da892,'29c189c88d5001','height bottom-top+1 signed32'),
        (0x6da8b7,'0fafd0','count IMUL32'),(0x6da8c1,'895028','count world+28 store'),
        (0x6da8ce,'85c07e1c','count positive guard'),(0x6da8dc,'85c07e0e','width positive guard'),(0x6da8ea,'85c07f0a','height positive guard'),
        (0x6da902,'4863d8','positive signed count extended64'),(0x6da908,'48c1e004','allocation count shift4'),
        (0x6da90f,'48c1e2064829c2','allocation subtract gives1008 count'),(0x6da916,'488d041a4883c00148c1e003','allocation (1009 count+1)*8'),
        (0x6da930,'488918','array count cookie QWORD'),(0x6da936,'4c8d6808','first object after8-byte cookie'),
        (0x6da93d,'488d43ff4989c6','constructor remaining count-1'),(0x6da94e,'4981c7881f0000','constructor stride8072'),
        (0x6da955,'4983ee01','constructor countdown decrement64'),(0x6da959,'4983feff0f95c0','constructor loop until minus1'),
        (0x6da964,'eb5d','normal jump skips cleanup block'),(0x6da9d1,'48895018','world+18 publication store after all constructors'),
        (0x6da9f7,'c745bc00000000','outer row starts0'),(0x6daa03,'c745b800000000','inner column starts0'),
        (0x6daa0f,'488d8590fdffff','setter uses formatted prefix buffer'),(0x6daa28,'0faf45bc0345b8','row-major width*row+column'),
        (0x6daa3e,'0355bc','Y top+row'),(0x6daa4b,'0345b8','X left+column'),
        (0x6daa5c,'4863c94869c9881f0000','signed32 index times8072'),
        (0x6daa74,'85c00f95c084c07442','coordinate return test gates reset and own index'),
        (0x6daabd,'8902','own index DWORD store'),(0x6daabf,'c745c400000000','neighbor loop starts0'),
        (0x6dab02,'6629c1','neighbor X subtraction16'),(0x6dab45,'6629c1','neighbor Y subtraction16'),
        (0x6dabf8,'837dc4070f9ec0','neighbor slots0..7 inclusive'),
        (0x6dac07,'8345b801','inner column increment'),(0x6dac15,'3b45b80f9fc0','signed column<width'),
        (0x6dac23,'8345bc01','outer row increment'),(0x6dac31,'3b45bc0f9fc0','signed row<height')]:
        b=bytes.fromhex(hexbytes);check(read(at,len(b))==b,label)
    # Exact dynsym, not misleading objdump nearest-symbol annotations.
    sh=struct.unpack_from('<Q',data,40)[0];size,n=struct.unpack_from('<HH',data,58)
    sections=[struct.unpack_from('<IIQQQQIIQQ',data,sh+i*size)for i in range(n)];symbols={}
    for sec in sections:
        if sec[1]!=11:continue
        strs=sections[sec[6]];table=data[strs[4]:strs[4]+strs[5]]
        for i in range(sec[5]//sec[9]):
            name,info,other,index,value,length=struct.unpack_from('<IBBHQQ',data,sec[4]+i*sec[9]);symbols[table[name:table.find(b'\0',name)].decode('ascii')]=value
    check(symbols.get('_Znam')==0x1355000 and symbols.get('_ZdaPv')==0x13543c0,'actual allocation/delete symbols only')
    check(0x6da5a6 not in symbols.values(),'no original world-setup function name invented')
    source_checks=len(passed)
    dependencies=json.loads((e/'dependency-baseline.json').read_text())['files']
    for row in dependencies:check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()==row['sha256'],'unchanged dependency '+row['path'])
    vectors=json.loads((a.output.parent/'layout-vectors.json').read_text())
    # Independent mathematical integer oracle: modulo65536 THEN signed interpretation.
    def s16(n):return (n+32768)%65536-32768
    dirs=[(0,1),(-1,1),(-1,0),(-1,-1),(0,-1),(1,-1),(1,0),(1,1)]
    for v in vectors:
        left,top,w,h,i,x,y=[v[k]for k in ['left','top','width','height','index','x','y']]
        expected=[]
        for dx,dy in dirs:
            u=s16(x+dx-left);t=s16(y+dy-top)
            expected.append(-1 if u<0 or t<0 or u>=w or t>=h else t*w+u)
        check(x==left+i%w and y==top+i//w and v['indices']==expected,'independent held-region layout vector '+str(len(passed)))
    inputs=json.loads((a.output.parent/'source-inputs.json').read_text())
    m=inputs['map100'];edit=inputs['deliberateEdit']
    check(m['constructed']==540 and m['presentMembers']==301 and m['unobservedMembers']==239,'constructed array distinct from member observations')
    check(m['sourceAllocationRequestBytes']==540*8072+8 and m['accountedManagedPayloadBytes']==540*(8072*5+8),'separate allocation and managed backing budgets on tested64bit process')
    check(edit['constructed']==4 and edit['originalWorSha256']!=edit['editedWorSha256'],'byte-backed source edit changes held array')
    actual_map_vectors=[v for v in vectors if(v['left'],v['top'],v['width'],v['height'])==(76,85,30,18)]
    check(len(actual_map_vectors)==540,'all original Map100 region vectors independently checked')
    result={'status':'PASS','checks':len(passed),'originalElfChecks':source_checks,'unchangedDependencyChecks':len(dependencies),'independentRegionVectors':len(vectors),'originalGsExecuted':False,'passed':passed}
    a.output.write_text(json.dumps(result,indent=2)+'\n');print(f'REGION_ARRAY_LAYOUT_ORIGINAL_PASS checks={len(passed)} source={source_checks} vectors={len(vectors)}')


if __name__=='__main__':main()
