import ast,hashlib,json,os,tempfile
from pathlib import Path
R=Path(__file__).resolve().parent;src=R/'stage_runtime.py';tree=ast.parse(src.read_text());fn=next(n for n in tree.body if isinstance(n,ast.FunctionDef) and n.name=='link');checks=[]
root=Path(tempfile.mkdtemp(prefix='stage-helper-',dir=R));out=root/'output';original=root/'source';original.mkdir();(original/'a').write_bytes(b'abc');(original/'sub').mkdir();(original/'sub/b').write_bytes(b'def')
g={'root':root,'out':out,'hashlib':hashlib,'os':os};exec(compile(ast.Module(body=[fn],type_ignores=[]),str(src),'exec'),g);stage=g['link']
def ck(n,v):assert v,n;checks.append(n)
stage(original,out/'assets');ck('directories are physical',not (out/'assets').is_symlink());ck('files share source inode',os.stat(original/'a').st_ino==os.stat(out/'assets/a').st_ino);stage(original,out/'assets');ck('idempotent same bytes', (out/'assets/a').read_bytes()==b'abc');ck('no symbolic links',not any(p.is_symlink() for p in out.rglob('*')))
wrong=root/'wrong';wrong.write_bytes(b'changed')
try:stage(wrong,out/'assets/a');raise AssertionError('not refused')
except RuntimeError:checks.append('different byte collision refused')
(out/'alias').symlink_to(original/'a')
try:stage(original/'a',out/'alias');raise AssertionError('not refused')
except RuntimeError:checks.append('existing symlink refused')
try:stage(original/'a',root/'escape');raise AssertionError('not refused')
except ValueError:checks.append('output escape refused')
ck('original source unchanged',(original/'a').read_bytes()==b'abc' and (original/'sub/b').read_bytes()==b'def')
(R/'stage-helper-checks.json').write_text(json.dumps({'status':'PASS','checks':checks,'sourceSha256':hashlib.sha256(src.read_bytes()).hexdigest(),'scope':'helper fixture tests; root actual runtime assets were separately materialized and engine-tested'},indent=2)+'\n');print({'checks':len(checks),'status':'PASS'})
