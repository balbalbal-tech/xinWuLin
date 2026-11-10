import pathlib,hashlib,json
p=pathlib.Path(__file__).resolve().parent
for path,h in json.loads((p/'input-pins.json').read_text()).items():
 assert hashlib.sha256(pathlib.Path(path).read_bytes()).hexdigest()==h,path
print('PASS client/producer/candidate/source/dependency input identities')
