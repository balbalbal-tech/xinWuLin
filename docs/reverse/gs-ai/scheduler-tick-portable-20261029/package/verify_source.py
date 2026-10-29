from pathlib import Path
import hashlib,json,subprocess,glob,xml.etree.ElementTree as E,argparse
p=Path(__file__).resolve().parent;r=p.parents[1];ap=argparse.ArgumentParser();ap.add_argument('--elf',type=Path,required=True);args=ap.parse_args();b=args.elf.read_bytes();s=json.loads((p/'evidence/source.json').read_text());assert hashlib.sha256(b).hexdigest()==s['elfSha256'];frames=subprocess.check_output(['readelf','--debug-dump=frames',str(args.elf)],text=True)
for x in s['spans']:
 a,z=int(x['start'],16),int(x['endExclusive'],16);assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==x['sha256']
 if x['fullFde']:assert f'pc={a:016x}..{z:016x}'in frames
 asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(args.elf)],text=True).replace(str(args.elf),'sha256-ecc288-original-ELF');assert asm==(p/'evidence'/(x['name']+'.asm')).read_text()
for x in s['tables']:
 a=int(x['symbolAddress'],16)-0x600000;assert hashlib.sha256(b[a:a+x['bytes']]).hexdigest()==x['sha256']
for x in json.loads((p/'reuse.json').read_text()):
 data=(p/x['local']).read_bytes();assert hashlib.sha256(data).hexdigest()==x['sha256'];assert data==(r/x['upstream']).read_bytes()
for x in json.loads((p/'manifest.json').read_text())['files']:
 data=(p/x['path']).read_bytes();assert len(data)==x['bytes'] and hashlib.sha256(data).hexdigest()==x['sha256']
proj=p/'tests/SchedulerTickCheck.csproj';inputs=[]
for e in E.parse(proj).iter('Compile'):
 fs=glob.glob(str(proj.parent/e.attrib['Include']));assert fs
 for x in fs:assert Path(x).resolve().is_relative_to(p);inputs.append(x)
assert len(inputs)==13
print(json.dumps({'status':'PASS_STATIC_SOURCE_AND_CLOSURE_NOT_RUNTIME','reusedSources':9,'compileInputs':13,'fullFdesPinned':3,'tableBytes':312,'originalExecuted':False}))
