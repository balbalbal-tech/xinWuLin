"""Export only selected test summaries and non-payload wire indices.

Never copy saved accounts, private projections, raw wire/2961 capabilities,
or the unfiltered actual log. This does not turn a failed run into a pass.
"""
from pathlib import Path
import base64,hashlib,json,sys
private,out,log=map(Path,sys.argv[1:4])
out.mkdir(parents=True,exist_ok=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def scan(v):
 if isinstance(v,dict):
  for k,x in v.items():
   assert not any(w in k.lower() for w in ('password','credential','capability','token','secret','authorization','accountname','payloadbase64','contact','access','refresh','request')),k
   scan(x)
 elif isinstance(v,list):
  for x in v:scan(x)
def put(name,value):
 scan(value);(out/name).write_text(json.dumps(value,ensure_ascii=False,indent=2)+'\n')
if log.exists():
 lines=[x for x in log.read_text().splitlines() if x.startswith(('PASS ','PASS44_POLICY_WIRE ','FINALPASS ','LIUHE44_POLICY_SOURCE_LINKED_RECEIVERS_PASS '))]
 if any(x.startswith('Unhandled exception.') for x in log.read_text().splitlines()):lines.append('EXCEPTION_PRESENT_DETAILS_RETAINED_PRIVATELY')
 (out/'SELECTED_LOG.txt').write_text('\n'.join(lines)+'\n')
if private.exists():
 for name in ('summary.json','health-observation-boundary.json'):
  p=private/name
  if p.is_file():
   value=json.loads(p.read_text());put(name,value)
 # Source-health rows contain selected immutable scalar diagnostics. Preserve
 # only their file hash here; full source observations remain private for review.
 health=private/'health-observations.jsonl'
 if health.exists():put('HEALTH_RAW_HASH_ONLY.json',{'bytes':health.stat().st_size,'sha256':sha(health),'contentsCopied':False})
 frames=[];sources=[]
 for p in sorted(private.glob('*wire.jsonl')):
  count=0
  for line in p.read_text().splitlines():
   if not line.strip():continue
   v=json.loads(line);raw=base64.b64decode(v['payloadBase64'],validate=True);count+=1
   frames.append({'source':p.name,'ordinal':count,'upload':v['Upload'],'timestamp':v['Timestamp'],'opcode':v['Opcode'],'payloadBytes':len(raw),'payloadSha256':hashlib.sha256(raw).hexdigest()})
  sources.append({'name':p.name,'frames':count,'sha256':sha(p),'rawExcluded':True})
 if sources:put('WIRE_INDEX_NO_PAYLOAD.json',{'sources':sources,'frames':frames})
 projections=[]
 for name in ('cold-before-stop.private.json','cold-after-stop.private.json','cold-durable-stop.private.json','cold-after-load.private.json'):
  p=private/name
  if p.exists():projections.append({'name':name,'bytes':p.stat().st_size,'sha256':sha(p)})
 if projections:put('COLD_PROJECTION_HASHES_ONLY.json',{'files':projections,'allFourPresent':len(projections)==4,'allAvailableEqual':len({x['sha256'] for x in projections})==1,'contentsCopied':False})
put('EXPORT_BOUNDARY.json',{'status':'SAFE_DERIVED_NOT_TEST_VERDICT','savedAccountsIncluded':False,'rawPayloadsIncluded':False,'onlyKnownSummaryFilesCopied':True,'warnings':['Original summary helper-v4 prose is historical. Actual source is the v3 exact two-writer helper, pinned by the enclosing handoff.','Only the enclosing run exit/assertions establish a pass. This exporter does not validate gameplay.']})
print('SAFE_DERIVED_EXPORT_COMPLETE_NO_RAW_PAYLOADS_OR_SAVES')
