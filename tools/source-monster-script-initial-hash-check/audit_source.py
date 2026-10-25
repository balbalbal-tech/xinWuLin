#!/usr/bin/env python3
"""Independent original-byte audit for the one new NPC field, never executes GS/Lua."""
import hashlib,json,sys
from pathlib import Path
sha=lambda b:hashlib.sha256(b).hexdigest()
b=Path(sys.argv[1]).read_bytes();assert sha(b)=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47'
assert b.decode('gbk').encode('gbk')==b
lines=b.split(b'\r\n');headers=[x.decode('gbk')for x in lines[0].split(b'\t')]
assert len(headers)==54 and headers[0]=='模板名字'and headers[52]=='行为树脚本'and headers[47]=='BodyRadius'
def folded_hash(raw):
 p=raw[:79];f=bytes(x+32 if 65<=x<=90 else 92 if x==47 else x for x in p);s=0
 for i,c in enumerate(f,1):
  s=(s+i*(c if c<128 else c-256))&0xffffffff
  if s>=0x8000000b:s-=0x8000000b
  s=(-17*s)&0xffffffff
 return p,f,(s^0x12345678)if p else 0
rows=[];digest=[];body=[]
for line,raw in enumerate(lines[1:],2):
 if not raw:continue
 cells=raw.split(b'\t');assert len(cells)==54 and not any(b'\0'in c for c in cells)
 name=cells[0];script=cells[52];p,f,h=folded_hash(script)
 state='EmptyNameSkipped'if not name else 'Over63ByteNameSkipped'if len(name)>63 else 'PassesNamePreludeOnly'
 digest.append(f'{line}:{name.hex()}:{script.hex()}:{p.hex()}:{f.hex()}:{h}:{state}\n')
 if script:rows.append(dict(line=line,name=name.decode('gbk'),rawBytesHex=script.hex(),rawAi=cells[23].decode('gbk'),namePreludeStatus=state,initialHashBitsIfProducerReached=h))
 if cells[47]:body.append(dict(line=line,name=name.decode('gbk'),rawColumn44=cells[43].decode('gbk'),rawColumn46=cells[45].decode('gbk'),rawColumn47=cells[46].decode('gbk'),rawColumn48=cells[47].decode('gbk')))
named=[r for r in rows if r['namePreludeStatus']=='PassesNamePreludeOnly'];assert len(digest)==4952 and len(rows)==103 and len(named)==102
assert sum(r['rawAi']=='32'for r in named)==101 and len(set(r['rawBytesHex']for r in named))==76
hash_groups={}
for r in named:hash_groups.setdefault(r['initialHashBitsIfProducerReached'],set()).add(r['rawBytesHex'])
r=dict(status='PASS',sourceRows=len(digest),rawNonempty=len(rows),namedNonempty=len(named),ai32=sum(r['rawAi']=='32'for r in named),excludedNonempty=len(rows)-len(named),distinctNamedReferences=len(set(r['rawBytesHex']for r in named)),namedMaximumRawBytes=max(len(r['rawBytesHex'])//2 for r in named),namedProjectedZeroHashes=sum(r['initialHashBitsIfProducerReached']==0 for r in named),distinctTextHashCollisions=sum(len(v)>1 for v in hash_groups.values()),allOriginalBytesGbkRoundTrip=True,projectionSha256=sha(''.join(digest).encode()),nonemptyRows=rows,exactNeighborHeaders=[dict(nativeColumn=i+1,managedIndex=i,header=headers[i])for i in range(43,54)],bodyRadiusBoundaryRows=body,bodyRadiusMappingEstablished=False,originalExecuted=False)
Path(sys.argv[2]).write_text(json.dumps(r,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in r.items()if k not in ('nonemptyRows','bodyRadiusBoundaryRows','exactNeighborHeaders')},indent=2))
