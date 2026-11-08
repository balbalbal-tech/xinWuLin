import hashlib,json,pathlib,struct
b=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data').read_bytes()
assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
whole=b[0x6a0776-0x400000:0x6a2803-0x400000]
assert hashlib.sha256(whole).hexdigest()==json.loads(pathlib.Path('docs/blue-cast-window-execution-20261108/source-pins.json').read_text())['ranges'][0]['sha256']
ranges=[]
for name,a,z in [('commonGate',0x6a143c,0x6a1694),('typeDispatchTable',0x13b400c,0x13b4078)]:
 data=b[a-0x400000:z-0x400000];ranges.append(dict(name=name,start=hex(a),endExclusive=hex(z),bytes=len(data),sha256=hashlib.sha256(data).hexdigest()))
routes={str(i+5):hex(0x13b400c+struct.unpack_from('<i',b,0x13b400c-0x400000+4*i)[0]) for i in range(27)}
print(json.dumps(dict(elfSha256=hashlib.sha256(b).hexdigest(),nativeExecuted=False,ranges=ranges,typeDispatch=routes),indent=2))
