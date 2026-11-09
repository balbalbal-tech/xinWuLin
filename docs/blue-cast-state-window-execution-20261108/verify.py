import pathlib,hashlib,json,base64
root=pathlib.Path.cwd(); p=root/'server/GS/WalkStep/Resources/skills.gbk.base64'
b=base64.b64decode(p.read_bytes());assert len(b)==470245
assert hashlib.sha256(b).hexdigest()=='6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5'
lines=b.splitlines();columns=lines[0].split(b'\t'); indexes={k:columns.index(k.encode()) for k in ['ID','FormerSkillID','SpecialStateLimit']};rows=[]
for line in lines[1:]:
 cells=line.split(b'\t')
 if cells[indexes['ID']] in [b'38',b'39',b'42']:
  values={k:int(cells[i] or b'0') for k,i in indexes.items()};raw=values['FormerSkillID'];values['ConsumerTenBitCandidates']=[(raw>>shift)&1023 for shift in (0,10,20)];rows.append(values)
assert len(rows)==3
elf=pathlib.Path('/workspace/scratch/82170c2f696a/missile-region-audit-20261108/derived.data').read_bytes()
assert hashlib.sha256(elf).hexdigest()=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
assert elf[0x13b41c9-0x400000:0x13b41c9-0x400000+14]==b'FormerSkillID\0'
ranges=[]
for name,start,end in [('stateAndWindow',0x6a1a22,0x6a1c6d),('formerProducer',0x6a5d4c,0x6a5d83)]:
 data=elf[start-0x400000:end-0x400000];ranges.append(dict(name=name,start=hex(start),endExclusive=hex(end),bytes=len(data),sha256=hashlib.sha256(data).hexdigest()))
result=dict(tableSha256=hashlib.sha256(b).hexdigest(),elfSha256=hashlib.sha256(elf).hexdigest(),nativeExecuted=False,rows=rows,ranges=ranges)
print(json.dumps(result,indent=2))
