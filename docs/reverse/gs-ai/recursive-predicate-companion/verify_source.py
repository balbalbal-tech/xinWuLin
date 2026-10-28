"""Read-only verification of six small functions and two caller slices.
Never executes/emulates the input. Requires Python3/readelf/objdump.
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
    source=json.loads((P/'source-map.json').read_text());b=args.elf.read_bytes()
    assert sha(b)==source['derivedElfSha256'] and b[:6]==b'\x7fELF\x02\x01' and struct.unpack_from('<H',b,18)[0]==62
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
    calls=[];branches=[];instructions={}
    for item in source['sourceSpans']:
        a=int(item['start'],16);z=int(item['endExclusive'],16);o=offset(a)
        assert(a,z)in fdes and o==int(item['fileOffset'],16)and z-a==item['bytes']and sha(b[o:o+z-a])==item['sha256']
        text,rows=decode(args.elf,a,z);stored=(P/item['asmFile']).read_bytes()
        assert text.encode()==stored and sha(stored)==item['asmSha256']
        for row in rows:
            instructions[row['pc']]=row
            if row['instruction'].startswith('call '):calls.append(dict(row,fde=item['start']))
            if re.match(r'^j(?!mp)[a-z]+\s',row['instruction']):branches.append(dict(row,fde=item['start']))
    assert calls==source['calls']and branches==[{k:r[k]for k in('pc','hex','instruction','fde')}for r in source['branches']]
    for row in source['criticalInstructions']:assert instructions[row['pc']]==row
    targets={int(x['instruction'].split()[1],16)for x in calls}
    assert targets=={int(x['start'],16)for x in source['sourceSpans']}
    assert sum(x['instruction']=='call   5d0c1a'for x in calls)==1
    for item in source['callerSlices']:
        a=int(item['start'],16);z=int(item['endExclusive'],16);o=offset(a)
        assert tuple(int(x,16)for x in item['containingFde'])in fdes
        assert o==int(item['fileOffset'],16)and z-a==item['bytes']and sha(b[o:o+z-a])==item['sha256']
        assert decode(args.elf,a,z)[1]==item['instructions']
        assert any(x['instruction']=='call   5d0c1a'for x in item['instructions'])
    reloc=[x.strip()for x in subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()if x.strip().startswith('0000000001e8e4c8 ')]
    symbol=[x.strip()for x in subprocess.check_output(['readelf','-Ws',str(args.elf)],text=True).splitlines()if x.rstrip().endswith(' g_GlobalVariable')]
    assert reloc==[source['globalRoot']['relocation']]and symbol==[source['globalRoot']['symbol']]
    result=dict(status='PASS',compiledFdes=len(source['sourceSpans']),compiledSourceBytes=sum(x['bytes']for x in source['sourceSpans']),conditionalBranches=len(branches),callSites=len(calls),criticalInstructions=len(source['criticalInstructions']),allDirectCalleeBodiesIncluded=True,selfRecursiveCallSites=1,callerSlices=len(source['callerSlices']),callerBytes=sum(x['bytes']for x in source['callerSlices']),rootRelocationVerified=True,originalExecuted=False,originalEmulated=False,terminationProvenForArbitraryInputs=False)
    output=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
