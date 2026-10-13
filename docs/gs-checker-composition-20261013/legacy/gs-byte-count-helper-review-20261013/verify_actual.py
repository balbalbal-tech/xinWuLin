#!/usr/bin/env python3
"""Independent exact full-view comparison. No SDK and no candidate-code import.
Only the runtime runner may write actual; this file never synthesizes actual stores.
"""
import argparse,gzip,hashlib,itertools,json,pathlib,sys
P=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser(description=__doc__);p.add_argument('actual',type=pathlib.Path);p.add_argument('--output',type=pathlib.Path);a=p.parse_args()
def sh(b): return hashlib.sha256(b).hexdigest()
try:
 stats=json.loads((P/'ORACLE_STATS.json').read_text()); frozen=json.loads((P/'FREEZE.json').read_text())
 for row in frozen['files']:
  file=P.parent/row['path']; b=file.read_bytes(); assert len(b)==row['size'] and sh(b)==row['sha256'],f'Frozen dependency changed: {file}'
 z=(P/'oracle.jsonl.gz').read_bytes(); raw=gzip.decompress(z)
 assert sh(z)==stats['sha256Gzip'] and sh(raw)==stats['sha256Raw'],'Fixture dual hash mismatch'
 actualz=a.actual.read_bytes(); actualraw=gzip.decompress(actualz)
 fixtures=[json.loads(line) for line in raw.splitlines()]; actuals=[json.loads(line) for line in actualraw.splitlines()]
 assert len(fixtures)==stats['cases'],'Frozen oracle row count mismatch'
 assert len(actuals)==len(fixtures),f'Actual row count {len(actuals)} != {len(fixtures)}'
 seen=set(); calls=0; accepted=0
 for e,x in zip(fixtures,actuals):
  assert set(x)=={'id','steps'},f'Unexpected actual schema for {x.get("id")}'
  assert x['id']==e['id'],f'Expected id {e["id"]}, found {x["id"]}'
  assert x['id'] not in seen,'Duplicate actual ID'; seen.add(x['id'])
  assert isinstance(x['steps'],list) and len(x['steps'])==len(e['calls'])==len(e['expected']),f'Step count mismatch {x["id"]}'
  for i,(ee,xx) in enumerate(zip(e['expected'],x['steps'])):
   assert set(xx)=={'returned','afterHex'},f'Unexpected actual step schema {x["id"]}/{i}'
   assert type(xx['returned']) is int and xx['returned']==ee['returned'],f'Return mismatch {x["id"]}/{i}: {xx["returned"]} != {ee["returned"]}'
   assert isinstance(xx['afterHex'],str) and len(xx['afterHex'])==896,f'448B actual shape mismatch {x["id"]}/{i}'
   eb=bytes.fromhex(ee['afterHex']); xb=bytes.fromhex(xx['afterHex'])
   if eb!=xb:
    diffs=[{'offset':hex(k),'expected':f'{u:02x}','actual':f'{v:02x}'} for k,(u,v) in enumerate(zip(eb,xb)) if u!=v]
    raise AssertionError(f'Full-view mismatch {x["id"]}/{i}: {diffs[:16]}')
   calls+=1;accepted+=xx['returned']
 assert calls==stats['calls'] and accepted==stats['acceptedCalls']
 out={'result':'PASS','scope':'Dynamic final state and return only; source write order is separately audited against actual IL. No dynamic store trace claimed.','cases':len(fixtures),'calls':calls,'acceptedCalls':accepted,'bytesCompared':calls*448,'actualPath':str(a.actual.resolve()),'actualGzipSha256':sh(actualz),'actualRawSha256':sh(actualraw),'fixtureGzipSha256':sh(z),'fixtureRawSha256':sh(raw)}
 rc=0
except Exception as e:
 out={'result':'FAIL','error':str(e),'actualPath':str(a.actual)};rc=1
if a.output: a.output.write_text(json.dumps(out,indent=2)+'\n')
print(json.dumps(out,indent=2));sys.exit(rc)
