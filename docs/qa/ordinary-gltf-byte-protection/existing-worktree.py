import os,subprocess,json,hashlib
from pathlib import Path
base=Path(__file__).resolve().parent;p=base/'existing-worktree-switch02';p.mkdir()
env=dict(os.environ,GIT_CONFIG_NOSYSTEM='1',GIT_CONFIG_GLOBAL='/dev/null',GIT_AUTHOR_NAME='Isolated QA',GIT_AUTHOR_EMAIL='qa@example.invalid',GIT_COMMITTER_NAME='Isolated QA',GIT_COMMITTER_EMAIL='qa@example.invalid')
def git(*a):return subprocess.run(['git','-C',str(p),*a],env=env,check=True,capture_output=True,text=True).stdout.strip()
git('init','-q');git('config','core.autocrlf','false');git('config','core.attributesfile','/dev/null')
target='client/assets/characters/wea_stick_4.gltf';f=p/target;f.parent.mkdir(parents=True);f.write_bytes(Path('next-equipment-appearance/assets/characters/wea_stick_4.gltf').read_bytes())
(p/'.gitattributes').write_bytes((base/'original.gitattributes').read_bytes());git('add','.');git('commit','-qm','Original exact inputs');old=git('rev-parse','HEAD')
(p/'.gitattributes').write_bytes((base/'patched.gitattributes').read_bytes());git('add','.gitattributes');git('commit','-qm','Exact path byte protection only');new=git('rev-parse','HEAD')
assert git('rev-parse',old+':'+target)==git('rev-parse',new+':'+target)=='7523c09b09351701e4ebcdcdc11d053911f4192e'
git('checkout','-q',old);git('config','core.autocrlf','true');f.unlink();git('checkout-index','--force','--',target)
def snap():
 b=f.read_bytes();return {'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'crlfCount':b.count(b'\r\n'),'targetStatus':git('status','--porcelain','--',target),'targetDiffNumstat':git('diff','--numstat','--',target),'attrs':git('check-attr','text','--',target)}
before=snap();assert before['bytes']==3051 and before['targetDiffNumstat']==''
git('checkout','-q',new);after=snap();assert after['bytes']==3051 and bool(after['targetDiffNumstat'])
result={'scope':'Isolated Linux local Git only, normal checkout to attributes-only commit with unchanged glTF blob; no forced asset refresh on switch.','sameAssetBlob':'7523c09b09351701e4ebcdcdc11d053911f4192e','before':before,'after':after,'conclusion':'Existing CRLF file was not rewritten; new -text attribute leaves it locally modified. Protection ensures fresh checkout bytes, not automatic repair of existing converted worktrees.'}
(base/'EXISTING-WORKTREE-RESULT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,indent=2))
