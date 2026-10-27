#!/usr/bin/env python3
"""Self-contained installer-only compatibility regression; does not run the game."""
from pathlib import Path
import copy,json,tempfile,sys,subprocess
from unittest.mock import patch
import apply_overlay as a
checks=[]
def check(condition,label):
 assert condition,label
 checks.append(label)
def save(root,path,data):
 p=root/path;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(data)
def snap(root):
 return {p.relative_to(root).as_posix():p.read_bytes() for p in root.rglob('*') if p.is_file() and '.cumulative-source-backup-' not in str(p)}
def alternate(state,data):
 return {'state':state,'source':a.identity(data),'checkout':a.identity(data.replace(b'\n',b'\r\n'))}
with tempfile.TemporaryDirectory(prefix='windows-checkout-test-') as td:
 r=Path(td);payload=r/'payload';payload.mkdir();target=r/'target';target.mkdir();manifest_path=r/'manifest.json'
 old=b'\xef\xbb\xbfold\nsecond\n';final=b'new\nsecond\n';dependency=b'legacy source\nsecond\n';binary=b'\x00\xffbinary\n';mixed=b'known\r\nmixed\n'
 m={'schema':a.SCHEMA,'deletions':[],'files':[],'requiredBaselineFiles':[{'path':'source/keep.txt',**{k:v for k,v in a.identity(dependency).items() if k!='exists'},'windowsCheckoutAlternates':[alternate('required',dependency)]}], 'windowsCheckoutCompatibility':{'schema':a.WINDOWS_CHECKOUT_SCHEMA,'sourceArchiveSha256':a.WINDOWS_SOURCE_ARCHIVE_SHA256,'transform':'pure-lf-to-crlf-byte-substitution','destinationPolicy':'exact-payload-writes-preserve-already-final-and-dependencies'}}
 for path,data,before in [('source/a.cs',final,old),('assets/exact.bin',binary,binary),('source/exact-mixed.txt',mixed,mixed),('source/new.cs',b'added\n',None)]:
  entry={'path':path,**{k:v for k,v in a.identity(data).items() if k!='exists'},**{s:a.identity(before) for s in a.BASELINE_STATES},'mode':'100644'}
  if path=='source/a.cs':entry['windowsCheckoutAlternates']=[alternate(s,old) for s in a.BASELINE_STATES]+[alternate('final',final)]
  m['files'].append(entry);save(payload,path,data)
  if before is not None:save(target,path,before.replace(b'\n',b'\r\n') if path=='source/a.cs' else before)
 save(target,'source/keep.txt',dependency.replace(b'\n',b'\r\n'));save(target,'unrelated.txt',b'unrelated\r\n');manifest_path.write_text(json.dumps(m))
 before=snap(target)
 plan,conflicts=a.preflight(m,payload,target,True);check(not conflicts,'known BOM-preserving CRLF and exact mixed/binary accepted')
 check(snap(target)==before and not list(target.glob('.cumulative-source-*')),'preflight no writes or transaction metadata')
 check(bool(a.preflight(m,payload,target)[1]),'without flag, CRLF alternatives refused')
 result=a.apply(m,manifest_path,payload,target,plan,True);backup=Path(result['backup'])
 check((backup/'before/source/a.cs').read_bytes()==before['source/a.cs'],'backup exact BOM and CRLF bytes')
 check((target/'source/a.cs').read_bytes()==final,'updated file exact payload bytes')
 check((target/'source/keep.txt').read_bytes()==before['source/keep.txt'],'dependency CRLF untouched')
 check((target/'assets/exact.bin').read_bytes()==binary and (target/'source/exact-mixed.txt').read_bytes()==mixed,'binary and known mixed bytes untouched')
 p,c=a.preflight(m,payload,target,True);check(not c and a.apply(m,manifest_path,payload,target,p,True)['written']==0,'post-install repeat no-op')
 check(not a.rollback(target,backup)['conflicts'],'rollback preview accepted')
 a.rollback(target,backup,write=True);check(snap(target)==before,'rollback restores exact original byte tree and absence')
 for path in ('source/a.cs','source/keep.txt'):
  original=(target/path).read_bytes()
  for label,data in [('whitespace',original+b' '),('BOM',b'\xef\xbb\xbf'+original),('one byte',original+b'X'),('mixed line ending',original.replace(b'\r\n',b'\n',1)),('bare CR',original.replace(b'\r\n',b'\r',1))]:
   save(target,path,data);snapshot=snap(target);p,c=a.preflight(m,payload,target,True);check(any(e['path']==path for e in c),path+' '+label+' refused')
   try:a.apply(m,manifest_path,payload,target,p,True);raise AssertionError('unsafe apply')
   except ValueError:pass
   check(snap(target)==snapshot,path+' '+label+' entire batch unchanged')
   save(target,path,original)
 for path in ('assets/exact.bin','source/exact-mixed.txt'):
  original=(target/path).read_bytes();save(target,path,original.replace(b'\n',b'\r\n'))
  check(any(e['path']==path for e in a.preflight(m,payload,target,True)[1]),path+' unenumerated newline conversion refused');save(target,path,original)
 dep=target/'source/keep.txt';data=dep.read_bytes();dep.unlink();check(any(e['path']=='source/keep.txt' for e in a.preflight(m,payload,target,True)[1]),'missing dependency refused');save(target,'source/keep.txt',data)
 for label,mutate in [('missing metadata',lambda v:v.pop('windowsCheckoutCompatibility')),('wrong scope',lambda v:v['windowsCheckoutCompatibility'].update(sourceArchiveSha256='0'*64)),('wrong source',lambda v:v['files'][0]['windowsCheckoutAlternates'][0]['source'].update(sha256='0'*64)),('missing hash',lambda v:v['files'][0]['windowsCheckoutAlternates'][0]['checkout'].pop('sha256')),('duplicate state',lambda v:v['files'][0]['windowsCheckoutAlternates'].append(copy.deepcopy(v['files'][0]['windowsCheckoutAlternates'][0]))),('wrong state',lambda v:v['files'][0]['windowsCheckoutAlternates'][0].update(state='unknown'))]:
  bad=copy.deepcopy(m);mutate(bad)
  try:a.preflight(bad,payload,target,True);raise AssertionError(label+' accepted')
  except ValueError:check(True,label+' refused')
 # Post-lock recheck must retain exact observed CRLF before identity.
 p,c=a.preflight(m,payload,target,True);save(target,'source/a.cs',old)
 try:a.apply(m,manifest_path,payload,target,p,True);raise AssertionError('stale plan accepted')
 except ValueError:check((target/'source/a.cs').read_bytes()==old,'equivalent LF edit after preflight refuses stale plan without overwrite')
 save(target,'source/a.cs',before['source/a.cs']);p,c=a.preflight(m,payload,target,True);replace=a.os.replace;calls=[0]
 def fail_once(source,destination):
  calls[0]+=1
  if calls[0]==2:raise OSError('controlled synthetic failure')
  return replace(source,destination)
 try:
  with patch.object(a.os,'replace',fail_once):a.apply(m,manifest_path,payload,target,p,True)
  raise AssertionError('fault missed')
 except OSError:check(snap(target)==before,'partial-write fault rollback retains exact CRLF/BOM and absences')
 result=a.apply(m,manifest_path,payload,target,p,True)
 save(target,'source/a.cs',final.replace(b'\n',b'\r\n'));snapshot=snap(target);p,c=a.preflight(m,payload,target,True)
 check(not c and a.apply(m,manifest_path,payload,target,p,True)['written']==0 and snap(target)==snapshot,'already-final CRLF preserved and no-op')
 # Older schemas retain their strict behavior with the opt-in disabled.
 for schema in a.SUPPORTED_SCHEMAS:
  old_schema=copy.deepcopy(m);old_schema['schema']=schema
  check(bool(a.preflight(old_schema,payload,target)[1]),schema+' default still exact-only')
print(json.dumps({'passed':True,'assertions':len(checks),'checks':checks},ensure_ascii=False,indent=2))
