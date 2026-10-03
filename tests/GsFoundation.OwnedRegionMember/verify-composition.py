#!/usr/bin/env python3
"""Independent byte/data checks for the NEW composition; never executes native code."""
from pathlib import Path
import argparse, hashlib, importlib.util, json, struct, sys

p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--pak-inputs',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args()
repo=Path(__file__).resolve().parents[2];base=Path(a.foundation_repo);out=Path(a.output_dir);checks=0

def check(value,label):
    global checks
    checks+=1
    if not value:raise AssertionError(label)
def sha(b):return hashlib.sha256(b).hexdigest()
def u32(b,p=0):return struct.unpack_from('<I',b,p)[0]

baseline=json.loads((repo/'docs/gs-foundation/owned-region-member/evidence/dependency-baseline.json').read_text())
for row in baseline['files']:check(sha((base/row['path']).read_bytes())==row['sha256'],'unchanged dependency '+row['path'])
elf=Path(a.elf).read_bytes();check(sha(elf)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF')
phoff=struct.unpack_from('<Q',elf,32)[0];entsize,num=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(num):
    kind,flags,offset,vaddr,paddr,size,memsize,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*entsize)
    if kind==1:segments.append((vaddr,offset,size))
def original(address,size):
    for vaddr,offset,extent in segments:
        if vaddr<=address and address-vaddr+size<=extent:return elf[offset+address-vaddr:offset+address-vaddr+size]
    raise AssertionError('unmapped original range')
elf_checks=0
for name in ['region-member-loading','packfile-release']:
    witness=json.loads((base/f'docs/gs-foundation/{name}/evidence/elf-witness.json').read_text())
    for key in ['ranges','strings','fileVtables','tables']:
        for row in witness.get(key,[]):
            b=bytes.fromhex(row['hex']);check(original(int(row['address'],16),len(b))==b,'original range '+row['label']);elf_checks+=1
# Production has a separately named NEW adapter; no source member is edited to manufacture return1.
source=(repo/'server/GS/OwnedRegionMember/New_OwnedRegionMember.cs').read_text()
check('OriginalOuterReturn =' not in source and 'OriginalOuterReturn,' in source,'no fabricated original return assignment')
check('System.IO' not in source and 'File.' not in source and 'DllImport' not in source,'no host/native bridge')
check('Action<' not in source and 'Func<' not in source,'no arbitrary callback substitute')
check('holder.Recovered_ReleaseAt6d8722(explicitPool)' in source,'actual concrete holder release')
check('loader = null; holder = null; lease = null; region = null;' in source,'private strong references ended')
check('3L * size' in source and '2L * size' in source,'dual steady and transient peak accounted')

spec=importlib.util.spec_from_file_location('original_pak',base/'docs/gs-foundation/pak/gs_pak.py');mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
packed=(Path(a.pak_inputs)/'maps_s.pak').read_bytes();check(sha(packed)=='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585','fixed package SHA');pak=mod.PakArchive(packed)
report=json.loads((out/'map100-owned-members.json').read_text());old=json.loads((base/'docs/gs-foundation/region-member-loading/evidence/map100-members.json').read_text());old_by_xy={(r['x'],r['y']):r for r in old['members']}
check(len(report['members'])==301,'301 report rows');check(report['absent']==239 and report['adapted']==265 and report['pendingNpc']==36,'distribution');check(report['finalActiveSessions']==0 and report['finalOwnedInputBytes']==0 and report['explicitCancelled']==36,'explicit end ownership after pending checks')
seen=set();pending=adapted=0
for row in report['members']:
    xy=(row['x'],row['y']);check(xy not in seen,'unique coordinates');seen.add(xy)
    raw_path=bytes.fromhex(row['pathHex']);entry=pak.lookup(raw_path);b=pak.extract(entry);check(row['memberSha256']==sha(b) and row['fileId']==f'{entry.file_id:08x}','actual package member identity')
    h=4+8*u32(b);sections=[]
    for i in range(4):offset,length=struct.unpack_from('<II',b,4+8*i);sections.append(b[h+offset:h+offset+length]);check(len(sections[-1])==length,'observed actual section bounds')
    check(len(sections[0])==2048,'source original exact barrier size');check(row['barrierSha256']==sha(sections[0]),'all barrier bytes independently match')
    trap=[0]*512;t=sections[1]
    if len(t)>11 and 12+8*u32(t)==len(t):
        for i in range(u32(t)):
            x,y,n,ignored,script=struct.unpack_from('<BBBBI',t,12+8*i)
            if y<=31 and x+n-1<=15:
                for xx in range(x,x+n):trap[xx*32+y]=script
    check(row['trapWordsSha256']==sha(struct.pack('<512I',*trap)),'independent run decoder all trap words')
    npc=sections[2];count=struct.unpack_from('<i',npc)[0] if len(npc)>11 else 0
    if count>0:
        pending+=1;check(row['state']=='PendingNpcRecord' and row['sourcePhase']=='PendingNpcRecordAt6ce51e' and row['pendingNpcCount']==count,'true nonempty callback retains source stop');check(row['leaseBytes']==len(b) and row['observationBytes']==len(b),'both owned layers retained');check(row['nativeCodeExecuted'] is None,'no premature receipt')
    else:
        adapted+=1;check(row['state']=='ManagedAdaptedCompletion' and row['sourcePhase']=='PendingFileReleaseAt6ce270','NEW completion leaves old source boundary');check(row['leaseBytes']==0 and row['observationBytes']==0,'both ownership layers ended');check(row['nativeCodeExecuted'] is False,'explicit managed receipt')
    check(row['originalOuterReturn'] is None,'positive original return stays unknown')
    prior=old_by_xy[xy];check(prior['memberSha256']==row['memberSha256'] and prior['barrierSha256']==row['barrierSha256'] and prior['trapWordsSha256']==row['trapWordsSha256'],'unchanged source prefix evidence')
check((pending,adapted)==(36,265),'independent source counts')
edit=report['editResult'];row=next(r for r in report['members'] if(r['x'],r['y'])==(edit['x'],edit['y']));b=bytearray(pak.extract(pak.lookup(bytes.fromhex(row['pathHex']))));check(sha(b)==edit['originalSha256'],'edit original source');struct.pack_into('<I',b,edit['byteOffset'],0x12345678);check(sha(b)==edit['editedSha256'] and edit['barrierWord0']==0x12345678,'independently reproduce deliberate edit');check(edit['explicitEditedObservation'] and not edit['originalArchiveClaimed'],'edit provenance is explicit')
result={'status':'PASS','checks':checks,'unchangedDependencies':len(baseline['files']),'elfByteChecks':elf_checks,'originalMembersReextracted':301,'pendingNpc':pending,'adapted':adapted,'originalGsExecuted':False}
(out/'composition-evidence.json').write_text(json.dumps(result,indent=2)+'\n');print('COMPOSITION_EVIDENCE_PASS '+json.dumps(result,separators=(',',':')))
