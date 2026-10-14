"""Second reviewer: raw-body parser from original ObjectProperty/BitMask logic.
Does not import fixture generator, previous contract codec, or candidate implementation.
"""
from pathlib import Path
import json,hashlib,collections,re
P=Path(__file__).parent;C=Path('/tmp/jianxia-mobile-attribute-codec-candidate-20261014');S=Path('/tmp/jianxia-mobile-attribute-contract-20261014/source');W=Path('/tmp/jianxia-mobile-world-codec-candidate-20261014/shared/MobileWorldProtocol')
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
# Manually transcribed from ObjectProperty.InitBuffer switch, and ObjectDef numeric enum.
SHAPES={2:(4,3),3:(4,3),4:(4,3),6:(23,24),7:(23,21),8:(23,21),9:(24,24),10:(25,24),11:(38,80),12:(39,81),13:(38,80)}
source=[]
for x in json.loads((C/'evidence/SOURCE_INDEX.json').read_text()):
 p=C/'evidence/mobile-source'/x['path'];b=p.read_bytes();assert sha(p)==x['sha256'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==x['git_blob_sha1'];assert b==(S/x['path']).read_bytes();source.append(x)
# Also independently anchor the constants/loops to retained source, not fixture metadata.
s=(S/'ObjectProperty.cs').read_text();assert 'public static uint OBJECT_VALUE64_START = 1000u;' in s or re.search(r'OBJECT_VALUE64_START\s*=\s*1000',s)
for a,b in set(SHAPES.values()):assert re.search(r'm_valuesCount32 = '+str(a)+r';\s*m_valuesCount64 = '+str(b)+r';',s)
bm=(S/'BitMask.cs').read_text();assert 'i < m_BitCount' in bm and 'Array[i >> 3], i & 7' in bm
fixture=C/'fixtures/source-cases.jsonl';assert sha(fixture)=='807f644f517d03d1afdfb69bc19bdd4c23ebbb71ad3cb9fde255330e0657355c'
rows=[json.loads(l) for l in fixture.read_text().splitlines()];assert len(rows)==6557 and [r['id'] for r in rows]==[f'c{i:05d}' for i in range(6557)]
def parse(row):
 op=row['opcode'];t=row['object_type'];bits=32 if op in (84,86) else 64;n=SHAPES[t][bits==64];raw=bytes.fromhex(row['body_hex']);guid=int.from_bytes(raw[:8],'little');cursor=8
 assert op in (84,85,86,87) and len(raw)>=8
 if op in (84,85):
  k=(n+7)//8;mask=raw[cursor:cursor+k];assert len(mask)==k;cursor+=k;indices=[i for i in range(n) if mask[i//8]&(1<<(i%8))]
  canon=bytearray(k)
  for i in indices:canon[i//8]|=1<<(i%8)
  canon=bytes(canon);padding=mask!=canon
 else:
  mask=None;indices=[int.from_bytes(raw[cursor:cursor+2],'little')];assert len(raw[cursor:cursor+2])==2 and indices[0]<n;cursor+=2;canon=indices[0].to_bytes(2,'little');padding=False
 values=[]
 for i in indices:
  vraw=raw[cursor:cursor+bits//8];assert len(vraw)==bits//8;cursor+=bits//8;u=int.from_bytes(vraw,'little');signed=int.from_bytes(vraw,'little',signed=True);values.append({'index':i,'raw_hex':f'{u:016x}','signed':str(signed)})
 assert cursor==len(raw)
 encoded=guid.to_bytes(8,'little')+(mask if mask is not None else canon)+b''.join(int(x['raw_hex'],16).to_bytes(bits//8,'little') for x in values)
 canonical=guid.to_bytes(8,'little')+canon+b''.join(int(x['raw_hex'],16).to_bytes(bits//8,'little') for x in values)
 d={'id':row['id'],'opcode':op,'object_type':t,'guid_raw_hex':f'{guid:016x}','body_hex':encoded.hex(),'canonical_body_hex':canonical.hex(),'mask_hex':None if mask is None else mask.hex(),'values':values,'notifications':[x['index']+(1000 if op==85 else 0) for x in values] if op<86 else []}
 assert row==dict(d,has_padding_bits=padding),(row['id'],'fixturesemantic')
 return d
expected=[parse(row) for row in rows]
(P/'INDEPENDENT_EXPECTED.jsonl').write_text(''.join(json.dumps(x,separators=(',',':'))+'\n' for x in expected))
actuals=[]
for name in ['actual-debug-final.jsonl','actual-release-final.jsonl']:
 p=C/'artifacts'/name;assert sha(p)=='e88045a32e838878269f979512aa66000b3439622fc66897c79268011698b152';a=[json.loads(l) for l in p.read_text().splitlines()];assert a==expected;actuals.append({'path':str(p),'sha256':sha(p),'cases':len(a),'fullObjectEquality':True})
# Ensure exhaustive singleton boundary coverage for every valid source slot and each opcode.
coverage=set()
for row in rows:
 if len(row['values'])==1:coverage.add((row['object_type'],row['opcode'],row['values'][0]['index'],int(row['values'][0]['raw_hex'],16)))
for t,counts in SHAPES.items():
 for op in (84,85,86,87):
  bits=32 if op in (84,86) else 64
  for i in range(counts[bits==64]):
   for v in [0,1,2**(bits-1)-1,2**(bits-1),2**bits-1]:assert (t,op,i,v) in coverage
world=[]
for x in json.loads((C/'evidence/WORLD_DEPENDENCY_IDENTITY.json').read_text())['files']:
 a=C/'shared/MobileWorldProtocol'/x['path'];b=W/x['path'];assert a.read_bytes()==b.read_bytes();assert sha(a)==x['sha256'];world.append(x)
pins=[]
for base in ['shared/MobileAttributeProtocol','tests/MobileAttributeProtocol.Tests']:
 for f in sorted((C/base).rglob('*')):
  if f.is_file() and 'obj' not in f.parts and f.suffix in ('.cs','.csproj','.dll'):pins.append({'path':str(f.relative_to(C)),'sha256':sha(f)})
result={'pass':True,'sourceFileIdentities':len(source),'sourceFixtures':6557,'fullFieldComparisons':actuals,'everySlotFiveBoundaryRawValuesAcrossAll11SchemasAnd4Opcodes':True,'paddingCases':sum(x['has_padding_bits'] for x in rows),'knownTargetTypeOutOfBand':True,'worldDependencySameBytes':world,'candidatePins':pins,'sourceExpectedSha256':sha(P/'INDEPENDENT_EXPECTED.jsonl'),'scope':'No SDK or PE execution by reviewer; original source static semantics and recorded actual comparisons'}
(P/'REVIEW_RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k not in ('worldDependencySameBytes','candidatePins')}))
if __name__!='__main__':raise RuntimeError('standalone reviewer only')
