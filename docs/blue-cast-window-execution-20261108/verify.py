import pathlib,hashlib,json,subprocess
b=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data').read_bytes()
assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
ranges=[]
for name,start,end in [('callerFde',0x6a0776,0x6a2803),('reachedGate',0x6a1ba6,0x6a1c6d),('previousGetter',0x6b14c8,0x6b14de),('deadlineGetter',0x6b14de,0x6b14f2),('callerReturn',0x6a27f9,0x6a2803)]:
 s=b[start-0x400000:end-0x400000]
 ranges.append(dict(name=name,start=hex(start),endExclusive=hex(end),bytes=len(s),sha256=hashlib.sha256(s).hexdigest()))
print(json.dumps(dict(elfSha256=hashlib.sha256(b).hexdigest(),nativeExecuted=False,ranges=ranges),indent=2))
