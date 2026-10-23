"""Negative CLI tests; generated evidence pins are test oracles, not reviewed provenance."""
import argparse,copy,hashlib,json,subprocess,sys,tempfile
from pathlib import Path

def main():
 p=argparse.ArgumentParser()
 for name in ['assets-root','worlddb','unity-source','decoder','evidence']:p.add_argument('--'+name,required=True,type=Path)
 p.add_argument('--evidence-sha256',required=True);a=p.parse_args();script=Path(__file__).with_name('check_fixed_body_inputs.py');raw=a.evidence.read_bytes();assert hashlib.sha256(raw).hexdigest()==a.evidence_sha256;e=json.loads(raw);checks=0
 with tempfile.TemporaryDirectory(prefix='fixed-body-negative-') as directory:
  root=Path(directory);sentinel=root/'EXECUTED';evil=root/'evil.py';evil.write_text('from pathlib import Path\nPath('+repr(str(sentinel))+').write_text("BAD")\n')
  base=[sys.executable,str(script),'--assets-root',str(a.assets_root),'--worlddb',str(a.worlddb),'--unity-source',str(a.unity_source),'--decoder',str(a.decoder)]
  def bad(name,mutate=None,decoder=None,raw_override=None,pin=None,extra=None):
   nonlocal checks
   x=copy.deepcopy(e)
   if mutate:mutate(x)
   b=raw_override if raw_override is not None else json.dumps(x,ensure_ascii=False).encode();f=root/(name+'.json');f.write_bytes(b);cmd=base.copy()
   if decoder:cmd[cmd.index('--decoder')+1]=str(decoder)
   if extra:cmd[cmd.index(extra[0])+1]=str(extra[1])
   r=subprocess.run(cmd+['--evidence',str(f),'--evidence-sha256',pin or hashlib.sha256(b).hexdigest()],capture_output=True,text=True)
   assert r.returncode!=0,name
   assert not sentinel.exists(),'untrusted decoder ran'
   checks+=1
  bad('wrong_external_pin',pin='0'*64)
  bad('self_authorized_decoder',lambda x:x.update(decoderSha256=hashlib.sha256(evil.read_bytes()).hexdigest()),decoder=evil)
  bad('changed_decoder_bytes',decoder=evil)
  bad('empty_files',lambda x:x.update(verifiedFiles=[]))
  bad('missing_resource',lambda x:x['verifiedFiles'].pop())
  bad('duplicate_resource',lambda x:x['verifiedFiles'].__setitem__(1,x['verifiedFiles'][0]))
  bad('traversal',lambda x:x['verifiedFiles'][0].update(path='../escape'))
  bad('absolute',lambda x:x['verifiedFiles'][0].update(path='/tmp/escape'))
  bad('backslash_alias',lambda x:x['verifiedFiles'][0].update(path='Assets\\escape'))
  bad('unknown_top',lambda x:x.update(untrusted=True))
  bad('unknown_nested',lambda x:x['descriptor'].update(untrusted=True))
  bad('duplicate_role',lambda x:x['descriptor']['originalResources'][1].update(role='prefab'))
  bad('file_budget',lambda x:x['verifiedFiles'][0].update(byteCount=2097153))
  bad('total_budget',lambda x:[f.update(byteCount=2097152) for f in x['verifiedFiles']])
  bad('case_alias',lambda x:x['verifiedFiles'][0].update(path=x['verifiedFiles'][0]['path'].lower()))
  bad('boolean_integer',lambda x:x['source'].update(sourceGsMapId=True))
  bad('nan',lambda x:x['descriptor'].update(modelScale=float('nan')))
  bad('duplicate_json',raw_override=b'{"assignment":"a","assignment":"b"}')
  bad('evidence_budget',raw_override=b' '*65537)
  link=root/'asset-link';link.symlink_to(a.assets_root.resolve(),target_is_directory=True);bad('symlink_root',extra=('--assets-root',link))
 print(json.dumps({'negativeChecks':checks,'untrustedDecoderExecuted':False,'gameRun':False}))
if __name__=='__main__':main()
