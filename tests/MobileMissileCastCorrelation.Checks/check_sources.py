"""Read-only portable source binding verification. Does not invoke SDK or Git."""
from pathlib import Path
import argparse,hashlib,json
HERE=Path(__file__).resolve().parent
REPO=HERE.parents[1]
def sha(b):return hashlib.sha256(b).hexdigest()
def need(v,m):
 if not v:raise AssertionError(m)
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--source-root',type=Path,default=REPO);ap.add_argument('--baseline-root',type=Path);args=ap.parse_args()
 source=args.source_root.resolve();data=json.loads((HERE/'SOURCE-BINDINGS.json').read_text())
 for variant,rows in data['compiled_documents'].items():
  need(len(rows)==9,'nine compiled source documents')
  for r in rows:
   b=(REPO/r['path']).read_bytes();need(len(b)==r['bytes'] and sha(b)==r['sha256'],'compiled source changed: '+r['path'])
 for r in data['current_production']:
  b=(source/r['path']).read_bytes();need(len(b)==r['bytes'] and sha(b)==r['sha256'],'current production changed: '+r['path'])
 for variant,rows in data['bindings'].items():
  root=source if variant=='fixed' else args.baseline_root
  if root is None:continue
  generated='\n'.join(p.read_text() for p in sorted((HERE/'generated'/variant).glob('*.cs')))
  for r in rows:
   s=(root/r['source']).read_text();fragment=s[r['start_char']:r['end_char']]
   need(sha(s.encode())==r['source_sha256'] and sha(fragment.encode())==r['excerpt_sha256'],'whole source/excerpt mismatch: '+r['source'])
   need(fragment in generated or ('whole actual filtered error-routing' in r['role'] and fragment[:-1] in generated),'actual excerpt absent')
 print(json.dumps({'status':'PASS_SOURCE_BINDING_ONLY','fixed_production_files':len(data['current_production']),'compiled_documents_per_variant':9,'historical_whole_sources_verified':args.baseline_root is not None,'SDK_executed':False},sort_keys=True))
if __name__=='__main__':main()

