from pathlib import Path
import subprocess,os,json,hashlib
base=Path(__file__).resolve().parent
attrs=(base/'original.gitattributes').read_bytes()
asset=Path('next-equipment-appearance/assets/characters/wea_stick_4.gltf').read_bytes()
sha=lambda b:hashlib.sha256(b).hexdigest()
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
assert blob(attrs)=='3ec29f65f1e72ef6a1b6b8f83f6baf200ceb0f57'
assert blob(asset)=='7523c09b09351701e4ebcdcdc11d053911f4192e'
assert len(asset)==3050 and asset.count(b'\n')==1 and not b'\r' in asset
assert attrs.endswith(b'\n')
addition=b'"/client/assets/characters/wea_stick_4.gltf" -text\n'
patched=attrs+addition
(base/'patched.gitattributes').write_bytes(patched)
(base/'exact-path.patch').write_text('--- a/.gitattributes\n+++ b/.gitattributes\n@@ -'+str(len(attrs.splitlines()))+',0 +'+str(len(attrs.splitlines())+1)+',1 @@\n+'+addition.decode())
env=dict(os.environ,GIT_CONFIG_NOSYSTEM='1',GIT_CONFIG_GLOBAL='/dev/null')
results=[]
for name,a in [('negative-original',attrs),('positive-exact-text-disabled',patched)]:
 p=base/name; p.mkdir(); target=p/'client/assets/characters/wea_stick_4.gltf';target.parent.mkdir(parents=True)
 def git(*args):return subprocess.run(['git','-C',str(p),*args],env=env,check=True,capture_output=True,text=True).stdout.strip()
 git('init','-q');git('config','core.autocrlf','false');git('config','core.attributesfile','/dev/null')
 (p/'.gitattributes').write_bytes(a);target.write_bytes(asset);git('add','.gitattributes','client/assets/characters/wea_stick_4.gltf')
 indexed=git('rev-parse',':client/assets/characters/wea_stick_4.gltf');assert indexed==blob(asset)
 git('config','core.autocrlf','true');target.unlink();git('checkout-index','--force','--','client/assets/characters/wea_stick_4.gltf')
 actual=target.read_bytes()
 results.append({'case':name,'autocrlf':git('config','--local','core.autocrlf'),'effectiveAttributes':git('check-attr','text','eol','--','client/assets/characters/wea_stick_4.gltf'),'indexBlob':indexed,'checkoutBytes':len(actual),'checkoutSha256':sha(actual),'sameOriginalBytes':actual==asset,'crlfCount':actual.count(b'\r\n')})
assert results[0]['checkoutBytes']==3051 and not results[0]['sameOriginalBytes']
assert results[1]['checkoutBytes']==3050 and results[1]['sameOriginalBytes']
report={'scope':'Isolated local Git checkout simulation on Linux; autocrlf true. No Windows/Godot runtime execution, no global/user config or remote mutation.','originalAttributes':{'bytes':len(attrs),'sha256':sha(attrs),'blob':blob(attrs)},'asset':{'bytes':len(asset),'sha256':sha(asset),'blob':blob(asset)},'patch':{'onlyAppendedBytes':len(addition),'bytes':len(patched),'sha256':sha(patched),'blob':blob(patched),'preservesOriginalPrefix':patched[:len(attrs)]==attrs},'results':results}
(base/'RESULTS.json').write_text(json.dumps(report,indent=2)+'\n');print(json.dumps(report,indent=2))
