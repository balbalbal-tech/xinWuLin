#!/usr/bin/env python3
"""Read frozen-form input only and derive expected from independent source spec."""
import gzip,json,pathlib
from integration_spec import run
from build_inputs import write
H=pathlib.Path(__file__).resolve().parent

def rows(p):
    with gzip.open(p,'rt') as f:
        for line in f:yield json.loads(line)

def main():
    index=[]
    for group in ('source','instrumentation'):
        output=[]
        for c in rows(H/f'{group}.inputs.jsonl.gz'):
            e=run(c);output.append(e);ev=[v for s in e['steps'] for v in s['events']]
            index.append({'id':c['id'],'class':c['class'],'ticks':sum(o['kind']=='tick' for o in c['operations']),
                'reads':sum(x['event']=='read' for x in ev),'aoi_entries':sum(x['event']=='aoi64844a' for x in ev),
                'aoi_returns':sum(x['event']=='aoi_return' for x in ev),
                'aoi_sends':sum(x['event']=='direct130b20' and 'same_aoi_backing' in x for x in ev),
                'self34':sum(x['event']=='direct130b20' and 'same_aoi_backing' not in x and x['packet_hex'].startswith('34') for x in ev),
                'direct88':sum(x['event']=='direct130b20' and x['packet_hex'].startswith('88') for x in ev),
                'errors':[s['error'] for s in e['steps'] if s['error']]})
            if c['class']!='new-boundary-probe':assert not index[-1]['errors'],index[-1]
        write(H/f'{group}.expected.jsonl.gz',output)
    (H/'CASE_INDEX.json').write_text(json.dumps(index,indent=2)+'\n')
    summary={'cases':len(index),'class_counts':{k:sum(c['class']==k for c in index) for k in sorted({c['class'] for c in index})}}
    for key in ['ticks','reads','aoi_entries','aoi_returns','aoi_sends','self34','direct88']:summary[key]=sum(c[key] for c in index)
    summary['errors']={c['id']:c['errors'] for c in index if c['errors']}
    (H/'GENERATION.json').write_text(json.dumps(summary,indent=2)+'\n');print(json.dumps(summary,indent=2))
if __name__=='__main__':main()
