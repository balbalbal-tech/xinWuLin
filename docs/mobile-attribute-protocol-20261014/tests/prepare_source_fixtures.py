"""Independent fixtures from frozen jian2Code source; never imports candidate codec."""
import hashlib,json,pathlib,random,re
ROOT=pathlib.Path(__file__).resolve().parents[1]
SRC=ROOT/'evidence/mobile-source'
for x in json.loads((ROOT/'evidence/SOURCE_INDEX.json').read_text()):
 b=(SRC/x['path']).read_bytes()
 assert hashlib.sha256(b).hexdigest()==x['sha256']
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['git_blob_sha1']
objdef=(SRC/'ObjectDef.cs').read_text()
enum=re.search(r'public enum OBJECT_TYPE\s*\{([^}]+)\}',objdef).group(1)
ids={name.strip():i for i,name in enumerate(enum.strip().split(','))}
source=(SRC/'ObjectProperty.cs').read_text()
init=source[source.index('public void InitBuffer'):source.index('public void BoardCastAttrDataChanged')]
known={};pending=[];a=b=None
for line in init.splitlines():
 m=re.search(r'case ObjectDef.OBJECT_TYPE.(\w+):',line)
 if m:pending.append(m.group(1))
 m=re.search(r'm_valuesCount32 = (\d+);',line)
 if m:a=int(m.group(1))
 m=re.search(r'm_valuesCount64 = (\d+);',line)
 if m:b=int(m.group(1))
 if line.strip()=='break;':
  assert pending and a is not None and b is not None
  for name in pending:known[ids[name]]=(a,b)
  pending=[];a=b=None
assert len(known)==11
assert 'recvPack.Read(out ushort value);' in source
assert 'BoardCastAttrDataChanged(OBJECT_VALUE64_START + (uint)num);' in source
assert 'recvPack.Read(out m_values64[value]._s64);' in source
rng=random.Random(0x20261014)
rows=[]
def build(op,t,entries,pad=0,guid_override=None):
 width=32 if op in (84,86) else 64
 count=known[t][0 if width==32 else 1]
 guid=(0xabcd000b11223344 if len(rows)%3 else (1<<64)-1)
 if guid_override is not None:guid=guid_override
 raw=guid.to_bytes(8,'little')
 if op<86:
  entries=sorted(entries)
  mask=bytearray((count+7)//8)
  for i,v in entries: mask[i//8]|=1<<(i%8)
  if pad:mask[-1]|=pad
  prefix=bytes(mask)
 else:
  assert len(entries)==1
  prefix=entries[0][0].to_bytes(2,'little');mask=None
 body=raw+prefix+b''.join(v.to_bytes(width//8,'little') for i,v in entries)
 row={'id':f'c{len(rows):05d}','opcode':op,'object_type':t,'guid_raw_hex':f'{guid:016x}',
      'body_hex':body.hex(),'canonical_body_hex':(body if not pad else raw + bytes(mask[:-1]) + bytes([mask[-1] & ((1 << (count % 8)) - 1)]) + body[8 + len(mask):]).hex(),'mask_hex':None if mask is None else bytes(mask).hex(),
      'values':[{'index':i,'raw_hex':f'{v:016x}','signed':str(v if v < 1<<(width-1) else v-(1<<width))} for i,v in entries],
      'notifications':[i+(1000 if op==85 else 0) for i,v in entries] if op<86 else[],
      'has_padding_bits':bool(pad)}
 rows.append(row)
for t,(a,b) in sorted(known.items()):
 for op in (84,85,86,87):
  w=32 if op in (84,86) else 64;count=a if w==32 else b
  for i in range(count):
   for v in (0,1,(1<<(w-1))-1,1<<(w-1),(1<<w)-1): build(op,t,[(i,v)])
 for op,count in ((84,a),(85,b)):
  build(op,t,[])
  if count%8:build(op,t,[],((1<<(8-count%8))-1)<<(count%8))
for _ in range(400):
 t=rng.choice(tuple(known));op=rng.choice((84,85));w=32 if op==84 else 64
 count=known[t][0 if w==32 else 1]
 indices=rng.sample(range(count),rng.randrange(count+1))
 build(op,t,[(i,rng.getrandbits(w)) for i in indices])
# Explicit float/double payload preservation without any numeric float conversion.
for r in (0x7f800001,0x7fc01234,0xffc01234,0x80000000,0x7f800000):build(84,11,[(9,r)])
for r in (0x7ff0000000000001,0x7ff8000000000123,0xfff8000000000123,0x8000000000000000):build(85,11,[(15,r)])
# Zero GUID remains an exact raw identity in the codec; no entity-existence claim.
for op in (84,85,86,87):build(op,11,[(0,1)],guid_override=0)
# Set real selected bits AND ignored padding bits in the same body.
for t,(a,b) in sorted(known.items()):
 for op,count in ((84,a),(85,b)):
  if count%8:
   width=32 if op==84 else 64
   build(op,t,[(0,1),(count-1,(1<<width)-1)],((1<<(8-count%8))-1)<<(count%8))
blob=''.join(json.dumps(x,separators=(',',':'))+'\n' for x in rows).encode()
(ROOT/'fixtures/source-cases.jsonl').write_bytes(blob)
meta={'count':len(rows),'bytes':len(blob),'sha256':hashlib.sha256(blob).hexdigest(),'schemas':{str(t):v for t,v in sorted(known.items())},'origin':'Independent source-formula fixture builder; no candidate module imported','seed':'0x20261014'}
(ROOT/'fixtures/SOURCE_FIXTURE_MANIFEST.json').write_text(json.dumps(meta,indent=2)+'\n')
print(json.dumps(meta))
