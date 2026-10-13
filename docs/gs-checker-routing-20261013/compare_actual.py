#!/usr/bin/env python3
from pathlib import Path
import argparse,gzip,json,hashlib,sys
p=argparse.ArgumentParser();p.add_argument('expected',type=Path);p.add_argument('actual',type=Path);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
def load(p):
 rows=[json.loads(x) for x in gzip.open(p,'rt')];assert rows, 'empty records'
 assert len(set(x['id'] for x in rows))==len(rows),'duplicate ids'
 return rows
e=load(a.expected);v=load(a.actual);diff=[]
if len(e)!=len(v):diff.append({'kind':'row_count','expected':len(e),'actual':len(v)})
for i,(x,y) in enumerate(zip(e,v)):
 if x!=y:
  keys=sorted(k for k in set(x)|set(y) if x.get(k)!=y.get(k));ev=None
  if 'events' in keys:
   for j,(ex,ac) in enumerate(zip(x['events'],y['events'])):
    if ex!=ac:ev={'index':j,'expected':ex,'actual':ac};break
   if ev is None:ev={'expected_count':len(x['events']),'actual_count':len(y['events'])}
  diff.append({'row':i,'id':x['id'],'keys':keys,'first_event_difference':ev})
r={'result':'PASS' if not diff else 'FAIL','rows':len(v),'raw_reads':sum(sum(t['event']=='read' for t in x['events']) for x in v),'direct_boundaries':sum(sum(t['event']=='direct130b20' for t in x['events']) for x in v),'aoi_boundaries':sum(sum(t['event']=='aoi64844a' for t in x['events']) for x in v),'expected_sha256':hashlib.sha256(a.expected.read_bytes()).hexdigest(),'actual_sha256':hashlib.sha256(a.actual.read_bytes()).hexdigest(),'differences':diff}
a.output.write_text(json.dumps(r,indent=2)+'\n');print(json.dumps({k:v for k,v in r.items() if k!='differences'}));sys.exit(bool(diff))
