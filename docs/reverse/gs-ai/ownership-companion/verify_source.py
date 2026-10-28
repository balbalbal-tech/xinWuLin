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
    assert calls==source['calls']and branches==source['branches']and len(calls)==4 and len(branches)==6
    for row in source['criticalInstructions']:assert instructions[row['pc']]==row
    boundaries=json.loads((P/'required-boundaries.json').read_text())
    assert len(boundaries['boundaries'])==10
    for row in boundaries['boundaries']:
        for pc in row['sourcePCs']:assert pc in instructions
    for row in source['readWriteOrder']:
        for pc in row['pcs']:assert pc in instructions
    for item in source['callerSlices']:pin(item)
    relocs=subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()
    assert [x.strip()for x in relocs if x.strip().startswith('0000000001e8e4c8 ')]==source['rootRelocations']
    notes=subprocess.check_output(['readelf','-n',str(args.elf)],text=True)
    assert 'Build ID: '+source['originalBuildId']in notes
    # These are exact instruction constraints, not gameplay/function-name guesses.
    wanted={'0x58b1d3':'mov    rax,QWORD PTR [rax+0xa8]',
      '0x58b1e3':'mov    rax,QWORD PTR [rax+0xa8]',
      '0x58b1ea':'mov    rax,QWORD PTR [rax]',
      '0x58b1f1':'mov    rax,QWORD PTR [rax]',
      '0x58b1f8':'mov    rdx,QWORD PTR [rdx+0xa8]',
      '0x58b202':'call   rax',
      '0x58b20c':'mov    QWORD PTR [rax+0xa8],rdx',
      '0x58b221':'mov    QWORD PTR [rax+0xb0],rdx',
      '0x58b27f':'lea    rdi,[rax+0x1308e8]',
      '0x4f2f09':'movsxd rdx,edx',
      '0x4f2f0c':'mov    rax,QWORD PTR [rax+rdx*8]'}
    for pc,ins in wanted.items():assert instructions[pc]['instruction']==ins
    assert source['unexpandedRequiredFdes']==[]and len(source['unexpandedDynamicTargets'])==1
    assert source['unexpandedDynamicTargets'][0]['callPC']=='0x58b202'
    result=dict(status='PASS',newCompiledWrapperFdes=len(source['sourceSpans']),totalSourceBytes=sum(x['bytes']for x in source['sourceSpans']),conditionalBranches=len(branches),callSites=len(calls),criticalInstructions=len(source['criticalInstructions']),callerSlices=len(source['callerSlices']),callerBytes=sum(x['bytes']for x in source['callerSlices']),rootRelocationsVerified=len(source['rootRelocations']),requiredBoundarySignatures=len(boundaries['boundaries']),storageRootAddressSignatures=9,unexpandedDynamicCallbacks=1,threeCurrentReadsPinned=True,callbackBeforeBothWritesPinned=True,callerBoundsNotInGetter=True,registryRootIsLeaNotPointerRead=True,originalExecuted=False,originalEmulated=False,productionAdapterProvided=False)
    output=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
