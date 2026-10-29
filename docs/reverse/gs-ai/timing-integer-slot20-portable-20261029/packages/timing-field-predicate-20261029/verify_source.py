from pathlib import Path
import argparse,json,hashlib,subprocess
p=Path(__file__).resolve().parent;ap=argparse.ArgumentParser();ap.add_argument('--elf',required=True,type=Path);a=ap.parse_args();b=a.elf.read_bytes();s=json.loads((p/'source-map.json').read_text());assert len(b)==s['elfBytes'];assert hashlib.sha256(b).hexdigest()==s['elfSha256'];frames=subprocess.check_output(['readelf','--debug-dump=frames',str(a.elf)],text=True)
for x in s['spans']:
 start,end=x['start'],x['endExclusive'];assert f'pc={start:016x}..{end:016x}' in frames;assert end-start==x['bytes'];assert hashlib.sha256(b[start-0x400000:end-0x400000]).hexdigest()==x['sha256'];asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={start}',f'--stop-address={end}',str(a.elf)],text=True).replace(str(a.elf),'verified-original-ELF');assert asm==(p/f'evidence/{start:x}.asm').read_text()
assert {int(c,16) for x in s['spans'] for c in x['calls']}<={x['start'] for x in s['spans']}
print(json.dumps({'status':'PASS_STATIC_ONLY_NOT_BUILT_NOT_RUN','completeFdes':len(s['spans']),'bytes':sum(x['bytes'] for x in s['spans']),'allDirectCalleesIncluded':True,'originalExecuted':False}))
