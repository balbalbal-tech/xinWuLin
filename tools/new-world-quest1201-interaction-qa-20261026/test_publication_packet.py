import gzip,hashlib,json,shutil,subprocess,tempfile,sys
from pathlib import Path
Q=Path(__file__).resolve().parent;O=Path(sys.argv[1]).resolve() if len(sys.argv)>1 else Q/'publication-overlay';D=Path('docs/new-world-quest1201-interaction-qa-20261026');V=Path('tools/new-world-quest1201-interaction-qa-20261026/verify_recorded_run.py')
results=[]
with tempfile.TemporaryDirectory(prefix='quest1201-portable-') as directory:
 root=Path(directory)/'relocated';shutil.copytree(O,root)
 def run():return subprocess.run(['python','-B',str(root/V),str(root)],text=True,capture_output=True)
 good=run();assert good.returncode==0,good.stderr;results.append({'name':'relocated_standalone_packet','passed':True,'result':json.loads(good.stdout)})
 p=root/D/'passed-run/fresh/wire.jsonl.gz';original=p.read_bytes();wire=[json.loads(x) for x in gzip.decompress(original).decode().splitlines()]
 # Deliberately update the outer inventory too: rejection must come from recursive
 # bearer validation, not just an easy file checksum mismatch.
 target=next(r['payload']['page'] for r in wire if r['opcode']==63016 and r['payload'].get('status')=='PageIssued');target['completionNonce']='SYNTHETIC_SECRET_MUST_BE_REJECTED'
 uncompressed=('\n'.join(json.dumps(r,ensure_ascii=False) for r in wire)+'\n').encode();data=gzip.compress(uncompressed,mtime=0);p.write_bytes(data)
 inv_path=root/D/'evidence-inventory.json';original_inv=inv_path.read_bytes();inv=json.loads(original_inv)
 row=next(r for r in inv['files'] if r['path']==p.relative_to(root).as_posix());row.update(bytes=len(data),sha256=hashlib.sha256(data).hexdigest(),uncompressedSha256=hashlib.sha256(uncompressed).hexdigest());inv_path.write_text(json.dumps(inv))
 bad=run();assert bad.returncode!=0 and 'unredacted_bearer_completionNonce' in bad.stderr;results.append({'name':'secret_negative_even_with_consistent_outer_hashes','passed':True})
 p.write_bytes(original);inv_path.write_bytes(original_inv)
 target=root/D/'passed-run/fresh/runtime-audit.json';target.write_bytes(target.read_bytes()+b' ')
 bad=run();assert bad.returncode!=0;results.append({'name':'tampered_audit_checksum_rejected','passed':True})
print(json.dumps({'status':'PASS_PORTABLE_RELOCATION_AND_NEGATIVES','checks':results,'runtimeStarted':False,'privateSaveRead':False},indent=2))
