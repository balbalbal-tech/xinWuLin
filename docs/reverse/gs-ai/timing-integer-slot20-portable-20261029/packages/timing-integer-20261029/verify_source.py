from pathlib import Path
import argparse,json,hashlib,subprocess,xml.etree.ElementTree as ET,glob
p=Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--elf',required=True,type=Path);ap.add_argument('--published-root',required=True,type=Path);args=ap.parse_args()
s=json.loads((p/'source-map.json').read_text());b=args.elf.read_bytes();assert len(b)==s['elfBytes'];assert hashlib.sha256(b).hexdigest()==s['elfSha256']
frames=subprocess.check_output(['readelf','--debug-dump=frames',str(args.elf)],text=True)
for f in s['spans']:
 a,z=f['start'],f['endExclusive'];assert f'pc={a:016x}..{z:016x}' in frames;assert z-a==f['bytes'];assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==f['sha256']
 asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(args.elf)],text=True).replace(str(args.elf),'sha256-'+s['elfSha256']);assert asm==(p/f['asmFile']).read_text()
f=s['callerFragment'];a,z=f['start'],f['endExclusive'];assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==f['sha256'];asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(args.elf)],text=True).replace(str(args.elf),'hash-verified-derived-ELF');assert asm==(p/'evidence/caller-signed-al.asm').read_text();assert 'setg' in asm and 'test   al,al' in asm
for f in s['exactPublishedReuse']:
 data=(p/f['local']).read_bytes();assert hashlib.sha256(data).hexdigest()==f['sha256'];assert data==(args.published_root/f['published']).read_bytes()
proj=p/'tests/TimingIntegerCheck.csproj';count=0
for e in ET.parse(proj).iter('Compile'):
 found=glob.glob(str(proj.parent/e.attrib['Include']));assert found
 for f in found:assert Path(f).resolve().is_relative_to(p);count+=1
print(json.dumps({'status':'PASS_STATIC_ONLY_NO_BUILD_RUN','completeFdes':4,'sourceBytes':sum(f['bytes'] for f in s['spans']),'exactPublishedReuse':2,'compileInputs':count,'callerFragmentNotFullFunction':True,'originalExecuted':False}))
