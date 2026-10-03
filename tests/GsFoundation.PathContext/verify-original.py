#!/usr/bin/env python3
"""Static original-byte/import checks plus an independent recursive full-buffer byte oracle."""
import argparse
import hashlib
import json
import struct
from pathlib import Path


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True)
    p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/path-context/evidence';passed=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        passed.append(label)
    d=a.elf.read_bytes();check(len(d)==26589960 and hashlib.sha256(d).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','exact original ELF')
    ph=struct.unpack_from('<Q',d,32)[0];z,n=struct.unpack_from('<HH',d,54);segments=[struct.unpack_from('<IIQQQQQQ',d,ph+i*z)for i in range(n)]
    def read(at,n):
        for t,f,o,v,pa,fs,ms,align in segments:
            if t==1 and v<=at and at+n<=v+fs:return d[o+at-v:o+at-v+n]
        raise AssertionError('unmapped original address')
    witness=json.loads((e/'elf-witness.json').read_text())
    for row in witness['ranges']+witness['strings']:
        b=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(b))==b,'original witness '+row['label'])
    for site,target in [(0xf55d04,0x44b4e8),(0xf55d84,0x44b028),(0xf55dad,0xf55cd4),
                        (0xf55df7,0x44b4e8),(0xf55e41,0x44b028),(0xf55e6a,0xf55dc7),
                        (0xf55e9f,0xf55cd4),(0xf55eaf,0xf55dc7),(0xf55fd7,0x44b3e8),
                        (0xf55fec,0x44b3e8),(0xf55ff8,0x44b3d8),(0xf5606a,0xf55e84),
                        (0xf56126,0x44b3e8),(0xf56154,0x44b3e8),(0xf56167,0x44b908),
                        (0xf5617f,0x44b3e8),(0xf561a8,0x44b908),(0xf561bb,0x44b908),
                        (0xf561fb,0x44b908),(0xf56210,0x44b908),(0xf562ca,0x44b3e8),
                        (0xf562df,0x44b3e8),(0xf562f2,0x44b908),(0xf562fe,0x44b3d8),
                        (0xf56315,0xf55e84),(0xf56321,0xf64d1c),(0xf5e8ae,0xf56292),
                        (0xf5e8bd,0xf5680b),(0xf5e8db,0xf5e7de),(0xf8101e,0xf560df),(0x6daa19,0xf55fa3)]:
        b=read(site,5);check(b[0]==0xe8 and site+5+struct.unpack_from('<i',b,1)[0]==target,f'direct call{site:x}->{target:x}')
    for at,target in [(0xf55fd0,0x1e9cc40),(0xf55fe5,0x1e9cc40),(0xf56063,0x1e9cc40),
                      (0xf5614a,0x1e9cb20),(0xf56175,0x1e9cb20),(0xf561b1,0x1e9cc40),(0xf562d5,0x1e9cc40)]:
        b=read(at,7);check(b[:2]==b'\x48\x8d'and at+7+struct.unpack_from('<i',b,3)[0]==target,f'explicit root/prefix reference{at:x}')
    for at,b,label in [(0xf55d1c,'4883c003','parent memmove source starts at trailing slash'),
                      (0xf55d26,'48836de001','parent backwards byte scan'),(0xf55d49,'0f97c0','unsigned pointer lower bound'),
                      (0xf55d6f,'4883c001','parent memmove count includes extra1'),
                      (0xf55e0b,'4883c002','dot memmove skips slash dot'),(0xf55e2c,'4883c001','dot memmove count extra1'),
                      (0xf55ffd,'8945fc','strlen narrowed32'),(0xf56043,'c604022f','append slash'),
                      (0xf56057,'c6040200','append terminator'),(0xf5605e,'83c001','original strlen plus1 parameter'),
                      (0xf5609a,'c604022f','backslash replacement only after reductions'),
                      (0xf560f3,'4883c0010fb600','loose reads byte1 before string guard'),
                      (0xf560fa,'3c3a','colon classification'),(0xf56105,'3c5c','double-backslash first byte'),
                      (0xf56114,'3c5c','double-backslash second byte'),(0xf561c7,'3c2e','relative leading dot branch'),
                      (0xf561ed,'488d5002','relative dot separator skip2'),
                      (0xf64d3c,'3c407e1d','ASCII signed lower comparison'),(0xf64d47,'3c5a7f12','ASCII signed upper comparison'),
                      (0xf5e88f,'c685f0feffff2f','PAK hash input leading slash')]:
        expected=bytes.fromhex(b);check(read(at,len(expected))==expected,label)
    sh=struct.unpack_from('<Q',d,40)[0];z,n=struct.unpack_from('<HH',d,58);sections=[struct.unpack_from('<IIQQQQIIQQ',d,sh+i*z)for i in range(n)]
    def sym(sec,i):
        strs=sections[sec[6]];table=d[strs[4]:strs[4]+strs[5]];name,info,other,ndx,value,size=struct.unpack_from('<IBBHQQ',d,sec[4]+i*sec[9]);return table[name:table.find(b'\0',name)].decode('ascii'),value
    imports={};symbols={}
    for sec in sections:
        if sec[1]==11:
            for i in range(sec[5]//sec[9]):name,value=sym(sec,i);symbols[name]=value
        elif sec[1]==4:
            for offset in range(sec[4],sec[4]+sec[5],sec[9]):
                at,info,addend=struct.unpack_from('<QQq',d,offset)
                if info&0xffffffff==7:imports[at]=sym(sections[sec[6]],info>>32)[0]
    for plt,name in [(0x44b4e8,'strstr'),(0x44b028,'memmove'),(0x44b3e8,'strcpy'),(0x44b3d8,'strlen'),(0x44b908,'strcat')]:
        b=read(plt,6);got=plt+6+struct.unpack_from('<i',b,2)[0];check(b[:2]==b'\xff\x25'and imports.get(got)==name,'original import '+name)
    check(not any(v in {0xf55fa3,0xf55cd4,0xf55dc7,0xf55e84,0xf560df,0xf56292}for v in symbols.values()),'no exact exported names claimed')
    source_count=len(passed)
    for row in json.loads((e/'dependency-baseline.json').read_text())['files']:
        check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()==row['sha256'],'unchanged path/hash dependency '+row['path'])

    # Separate recursive semantic oracle. Preserves the whole observed destination, including
    # the one byte beyond NUL copied by source memmove. Does not load or execute native code.
    def cstr(b,start=0):return bytes(b[start:b.index(0,start)])
    def put(b,start,payload):
        end=start+len(payload)+1
        assert 0<=start and end<=len(b)
        b[start:end]=payload+b'\0'
    def append(b,start,payload):put(b,b.index(0,start),payload)
    def parent(b,start,n):
        found=cstr(b,start).find(b'/../')
        if found<0:return n
        found+=start;source=found+3;dest=found
        while dest>start:
            dest-=1
            if b[dest]in(47,92):break
        count=n-(source-start)+1;assert count>=0 and source+count<=len(b)
        b[dest:dest+count]=bytes(b[source:source+count])
        return parent(b,start,n-(source-dest))
    def dots(b,start,n):
        found=cstr(b,start).find(b'/./')
        if found<0:return n
        found+=start;source=found+2;count=n-(source-start)+1;assert count>=0 and source+count<=len(b)
        b[found:found+count]=bytes(b[source:source+count])
        return dots(b,start,n-2)
    def reduce(b,start,n):return dots(b,start,parent(b,start,n))
    def package(b,start,text,prefix):
        if text and text[0]in(47,92):put(b,start,text[1:])
        else:put(b,start,cstr(prefix)+text)
        reduce(b,start,len(cstr(b,start))+1)
        for i in range(start,b.index(0,start)):
            if 65<=b[i]<=90:b[i]+=32
    vectors=json.loads((a.output.parent/'path-vectors.json').read_text())
    for i,v in enumerate(vectors):
        root=bytearray.fromhex(v['root']);prefix=bytearray.fromhex(v['prefix']);inp=bytearray.fromhex(v['input']);text=cstr(inp)
        kind=v['kind'];out=prefix.copy()if kind=='set'else bytearray.fromhex(v['prior'])
        if kind=='set':
            if text and text[0]in(47,92):text=text[1:]
            put(out,0,text);length=len(text)
            if length and text[-1]not in(47,92):put(out,length,b'/')
            reduce(out,0,length+1)
            for j in range(out.index(0)):
                if out[j]==92:out[j]=47
        elif kind=='loose':
            assert len(inp)>=2
            if inp[1]==58 or inp[0]==92 and inp[1]==92:put(out,0,text)
            elif inp[0]in(47,92):put(out,0,cstr(root)+text)
            else:
                base=cstr(root)+(b''if prefix[0]in(47,92)else b'/')+cstr(prefix)
                if inp[0]==46 and inp[1]in(47,92):text=text[2:]
                put(out,0,base+text)
        elif kind=='relative':package(out,0,text,prefix)
        elif not text:out=bytearray()
        else:out[0]=47;package(out,1,text,prefix)
        check(bytes(out)==bytes.fromhex(v['output']),'independent full-buffer vector '+str(i)+' '+kind)
    result=dict(status='PASS',checks=len(passed),originalElfChecks=source_count,unchangedDependencyChecks=4,independentFullBufferVectors=len(vectors),originalGsExecuted=False,passed=passed)
    a.output.write_text(json.dumps(result,indent=2)+'\n');print(f'PATH_CONTEXT_ORIGINAL_PASS checks={len(passed)} source={source_count} vectors={len(vectors)}')


if __name__=='__main__':main()
