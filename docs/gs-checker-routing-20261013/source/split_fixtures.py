#!/usr/bin/env python3
"""Mechanical fixture separation: runtime harness must receive inputs only."""
import gzip, hashlib, json
from pathlib import Path
P=Path(__file__).resolve().parent
cases=json.loads(gzip.decompress((P/'oracle-fixtures.json.gz').read_bytes()))['cases']
products={
 'source.inputs.jsonl.gz':[dict((k,v) for k,v in c.items() if k!='expected') for c in cases],
 'source.expected.jsonl.gz':[{'id':c['id'],**{k:v for k,v in c['expected'].items() if k not in ('reference_constructed_packets','constructed_packet_note')}} for c in cases]
}
manifest={}
for name,rows in products.items():
 raw=('\n'.join(json.dumps(r,separators=(',',':')) for r in rows)+'\n').encode()
 with (P/name).open('wb') as f:
  with gzip.GzipFile(filename='',mode='wb',fileobj=f,mtime=0) as z:z.write(raw)
 manifest[name]={'rows':len(rows),'bytes':(P/name).stat().st_size,'gzip_sha256':hashlib.sha256((P/name).read_bytes()).hexdigest(),'raw_sha256':hashlib.sha256(raw).hexdigest()}
(P/'SPLIT_FREEZE.json').write_text(json.dumps(manifest,indent=2)+'\n')
print(json.dumps(manifest,indent=2))
