#!/usr/bin/env python3
"""Read-only original-byte/relocation checks and an independent Python integer-vector oracle."""
import argparse,hashlib,json,struct
from pathlib import Path

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True)
    p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/clock-reference/evidence';passed=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        passed.append(label)
    d=a.elf.read_bytes();check(len(d)==26589960 and hashlib.sha256(d).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','exact original ELF')
    ph=struct.unpack_from('<Q',d,32)[0];size,n=struct.unpack_from('<HH',d,54)
    segments=[struct.unpack_from('<IIQQQQQQ',d,ph+i*size)for i in range(n)]
    def read(at,n):
        for t,f,o,v,pa,fs,ms,al in segments:
            if t==1 and v<=at and at+n<=v+fs:return d[o+at-v:o+at-v+n]
        raise AssertionError('unmapped original address')
    w=json.loads((e/'elf-witness.json').read_text())
    for r in w['ranges']+w['strings']:
        b=bytes.fromhex(r['hex']);check(read(int(r['address'],16),len(b))==b,'original witness '+r['label'])
    for site,target in [(0x67b33d,0x44add8),(0x67b419,0xf6029c),(0x67b464,0xf6299e),(0x67b471,0x67b2e5),
        (0x67b4ad,0x44add8),(0x67b52f,0x44add8),(0x67b628,0x67df64),
        (0x67dfa0,0xf6297a),(0x67dfb3,0xf6295a),(0xf62972,0x44b548),(0xf62996,0x44b548),(0xf629b7,0x44b548)]:
        b=read(site,5);check(b[0]==0xe8 and site+5+struct.unpack_from('<i',b,1)[0]==target,f'call {site:x}->{target:x}')
    for at,h in [(0x67b331,'7f0a'),(0x67b370,'0f86af000000'),(0x67b37e,'0f84a1000000'),
        (0x67b58c,'0f8e9b000000'),(0x67b5cd,'f77d8c'),(0x67b61f,'7e0c'),
        (0x67b5f0,'895018'),(0x67b5fd,'895014'),(0x67df81,'895020'),(0x67df8b,'c7401400000000'),
        (0xf629d0,'69d8e8030000'),(0xf629fe,'8d0403')]:
        b=bytes.fromhex(h);check(read(at,len(b))==b,'source width/branch/write '+hex(at))
    check(0x67b338+5+struct.unpack('<i',read(0x67b339,4))[0]==0x67b43a,'normal acceptance skips CPU/history block')
    check(0x67b58c+6+struct.unpack('<i',read(0x67b58e,4))[0]==0x67b62d,'statistics-threshold skip bypasses reset too')
    check(struct.unpack('<Q',read(0xf629dc,8))[0]==0x20c49ba5e353f7cf,'signed reciprocal division magic')
    for site,target in [(0x67b428,0x26aaaf0),(0x67b431,0x26aaaf4),(0x67b55e,0x26aaae0),(0x67b567,0x26aaae4)]:
        b=read(site,6);check(b[:2]==b'\x89\x05' and site+6+struct.unpack_from('<i',b,2)[0]==target,'distinct raw history store '+hex(site))
    sh=struct.unpack_from('<Q',d,40)[0];es,n=struct.unpack_from('<HH',d,58);sections=[struct.unpack_from('<IIQQQQIIQQ',d,sh+i*es)for i in range(n)]
    def symbol(sec,index):
        strings=sections[sec[6]];table=d[strings[4]:strings[4]+strings[5]]
        name,info,other,ndx,value,size=struct.unpack_from('<IBBHQQ',d,sec[4]+index*sec[9]);return table[name:table.find(b'\0',name)].decode('ascii')
    imports={}
    for sec in sections:
        if sec[1]!=4:continue
        for off in range(sec[4],sec[4]+sec[5],sec[9]):
            offset,info,addend=struct.unpack_from('<QQq',d,off)
            if info&0xffffffff==7:imports[offset]=symbol(sections[sec[6]],info>>32)
    for plt,got,name in [(0x44add8,0x1e8e590,'clock'),(0x44b548,0x1e8e948,'gettimeofday')]:
        b=read(plt,6);check(b[:2]==b'\xff\x25' and plt+6+struct.unpack_from('<i',b,2)[0]==got and imports.get(got)==name,'original import identity '+name)
    source_checks=len(passed)
    for row in json.loads((e/'normal-default-baseline.json').read_text())['files']:
        check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()==row['sha256'],'unchanged default '+row['path'])
    def i32(x):return (x+2**31)%2**32-2**31
    def truncdiv(x,y):return (abs(x)//abs(y))*(-1 if (x<0)!=(y<0)else 1)
    vectors=json.loads((a.output.parent/'reference-vectors.json').read_text())
    for i,v in enumerate(vectors):
        if v['kind']=='timer':check(v['result']==i32((v['now']-v['start'])*1000+truncdiv(v['us'],1000)),'independent timer vector '+str(i))
        elif v['kind']=='gate':
            expr=i32((v['frame']-v['baseline'])*1000-v['fps']*v['elapsed']);delta=(v['cpu']-v['previousCpu'])%2**32
            expected=0 if expr<=0 else 3 if v['previousCpu']!=0 and delta>999999 else 2
            check(v['expression']==expr and v['disposition']==expected,'independent gate vector '+str(i))
        else:
            delta=i32(v['frame']-v['statisticsFrame']);num=i32(delta*1000);den=i32(v['elapsed']-v['statisticsElapsed']);q=None
            if delta<=179:expected=1
            elif den==0:expected=4
            elif num==-2**31 and den==-1:expected=5
            else:q=truncdiv(num,den);expected=3 if i32(v['frame']-v['baseline'])>64799 else 2
            check(v['disposition']==expected and v['quotient']==q,'independent statistics vector '+str(i))
    result=dict(status='PASS',checks=len(passed),originalElfChecks=source_checks,unchangedDefaultFiles=4,independentVectors=len(vectors),originalGsExecuted=False,passed=passed)
    a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(result,indent=2)+'\n')
    print('CLOCK_REFERENCE_ORIGINAL_PASS checks='+str(len(passed))+' source='+str(source_checks)+' vectors='+str(len(vectors)))
if __name__=='__main__':main()
