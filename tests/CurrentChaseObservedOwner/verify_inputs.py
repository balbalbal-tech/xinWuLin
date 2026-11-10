import pathlib,json,hashlib
s=pathlib.Path(__file__).resolve().parent
pins=json.loads((s/'input-pins.json').read_text())
for p,h in pins.items():assert hashlib.sha256(pathlib.Path(p).read_bytes()).hexdigest()==h,p
print('PASS Host narrow semantic component source/resource/SDK/wrapper pins',len(pins))
