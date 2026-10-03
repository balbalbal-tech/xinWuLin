#!/usr/bin/env python3
"""Static original-byte/order witnesses, additive-preservation proof and independent PAK/member audit."""
import argparse,hashlib,json,struct,sys
from pathlib import Path


def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path,required=True);p.add_argument('--foundation-repo',type=Path,required=True);p.add_argument('--pak-inputs',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
    repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/region-member-loading/evidence';passed=[]
    def check(ok,label):
        if not ok:raise AssertionError(label)
        passed.append(label)
    data=a.elf.read_bytes();check(len(data)==26589960 and hashlib.sha256(data).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed source ELF')
    ph=struct.unpack_from('<Q',data,32)[0];z,n=struct.unpack_from('<HH',data,54);segments=[struct.unpack_from('<IIQQQQQQ',data,ph+i*z)for i in range(n)]
    def read(at,length):
        for t,f,o,v,pa,fs,ms,al in segments:
            if t==1 and v<=at and at+length<=v+fs:return data[o+at-v:o+at-v+length]
        raise AssertionError('unmapped witness')
    w=json.loads((e/'elf-witness.json').read_text())
    for row in w['ranges']+w['strings']+w['fileVtables']:
        b=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(b))==b,'source bytes '+row['label'])
    for at,target in [(0x6cdf72,0x6d869e),(0x6cdf81,0xf560be),(0xf560d8,0x44b3e8),(0x6cdfa9,0x44bfb8),(0x6cdfd8,0x44bfb8),
                      (0x6cdff1,0xf55a87),(0x6ce003,0x6d86ce),(0x6ce166,0x6ce2e8),(0x6ce1b6,0x6ce362),
                      (0x6ce20d,0x6ce4aa),(0x6ce264,0x6ce670),(0x6ce69c,0x7b2f70),(0x6ce270,0x6d8722),
                      (0x6ce28b,0x6ce2e8),(0x6ce2a4,0x6ce362),(0x6ce2b5,0x6d86b4),(0x6d86c7,0x6d8722),
                      (0x6d86e5,0x6d8722),(0x6ce5b0,0x6f654c),(0x6ce5fc,0x4ce256),(0x6ce626,0x4ca85e),(0x6ce647,0x5a9398)]:
        b=read(at,5);check(b[0]==0xe8 and at+5+struct.unpack_from('<i',b,1)[0]==target,f'call {at:x}->{target:x}')
    for at,hexbytes,label in [
        (0x6cdf86,'8b8decfeffff','Y parameter used in directory format'),(0x6cdfae,'8b8df0feffff','X parameter used in filename format'),
        (0x6cdfe4,'ba00000000be00000000','ordinary open mode0 flags0'),
        (0x6ce038,'83f8330f96c0','unsigned whole length<=51'),(0x6ce049,'480570010000','short member only Barrier address'),
        (0x6ce089,'8b45dc83f8067655','directory count<=6 branch'),(0x6ce0a7,'ba30000000','six directory pairs only'),
        (0x6ce0cd,'81c2faffff1fc1e203','extra directory relative skip modulo32'),
        (0x6ce109,'8b45dc89c04801c04883c001c1e002','header byte base low32 count*8+4'),
        (0x6ce131,'8b55a00355ec','section0 relative offset'),(0x6ce181,'8b55a80355ec','section1 relative offset'),
        (0x6ce1d1,'8b55b00355ec','section2 relative offset'),(0x6ce228,'8b55b80355ec','section3 relative offset'),
        (0x6ce2a9,'bb01000000','outer return1 distinct from helper returns'),(0x6ce2ba,'89d8','outer return after holder destructor'),
        (0x6ce2fc,'48837de000','Barrier null stream test'),(0x6ce303,'817ddc00080000','Barrier exact2048 guard'),
        (0x6ce328,'b800000000','Barrier clear return0'),(0x6ce355,'b801000000','Barrier observed read return1'),
        (0x6ce37a,'480570090000','MapTrap initial clear field'),(0x6ce392,'48837db000','MapTrap null tested after clear'),
        (0x6ce399,'837dac0b770a','MapTrap unsigned size>11'),(0x6ce39f,'b800000000','MapTrap early return0'),
        (0x6ce3c8,'8b45d089c048c1e003488d500c','MapTrap64bit unsigned count*8+12'),
        (0x6ce3dd,'b800000000','MapTrap size mismatch return0'),(0x6ce49e,'b801000000','MapTrap full branch return1'),
        (0x6ce4da,'83bde4feffff0b770a','NPC unsigned size>11'),(0x6ce4e3,'b800000000','NPC short return0'),
        (0x6ce650,'8b45d03b45ec0f9fc0','NPC count signed greater'),(0x6ce661,'b801000000','NPC empty/full branch return1'),
        (0x7b2fa0,'83bd64feffff0b770a','object unsigned size>11'),(0x7b2fa9,'b800000000','object short return0'),
        (0x7b331a,'8b45d03b45ec0f97c0','object count unsigned above'),(0x7b332b,'b801000000','object empty/full branch return1'),
        (0x6d86aa,'48c70000000000','file holder initializes null'),(0x6d86f2,'488910','observed open assigned after old-null release'),
        (0x6d8735,'4885c07428','null holder skips release'),(0x6d8744,'4883c060','positive stream virtual+60 required'),
        (0x6d8755,'ffd0','positive release indirect call'),(0x6d875b,'48c70000000000','clear holder only after release')]:
        b=bytes.fromhex(hexbytes);check(read(at,len(b))==b,label)
    for address,expected in [(0x13ce147,b'\\%sv_%03d\0'),(0x13ce151,b'Region_S.dat\0'),(0x13ce15e,b'%s\\%03d_%s\0')]:check(read(address,len(expected))==expected,'exact format string '+hex(address))
    for table,slots in [(0x1c26840,[0xf597e6,0xf59a6e,0xf59b2c,0xf59ba0]),(0x1c2c600,[0xf8129c,0xf8145e,0xf814f4,0xf815a2])]:
        for off,target in zip([0,0x18,0x28,0x60],slots):check(struct.unpack('<Q',read(table+16+off,8))[0]==target,f'concrete vtable {table:x}+{off:x}')
    source_checks=len(passed)
    changes={r['path']:r for r in json.loads((e/'changed-file-baseline.json').read_text())['files']}
    dependencies=json.loads((e/'dependency-baseline.json').read_text())['files']
    for row in dependencies:
        digest=hashlib.sha256((a.foundation_repo/row['path']).read_bytes()).hexdigest();allowed={row['sha256']}
        if row['path']in changes:allowed.add(changes[row['path']]['afterSha256'])
        check(digest in allowed,'dependency baseline '+row['path'])
    for rel,row in changes.items():check(hashlib.sha256((repo/rel).read_bytes()).hexdigest()==row['afterSha256'],'explicit additive after hash '+rel)
    rel='server/GS/RegionConstruction/Recovered_RegionConstruction.cs';text=(repo/rel).read_text()
    start=text.index('// BEGIN region-member-loading additive source operations');end=text.index('// END region-member-loading exception',start)+len('// END region-member-loading exception\n\n');text=text[:start]+text[end:]
    start=text.index('    // BEGIN region-member-loading additive source operations');end=text.index('    // END region-member-loading additive source operations',start)+len('    // END region-member-loading additive source operations\n\n');text=text[:start]+text[end:]
    text=text.replace('NeighborIndexAssignmentWrite, MemberLoaderWrite','NeighborIndexAssignmentWrite')
    check(hashlib.sha256(text.encode()).hexdigest()==changes[rel]['beforeSha256'],'removing only declared new methods/exception/enum reproduces whole prior source')
    rel='docs/gs-foundation/region-construction/README.md';text=(repo/rel).read_text().split('\n## Additive observed member-plane operations')[0]
    check(hashlib.sha256(text.encode()).hexdigest()==changes[rel]['beforeSha256'],'README append preserves previous bytes')
    revision_checks=4
    sys.path.insert(0,str(a.foundation_repo/'docs/gs-foundation/pak'))
    from gs_pak import PakArchive,filename_hash
    b=(a.pak_inputs/'maps_s.pak').read_bytes();check(hashlib.sha256(b).hexdigest()=='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585','actual PAK input')
    pak=PakArchive(b);report=json.loads((a.output.parent/'map100-members.json').read_text());rows=report['members'];check(len(rows)==301,'all original301 observed member results')
    absent=0;expected_keys=set()
    for y in range(85,103):
        for x in range(76,106):
            path=b'\\maps\\'+bytes.fromhex('bdadc4cfc7f85cc8aad6dd')+f'\\v_{y:03}\\{x:03}_Region_S.dat'.encode()
            if filename_hash(path)in pak.by_id:expected_keys.add((x,y))
            else:absent+=1
    check({(r['x'],r['y'])for r in rows}==expected_keys and absent==239,'exact supplied membership observation set')
    npc=release=0
    for row in rows:
        path=bytes.fromhex(row['pathHex']);canonical=bytes.fromhex(row['descriptorPathHex']);check(path.replace(b'/',b'\\')==canonical and filename_hash(path)==filename_hash(canonical),'source path/canonical relation '+row['fileId'])
        entry=pak.by_id[filename_hash(path)];data=pak.extract(entry);check(hashlib.sha256(data).hexdigest()==row['memberSha256'] and entry.file_id==int(row['fileId'],16),'member original hash '+row['fileId'])
        n=struct.unpack_from('<I',data)[0];base=4+8*n;sections=[]
        for i in range(4):off,size=struct.unpack_from('<II',data,4+8*i);sections.append(data[base+off:base+off+size])
        barrier,trap,npcs,objects=sections;check(hashlib.sha256(barrier).hexdigest()==row['barrierSha256'],'barrier hash '+row['fileId'])
        out=[0]*512
        if len(trap)>=12:
            count=struct.unpack_from('<I',trap)[0]
            if 12+8*count==len(trap):
                for i in range(count):
                    x,y,length,raw,identifier=struct.unpack_from('<BBBBI',trap,12+8*i)
                    if y<=31 and x+length-1<=15:
                        for dx in range(length):out[(x+dx)*32+y]=identifier
        check(hashlib.sha256(struct.pack('<512I',*out)).hexdigest()==row['trapWordsSha256'],'independent MapTrap state '+row['fileId'])
        count=struct.unpack_from('<i',npcs)[0]if len(npcs)>=12 else 0
        if count>0:npc+=1;expected='PendingNpcRecordAt6ce51e'
        else:
            check(len(objects)<=11 or struct.unpack_from('<I',objects)[0]==0,'original empty object branch '+row['fileId']);release+=1;expected='PendingFileReleaseAt6ce270'
        check(row['stop']==expected and row['pendingNpcCount']==(count if count>0 else None),'first unclosed source boundary '+row['fileId'])
    check((npc,release,report['absent'])==(36,265,239),'source result distribution not outer completion')
    edit=report['sourceEdit'];original=pak.extract(pak.by_id[filename_hash(bytes.fromhex(edit['pathHex']))]);edited=bytearray(original);struct.pack_into('<I',edited,edit['byteOffset'],0x12345678)
    check(hashlib.sha256(original).hexdigest()==edit['originalSha256'] and hashlib.sha256(edited).hexdigest()==edit['editedSha256'] and edit['barrierWord0']==0x12345678 and edit['kind']=='LooseMemory','deliberate original-byte edit and separate loose origin')
    result={'status':'PASS','checks':len(passed),'originalElfChecks':source_checks,'dependencyChecks':len(dependencies),'additivePreservationChecks':revision_checks,'originalMembersCompared':301,'originalGsExecuted':False,'passed':passed}
    a.output.write_text(json.dumps(result,indent=2)+'\n');print(f'REGION_MEMBER_LOADING_ORIGINAL_PASS checks={len(passed)} source={source_checks} members=301')


if __name__=='__main__':main()
