"""Select versioned Int32 cohorts from checked reader output and historical inventories.
Usage: materialize_shards.py <checked-new-records.json> <pilot.json> <output-directory> <baseline inventories...>
No Lua or arithmetic evaluation; duplicate IDs and unmatched source identities fail closed.
"""
import gzip,hashlib,json,pathlib,sys
new={s['source']:s for s in json.loads(pathlib.Path(sys.argv[1]).read_bytes())}
pilot=json.loads(pathlib.Path(sys.argv[2]).read_bytes());seen={r['sourceSkillId']:r for r in pilot['rows']};out=pathlib.Path(sys.argv[3]);out.mkdir(parents=True,exist_ok=True);summary=[]
for arg in sys.argv[4:]:
 path=pathlib.Path(arg);raw=path.read_bytes();data=gzip.decompress(raw) if path.suffix=='.gz' else raw;baseline=json.loads(data);rows=[]
 for row in baseline['rows']:
  old=row['levels'];source=(row.get('script') or {}).get('upstreamPath');id=row['sourceSkillId']
  if not old or any(l['reason']!='literal_skill_unsupported:integer_domain' for l in old) or source not in new:continue
  if id in seen:
   previous=seen[id]
   assert all(previous[k]==row[k] for k in ['sourceLine','rawRowSha256','maxLevel','script']),('duplicate identity drift',id)
   continue
  body=new[source];assert body['sha256']==row['script']['sha256'] and id in body['sourceSkillIds']
  levels={l['level']:l for l in body['levels']};assert all(l['level'] in levels for l in old)
  seen[id]=row;rows.append(dict(sourceSkillId=id,sourceLine=row['sourceLine'],rawRowSha256=row['rawRowSha256'],maxLevel=row['maxLevel'],script=row['script'],previousStatus='integer_domain-under-million-v1',levels=[levels[l['level']] for l in old],execution='not-admitted-by-this-data'))
 if not rows:continue
 name=path.name.removesuffix('.gz').replace('literal-levels.','literal-levels.int32-')+'.gz'
 artifact=dict(schemaVersion=1,authority='source-line-int32-cohort-not-runtime-admission',parser='integer-points-signed-int32-default-or-explicit-Line-v2',baselineFile=path.name,baselineSha256=hashlib.sha256(raw).hexdigest(),baselineCanonicalSha256=hashlib.sha256(data).hexdigest(),baselineSourceInventories={k:v for k,v in baseline.items() if k in ['inventory','sourceInventory','additionalSourceInventory','thirdSourceInventory']},sourceIndex=baseline.get('sourceIndex',{'path':'config/skills/source-script-index-v1.json','sha256':'0a3d2228f6fdf29436847073a1d729f634d3c92ab3e56b38ec551aad2254bd0c'}),table=baseline['table'],helper=baseline['helper'],rows=rows,runtimeAdmissionChanged=False)
 canonical=json.dumps(artifact,ensure_ascii=False,separators=(',',':')).encode();payload=gzip.compress(canonical,mtime=0);(out/name).write_bytes(payload)
 summary.append(dict(file=name,rows=len(rows),levels=sum(len(r['levels']) for r in rows),sourceSkillIds=[r['sourceSkillId'] for r in rows],sha256=hashlib.sha256(payload).hexdigest(),bytes=len(payload),canonicalSha256=hashlib.sha256(canonical).hexdigest(),canonicalBytes=len(canonical)))
print(json.dumps(dict(shards=summary,totalRows=sum(x['rows'] for x in summary),totalLevels=sum(x['levels'] for x in summary),pilotExcluded=sorted(r['sourceSkillId'] for r in pilot['rows']),duplicateCohorts=0),ensure_ascii=False,indent=2))
