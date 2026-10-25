"""Data-only authoring: inputs.json newly-read.json still-rejected.json skills.txt output.json.gz."""
import gzip,hashlib,json,pathlib,sys
inputs={s['upstreamPath']:s for s in json.loads(pathlib.Path(sys.argv[1]).read_bytes())};new=json.loads(pathlib.Path(sys.argv[2]).read_bytes());errors={(s['source'],s['level']):s['reason'] for s in json.loads(pathlib.Path(sys.argv[3]).read_bytes())}
master=pathlib.Path(sys.argv[4]).read_bytes();assert hashlib.sha256(master).hexdigest()=='6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5'
byid={int(line.split(b'\t')[0]):(i+1,line) for i,line in enumerate(master.splitlines()) if line.split(b'\t')[0].isdigit()};rows=[];seen=set()
assert {tuple(item['sourceSkillIds']) for item in new}=={(1793,),(30023,)}
assert sum(len(item['levels']) for item in new)==40
for item in new:
 src=inputs[item['source']];assert src['sha256']==item['sha256'];mapped={l['level']:l['records'] for l in item['levels']}
 for id in item['sourceSkillIds']:
  assert id not in seen and id in src['sourceSkillIds'];seen.add(id)
  line,raw=byid[id];maximum=int(raw.split(b'\t')[2]);levels=[]
  for n in range(1,maximum+1):
   levels.append(dict(level=n,status='literal-pinned-lua4-setmap-v4-data-only' if n in mapped else 'unsupported-finite-integer-helper-domain',reason='' if n in mapped else errors[(item['source'],n)],records=mapped.get(n,[])))
  rows.append(dict(sourceSkillId=id,sourceLine=line,rawRowSha256=hashlib.sha256(raw).hexdigest(),maxLevel=maximum,script={k:src[k] for k in ['upstreamPath','gitBlob','sha256','bytes']},levels=levels,execution='not-admitted-by-this-data'))
payload=dict(schemaVersion=1,authority='source-lua4-map-order-cohort-not-runtime-admission',parser='integer-points-signed-int32-helper-lua4-map-order-v4',previousParser='integer-points-signed-int32-helper-observable-shapes-v3',nativeDerivedElfSha256='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',recordFieldsPerFlush=31,sourceRepository='balbalbal-tech/gs',sourceCommit='5988037fa7f800370581c30c23d3b12a37655a9c',sourceIndexSha256='0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c',masterSha256=hashlib.sha256(master).hexdigest(),helperSha256='1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818',rows=sorted(rows,key=lambda x:x['sourceSkillId']),runtimeAdmissionChanged=False)
pathlib.Path(sys.argv[5]).write_bytes(gzip.compress(json.dumps(payload,ensure_ascii=False,separators=(',',':')).encode(),mtime=0))
