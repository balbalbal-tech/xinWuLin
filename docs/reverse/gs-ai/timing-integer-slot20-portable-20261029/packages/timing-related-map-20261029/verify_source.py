from pathlib import Path
import hashlib,json,subprocess,xml.etree.ElementTree as ET,glob
p=Path(__file__).resolve().parent;r=p.parents[1];elf=r/'toolchain/original-gs/derived.data';b=elf.read_bytes();s=json.loads((p/'source-map.json').read_text());assert hashlib.sha256(b).hexdigest()==s['elfSha256'];frames=subprocess.check_output(['readelf','--debug-dump=frames',str(elf)],text=True)
for f in s['fullFdes']:
 a,z=int(f['start'],16),int(f['endExclusive'],16);assert f'pc={a:016x}..{z:016x}' in frames;assert z-a==f['bytes'];assert hashlib.sha256(b[a-0x400000:z-0x400000]).hexdigest()==f['sha256'];asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={a}',f'--stop-address={z}',str(elf)],text=True).replace(str(elf),'verified-derived-ELF');assert asm==(p/f'evidence/{a:x}.asm').read_text()
for f in s['reuse']:
 data=(p/f['path']).read_bytes();assert hashlib.sha256(data).hexdigest()==f['sha256'];assert data==(r/f['published']).read_bytes()
proj=p/'tests/RelatedMapCheck.csproj';count=0
for e in ET.parse(proj).iter('Compile'):
 fs=glob.glob(str(proj.parent/e.attrib['Include']));assert fs
 for f in fs:assert Path(f).resolve().is_relative_to(p);count+=1
subprocess.run(['python3',str(p/'verify_map_graph.py')],check=True)
print(json.dumps({'status':'PASS_STATIC_ONLY_NO_CSHARP_RUN','newFunctions':2,'newFunctionBytes':267,'wrapperFdesAlsoPinned':4,'fullMapGraphPairs':19,'compileInputs':count,'libcMemsetInternalWritesRecovered':False,'originalExecuted':False}))
