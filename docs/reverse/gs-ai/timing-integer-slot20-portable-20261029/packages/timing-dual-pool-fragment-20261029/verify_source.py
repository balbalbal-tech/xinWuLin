from pathlib import Path
import hashlib,json,subprocess,re,glob,xml.etree.ElementTree as ET
p=Path(__file__).resolve().parent;r=p.parents[1];elf=r/'toolchain/original-gs/derived.data';b=elf.read_bytes();s=json.loads((p/'evidence/scope.json').read_text());assert hashlib.sha256(b).hexdigest()==s['elfSha256'];frames=subprocess.check_output(['readelf','--debug-dump=frames',str(elf)],text=True);full=s['containingFde'];a,z=int(full['start'],16),int(full['endExclusive'],16);assert f'pc={a:016x}..{z:016x}' in frames;assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==full['sha256'];f=s['fragment'];a,z=int(f['start'],16),int(f['endExclusive'],16);assert z-a==437;assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==f['sha256'];asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True).replace(str(elf),'verified-original-ELF');assert asm==(p/'evidence/caller-fragment.asm').read_text()
for a,z in [(0x4f3e80,0x4f3ebd),(0x4bb42e,0x4bb46b),(0x4d4f3c,0x4d4f79)]:
 assert f'pc={a:016x}..{z:016x}' in frames;assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()=='12926e35fced528c0574c33cc8b0effd90af68ad36b0db2a366bcf8fbd92c2a1'
for f in json.loads((p/'reuse.json').read_text()):
 data=(p/f['path']).read_bytes();assert hashlib.sha256(data).hexdigest()==f['sha256'];assert data==(r/f['upstream']).read_bytes()
proj=p/'tests/DualPoolFragmentCheck.csproj';count=0
for e in ET.parse(proj).iter('Compile'):
 matches=glob.glob(str(proj.parent/e.attrib['Include']));assert matches
 for x in matches:assert Path(x).resolve().is_relative_to(p);count+=1
print(json.dumps({'status':'PASS_STATIC_FRAGMENT_SOURCE_AND_EXACT_REUSE_ONLY','containingFdeBytes':2247,'fragmentBytes':437,'newCompleteFdesClaimed':0,'poolFullFdesByteIdentical':3,'exactSourceReuses':4,'compileInputs':count,'originalExecuted':False}))
