import pathlib,json,hashlib
s=pathlib.Path(__file__).resolve().parent;root=s.parent
for manifest in [root/'input-pins.json',root/'fixed01/delta-pins.json',s/'delta-pins.json']:
 for p,h in json.loads(manifest.read_text()).items():assert hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()==h,p
for manifest in [root/'first-preserved-files-sha256.json',root/'fixed01/preserved-all-sha256.json']:
 for p,h in json.loads(manifest.read_text()).items():assert hashlib.sha256((root/p).read_bytes()).hexdigest()==h,p
print('PASS fixed02 exact inputs and both prior failed runs preservation')
