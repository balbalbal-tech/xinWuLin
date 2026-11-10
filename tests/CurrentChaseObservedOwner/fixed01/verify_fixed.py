import pathlib,json,hashlib
s=pathlib.Path(__file__).resolve().parent
for manifest in [s.parent/'input-pins.json',s/'delta-pins.json']:
 for p,h in json.loads(manifest.read_text()).items():assert hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()==h,p
for p,h in json.loads((s.parent/'first-preserved-files-sha256.json').read_text()).items():assert hashlib.sha256((s.parent/p).read_bytes()).hexdigest()==h,p
print('PASS fixed exact inputs and first preservation')
