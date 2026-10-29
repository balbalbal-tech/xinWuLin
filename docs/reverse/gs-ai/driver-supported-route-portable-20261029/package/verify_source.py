from pathlib import Path
import json,hashlib,subprocess,argparse,glob,xml.etree.ElementTree as E
p=Path(__file__).resolve().parent;r=p.parents[1];a=argparse.ArgumentParser();a.add_argument('--elf',required=True,type=Path);args=a.parse_args();b=args.elf.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';s=json.loads((p/'evidence/source.json').read_text());frames=subprocess.check_output(['readelf','--debug-dump=frames',str(args.elf)],text=True);assert 'pc=00000000005aa094..00000000005aaec5'in frames
for x in s['spans']:
 aa,z=int(x['start'],16),int(x['endExclusive'],16);assert hashlib.sha256(b[aa-0x400000:z-0x400000]).hexdigest()==x['sha256'];asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={aa}',f'--stop-address={z}',str(args.elf)],text=True).replace(str(args.elf),'exact-original-ELF');assert asm==(p/'evidence'/(x['name']+'.asm')).read_text()
for x in json.loads((p/'reuse.json').read_text()):
 v=(p/x['local']).read_bytes();assert hashlib.sha256(v).hexdigest()==x['sha256'] and v==(r/x['upstream']).read_bytes()
for x in json.loads((p/'manifest.json').read_text())['files']:
 v=(p/x['path']).read_bytes();assert len(v)==x['bytes'] and hashlib.sha256(v).hexdigest()==x['sha256']
proj=p/'tests/SupportedRouteCheck.csproj';count=0
for x in E.parse(proj).iter('Compile'):
 fs=glob.glob(str(proj.parent/x.attrib['Include']));assert fs
 for q in fs:assert Path(q).resolve().is_relative_to(p);count+=1
assert count==15
print(json.dumps({'status':'PASS_STATIC_ONLY_NOT_RUNTIME','sourceBlocksBytes':135,'exactReuses':13,'compileInputs':15,'consumerAndOtherBranchesRequired':True}))
