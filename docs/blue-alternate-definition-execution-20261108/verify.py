import pathlib,hashlib,json
b=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data').read_bytes()
assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
whole=b[0x6a0776-0x400000:0x6a2803-0x400000]
prior=json.loads(pathlib.Path('docs/blue-cast-window-execution-20261108/source-pins.json').read_text())
assert hashlib.sha256(whole).hexdigest()==prior['ranges'][0]['sha256']
ranges=[]
for name,start,end in [('reachedAlternate',0x6a0a55,0x6a0ad6),('signedIdGetter',0x6b15c8,0x6b15de),('unsignedLevelGetter',0x6b15de,0x6b15f6)]:
 s=b[start-0x400000:end-0x400000];ranges.append(dict(name=name,start=hex(start),endExclusive=hex(end),bytes=len(s),sha256=hashlib.sha256(s).hexdigest()))
print(json.dumps(dict(elfSha256=hashlib.sha256(b).hexdigest(),callerSha256=hashlib.sha256(whole).hexdigest(),nativeExecuted=False,ranges=ranges),indent=2))
