#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation).resolve();out=Path(a.output).resolve();e=repo/'docs/gs-foundation/lua-stdio-output-aliases/evidence'
assert out!=foundation and foundation not in out.parents,'Read-only foundation must not receive output'
def sha(b):return hashlib.sha256(b).hexdigest()
baseline=json.loads((e/'baseline-sources.json').read_text());shared={str(p.relative_to(e/'before')):p for p in(e/'before').rglob('*.cs')};assert len(shared)==3
for row in baseline['files']:
 path=row['path'];actual=(foundation/path).read_bytes();before=shared[path].read_bytes()if path in shared else actual
 assert sha(before)==row['sha256']and len(before)==row['bytes']and hashlib.sha1(b'blob '+str(len(before)).encode()+b'\0'+before).hexdigest()==row['blob'],'pin '+path
 assert actual==before or path in shared and actual==(repo/path).read_bytes(),'unexpected input '+path
 for flavor in ['before','current']:
  dst=out/flavor/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(before)
for path in shared:(out/'current'/path).write_bytes((repo/path).read_bytes())
for path in ['server/GS/LuaFreshTable/Recovered_OutputUserdata.cs','server/GS/LuaContextArrayOwned/Recovered_StdioOutputAliases.cs']:
 dst=out/'current'/path;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes((repo/path).read_bytes())
for path in (repo/'tests/GsFoundation.LuaStdioOutputAliases').iterdir():
 if path.suffix in ['.cs','.csproj']:
  dst=out/'current'/path.relative_to(repo);dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(path.read_bytes())
print(json.dumps({'status':'OUTPUT_ALIAS_VARIANTS_PREPARED','sourcePins':len(baseline['files']),'sharedFiles':3,'newProduction':2}))
