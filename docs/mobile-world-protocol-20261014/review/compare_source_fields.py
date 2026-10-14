"""Compare independent consumed-field expectations to worker C# decoder output, no SDK."""
import json,re,hashlib,argparse
from pathlib import Path
P=Path(__file__).parent
ap=argparse.ArgumentParser();ap.add_argument('--actual',type=Path,default=Path('/tmp/jianxia-mobile-world-codec-candidate-20261014/artifacts/decoded-semantics.json'));ap.add_argument('--out',type=Path,default=P/'ACTUAL_SEMANTIC_COMPARISON.json');a=ap.parse_args()
e=json.loads((P/'SOURCE_FIELD_EXPECTED.json').read_text());v=json.loads(a.actual.read_text());results=[]
def get(x,path):
 for token in re.findall(r'[^.\[\]]+',path):
  if isinstance(x,list):x=len(x) if token=='Count' else x[int(token)]
  else:x=x[token]
 return x
expected_cases=[c for c in e['cases'] if c['opcode']==82]
assert list(v)==[c['name'] for c in expected_cases], 'missing/reordered/extra case'
for c in expected_cases:
 actual=v[c['name']];obj={'Guid':{'Raw':int(actual['guidHex'],16)},'Body':actual['body']}
 for f in c['fields']:
  got=get(obj,f['path']);want=f['value'];assert type(got)==type(want) or isinstance(want,float) and isinstance(got,int),(c['name'],f['path'],'type',type(got),type(want))
  assert got==want,(c['name'],f['path'],got,want)
 results.append({'case':c['name'],'checkedFields':len(c['fields'])})
r={'pass':True,'cases':len(results),'fieldComparisons':sum(x['checkedFields'] for x in results),'actualSha256':hashlib.sha256(a.actual.read_bytes()).hexdigest(),'expectedSha256':hashlib.sha256((P/'SOURCE_FIELD_EXPECTED.json').read_bytes()).hexdigest(),'details':results,'scope':'C# decoder actual output full consumed-field comparison; static source review handles other 18 packets'}
a.out.write_text(json.dumps(r,indent=2)+'\n');print(json.dumps({k:v for k,v in r.items() if k!='details'}))
