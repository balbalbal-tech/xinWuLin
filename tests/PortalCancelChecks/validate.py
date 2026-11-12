from pathlib import Path
import json,hashlib,argparse
T=Path(__file__).resolve().parent;args=argparse.ArgumentParser();args.add_argument('--repo',type=Path,default=T.parent.parent);repo=args.parse_args().repo;b=json.loads((T/'SOURCE-BINDINGS.json').read_text());identity=json.loads((T/'IDENTITY.json').read_text())
for name,sha in identity['documents'].items():assert hashlib.sha256((T/name).read_bytes()).hexdigest()==sha
main=(repo/b['main_repo_path']).read_text();assert hashlib.sha256(main.encode()).hexdigest()==b['main_sha256']
fixture=(T/'ControlledPortal.cs').read_text()
for key in ['tick','cancel']:
 r=b[key];text=main[r['char_start']:r['char_end']];assert hashlib.sha256(text.encode()).hexdigest()==r['sha256'] and fixture.count(text)==1
assert hashlib.sha256((repo/b['feedback_repo_path']).read_bytes()).hexdigest()==b['feedback_sha256']
assert hashlib.sha256((repo/b['shared_contract_repo_path']).read_bytes()).hexdigest()==b['shared_contract_sha256']
e=json.loads((T/'ACTUAL-LABEL-SUMMARY.json').read_text());assert (T/'ACTUAL-RUN.log').read_text().splitlines()==['CHECK '+x for x in e['labels']]+['PASS controlled portal cancellation 6'];assert (T/'ACTUAL-COMPILE.log').read_bytes()==b''
assert e['observer_state_report'] is False and e['loaded_identity_observed'] is False
print('PASS exact source slices, 3 PDB source checksums and complete actual logs; no SDK')
