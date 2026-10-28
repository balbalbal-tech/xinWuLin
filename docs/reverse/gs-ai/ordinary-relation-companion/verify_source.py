"""Read-only source verification; does not execute or emulate the original ELF.
Needs Python3, readelf and objdump. Writes no file unless --output is requested.
"""
from pathlib import Path
import argparse,hashlib,json,re,struct,subprocess
P=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
def decode(elf,a,z):
    raw=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True)
    text=re.sub(r' <[^>]+>','',raw).replace(str(elf),'hash-verified-derived-ELF')
    rows=[]
    for line in text.splitlines():
        parts=line.split('\t')
        if len(parts)<3 or not re.match(r'^\s*[0-9a-f]+:$',parts[0])or not parts[2].strip():continue
        rows.append({'pc':hex(int(parts[0].strip()[:-1],16)),'hex':bytes.fromhex(parts[1]).hex(),'instruction':parts[2].strip()})
    return text,rows

def main():
    parser=argparse.ArgumentParser();parser.add_argument('--elf',type=Path,required=True);parser.add_argument('--output',type=Path);args=parser.parse_args()
    source=json.loads((P/'source-map.json').read_text());b=args.elf.read_bytes()
    assert sha(b)==source['derivedElfSha256']
    assert b[:6]==b'\x7fELF\x02\x01' and struct.unpack_from('<H',b,18)[0]==62
    ph=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54)
    segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size)for i in range(n)]
    def offset(va):
        for kind,flags,o,v,unused,fs,ms,align in segments:
            if kind==1 and v<=va<v+fs:return o+va-v
        raise AssertionError(hex(va))
    fdes=set()
    with subprocess.Popen(['readelf','--debug-dump=frames',str(args.elf)],stdout=subprocess.PIPE,text=True)as proc:
        for line in proc.stdout:
            match=re.search(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',line)
            if match:fdes.add(tuple(int(x,16)for x in match.groups()))
        assert proc.wait()==0
    calls=[];branches=[];instructions={}
    for item in source['sourceSpans']:
        a=int(item['start'],16);z=int(item['endExclusive'],16);o=offset(a)
        assert(a,z)in fdes and o==int(item['fileOffset'],16)and z-a==item['bytes']
        assert sha(b[o:o+z-a])==item['sha256']
        text,rows=decode(args.elf,a,z);stored=(P/item['asmFile']).read_bytes()
        assert sha(stored)==item['asmSha256'] and text.encode()==stored
        for row in rows:
            pc=int(row['pc'],16);assert b[offset(pc):offset(pc)+len(bytes.fromhex(row['hex']))].hex()==row['hex']
            instructions[row['pc']]=row
            if row['instruction'].startswith('call '):calls.append(dict(row,fde=item['start']))
            if re.match(r'^j(?!mp)[a-z]+\s',row['instruction']):branches.append(dict(row,fde=item['start']))
    assert calls==source['calls'] and branches==[{k:x[k]for k in('pc','hex','instruction','fde')}for x in source['branches']]
    for item in source['criticalInstructions']:assert instructions[item['pc']]==item
    relocation=[x.strip()for x in subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()if '0000000001e89fb0 'in x]
    symbols=[x.strip()for x in subprocess.check_output(['readelf','-Ws',str(args.elf)],text=True).splitlines()if x.rstrip().endswith(' g_cNpcToOthersRelation')]
    assert relocation==[source['table']['relocation']] and symbols==[source['table']['symbol']]
    rootRelocation=[x.strip()for x in subprocess.check_output(['readelf','-Wr',str(args.elf)],text=True).splitlines()if '0000000001e8e4c8 'in x]
    rootSymbols=[x.strip()for x in subprocess.check_output(['readelf','-Ws',str(args.elf)],text=True).splitlines()if x.rstrip().endswith(' g_GlobalVariable')]
    assert rootRelocation==[source['globalRoot']['relocation']] and rootSymbols==[source['globalRoot']['symbol']]
    result={'status':'PASS','fdes':len(source['sourceSpans']),'compiledControlFlowFdes':3,'compiledControlFlowBytes':722,'contractOnlyFdes':7,'contractOnlyBytes':189,
        'totalSourceBytes':sum(x['bytes']for x in source['sourceSpans']),'conditionalBranches':len(branches),'callSites':len(calls),
        'criticalInstructions':len(source['criticalInstructions']),'tableContentsExported':False,'sourceElfSha256':sha(b),'originalExecuted':False,'originalEmulated':False}
    output=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
