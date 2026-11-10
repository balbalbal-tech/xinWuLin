import pathlib,json,hashlib
r=pathlib.Path(__file__).resolve().parents[2];t=pathlib.Path(__file__).resolve().parent
for p,h in json.loads((t/'input-pins.json').read_text()).items():
 assert hashlib.sha256((r/p).read_bytes()).hexdigest()==h,p
print('PASS immutable source input pins')
