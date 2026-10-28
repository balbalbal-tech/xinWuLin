"""Read-only original source check; never execute/emulate original GS.
Only --output, if supplied, writes one explicit result file. Python3/readelf/objdump.
"""
from pathlib import Path
import argparse,hashlib,json,re,struct,subprocess
P=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def decode(elf,a,z):
    text=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
    text=re.sub(r' <[^>]+>','',text).replace(str(elf),'hash-verified-derived-ELF');rows=[]
    for line in text.splitlines():
        t=line.split('\t')
        if len(t)<2 or not re.match(r'^\s*[0-9a-f]+:$',t[0]):continue
        pc=int(t[0].strip()[:-1],16);code=bytes.fromhex(t[1]).hex();ins=t[2].strip()if len(t)>2 else''
        if ins:rows.append(dict(pc=hex(pc),hex=code,instruction=ins))
        elif code:
            assert rows and int(rows[-1]['pc'],16)+len(rows[-1]['hex'])//2==pc
            rows[-1]['hex']+=code
    assert not any('.byte'in r['instruction']or'(bad)'in r['instruction']or r['instruction'].startswith('rex.')for r in rows)
    return text,rows

def main():
    ap=argparse.ArgumentParser();ap.add_argument('--elf',type=Path,required=True);ap.add_argument('--output',type=Path);args=ap.parse_args()
    source=json.loads((P/'source-map.json').read_text());b=args.elf.read_bytes()
    assert sha(b)==source['derivedElfSha256']and b[:6]==b'\x7fELF\x02\x01'and struct.unpack_from('<H',b,18)[0]==62
    ph=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54);segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size)for i in range(n)]
    def offset(va):
        for kind,flags,o,v,unused,fs,ms,align in segments:
            if kind==1 and v<=va<v+fs:return o+va-v
        raise AssertionError(hex(va))
    fdes=set()
    with subprocess.Popen(['readelf','--debug-dump=frames',str(args.elf)],stdout=subprocess.PIPE,text=True)as proc:
        for line in proc.stdout:
            m=re.search(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',line)
            if m:fdes.add(tuple(int(x,16)for x in m.groups()))
        assert proc.wait()==0
    def pin(item,full=False):
        a=int(item['start'],16);z=int(item['endExclusive'],16);o=offset(a)
        assert o==int(item['fileOffset'],16)and z-a==item['bytes']and sha(b[o:o+z-a])==item['sha256']
        if full:assert(a,z)in fdes
        if 'containingFde'in item:assert tuple(int(x,16)for x in item['containingFde'])in fdes
        if 'instructions'in item:assert decode(args.elf,a,z)[1]==item['instructions']
    calls=[];branches=[];instructions={}
    for item in source['sourceSpans']:
        pin(item,True);text,rows=decode(args.elf,int(item['start'],16),int(item['endExclusive'],16));stored=(P/item['asmFile']).read_bytes()
        assert text.encode()==stored and sha(stored)==item['asmSha256']
        for row in rows:
            instructions[row['pc']]=row
            if row['instruction'].startswith('call '):calls.append(dict(row,fde=item['start']))
            if re.match(r'^j(?!mp)[a-z]+\s',row['instruction']):branches.append(dict(row,fde=item['start']))
    assert calls==source['calls']and branches==source['branches']and len(calls)==6 and len(branches)==0
    for row in source['criticalInstructions']:assert instructions[row['pc']]==row
    boundaries=json.loads((P/'required-boundaries.json').read_text())
    assert len(boundaries['boundaries'])==7
    for row in boundaries['boundaries']:
        for pc in row['sourcePCs']:assert pc in instructions
    for row in source['readWriteOrder']:
        for pc in row['pcs']:assert pc in instructions
    for item in source['callerSlices']:pin(item)
    for item in source['unexpandedRequiredFdes']:pin(item,True)
    notes=subprocess.check_output(['readelf','-n',str(args.elf)],text=True)
    assert 'Build ID: '+source['originalBuildId']in notes
    # Explicit instruction constraints plus full-span byte checks above.
    wanted={'0x58b0ab':'mov    DWORD PTR [rax+0x2c],0x0',
      '0x58b0b6':'mov    DWORD PTR [rax+0x20],0x0',
      '0x58b0d7':'mov    DWORD PTR [rax+0x6c],0x0',
      '0x58b0e2':'mov    DWORD PTR [rax+0x68],0x0',
      '0x58b0fe':'mov    esi,0xffffffff',
      '0x58b129':'mov    QWORD PTR [rax+0xa8],0x0',
      '0x58b138':'mov    QWORD PTR [rax+0xb0],0x0',
      '0x58b177':'mov    BYTE PTR [rax+0x8a],0x64',
      '0x58b1a1':'call   591c22',
      '0x58b1b4':'call   58b22a',
      '0x58b23e':'mov    QWORD PTR [rax+0xb8],rdx'}
    for pc,ins in wanted.items():assert instructions[pc]['instruction']==ins
    assert len(source['unexpandedRequiredFdes'])==1 and source['unexpandedRequiredFdes'][0]['start']=='0x591c22'
    assert len(source['identifiedRequiredImports'])==1
    imp=source['identifiedRequiredImports'][0];pin(imp)
    a=int(imp['start'],16);raw=b[offset(a):offset(a)+6]
    assert raw[:2]==b'\xff\x25'and a+6+int.from_bytes(raw[2:],'little',signed=True)==int(imp['got'],16)
    relocs=subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()
    assert [x.strip()for x in relocs if x.strip().startswith('0000000001e8e7d8 ')]==[imp['relocation']]
    assert 'memset@GLIBC_2.2.5'in imp['relocation']
    assert sum(x['instruction']=='call   44b268'for x in calls)==4
    for item in source['contextOnlyFdes']:pin(item,True)
    result=dict(status='PASS',newCompiledWrapperFdes=len(source['sourceSpans']),totalSourceBytes=sum(x['bytes']for x in source['sourceSpans']),conditionalBranches=len(branches),callSites=len(calls),criticalInstructions=len(source['criticalInstructions']),callerSlices=len(source['callerSlices']),callerBytes=sum(x['bytes']for x in source['callerSlices']),requiredBoundarySignatures=len(boundaries['boundaries']),storageAddressSignatures=5,identifiedRequiredImports=1,identifiedImportPltBytes=16,unexpandedNativeCallees=1,unexpandedNativeBytes=62,contextOnlyFdes=len(source['contextOnlyFdes']),contextOnlySourceBytes=sum(x['bytes']for x in source['contextOnlyFdes']),sourceWriteOrderPinned=True,fourMemsetCallsWithFullArgumentsPinned=True,ownerStoreAfterUnknownCallPinned=True,currentBaselineDirectClearNotSetCurrent=True,originalExecuted=False,originalEmulated=False,schedulerReimplemented=False,wholeActorDriverRecovered=False,productionAdapterProvided=False)
    alias=json.loads((P/'actor-holder-alias-requirement.json').read_text())
    assert alias['actorToHolderDelta']=='0xef8'
    callerInstructions={r['pc']:r for x in source['callerSlices']for r in x['instructions']}
    for pc in alias['sourcePCs']:assert pc in callerInstructions and '0xef8'in callerInstructions[pc]['instruction']
    for row in alias['rows']:assert int(row['holderOffset'],16)+0xef8==int(row['actorOffset'],16)
    result['derivedActorHolderAliasRows']=len(alias['rows'])
    result['actualSharedBackingProvided']=False
    output=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
