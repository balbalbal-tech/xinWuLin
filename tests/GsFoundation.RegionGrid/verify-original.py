#!/usr/bin/env python3
"""Static fixed ELF checks and independent bounded PAK/region byte validation. No native code runs."""
import argparse, hashlib, json, struct, sys
from pathlib import Path

def main():
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf',type=Path,required=True);p.add_argument('--packages',type=Path,required=True)
    p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--output',type=Path,required=True)
    a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/region-grid/evidence';checks=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        checks.append(label)
    d=a.elf.read_bytes();w=json.loads((e/'elf-witness.json').read_text())
    check(len(d)==26589960 and hashlib.sha256(d).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF identity')
    ph=struct.unpack_from('<Q',d,32)[0];size,n=struct.unpack_from('<HH',d,54)
    segments=[struct.unpack_from('<IIQQQQQQ',d,ph+i*size)for i in range(n)]
    def read(at,n):
        for t,f,o,v,pa,fs,ms,al in segments:
            if t==1 and v<=at and at+n<=v+fs:return d[o+at-v:o+at-v+n]
        raise AssertionError('unmapped witness address')
    for r in w['ranges']+w['strings']+w['registrationEntries']:
        b=bytes.fromhex(r['hex']);check(read(int(r['address'],16),len(b))==b,'original bytes: '+r['label'])
    for at,expected in [(0x1e994d0,(0x154c389,0xe35bb7)),(0x1e994e0,(0x154c396,0xe35c3d)),(0x1e9a470,(0x154d20a,0xe38e19))]:
        check(struct.unpack('<QQ',read(at,16))==expected,'original Lua name/function registration '+hex(at))
    calls=[(0x6ce166,0x6ce2e8),(0x6ce1b6,0x6ce362),(0x6ce28b,0x6ce2e8),(0x6ce2a4,0x6ce362),
           (0x6da1e2,0x6cf854),(0xe38ee9,0x6da05e),(0x6da100,0x6dd720),
           (0xe35cf9,0xf5680b),(0xe35d46,0x6d93fe),(0xe35c31,0x6d93b2),(0x6d93e2,0x6d2230),
           (0x6d9478,0x6d225a),(0x5f098c,0x6cf6ca),(0x5f0a02,0x4b223a),(0x4b2323,0x6f641c),(0x6da051,0x6cf71c)]
    for at,to in calls:
        b=read(at,5);check(b[0]==0xe8 and at+5+struct.unpack_from('<i',b,1)[0]==to,f'original rel32 call {at:x}->{to:x}')
    for at,h in [(0x6da1d4,'41b900000000'),(0x6ce303,'817ddc00080000'),(0x6ce416,'3c1f'),
                 (0x6ce42e,'83f80f'),(0x6ce45c,'48c1e305'),(0x6cf88c,'4883c25c'),
                 (0x6cf95c,'83f820'),(0x6cf95f,'7e3a'),(0x6cf96e,'7d2e'),(0x6cf97d,'7e22'),
                 (0x6cf98f,'83f81f'),(0x6cf992,'7f0e'),(0x6dd76a,'0fbf55fc')]:
        b=bytes.fromhex(h);check(read(at,len(b))==b,'decisive mode/bound/width '+hex(at))
    static_count=len(checks)

    # Import only the already published, source-reviewed Python container reader.
    pak_script=a.foundation_repo/'docs/gs-foundation/pak/gs_pak.py'
    check(hashlib.sha256(pak_script.read_bytes()).hexdigest()=='56ffb28fcc285402518cc9c696f62b8746bfd1085ee699efd34e21faf2c8eca3','published Python PAK reader identity')
    sys.path.insert(0,str(pak_script.parent));from gs_pak import PakArchive,filename_hash
    raw=(a.packages/'maps_s.pak').read_bytes()
    check(hashlib.sha256(raw).hexdigest()=='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585','fixed maps package identity')
    pak=PakArchive(raw)
    by_xy={(r['X'],r['Y']):r for r in json.loads((e/'quanzhou-grid-members.json').read_text())}
    check(len(by_xy)==301,'301 unique frozen member observations')
    agg=hashlib.sha256();present=absent=run_total=trap_cells=0;raw_values={};trap_values={}
    for y in range(85,103):
        for x in range(76,106):
            path=bytes.fromhex('5c6d6170735cbdadc4cfc7f85cc8aad6dd')+f'\\v_{y:03d}\\{x:03d}_Region_S.dat'.encode('ascii')
            file_id=filename_hash(path);entry=pak.by_id.get(file_id)
            if entry is None:
                absent+=1;check((x,y)not in by_xy,f'absent member {x},{y} is not supplied state');continue
            present+=1;b=pak.extract(entry);count=struct.unpack_from('<I',b)[0];base=4+8*count
            check(count==6 and base<=len(b),f'actual six-section header {x},{y}')
            parts=[]
            for i in range(2):
                off,size=struct.unpack_from('<II',b,4+8*i)
                check(off+size<=len(b)-base,f'section bounds {x},{y}/{i}')
                parts.append(b[base+off:base+off+size])
            first,second=parts;check(len(first)==2048,f'exact first grid {x},{y}')
            trap=[0]*512
            if second:
                n,h4,h8=struct.unpack_from('<III',second);check(len(second)==12+8*n,f'run length equation {x},{y}');run_total+=n
                for j in range(n):
                    sx,yy,ln,opaque,value=struct.unpack_from('<BBBBI',second,12+8*j)
                    check(yy<=31 and sx+ln-1<=15,f'actual run bounded {x},{y}/{j}')
                    for xx in range(sx,sx+ln):trap[xx*32+yy]=value
            expanded=struct.pack('<512I',*trap);record=by_xy[(x,y)]
            expected=dict(X=x,Y=y,pathHex=path.hex().upper(),fileId=f'{file_id:08x}',bytes=len(b),sha256=hashlib.sha256(b).hexdigest(),
                section0Bytes=len(first),section0Sha256=hashlib.sha256(first).hexdigest(),section1Bytes=len(second),section1Sha256=hashlib.sha256(second).hexdigest(),trapGridSha256=hashlib.sha256(expanded).hexdigest())
            check(record==expected,f'independent original member and both grid digests {x},{y}')
            agg.update(struct.pack('<III',x,y,file_id));agg.update(first);agg.update(expanded)
            for v in struct.unpack('<512I',first):raw_values[f'{v:08x}']=raw_values.get(f'{v:08x}',0)+1
            for v in trap:
                if v:trap_cells+=1;trap_values[f'{v:08x}']=trap_values.get(f'{v:08x}',0)+1
    summary=json.loads((e/'acceptance-summary.json').read_text())
    check((present,absent,run_total,trap_cells)==(301,239,20,40),'independent full map count summary')
    check(agg.hexdigest()==summary['aggregateSha256']=='5db71189e4c9af302acaf04416b9945414b6f4f297c25be55a9bab088d1f2b64','independent all-grid digest')
    check(raw_values==summary['rawBarrierValues'] and trap_values==summary['trapIdCellCounts'],'independent exact grid value distributions')
    output=dict(status='PASS',checks=len(checks),staticChecks=static_count,fixtureChecks=len(checks)-static_count,present=present,absent=absent,
        aggregateSha256=agg.hexdigest(),originalGsExecuted=False,worlddbRead=False)
    a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(output,indent=2)+'\n')
    print('REGION_GRID_ORIGINAL_PASS '+json.dumps(output,separators=(',',':')))
if __name__=='__main__':main()
