#!/usr/bin/env python3
"""Actual Git add/commit/checkout in disposable fixtures; no project Git writes."""
from pathlib import Path
import hashlib,json,os,shutil,subprocess,tempfile

ROOT=Path(__file__).resolve().parents[2]
SOURCE=Path('docs/HeadgearIcons/source')
NAMES=['ItemArmorPrototype.cs.txt','ItemPrototype.cs.txt','ResourceModel.cs.txt','ResourceTexture.cs.txt']
sha=lambda data:hashlib.sha256(data).hexdigest()
blob=lambda data:hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()
original={name:(ROOT/SOURCE/name).read_bytes() for name in NAMES}
pins={row['originalPath']:row for row in json.loads((ROOT/'docs/HeadgearIcons/verification.json').read_text())['verifiedSources']}
for name,data in original.items():
    pin=pins[name.removesuffix('.txt')];assert sha(data)==pin['sha256'] and blob(data)==pin['gitBlob']
assert all(b'\r\n' in data and data.count(b'\n')==data.count(b'\r\n') for data in original.values())
expected_rules=[f'/{name} -text' for name in NAMES]
assert [s for s in (ROOT/SOURCE/'.gitattributes').read_text().splitlines() if s and not s.startswith('#')]==expected_rules
root_attributes=(ROOT/'.gitattributes').read_bytes()
results=[]
with tempfile.TemporaryDirectory(prefix='headgear-icon-git-byte-check-') as folder:
    parent=Path(folder)
    env={**os.environ,'HOME':str(parent/'home'),'GIT_CONFIG_NOSYSTEM':'1','GIT_CONFIG_GLOBAL':os.devnull,
         'GIT_AUTHOR_DATE':'2026-10-08T00:00:00Z','GIT_COMMITTER_DATE':'2026-10-08T00:00:00Z'}
    Path(env['HOME']).mkdir()
    for mode in ['true','input','false']:
        repo=parent/mode;repo.mkdir()
        def git(*args):
            return subprocess.run(['git',*args],cwd=repo,env=env,check=True,capture_output=True).stdout
        git('init','--quiet');git('config','user.name','Local byte-preservation fixture');git('config','user.email','byte-fixture@example.invalid')
        git('config','core.autocrlf',mode);git('config','core.safecrlf','false')
        (repo/SOURCE).mkdir(parents=True)
        (repo/'.gitattributes').write_bytes(root_attributes+b'\n# Fixture-only positive conversion control\n/forced-conversion.txt text eol=lf\n')
        shutil.copy2(ROOT/SOURCE/'.gitattributes',repo/SOURCE/'.gitattributes')
        for name,data in original.items():(repo/SOURCE/name).write_bytes(data)
        control=b'normalization must be exercised\r\nsecond line\r\n'
        (repo/'forced-conversion.txt').write_bytes(control)
        (repo/'autocrlf-control.txt').write_bytes(control)
        git('add','--all')
        attribute_rows=git('check-attr','--cached','text','--',*[str(SOURCE/name) for name in NAMES]).decode().splitlines()
        assert all(line.endswith(': text: unset') for line in attribute_rows)
        protected=[]
        for name,data in original.items():
            path=str(SOURCE/name); staged=git('show',':'+path)
            assert staged==data
            assert git('rev-parse',':'+path).decode().strip()==blob(data)
            protected.append({'path':path,'bytes':len(data),'originalSha256':sha(data),'originalGitBlob':blob(data),
                              'indexSha256':sha(staged),'effectiveTextAttribute':'unset'})
        assert git('show',':forced-conversion.txt')==control.replace(b'\r\n',b'\n'),'positive normalization control did not convert'
        expected_auto=control.replace(b'\r\n',b'\n') if mode in ['true','input'] else control
        assert git('show',':autocrlf-control.txt')==expected_auto
        git('commit','--quiet','-m','Verify isolated exact source bytes')
        for record in protected:
            data=git('show','HEAD:'+record['path']);assert data==original[Path(record['path']).name]
            record['committedSha256']=sha(data)
            (repo/record['path']).unlink()
        (repo/'forced-conversion.txt').unlink();(repo/'autocrlf-control.txt').unlink()
        git('checkout','--force','HEAD','--','.')
        for record in protected:
            data=(repo/record['path']).read_bytes();assert data==original[Path(record['path']).name]
            record['checkoutSha256']=sha(data)
        assert (repo/'forced-conversion.txt').read_bytes()==control.replace(b'\r\n',b'\n')
        expected_worktree=control if mode in ['true','false'] else control.replace(b'\r\n',b'\n')
        assert (repo/'autocrlf-control.txt').read_bytes()==expected_worktree
        assert not git('status','--porcelain')
        results.append({'autocrlf':mode,'status':'PASS','protectedSources':protected,
            'forcedConversionControl':{'input':'CRLF','index':'LF','commitCheckout':'LF','converted':True},
            'automaticControl':{'input':'CRLF','index':'LF' if mode!='false' else 'CRLF','checkout':'LF' if mode=='input' else 'CRLF'},
            'cleanAfterCheckout':True})
assert (ROOT/'.gitattributes').read_bytes()==root_attributes
for name,data in original.items():assert (ROOT/SOURCE/name).read_bytes()==data
print(json.dumps({'status':'PASS','scope':'Isolated disposable Git fixtures only; real add, commit and checkout; no project or remote Git writes',
    'rootGlobalAttributesUnchanged':True,'exactNestedAttributeRules':expected_rules,'runs':results},ensure_ascii=False,indent=2))
