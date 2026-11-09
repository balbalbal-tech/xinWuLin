import hashlib,json,pathlib
p=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data')
b=p.read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
whole=b[0x5bea98-0x400000:0x5bea98-0x400000+1469]
assert hashlib.sha256(whole).hexdigest()=='691cbb02472edf107c3a62623e9503217aaa84e02ed09947cb20c0fa157048c7'
s=b[0x5beb8d-0x400000:0x5bec72-0x400000]
print(json.dumps({'elfSha256':hashlib.sha256(b).hexdigest(),'wholeFunction':'5bea98','wholeLength':len(whole),'wholeSha256':hashlib.sha256(whole).hexdigest(),'reachedStart':'5beb8d','endExclusive':'5bec72','length':len(s),'sha256':hashlib.sha256(s).hexdigest(),'nativeExecuted':False},indent=2))
