"""Read-only file analysis. Never executes/emulates original GS; no downloads.
Requires Python3/readelf/objdump. No writes unless --output supplied.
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
    parser=argparse.ArgumentParser();parser.add_argument('--elf',type=Path,required=True);parser.add_argument('--output',type=Path);a=parser.parse_args()
    source=json.loads((P/'source-map.json').read_text());bindings=json.loads((P/'binding-map.json').read_text());b=a.elf.read_bytes()
    assert sha(b)==source['derivedElfSha256'] and b[:6]==b'\x7fELF\x02\x01'and struct.unpack_from('<H',b,18)[0]==62
    ph=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54);segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size)for i in range(n)]
    def offset(va):
        for kind,flags,o,v,unused,fs,ms,align in segments:
            if kind==1 and v<=va<v+fs:return o+va-v
        raise AssertionError(hex(va))
    fdes=set()
    with subprocess.Popen(['readelf','--debug-dump=frames',str(a.elf)],stdout=subprocess.PIPE,text=True)as proc:
        for line in proc.stdout:
            m=re.search(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',line)
            if m:fdes.add(tuple(int(x,16)for x in m.groups()))
        assert proc.wait()==0
    instructions={};calls=[];branches=[]
    for s in source['sourceSpans']:
        start=int(s['start'],16);z=int(s['endExclusive'],16);o=offset(start)
        assert(start,z)in fdes and o==int(s['fileOffset'],16)and z-start==s['bytes']
        assert sha(b[o:o+z-start])==s['sha256']
        text,rows=decode(a.elf,start,z);stored=(P/s['asmFile']).read_bytes();assert sha(stored)==s['asmSha256']and text.encode()==stored
        for row in rows:
            instructions[row['pc']]=row
            if row['instruction'].startswith('call '):calls.append(dict(row,fde=s['start']))
            if re.match(r'^j(?!mp)[a-z]+\s',row['instruction']):branches.append(dict(row,fde=s['start']))
    assert calls==source['calls']and branches==[{k:r[k]for k in('pc','hex','instruction','fde')}for r in source['branches']]
    for r in source['criticalInstructions']:assert instructions[r['pc']]==r
    relocations=subprocess.check_output(['readelf','-Wr',str(a.elf)],text=True).splitlines()
    symbols=subprocess.check_output(['readelf','-Ws',str(a.elf)],text=True).splitlines()
    def check_pin(s):
        start=int(s['start'],16);z=int(s['endExclusive'],16);o=offset(start)
        assert o==int(s['fileOffset'],16) and z-start==s['bytes'] and sha(b[o:o+z-start])==s['sha256']
        if 'hex'in s:assert b[o:o+z-start].hex()==s['hex']
        if 'instructions'in s:assert decode(a.elf,start,z)[1]==s['instructions']
        if 'containingFde'in s:assert tuple(int(x,16)for x in s['containingFde'])in fdes
    check_pin(source['searchCaller'])
    targetCounts={};bindingBytes=0
    for s in bindings['classes']:
        for key in('constructorVptrSlice','constructorReceiverStore','factoryCall','factorySlotStore','slot20'):
            check_pin(s[key]);bindingBytes+=s[key]['bytes']
        got=int(s['vtableGot'],16);base=int(s['vtable'],16);point=int(s['addressPoint'],16)
        assert point==base+16 and int(s['slot20']['start'],16)==point+32
        assert struct.unpack_from('<Q',b,offset(point+32))[0]==int(s['target'],16)
        assert [x.strip()for x in relocations if x.strip().startswith(f'{got:016x} ')]==[s['relocation']]
        assert [x.strip()for x in symbols if x.rstrip().endswith(' '+s['vtableSymbol'])]==[s['symbol']]
        rows=s['constructorVptrSlice']['instructions'];assert len(rows)==4
        assert rows[0]['instruction']==f"mov    rax,QWORD PTR [rbp-{s['receiverStackOffset']}]"
        assert rows[1]['instruction'].startswith('mov    rdx,QWORD PTR [rip+')and rows[1]['instruction'].endswith(f'# {got:x}')
        assert rows[2]['instruction']=='lea    rdx,[rdx+0x10]'and rows[3]['instruction']=='mov    QWORD PTR [rax],rdx'
        assert s['constructorReceiverStore']['instructions'][0]['instruction']==f"mov    QWORD PTR [rbp-{s['receiverStackOffset']}],rdi"
        assert s['factoryCall']['instructions'][0]['instruction']==f"call   {int(s['constructor'],16):x}"
        targetCounts[s['target']]=targetCounts.get(s['target'],0)+1
    assert targetCounts=={'0xe0b96c':20,'0x560c70':1,'0x8d5b24':1,'0x59b2e6':1}
    result=dict(status='PASS',compiledFdes=len(source['sourceSpans']),compiledSourceBytes=sum(x['bytes']for x in source['sourceSpans']),conditionalBranches=len(branches),callSites=len(calls),criticalInstructions=len(source['criticalInstructions']),searchCallerBytes=source['searchCaller']['bytes'],boundClasses=len(bindings['classes']),bindingEvidenceBytes=bindingBytes,conditionalTargetCounts=targetCounts,fullVtablesExported=False,liveCurrentTypeProven=False,originalExecuted=False,originalEmulated=False)
    output=json.dumps(result,indent=2)+'\n'
    if a.output:a.output.write_text(output)
    print(output,end='')
if __name__=='__main__':main()
