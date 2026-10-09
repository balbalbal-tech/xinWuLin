import importlib.util,json,tempfile,hashlib,subprocess,sys,os
from pathlib import Path
from unittest.mock import patch
ROOT=Path(__file__).parent
spec=importlib.util.spec_from_file_location('repair',ROOT/'audit_business_resources.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
checks=[]
def row(path,original):
 lf=original.replace(b'\r\n',b'\n');variants={m.sha(b):{'bytes':len(b)} for b in (lf,lf.replace(b'\n',b'\r\n')) if b!=original}
 return {'path':path,'bytes':len(original),'sha256':m.sha(original),'gitBlob':hashlib.sha1(b'blob '+str(len(original)).encode()+b'\0'+original).hexdigest(),'knownLineEndingVariants':variants}
def scenario(name,original,current,kind='success',failure=None):
 with tempfile.TemporaryDirectory() as d:
  root=Path(d);p=root/'data/a';p.parent.mkdir();p.write_bytes(current);s=row('data/a',original);manifest={'files':[s]}
  rows,plan=m.audit(root,manifest)
  if kind=='refuse':
   assert rows[0]['status']=='unknown-refused'
   try:m.repair(root,manifest,rows,plan,lambda *a:original)
   except ValueError:pass
   else:raise AssertionError('should refuse')
   assert p.read_bytes()==current and not (root/'runtime').exists()
  elif failure:
   real_replace=m.os.replace;real_open=Path.open
   def replace(a,b):
    if Path(b)==p:raise OSError('injected replacement failure')
    return real_replace(a,b)
   def opening(path,*args,**kwargs):
    if '/before/' in str(path) and args and args[0]=='xb':raise OSError('injected backup failure')
    return real_open(path,*args,**kwargs)
   with patch.object(m.os,'replace',replace) if failure=='replace' else patch.object(Path,'open',opening):
    try:m.repair(root,manifest,rows,plan,lambda *a:original)
    except RuntimeError:pass
    else:raise AssertionError('must fail')
   assert p.read_bytes()==current
   journals=list(root.glob('runtime/*/journal.json'));assert journals and json.loads(journals[0].read_text())['state']=='failed-review-required'
   if failure=='replace':assert list(root.glob('runtime/*/before/data/a'))[0].read_bytes()==current
  else:
   folder=m.repair(root,manifest,rows,plan,lambda *a:original)
   assert p.read_bytes()==original
   if current!=original:
    assert (folder/'before/data/a').read_bytes()==current
    assert json.loads((folder/'journal.json').read_text())['state']=='complete'
   else:assert folder is None
  checks.append(name)
scenario('normal-lf',b'a\nb\n',b'a\nb\n')
scenario('crlf-to-original-lf',b'a\nb\n',b'a\r\nb\r\n')
scenario('original-crlf-not-normalized',b'a\r\nb\r\n',b'a\r\nb\r\n')
scenario('lf-to-original-crlf',b'a\r\nb\r\n',b'a\nb\n')
scenario('mixed-original-recovered-exactly',b'a\r\nb\n',b'a\r\nb\r\n')
scenario('unexpected-mixed-refused',b'a\nb\n',b'a\r\nb\n','refuse')
scenario('unknown-edit-refused',b'a\nb\n',b'X\r\nb\r\n','refuse')
scenario('backup-failure-no-write',b'a\nb\n',b'a\r\nb\r\n',failure='backup')
scenario('replace-failure-backup-preserved',b'a\nb\n',b'a\r\nb\r\n',failure='replace')
# Any unknown file blocks all otherwise repairable files before backups/writes.
with tempfile.TemporaryDirectory() as d:
 root=Path(d);(root/'a').write_bytes(b'x\r\n');(root/'b').write_bytes(b'changed');ss=[row('a',b'x\n'),row('b',b'y\n')];rows,plan=m.audit(root,{'files':ss})
 try:m.repair(root,{},rows,plan,lambda *a:b'x\n')
 except ValueError:pass
 else:raise AssertionError()
 assert (root/'a').read_bytes()==b'x\r\n' and not (root/'runtime').exists()
 checks.append('all-file-preflight')
# Real Git show byte path uses a tiny isolated local repo; no external worktree modified.
with tempfile.TemporaryDirectory() as d:
 root=Path(d)
 def git(*args):
  env={k:v for k,v in os.environ.items() if not k.startswith('GIT_')};env.update(GIT_CONFIG_NOSYSTEM='1',GIT_CONFIG_GLOBAL=os.devnull,GIT_TERMINAL_PROMPT='0')
  return subprocess.check_output(['git','-c','core.autocrlf=false','-c','commit.gpgsign=false',*args],cwd=root,env=env,stderr=subprocess.DEVNULL,timeout=30)
 git('init');(root/'a').write_bytes(b'a\r\nb\n');git('add','a');git('-c','user.name=Fixture','-c','user.email=fixture@example.invalid','commit','-m','fixture');commit=git('rev-parse','HEAD').decode().strip()
 with patch.object(m,'COMMIT',commit):assert m.git_original(root,row('a',b'a\r\nb\n'))==b'a\r\nb\n'
 checks.append('git-object-byte-retrieval')
# Partial batch failure: preserve all backups and accurately report completed first file.
with tempfile.TemporaryDirectory() as d:
 root=Path(d);(root/'a').write_bytes(b'x\r\n');(root/'b').write_bytes(b'y\r\n');ss=[row('a',b'x\n'),row('b',b'y\n')];rows,plan=m.audit(root,{'files':ss});real=m.os.replace
 def fail_second(a,b):
  if Path(b)==root/'b':raise OSError('injected second-file failure')
  return real(a,b)
 with patch.object(m.os,'replace',fail_second):
  try:m.repair(root,{},rows,plan,lambda _,spec: b'x\n' if spec['path']=='a' else b'y\n')
  except RuntimeError:pass
  else:raise AssertionError()
 assert (root/'a').read_bytes()==b'x\n' and (root/'b').read_bytes()==b'y\r\n'
 folder=next(root.glob('runtime/business-resource-backup-*'));j=json.loads((folder/'journal.json').read_text());assert j['files'][0]['state']=='restored' and j['files'][1]['state']=='replacing'
 assert (folder/'before/a').read_bytes()==b'x\r\n' and (folder/'before/b').read_bytes()==b'y\r\n'
 checks.append('partial-batch-failure-full-backup-journal')
# Git missing / timeout stop clearly, without resource changes.
for failure in [FileNotFoundError('git'), subprocess.TimeoutExpired('git',30)]:
 with patch.object(m.subprocess,'run',side_effect=failure):
  try:m.git_original(Path('.'),row('a',b'a\n'))
  except ValueError as exc:assert 'Git' in str(exc)
  else:raise AssertionError('expected clear Git stop')
 checks.append('git-' + type(failure).__name__)
manifest=m.load_manifest()
if '--fixtures-only' not in sys.argv:
 rows,plan=m.audit(ROOT.parents[1],manifest);assert len(rows)==72 and not plan and all(r['status']=='original' for r in rows);checks.append('all-72-baseline-resources')
print(json.dumps({'passed': True, 'checks': checks, 'scope': 'Portable Python fixtures; no Windows gameplay claim'}, indent=2))
