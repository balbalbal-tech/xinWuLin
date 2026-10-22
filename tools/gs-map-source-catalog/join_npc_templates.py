"""Read-only original byte key joins. A hash is NOT a mobile/network template ID."""
from pathlib import Path
import os,json,gzip,hashlib,collections
P=Path(os.environ.get('GS_SPAWN_AUDIT_DIR',str(Path(__file__).resolve().parent)))
def h(b):
 if not b:return 0
 a=0
 for i,c in enumerate(b,1):
  if 65<=c<=90:c+=32
  if c>=128:c-=256
  a=(a+c*i)&0xffffffff
  if a>=0x8000000b:a-=0x8000000b
  a=(-17*a)&0xffffffff
 return a^0x12345678
raw=gzip.decompress((P/'raw/npcs.original.txt.gz').read_bytes());assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()=='5e5d855977571fe3d577b615a24ab88ab1d15c57'
lines=raw.splitlines(keepends=True);keys={};hashed=collections.defaultdict(list)
for i,line in enumerate(lines[1:],2):
 cells=line.rstrip(b'\r\n').split(b'\t');key=cells[0];r=dict(physicalLine=i,rawRowIncludingNewlineSha256=hashlib.sha256(line).hexdigest(),cells=[x.decode('gbk',errors='backslashreplace') for x in cells]);keys.setdefault(key,[]).append(r);hashed[h(key)].append((key,i))
used=collections.defaultdict(set)
for mid,rs in json.load(gzip.open(P/'all-dynamic-spawn-records.json.gz','rt')).items():
 for r in rs:
  key=r['templateKey'].encode('gbk');assert key.decode('gbk')==r['templateKey'];used[key].add('dynamic DAT')
for r in json.load(gzip.open(P/'region-catalog.json.gz','rt')):
 for npc in r.get('fixedRecords') or []:used[bytes.fromhex(npc['templateKeyHex'])].add('decoded fixed region')
result=[]
for key,uses in sorted(used.items()):
 rows=keys.get(key,[]);lookup=hashed[h(key)];result.append(dict(templateKey=key.decode('gbk',errors='backslashreplace'),templateKeyHex=key.hex(),uses=sorted(uses),nativeHashUint32=h(key),nativeHashHex=f'0x{h(key):08x}',sourceTemplateRows=rows,allNpcRowsWithSameHash=[dict(keyHex=k.hex(),physicalLine=i) for k,i in lookup],joinStatus='unique raw key and unique native hash' if len(rows)==len(lookup)==1 else 'requires duplicate/hash/default-template review',mobileTemplateId=None))
(P/'source-npc-template-joins.json.gz').write_bytes(gzip.compress(json.dumps(dict(npcsSourceBlob='5e5d855977571fe3d577b615a24ab88ab1d15c57',hashEvidence='native-loader-audit/name-hash.asm:0x4b306a',templates=result),ensure_ascii=False,separators=(',',':')).encode(),mtime=0))
summary=dict(referencedUniqueKeys=len(result),uniqueRawKeyAndHash=sum(x['joinStatus']=='unique raw key and unique native hash' for x in result),missingRawKeys=sum(not x['sourceTemplateRows'] for x in result),multipleRawKeyRows=sum(len(x['sourceTemplateRows'])>1 for x in result),ambiguousNativeHashes=sum(len(x['allNpcRowsWithSameHash'])>1 for x in result),allNpcsPhysicalDataRows=len(lines)-1)
(P/'evidence/npc-template-join-summary.json').write_text(json.dumps(summary,indent=2));print(summary)
