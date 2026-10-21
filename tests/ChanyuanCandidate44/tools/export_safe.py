#!/usr/bin/env python3
"""Export only named safe results from an existing run; never execute a Host or touch saves."""
from pathlib import Path
import sys,json,hashlib,base64,collections
if len(sys.argv)!=4 or sys.argv[1]not in('MixedCold','FourRootMixed','TypedForeignCold'):raise SystemExit('kind_existing_result_fresh_safe_output_required')
kind=sys.argv[1];src=Path(sys.argv[2]).resolve(strict=True);out=Path(sys.argv[3]).resolve();here=Path(__file__).resolve().parents[1]
def overlap(a,b):return a==b or a in b.parents or b in a.parents
if out.exists()or overlap(src,out)or overlap(out,here):raise SystemExit('fresh_disjoint_safe_output_required')
names=['PUBLIC_RESULT.json']if kind in('MixedCold','TypedForeignCold')else['actual2367-window-interruption.json','STOPPED_GAMEPLAY_PROJECTION.json','actual110-equip-interruption.json','wire.jsonl','source-idle.json','actual110-accepted-window.json','current44-primary-result.json','actual45-final-tick.json','actual45-created-prefix.json','target-readiness.json','restart-final-cold-result.json']
forbidden={'password','contacttoken','token','resumetoken','accesstoken','refreshtoken','secret','accounts','account','authentication','privatekey'}
def check(x,depth=0):
 if depth>64:raise SystemExit('public_json_too_deep')
 if isinstance(x,dict):
  for k,v in x.items():
   if k.lower()in forbidden:raise SystemExit('sensitive_key_rejected')
   check(v,depth+1)
 elif isinstance(x,list):
  for v in x:check(v,depth+1)
 elif isinstance(x,str)and x.lstrip().startswith(('{','[')):
  try:v=json.loads(x)
  except json.JSONDecodeError:return
  check(v,depth+1)
sha=lambda b:hashlib.sha256(b).hexdigest()
allowed={82,98,106,99,417,47,49,187,85,188,193,194,195,197,176};retained=[];frames=[]
for name in names:
 p=src/name
 if p.is_symlink()or not p.is_file()or p.stat().st_size>8*1024*1024:raise SystemExit('bounded_plain_public_file_required')
 data=p.read_bytes()
 if name=='wire.jsonl':
  rows=[json.loads(x)for x in data.decode().splitlines()]
  for row in rows:
   if set(row)!={'Upload','Timestamp','Opcode','payloadBase64'}or row['Opcode']not in allowed:raise SystemExit('unsafe_or_unexpected_wire_envelope')
   if not isinstance(row['Upload'],bool)or not isinstance(row['Timestamp'],int):raise SystemExit('wire_shape')
   base64.b64decode(row['payloadBase64'],validate=True)
  frames=rows
 else:check(json.loads(data))
 retained.append((name,data))
# Validate every source before creating output; preserve original bytes of these already-safe files.
out.mkdir(parents=True)
for name,data in retained:(out/name).write_bytes(data)
for name,data in retained:
 if(src/name).read_bytes()!=data:raise SystemExit('source_public_file_changed_during_export')
result={'status':'READONLY_EXPORT_OF_EXISTING_RESULT_NOT_A_NEW_TEST','kind':kind,'rawAuthOrSaveCopied':False,'excludedOpcodes':[2432,2433,2434,2961],'wireFrames':len(frames),'opcodeCounts':dict(collections.Counter(r['Opcode']for r in frames)),'unchangedSafeFileBytes':[{'path':n,'bytes':len(b),'sha256':sha(b)}for n,b in retained],'sourceUnchangedAfter':True,'scope':'Only explicit safe top-level outputs. Original run/save/authentication files are not enumerated or copied. No game/constructor executes.'}
(out/'EXPORT_RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print('SAFE_EXISTING_RESULT_EXPORT '+kind+' files='+str(len(retained))+' frames='+str(len(frames)))
