from pathlib import Path
import json,hashlib
r=Path(__file__).resolve().parents[2];p=Path(__file__).resolve().parent
host=Path('/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0')
pins=json.loads((p/'host-pins.json').read_text())
for n,h in pins.items():assert hashlib.sha256((host/n).read_bytes()).hexdigest()==h,n
source_pins=json.loads((p/'input-pins.json').read_text())
files=[r/n for n in source_pins]
for n,h in source_pins.items():assert hashlib.sha256((r/n).read_bytes()).hexdigest()==h,n
out=p/'obj';out.mkdir(exist_ok=True)
(out/'SourceClosure.props').write_text('<Project><ItemGroup>'+''.join('<Compile Include="'+str(f)+'" />' for f in files)+'</ItemGroup></Project>')
(p/'source-pins.json').write_text(json.dumps({str(f.relative_to(r)):hashlib.sha256(f.read_bytes()).hexdigest() for f in files},indent=2)+'\n')
print('VERIFIED',len(pins),'dependencies;',len(files),'actual source files')
