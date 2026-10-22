#!/usr/bin/env python3
import hashlib,json,pathlib,shutil,sys,os
p=pathlib.Path(__file__).resolve().parent
name,label=sys.argv[1:3]
if name not in ['RootCurrent','TaskCurrent','NpcCurrent'] or not label.replace('-','').replace('_','').isalnum():raise ValueError('name_label')
deploy=p/('equipment262-deployment-'+label)
if deploy.exists():raise ValueError('fresh_deployment_required')
base=pathlib.Path(os.environ.get('FINAL_BASE',str(p/'final-base'))).resolve()
if base.parent!=p or not base.name.startswith('final-base'):raise ValueError('private_final_base_required')
shutil.copytree(base,deploy)
built=p/name/'bin/Debug/net8.0'
for f in built.iterdir():
 if f.name.startswith('Jianxia2.BusinessHost.Tests.') and f.is_file():shutil.copy2(f,deploy/f.name)
expected=json.loads((deploy/'FINAL_BINARIES.json').read_text())
for n,h in expected.items():
 if n.startswith('Jianxia2.BusinessHost.Tests.'):continue
 if hashlib.sha256((deploy/n).read_bytes()).hexdigest()!=h:raise RuntimeError('final_binary_changed_'+n)
(p/'evidence'/(label+'-deployment.json')).write_text(json.dumps({'test':name,'base':str(base),'deployment':str(deploy),'final':expected,'testSource':{str(f.relative_to(p)):hashlib.sha256(f.read_bytes()).hexdigest() for f in (p/name).glob('*.cs')},'commonTestSourceSha256':hashlib.sha256((p/'RuntimeBindings.cs').read_bytes()).hexdigest(),'testPdbSha256':hashlib.sha256((deploy/'Jianxia2.BusinessHost.Tests.pdb').read_bytes()).hexdigest(),'testDllSha256':hashlib.sha256((deploy/'Jianxia2.BusinessHost.Tests.dll').read_bytes()).hexdigest()},indent=2)+'\n')
print(deploy)
