"""Read-only source verification; never execute/emulate GS. Python3/readelf/objdump.
No writes except an explicitly supplied --output destination.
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
    parser=argparse.ArgumentParser();parser.add_argument('--elf',type=Path,required=True);parser.add_argument('--output',type=Path);args=parser.parse_args()
    source=json.loads((P/'source-map.json').read_text());reuse=json.loads((P/'reused-sources.json').read_text());b=args.elf.read_bytes()
    assert sha(b)==source['derivedElfSha256']and b[:6]==b'\x7fELF\x02\x01'and struct.unpack_from('<H',b,18)[0]==62
    for row in reuse['files']:
        data=(P/row['path']).read_bytes();assert len(data)==row['bytes']and sha(data)==row['sha256']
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
    assert calls==source['calls']and branches==source['branches']and len(calls)==6 and len(branches)==8
    for row in source['criticalInstructions']:assert instructions[row['pc']]==row
    boundaries=json.loads((P/'required-boundaries.json').read_text())
    for row in boundaries['boundaries']:
        for pc in row['sourcePCs']:assert pc in instructions
    for row in source['readWriteOrder']:
        for pc in row['pcs']:assert pc in instructions
    for item in source['callerSlices']:pin(item)
    for item in source['unexpandedRequiredFdes']:pin(item,True)
    relocs=subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()
    roots=['1e8d920']
    assert [x.strip()for x in relocs if any(x.strip().startswith(v.zfill(16)+' ')for v in roots)]==source['rootRelocations']
    assert instructions['0x56d7f4']['instruction']=='jmp    56d7fb'
    assert instructions['0x56d7b8']['instruction']=='jns    56d7c1'
    assert instructions['0x56d74c']['instruction']=='shr    eax,0x10'
    assert instructions['0x56d796']['instruction']=='imul   ecx,DWORD PTR [rbp-0x1c]'
    new=[x for x in source['sourceSpans']if x['newCompiledWrapper']]
    reused=[x for x in source['sourceSpans']if not x['newCompiledWrapper']]
    result=dict(status='PASS',newCompiledWrapperFdes=len(new),newCompiledWrapperSourceBytes=sum(x['bytes']for x in new),exactReusedHelperFdes=len(reused),exactReusedHelperBytes=sum(x['bytes']for x in reused),totalFdes=len(source['sourceSpans']),totalSourceBytes=sum(x['bytes']for x in source['sourceSpans']),conditionalBranches=len(branches),callSites=len(calls),criticalInstructions=len(source['criticalInstructions']),callerSlices=len(source['callerSlices']),callerBytes=sum(x['bytes']for x in source['callerSlices']),unexpandedRequiredFdes=len(source['unexpandedRequiredFdes']),unexpandedRequiredBytes=sum(x['bytes']for x in source['unexpandedRequiredFdes']),requiredBoundarySignatures=len(boundaries['boundaries']),reusedSourceFiles=len(reuse['files']),rootRelocationsVerified=len(source['rootRelocations']),zeroAttributePathBypassesNegativeClamp=True,logicalHigh16ShiftPinned=True,wrap32ProductBeforeSignedDivisionPinned=True,virtualTargetBound=False,actualSkillOrUnityRangeMappingAsserted=False,originalExecuted=False,originalEmulated=False,productionAdapterProvided=False)
    output=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
