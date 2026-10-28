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
    assert sha(b)==source['derivedElfSha256'] and b[:6]==b'\x7fELF\x02\x01' and struct.unpack_from('<H',b,18)[0]==62
    ph=struct.unpack_from('<Q',b,32)[0];size,n=struct.unpack_from('<HH',b,54);segments=[struct.unpack_from('<IIQQQQQQ',b,ph+i*size)for i in range(n)]
    frames=subprocess.check_output(['readelf','--debug-dump=frames',str(args.elf)],text=True)
    fdes={tuple(int(x,16)for x in m)for m in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',frames)}
    for x in source['sourceSpans']:
        a=int(x['start'],16);z=int(x['endExclusive'],16)
        offsets=[o+a-v for kind,flags,o,v,unused,fs,ms,align in segments if kind==1 and v<=a and z<=v+fs]
        assert len(offsets)==1; o=offsets[0]
        assert (a,z) in fdes and z-a==x['bytes'] and sha(b[o:o+z-a])==x['sha256'] and o==int(x['fileOffset'],16)
        text,rows=decode(args.elf,a,z)
        assert rows==x['instructions'] and text==(P/x['asmFile']).read_text()
        assert sum(len(r['hex'])//2 for r in rows)==z-a
    assert len(source['sourceSpans'])==21 and sum(x['bytes'] for x in source['sourceSpans'][:13])==611 and sum(x['bytes'] for x in source['sourceSpans'][13:])==395
    rows=[r for x in source['sourceSpans'] for r in x['instructions']]
    assert [r for r in rows if r['instruction'].startswith('call ')]==source['calls']
    assert len(source['calls'])==25
    known={int(x['start'],16) for x in source['sourceSpans']}
    assert all(int(r['instruction'].split()[1],16) in known for r in source['calls'])
    reuse=json.loads((P/'reused-source.json').read_text())
    assert sha((P/reuse['path']).read_bytes())==reuse['sha256']
    assert source['originalBuildId'] in subprocess.check_output(['readelf','-n',str(args.elf)],text=True)
    result=dict(status='PASS',newFdes=13,newBytes=611,reusedFdes=8,reusedBytes=395,callSites=25,requiredStorageMethods=2,unknownNativeCallees=0,originalExecuted=False,originalEmulated=False,productionAdapterProvided=False)
    out=json.dumps(result,indent=2)+'\n'
    if args.output:args.output.write_text(out)
    print(out,end='')
if __name__=='__main__':main()
