from pathlib import Path
import json,hashlib,subprocess,struct,xml.etree.ElementTree as ET,glob
p=Path(__file__).resolve().parent;r=p.parents[1];elf=r/'toolchain/original-gs/derived.data';b=elf.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf';frames=subprocess.check_output(['readelf','--debug-dump=frames',str(elf)],text=True)
for f in json.loads((p/'evidence/source-spans.json').read_text()):
 a,z=int(f['start'],16),int(f['endExclusive'],16);assert f'pc={a:016x}..{z:016x}' in frames;assert z-a==f['bytes'];assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==f['sha256'];asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True).replace(str(elf),'verified-original-ELF');assert asm==(p/f'evidence/{a:x}.asm').read_text()
t=json.loads((p/'evidence/vtable-static.json').read_text());o=int(t['fileOffset'],16);assert hashlib.sha256(b[o:o+72]).hexdigest()==t['sha256'];assert [hex(x)for x in struct.unpack_from('<9Q',b,o)]==t['words']
for f in json.loads((p/'reuse.json').read_text()):
 data=(p/f['local']).read_bytes();assert hashlib.sha256(data).hexdigest()==f['sha256'];assert data==(r/f['upstream']).read_bytes()
proj=p/'tests/Slot20Check.csproj';count=0
for e in ET.parse(proj).iter('Compile'):
 fs=glob.glob(str(proj.parent/e.attrib['Include']));assert fs
 for x in fs:assert Path(x).resolve().is_relative_to(p);count+=1
subprocess.run(['python3',str(p/'verify_map_graph.py')],check=True)
print(json.dumps({'status':'PASS_STATIC_RECONSTRUCTED_SOURCE_ONLY','completeSourceFdes':3,'sourceBytes':518,'equivalentMapFdePairs':35,'initialVtableBytes':72,'publishedReusedSources':3,'compileInputs':count,'virtual18UnknownTargetsRequired':True,'originalExecuted':False}))
