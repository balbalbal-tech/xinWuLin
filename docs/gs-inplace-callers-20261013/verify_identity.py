#!/usr/bin/env python3
from pathlib import Path
import argparse,json,hashlib
p=argparse.ArgumentParser();p.add_argument('--logs',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
b=json.loads((a.logs/'baseline.il.json').read_text());c=json.loads((a.logs/'candidate.il.json').read_text())
def methodmap(data,assembly):
 return {(m['type'],m['signature']):json.loads(json.dumps(m['instructions']).replace(', '+assembly+', Version=0.0.0.0, Culture=neutral, PublicKeyToken=null',', SELF, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null')) for m in data['methods']}
bm=methodmap(b,'GsInplaceCallers.Baseline');cm=methodmap(c,'GsInplaceCallers.Candidate');errors=[str(k) for k,v in bm.items() if cm.get(k)!=v]
raw={(m['type'],m['signature']):m['rawIlSha256'] for m in c['methods']};rawsame=sum(raw.get((m['type'],m['signature']))==m['rawIlSha256'] for m in b['methods'])
r={'result':'PASS' if not errors else 'FAIL','oldStaticMethods':len(bm),'candidateStaticMethods':len(cm),'unchangedRawIlMethods':rawsame,'changed':errors,'normalization':'Only baseline/candidate self-assembly name in generic DeclaringType.FullName; opcode, offset, operands, signatures unchanged','baselineAssemblySha256':b['assemblySha256'],'candidateAssemblySha256':c['assemblySha256']};a.output.write_text(json.dumps(r,indent=2)+'\n');print(json.dumps(r));raise SystemExit(bool(errors))
