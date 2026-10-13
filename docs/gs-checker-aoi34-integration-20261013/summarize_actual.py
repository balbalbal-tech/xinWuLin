#!/usr/bin/env python3
"""Measure executed traces only; does not read oracle expected or source models."""
import argparse,gzip,json,pathlib
ap=argparse.ArgumentParser();ap.add_argument('--actual-root',type=pathlib.Path,required=True);ap.add_argument('--output',type=pathlib.Path,required=True);a=ap.parse_args();cases=[]
for group in ['source','instrumentation']:
 with gzip.open(a.actual_root/(group+'.actual.jsonl.gz'),'rt') as f:
  for line in f:
   c=json.loads(line);es=[e for s in c['steps'] for e in s['events']];sends=[e for e in es if e['event']=='direct130b20'];aoi=[e for e in sends if 'same_aoi_backing' in e]
   assert all(e['same_aoi_backing'] is True for e in aoi)
   for e in es:
    assert all(len(bytes.fromhex(v))==448 for v in e['state']['checkers'].values())
   cases.append(dict(id=c['id'],group=group,steps=len(c['steps']),ticks=sum(s['kind']=='tick' for s in c['steps']),reads=sum(e['event']=='read' for e in es),aoi_entries=sum(e['event']=='aoi64844a' for e in es),aoi_returns=sum(e['event']=='aoi_return' for e in es),aoi_sender_calls=len(aoi),same_backing_checks=len(aoi),direct88=sum(e['packet_hex'].startswith('88') for e in sends),self34=sum(e['packet_hex'].startswith('34') and 'same_aoi_backing' not in e for e in sends),packet_lengths=sorted(set(e['length'] for e in sends)),errors=[s['error'] for s in c['steps'] if s['error'] is not None]))
metrics=['steps','ticks','reads','aoi_entries','aoi_returns','aoi_sender_calls','same_backing_checks','direct88','self34'];out=dict(case_count=len(cases),totals={k:sum(c[k] for c in cases) for k in metrics},cases=cases);a.output.write_text(json.dumps(out,indent=2)+'\n');print(json.dumps({k:v for k,v in out.items() if k!='cases'},indent=2))
