#!/usr/bin/env python3
"""Independent original-package oracle for the read-only world-map query fixture; never runs original GS."""
import argparse,hashlib,json,struct,sys
from pathlib import Path

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--packages',type=Path,required=True)
    p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/world-map/evidence';n=0
    def check(condition,why):
        nonlocal n
        n+=1
        if not condition:raise AssertionError(why)
    contract=json.loads((e/'dependency-contract.json').read_text())
    for row in contract['files']:
        b=(a.foundation_repo/row['path']).read_bytes();check(len(b)==row['bytes'] and hashlib.sha256(b).hexdigest()==row['sha256'],'published dependency '+row['path'])
    sys.path.insert(0,str(a.foundation_repo/'docs/gs-foundation/pak'));from gs_pak import PakArchive,filename_hash
    packages=[]
    for name,sha in [('settings_s.pak','3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0'),('maps_s.pak','97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585')]:
        b=(a.packages/name).read_bytes();check(hashlib.sha256(b).hexdigest()==sha,'original package '+name);packages.append(PakArchive(b))
    settings,maps=packages;check(not(set(settings.by_id)&set(maps.by_id)),'no ID shadowing between supplied successful packages')
    output_dir=a.output.parent;actual=json.loads((output_dir/'tests.json').read_text());origins=json.loads((output_dir/'region-origins.json').read_text())
    byxy={(r['X'],r['Y']):r for r in origins};check(len(byxy)==len(origins)==301,'all selected-source origin records unique')
    original_rows=json.loads((a.foundation_repo/'docs/gs-foundation/region-grid/evidence/quanzhou-grid-members.json').read_text())
    check({(r['X'],r['Y'])for r in original_rows}==set(byxy),'same exact original member set as RegionGrid proof')
    digest=hashlib.sha256();found=absent=points=0;counts={};grid_by_xy={}
    for ry in range(85,103):
        for rx in range(76,106):
            path=bytes.fromhex('5c6d6170735cbdadc4cfc7f85cc8aad6dd')+f'\\v_{ry:03d}\\{rx:03d}_Region_S.dat'.encode('ascii');fid=filename_hash(path)
            entry=maps.by_id.get(fid)
            if entry is None:absent+=1;check((rx,ry)not in byxy,'absent remains unobserved');continue
            found+=1;b=maps.extract(entry);count=struct.unpack_from('<I',b)[0];base=4+count*8
            def section(i):
                off,size=struct.unpack_from('<II',b,4+i*8);check(off+size<=len(b)-base,'bounded original section');return b[base+off:base+off+size]
            first,second=section(0),section(1);check(len(first)==2048,'original grid size');barriers=struct.unpack('<512I',first);traps=[0]*512
            if second:
                run_count=struct.unpack_from('<I',second)[0];check(len(second)==12+run_count*8,'exact original run section')
                for i in range(run_count):
                    x,y,length,raw3,value=struct.unpack_from('<BBBBI',second,12+i*8);check(y<32 and x+length-1<=15,'source run bounds')
                    for xx in range(x,x+length):traps[xx*32+y]=value
            expected={'X':rx,'Y':ry,'pathHex':path.hex().upper(),'fileId':f'{fid:08x}','sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b),
                'Origin':{'Kind':1,'SourceId':'maps_s.pak','RequestedPathHex':path.hex().upper(),'OpenedPathHex':path.replace(b'\\',b'/').hex().upper(),
                    'UsedAsciiLowercaseRetry':False,'MountIndex':1,'ConfigurationKey':3,'PackageFileId':fid}}
            check(byxy[(rx,ry)]==expected,'exact source metadata and bytes '+str((rx,ry)));grid_by_xy[(rx,ry)]=(barriers,traps)
            for x in range(16):
                for y in range(32):
                    raw=barriers[x*32+y];code=raw&15;shape=(raw>>4)&15;trap=traps[x*32+y]
                    for off in (0,16,31):
                        keep=({2:off+off<=32,3:off>=off,4:off<=off,5:off+off>=32}).get(shape,True)
                        result=code if keep else 0;gx=rx*512+x*32+off;gy=ry*1024+y*32+off
                        digest.update(struct.pack('<IIIII',fid,gx,gy,result,trap));points+=1;counts[str(result)]=counts.get(str(result),0)+1
    check((found,absent,points)==(301,239,462336),'independent original coverage')
    check(digest.hexdigest()==actual['aggregateSha256']=='2862d1f309f97845c136d02da1ecb1814ae46c05b2b4e6470bf5e8cc4d3060a0','all 462336 point results independent digest')
    check(counts==actual['barrierReturnCounts'],'all source static return counts')
    for proof in actual['actualTriangleProof']:
        for name in ['edge','beyond']:
            q=proof[name];gx,gy=q['GsX'],q['GsY'];rx,ry=gx//512,gy//1024;cx,cy=(gx%512)//32,(gy%1024)//32;raw=grid_by_xy[(rx,ry)][0][cx*32+cy]
            check(raw==proof['rawCell'] and ((raw>>4)&15)==2,'actual original triangle raw value')
            check(q['StaticBarrier']['Value']==((raw&15)if(gx%32+gy%32<=32)else 0),'actual original triangle strict boundary')
    check(len(actual['actualTriangleProof'])==1,'one real source triangle proof')
    check(actual['cache']['Entries']==540 and actual['cache']['OwnedGridBytes']==301*4096 and actual['cache']['SourceReadAttempts']==540,'bounded source instance cache metrics')
    result={'status':'PASS','checks':n,'present':found,'unobserved':absent,'points':points,'aggregateSha256':digest.hexdigest(),'originalGsExecuted':False,'worlddbRead':False}
    a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(result,indent=2)+'\n');print('WORLD_MAP_ORIGINAL_PASS '+json.dumps(result,separators=(',',':')))
if __name__=='__main__':main()
