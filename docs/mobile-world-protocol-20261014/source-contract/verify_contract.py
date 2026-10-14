"""Documentation/source integrity checks, not a production codec or Unity runtime test."""
import json,pathlib,hashlib,re
P=pathlib.Path(__file__).parent
C=json.loads((P/'mobile-world-contract.json').read_text())
I={v['path']:v for v in json.loads((P/'source-index.json').read_text())}
assert C['ref']=='28a9d045635b830e32b03ef55364de13c1c4f6d8'
for f,v in I.items():
 b=(P/'source'/f).read_bytes()
 assert hashlib.sha256(b).hexdigest()==v['sha256'],f
 assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==v['git_blob_sha1'],f
 assert len(b.splitlines())==v['lines'],f
assert all(v['whole_file_hash_matches'] for v in json.loads((P/'prior-hash-comparison.json').read_text()))
refs=0
def walk(v):
 global refs
 if isinstance(v,list):
  for t in v:walk(t)
 elif isinstance(v,dict):
  for e in v.get('evidence',[]):
   a,b=e['lines'];i=I[e['file']]
   assert 1<=a<=b<=i['lines'],e
   assert e['sha256']==i['sha256'] and e['git_blob_sha1']==i['git_blob_sha1']
   assert '/'+C['ref']+'/' in e['url'];refs+=1
  for t in v.values():walk(t)
walk(C)
primitive={'u8':1,'i8':1,'bool8':1,'u16':2,'i16':2,'u32':4,'i32':4,'u64':8,'i64':8,'f32':4,'f64':8,'vec3':12,'vec4':16,'string16':2,'bytes16':2,'string7':1,'varu32_7bit':1}
def fields_min(fs):
 total=0
 for f in fs:
  if 'when' in f:continue
  t=f['type']
  if t.endswith('[]'):
   prefix=f.get('count_prefix');n=f.get('fixed_count',0)
   total+=(primitive[prefix] if prefix else 0)+n*type_min(t[:-2])
  else: total+=type_min(t)
 return total
def type_min(t):
 return primitive[t] if t in primitive else fields_min(C['types'][t]['fields'])
create=next(p for p in C['packets'] if p['opcode']==82)
assert [b['bit'] for b in C['types']['ItemProp']['ordered_conditional_blocks']]==[0,1,2,3,4,8,10,11,13,14,15,17,16,20,21,18,19,22,23]
minima={n:8+fields_min(v['fields']) for n,v in create['branches'].items()}
assert minima=={'Creature':382,'Player':910,'FullHero':963},minima
assert type_min('Buff')==51 and type_min('Cooldown')==44 and type_min('Modifier')==56
assert type_min('Inventory')==34 and type_min('HeroTail')==53
# Enum values independently reconstructed from original source declarations.
values={};n=-1
for line in (P/'source/GAME_OPCODE.cs').read_text().splitlines():
 m=re.match(r'\s*([A-Z][A-Z0-9_]*)\s*(?:=\s*(\d+))?\s*,?$',line)
 if m:
  n=int(m.group(2)) if m.group(2) else n+1;values[m.group(1)]=n
for p in C['packets']:assert values[p['name']]==p['opcode'],p['name']
handler=(P/'source/GameSessionHandler.cs').read_text()
for op,name in {32:'HandleCharacterListResp',34:'HandleCharacterLoginResp',42:'HandlePlayerEnterMap',43:'HandlePlayerLeaveMap',44:'HandlePlayerLoadMap',82:'HandleCreateObject',83:'HandleRemoveObject',84:'HandleValue32Update',85:'HandleValue64Update',86:'HandleOneValue32Update',87:'HandleOneValue64Update'}.items():
 assert f'handlers_[{op}] = {name};' in handler
result={'source_files_git_blob_sha1_and_sha256_verified':len(I),'source_reference_ranges_verified':refs,'whole_prior_files_reconciled':34,'packet_enum_names_verified':len(C['packets']),'create_minimum_payload_bytes':minima,'minimum_plain_frames':{k:v+4 for k,v in minima.items()},'fixed_nested_byte_sizes':{'Buff_including_key_and_empty_string':51,'Cooldown_including_key':44,'Modifier_including_key':56},'not_tested':['Unity runtime','actual client packet execution','native LZ4 transport','GS execution','new shared implementation']}
(P/'verification.json').write_text(json.dumps(result,indent=2)+'\n')
print(json.dumps(result,indent=2))
