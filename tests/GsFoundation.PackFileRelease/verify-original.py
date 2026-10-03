#!/usr/bin/env python3
"""Verify source closure bytes/relocations and replay a separate four-slot identity model."""
import argparse,hashlib,json,struct
from pathlib import Path


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True);p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    root=Path(__file__).resolve().parents[2];e=root/'docs/gs-foundation/packfile-release/evidence';passed=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        passed.append(label)
    b=a.elf.read_bytes();check(len(b)==26589960 and hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF')
    ph=struct.unpack_from('<Q',b,32)[0];z,n=struct.unpack_from('<HH',b,54);segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*z)for i in range(n)]
    def read(at,count):
        for t,f,o,v,pa,fs,ms,al in segments:
            if t==1 and v<=at and at+count<=v+fs:return b[o+at-v:o+at-v+count]
        raise AssertionError('unmapped witness')
    witness=json.loads((e/'elf-witness.json').read_text())
    for row in witness['ranges']+witness['tables']:
        data=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(data))==data,'original bytes '+row['label'])
    for at,target in [(0xf59b62,0x13543c0),(0xf59bd4,0xf59e02),(0xf59e50,0xbd393b),(0xf59f26,0xbd393b),
                      (0xf59ca4,0xf59dc2),(0xf59f6f,0x1355000),(0xf59f7d,0xf5964c),(0xf5965f,0xf59d3c),
                      (0xf5974f,0xf596c4),(0xf596ec,0xf59b3e),(0xf59719,0xf59ce0),(0xf5975b,0x13543c0),
                      (0x6d86c7,0x6d8722),(0x6d86e5,0x6d8722)]:
        data=read(at,5);check(data[0]==0xe8 and at+5+struct.unpack_from('<i',data,1)[0]==target,f'exact normal call {at:x}->{target:x}')
    for at,hexbytes,label in [
        (0xf59bb3,'4883c058','release calls concrete close slot58 first'),(0xf59bc1,'ffd0','close call before recycling'),
        (0xf59b52,'4885c0741c','buffer null skips delete and pointer null-store'),(0xf59b6b,'48c7402000000000','buffer pointer cleared after delete'),
        (0xf59b77,'c7400800000000','first DWORD08 reset'),(0xf59b82,'66c7400effff','second WORD0e reset'),
        (0xf59b8c,'c7401400000000','third DWORD14 reset'),(0xf59b97,'c7401800000000','fourth DWORD18 reset'),
        (0xf59dce,'c7402001000000','pool mode1 constructor'),(0xf59de8,'48c704d000000000','pool QWORD slot initialized null'),
        (0xf59df4,'837dfc030f9ec0','pool ctor exactly slots0..3'),(0xf59e12,'48837de000','put null candidate guard'),
        (0xf59e34,'4885c07527','put examines null slots only'),(0xf59e55,'488945e048837de000','put carries displaced XCHG result'),
        (0xf59e64,'837dfc030f9ec0','put four slots in ascending order'),(0xf59e79,'488b45e88b402083f801','full pool mode1 selector'),
        (0xf59eaa,'4883c070','mode1 concrete deleting destructor slot70'),(0xf59eb8,'ffd0','deleting virtual call'),
        (0xf59f0c,'4885c07425','acquire considers occupied slots only'),(0xf59f1e,'be00000000','acquire exchanges null'),
        (0xf59f2f,'48837dd0007511','acquire stops on nonnull exchanged identity'),(0xf59f3a,'837ddc030f9ec0','acquire exactly slots0..3'),
        (0xf59f53,'8b402085c07510','mode0 malloc versus nonzero constructor branch'),(0xf59f6a,'bf28000000','new object requested extent40'),
        (0xbd394f,'488702','actual64bit memory XCHG'),
        (0xf5967a,'c7400800000000','fresh08 zero'),(0xf59685,'66c7400c0000','fresh0c zero'),(0xf5968f,'c7401000000000','fresh10 zero'),
        (0xf5969a,'66c7400effff','fresh0e ffff'),(0xf596a4,'c7401400000000','fresh14 zero'),(0xf596af,'c7401800000000','fresh18 zero'),
        (0xf596ba,'48c7402000000000','fresh buffer null'),
        (0xf596de,'488d5210','destructor restores KPackFile address point'),(0xf59cf7,'488d5210488910','base destructor IFile address point store'),
        (0x6d86aa,'48c70000000000','holder starts null'),(0x6d86f2,'488910','holder assignment after release'),
        (0x6d8735,'4885c07428','holder null early branch'),(0x6d8744,'4883c060','holder virtual release slot60'),
        (0x6d8755,'ffd0','holder concrete release call'),(0x6d875b,'48c70000000000','holder cleared only after release')]:
        data=bytes.fromhex(hexbytes);check(read(at,len(data))==data,label)
    for off,target in [(0x58,0xf59b3e),(0x60,0xf59ba0),(0x68,0xf596c4),(0x70,0xf5973c)]:check(struct.unpack('<Q',read(0x1c26840+16+off,8))[0]==target,'KPackFile exact virtual slot '+hex(off))
    # Confirm the actual dynamic names and GOT relocations; nearest-symbol output is not evidence.
    sh=struct.unpack_from('<Q',b,40)[0];z,n=struct.unpack_from('<HH',b,58);sections=[struct.unpack_from('<IIQQQQIIQQ',b,sh+i*z)for i in range(n)]
    def symbol(sec,i):
        strings=sections[sec[6]];table=b[strings[4]:strings[4]+strings[5]];name,info,other,index,value,size=struct.unpack_from('<IBBHQQ',b,sec[4]+i*sec[9]);return table[name:table.find(b'\0',name)].decode('ascii'),value
    symbols={};relocs={}
    for sec in sections:
        if sec[1]==11:
            for i in range(sec[5]//sec[9]):name,value=symbol(sec,i);symbols[name]=value
        elif sec[1]==4:
            for offset in range(sec[4],sec[4]+sec[5],sec[9]):
                addr,info,add=struct.unpack_from('<QQq',b,offset)
                if info&0xffffffff in(6,7):relocs[addr]=symbol(sections[sec[6]],info>>32)[0]
    for name,value in [('_ZTV9KPackFile',0x1c26840),('_ZN9KPackFile10ms_RecycleE',0x48fe1a0),('_ZN11KRecycleBinI9KPackFileLi4EL25RECYCLEBIN_ALLOCFREE_MANA1EED1Ev',0xf59fb4),('_ZdaPv',0x13543c0),('_Znam',0x1355000)]:check(symbols.get(name)==value,'exact symbol '+name)
    for addr,name in [(0x1e8dd38,'_ZTV9KPackFile'),(0x1e8cac8,'_ZTV5IFile'),(0x1e8aaf8,'_ZN9KPackFile10ms_RecycleE')]:check(relocs.get(addr)==name,'exact GOT class/pool '+hex(addr))
    check(not any(v in {0xf59b3e,0xf59ba0,0xf59e02,0xf59edc,0xbd393b,0x6d8722}for v in symbols.values()),'method names remain recovered-address names')
    source_checks=len(passed)
    dependency_rows=[]
    for name in ['dependency-baseline.json','unchanged-member-boundary.json']:
        rows=json.loads((e/name).read_text())['files'];dependency_rows+=rows
        for row in rows:check(hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest()==row['sha256'],'unchanged source '+row['path'])
    events=json.loads((a.output.parent/'identity-trace.json').read_text());slots=[None]*4;active=set();next_identity=0
    for i,event in enumerate(events):
        if event['op']=='open':
            indices=[j for j,v in enumerate(slots)if v is not None]
            slot=indices[0]if indices else None
            expected=slots[slot]if slot is not None else next_identity
            if slot is None:next_identity+=1
            else:slots[slot]=None
            check(event['id']==expected and event['slot']==slot and expected not in active,'independent acquire step '+str(i));active.add(expected)
        else:
            check(event['id']in active,'release requires live owned identity '+str(i));active.remove(event['id'])
            free=[j for j,v in enumerate(slots)if v is None];slot=free[0]if free else None
            if slot is not None:slots[slot]=event['id']
            check(event['slot']==slot,'independent release step '+str(i))
    fixture=json.loads((a.output.parent/'source-input.json').read_text());check(fixture['memberSha256']=='53ff19c4d9e53b53772abd77a3536a19e7301f09ee50d46457ca71ab202e0495'and fixture['nativeCodeExecuted']is False,'real original member copied into NEW owned lifetime')
    result={'status':'PASS','checks':len(passed),'originalElfChecks':source_checks,'unchangedDependencyAndPendingChecks':len(dependency_rows),'independentLifecycleEvents':len(events),'nativeCodeExecuted':False,'passed':passed};a.output.write_text(json.dumps(result,indent=2)+'\n');print(f'PACKFILE_RELEASE_ORIGINAL_PASS checks={len(passed)} source={source_checks} events={len(events)}')


if __name__=='__main__':main()
