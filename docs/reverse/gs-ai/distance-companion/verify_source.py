"""Read-only Distance source verifier, never executes/emulates original GS.
Requires Python3/readelf/objdump. Writes only with explicit --output.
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
        if len(t)<3 or not re.match(r'^\s*[0-9a-f]+:$',t[0])or not t[2].strip():continue
        rows.append(dict(pc=hex(int(t[0].strip()[:-1],16)),hex=bytes.fromhex(t[1]).hex(),instruction=t[2].strip()))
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
    assert calls==source['calls']and branches==source['branches']
    for row in source['criticalInstructions']:assert instructions[row['pc']]==row
    boundaries=json.loads((P/'required-boundaries.json').read_text())
    for row in boundaries['boundaries']:
        for pc in row['sourcePCs']:assert pc in instructions
    for item in source['callerSlices']:pin(item)
    pin(source['sqrtPlt'])
    relocs=subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()
    assert [x.strip()for x in relocs if any(x.strip().startswith(a+' ')for a in ['0000000001e8df68','0000000001e8e4c8','0000000001e8e940'])]==source['relocations']
    dynamic=subprocess.check_output(['readelf','-d',str(args.elf)],text=True).splitlines()
    symbols=subprocess.check_output(['readelf','-Ws',str(args.elf)],text=True).splitlines()
    assert source['externalSqrt']['dynamicNeeded']in[x.strip()for x in dynamic]
    assert source['externalSqrt']['undefinedSymbol']in[x.strip()for x in symbols]
    native=[r for pc,r in instructions.items()if 0x4ca0a4<=int(pc,16)<0x4ca26c]
    counts={key:sum(r['instruction'].split()[0]==key for r in native)for key in ['cvtsi2ss','unpcklps','cvtps2pd','cvttsd2si']};assert all(v==2 for v in counts.values())
    assert len(calls)==7 and len(branches)==8
    assert [x['instruction']for x in calls if x['fde']=='0x4ca0a4']==['call   4bb42e','call   4bb42e','call   44b538','call   5ffc8a','call   5ffc8a','call   44b538']
    result=dict(status='PASS',newCompiledFdes=1,newCompiledSourceBytes=456,reusedNativeFdes=3,reusedNativeBytes=384,totalFdes=4,totalSourceBytes=840,conditionalBranches=len(branches),newFunctionConditionalBranches=sum(x['fde']=='0x4ca0a4'for x in branches),callSites=len(calls),newFunctionCallSites=6,criticalInstructions=len(source['criticalInstructions']),fpInstructionCounts=counts,callerSlices=len(source['callerSlices']),callerBytes=sum(x['bytes']for x in source['callerSlices']),sqrtPltBytes=16,rootAndSqrtRelocationsVerified=True,reusedSourceFiles=len(reuse['files']),reusedSourceBytes=sum(x['bytes']for x in reuse['files']),nativeSqrtRecovered=False,nativeSqrtExecuted=False,originalExecuted=False,originalEmulated=False,originalFpEnvironmentVerified=False,productionAdapterProvided=False)
    output=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
