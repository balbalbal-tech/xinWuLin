import pathlib,json,hashlib
p=pathlib.Path(__file__).resolve().parent
for file,h in json.loads((p/'input-pins.json').read_text()).items():assert hashlib.sha256(pathlib.Path(file).read_bytes()).hexdigest()==h,file
print('PASS native actual whole-partial/source/dependency/fixture pins')
