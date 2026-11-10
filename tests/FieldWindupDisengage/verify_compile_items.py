import json,pathlib,hashlib
p=pathlib.Path(__file__).resolve().parent;r=p.parents[1]
expected=json.loads((p/'fixed04-expected-compile-items.json').read_text())
data=json.loads((p/'fixed04-evaluated-compile-items.json').read_text())
items=data['Items']['Compile']
paths=[pathlib.Path(i['FullPath']).resolve() for i in items]
assert len(paths)==len(set(paths))==23,paths
assert set(paths)=={(r/n).resolve() for n in expected},paths
for n,h in expected.items():assert hashlib.sha256((r/n).read_bytes()).hexdigest()==h,n
print('VERIFIED evaluated MSBuild Compile set: exact20 production +3 fixture, all hashes match; no backup source')
