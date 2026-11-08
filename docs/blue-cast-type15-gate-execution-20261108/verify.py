import pathlib,base64,hashlib,json,struct
b=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data').read_bytes();assert hashlib.sha256(b).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
t=base64.b64decode(pathlib.Path('server/GS/WalkStep/Resources/skills.gbk.base64').read_bytes());assert len(t)==470245 and hashlib.sha256(t).hexdigest()=='6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5'
lines=[x.split(b'\t') for x in t.splitlines()];idc=lines[0].index(b'ID');typec=lines[0].index(b'Type');rows=[]
for row in lines[1:]:
 if len(row)>typec and row[typec] in [b'15',b'16']:
  kind=int(row[typec]);target=0x13b400c+struct.unpack_from('<i',b,0x13b400c-0x400000+(kind-5)*4)[0];assert target==0x6a13db
  rows.append(dict(id=int(row[idc]),type=kind,dispatch=hex(target)))
assert len(rows)==85 and all(r['type']==15 for r in rows)
ranges=[]
for n,a,z in [('branch',0x6a13db,0x6a1402),('clearContinuation',0x6a143b,0x6a143c),('flagsGetter',0x4d48e2,0x4d4906)]:
 data=b[a-0x400000:z-0x400000];ranges.append(dict(name=n,start=hex(a),endExclusive=hex(z),bytes=len(data),sha256=hashlib.sha256(data).hexdigest()))
print(json.dumps(dict(elfSha256=hashlib.sha256(b).hexdigest(),tableSha256=hashlib.sha256(t).hexdigest(),ranges=ranges,rows=rows,nativeExecuted=False),indent=2))
