"""Read-only fixed-commit index verification. No runtime/gameplay claims."""
import json
from pathlib import Path
import re
import subprocess
root=Path(__file__).resolve().parents[2]
manifest=json.loads(Path(__file__).with_name('manifest.json').read_text())
def git(*args):
    return subprocess.check_output(['git','-C',str(root),*args])
checks=[]
def check(name, condition):
    assert condition, name
    checks.append(name)
page=(root/'docs/FEATURE-GAPS.md').read_text()
check('fixed main baseline documented',manifest['baseline'] in page)
check('six distinct audit commits',len({a['commit'] for a in manifest['audits']})==6)
for a in manifest['audits']:
    sha,path=a['commit'],a['path']
    check('full commit '+sha,bool(re.fullmatch('[0-9a-f]{40}',sha)))
    check('baseline ancestor '+sha,subprocess.call(['git','-C',str(root),'merge-base','--is-ancestor',manifest['baseline'],sha])==0)
    check('audit ancestor '+sha,subprocess.call(['git','-C',str(root),'merge-base','--is-ancestor',sha,'HEAD'])==0)
    check('published report matches local '+path,git('show',sha+':'+path)==(root/path).read_bytes())
    check('pinned report linked '+path,f'https://github.com/balbalbal-tech/xinWuLin/blob/{sha}/{path}' in page)
links=re.findall(r'\]\(([^)]+)\)',page)
local=[s for s in links if not s.startswith(('https://','http://','#'))]
for path in sorted(set(local)):
    check('relative link exists '+path,(root/'docs'/path).is_file())
for label in ['组件','optional fixture / 可选入口','真实普通入口','未合main不等于全项目尚无实现','没有Host、Client、Godot']:
    check('scope label '+label,label in page)
print(json.dumps({'kind':'index-static-only','checksPassed':len(checks),'checks':checks,'relativeLinks':sorted(set(local)),'runtimeTestsRun':False},ensure_ascii=False,indent=2))
