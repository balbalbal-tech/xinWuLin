from pathlib import Path
import json,hashlib
r=Path(__file__).resolve().parents[2];t=Path(__file__).resolve().parent
host=Path('/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0')
for p,h in json.loads((t/'host-pins.json').read_text()).items():assert hashlib.sha256((host/p).read_bytes()).hexdigest()==h,p
for file in ['source-pins.json','test-pins.json','reused-output-pins.json']:
 for p,h in json.loads((t/file).read_text()).items():assert hashlib.sha256((r/p).read_bytes()).hexdigest()==h,p
for p,h in json.loads((t/'tool-pins.json').read_text()).items():assert hashlib.sha256(Path(p).read_bytes()).hexdigest()==h,p
with open(t/'extraction.json') as f:e=json.load(f)
host=(r/e['candidate']).read_text();assert hashlib.sha256((r/e['candidate']).read_bytes()).hexdigest()==e['sha256']
for text in e['verbatim'].values():assert text in host and text in (t/'ExtractedHostCalls.cs').read_text()
print('PASS current source/test/dependency/tool pins and verbatim actual Host calls')
