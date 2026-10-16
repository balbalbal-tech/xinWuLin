"""Run the actual PowerShell entry against temporary original-source fixtures."""
import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess
import tempfile

p=argparse.ArgumentParser();p.add_argument('--pwsh',default='pwsh');p.add_argument('--python',default='python');a=p.parse_args()
repo=Path(__file__).resolve().parents[2]
checks=0

def check(condition,label):
    global checks
    if not condition: raise AssertionError(label)
    checks+=1;print('PASS '+label)

with tempfile.TemporaryDirectory() as temp:
    root=Path(temp);tree=root/'repo';(tree/'scripts').mkdir(parents=True);(tree/'tools/modern_lua_business').mkdir(parents=True)
    for name in ['scripts/Test-OriginalLuaDependencies.ps1','tools/modern_lua_business/preflight_dependencies.py','tools/modern_lua_business/playerlogin-fixed-index.json']:
        shutil.copyfile(repo/name,tree/name)
    source=root/'original';source.mkdir();raw=b'function ready() end';(source/'a.lua').write_bytes(raw)
    blob=hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()
    index=root/'index.json';index.write_text(json.dumps([dict(path='a.lua',blob=blob)]))
    def run(extra):
        return subprocess.run([a.pwsh,'-NoLogo','-NoProfile','-File',str(tree/'scripts/Test-OriginalLuaDependencies.ps1'),'-SourceRoot',str(source),'-Python',a.python]+extra,capture_output=True,text=True)
    out=root/'pass';r=run(['-IndexPath',str(index),'-RootPath','a.lua','-OutputDirectory',str(out)])
    check(r.returncode==0,'actual PowerShell invokes Python scanner successfully')
    check(json.loads((out/'dependencies.json').read_text())['complete'],'report created')
    check(json.loads((out/'reader-paths.json').read_text())==['\\a.lua'],'actual reader paths exported')
    r=run(['-IndexPath',str(index),'-RootPath','a.lua','-OutputDirectory',str(out)])
    check(r.returncode!=0,'existing output is never overwritten')
    (source/'a.lua').write_bytes(raw+b' ')
    r=run(['-IndexPath',str(index),'-RootPath','a.lua','-OutputDirectory',str(root/'mismatch')])
    check(r.returncode==2,'OID mismatch preserves scanner exit2')
    (source/'a.lua').write_bytes(raw)
    r=run([])
    check(r.returncode==2,'one-argument default index runs and reports absent original root')
    reports=list((tree/'runtime').glob('lua-preflight-*/dependencies.json'))
    check(len(reports)==1,'default unique report directory is usable')
    check(json.loads(reports[0].read_text())['missing'][0]['path']=='script/global/playerloginin.lua','fixed default is actual playerlogin root')
    check((source/'a.lua').read_bytes()==raw,'original source remains untouched')
print(f'PASS {checks} actual PowerShell checks; no SDK, Lua or game execution')
