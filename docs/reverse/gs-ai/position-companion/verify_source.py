"""Read-only position source/inventory verifier. Does not execute or emulate GS.
Requires Python3, readelf and objdump; writes only with explicit --output.
"""
from pathlib import Path
import argparse,hashlib,json,re,struct,subprocess
P=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def decode(elf,a,z):
    text=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
    text=re.sub(r' <[^>]+>','',text).replace(str(elf),'hash-verified-derived-ELF')
    rows=[]
    for line in text.splitlines():
        parts=line.split('\t')
        if len(parts)<3 or not re.match(r'^\s*[0-9a-f]+:$',parts[0])or not parts[2].strip():continue
        rows.append({'pc':hex(int(parts[0].strip()[:-1],16)),'hex':bytes.fromhex(parts[1]).hex(),'instruction':parts[2].strip()})
    return text,rows

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--elf',type=Path,required=True);parser.add_argument('--output',type=Path);args=parser.parse_args()
    source=json.loads((P/'source-map.json').read_text());inventory=json.loads((P/'prior-inventory.json').read_text());b=args.elf.read_bytes()
    assert sha(b)==source['derivedElfSha256']and b[:6]==b'\x7fELF\x02\x01'and struct.unpack_from('<H',b,18)[0]==62
    reused=(P/source['reusedScalar']['path']).read_bytes();assert len(reused)==2312 and sha(reused)=='910e8e33562f3d344e3a8ebf30ffd2cb3916e5ace8b57fda058ef022e69a9521'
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
    def check_pin(item,full=False):
        a=int(item['start'],16);z=int(item['endExclusive'],16);o=offset(a)
        assert o==int(item['fileOffset'],16)and z-a==item['bytes']and sha(b[o:o+z-a])==item['sha256']
        if full:assert(a,z)in fdes
        if 'containingFde'in item:assert tuple(int(x,16)for x in item['containingFde'])in fdes
        if 'instructions'in item:assert decode(args.elf,a,z)[1]==item['instructions']
    calls=[];branches=[];instructions={}
    for item in source['sourceSpans']:
        check_pin(item,True);text,rows=decode(args.elf,int(item['start'],16),int(item['endExclusive'],16));stored=(P/item['asmFile']).read_bytes()
        assert text.encode()==stored and sha(stored)==item['asmSha256']
        for row in rows:
            instructions[row['pc']]=row
            if row['instruction'].startswith('call '):calls.append(dict(row,fde=item['start']))
            if re.match(r'^j(?!mp)[a-z]+\s',row['instruction']):branches.append(dict(row,fde=item['start']))
    assert calls==source['calls']and branches==[{k:r[k]for k in('pc','hex','instruction','fde')}for r in source['branches']]
    assert len(calls)==1 and calls[0]['instruction']=='call   6d99d0'
    for row in source['criticalInstructions']:assert instructions[row['pc']]==row
    for item in source['callerSlices']:check_pin(item)
    for item in inventory['deferredNativeSpans']:check_pin(item,True)
    check_pin(inventory['deferredSqrtPlt'])
    relocations=subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines();symbols=subprocess.check_output(['readelf','-Ws',str(args.elf)],text=True).splitlines()
    assert [x.strip()for x in relocations if x.strip().startswith('0000000001e8df68 ')]==[source['worldRoot']['relocation']]
    assert [x.strip()for x in symbols if x.rstrip().endswith(' g_SubWorldSet')]==[source['worldRoot']['symbol']]
    assert [x.strip()for x in relocations if x.strip().startswith('0000000001e8e940 ')]==[inventory['deferredSqrtRelocation']]
    result=dict(status='PASS',newCompiledFdes=2,newCompiledSourceBytes=323,conditionalBranches=len(branches),callSites=len(calls),criticalInstructions=len(source['criticalInstructions']),callerSlices=len(source['callerSlices']),callerBytes=sum(x['bytes']for x in source['callerSlices']),reusedScalarBytes=len(reused),reusedScalarExact=True,deferredNotCompiledFdes=len(inventory['deferredNativeSpans']),deferredNotCompiledBytes=sum(x['bytes']for x in inventory['deferredNativeSpans']),deferredSqrtPltBytes=inventory['deferredSqrtPlt']['bytes'],rootAndDeferredSqrtRelocationsVerified=True,originalExecuted=False,originalEmulated=False,productionAdapterProvided=False)
    output=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
