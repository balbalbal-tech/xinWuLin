#!/usr/bin/env python3
"""Validate all pinned inputs and reconstruct exact before/current source-only trees."""
from pathlib import Path
import argparse,hashlib,json
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation).resolve();out=Path(a.output).resolve();ev=repo/'docs/gs-foundation/lua-stdio-input/evidence'
assert out!=foundation and foundation not in out.parents,'Do not write under foundation/target'
def sha(b):return hashlib.sha256(b).hexdigest()
baseline=json.loads((ev/'baseline-sources.json').read_text());shared={str(p.relative_to(ev/'before')):p for p in (ev/'before').rglob('*.cs')};assert len(shared)==4
for row in baseline['files']:
 path=row['path'];actual=(foundation/path).read_bytes();before=(shared[path].read_bytes() if path in shared else actual)
 assert len(before)==row['bytes'] and sha(before)==row['sha256'] and hashlib.sha1(b'blob '+str(len(before)).encode()+b'\0'+before).hexdigest()==row['blob'],'pin '+path
 assert actual==before or path in shared and actual==(repo/path).read_bytes(),'unexpected shared source '+path
 for flavor in ['before','current']:
  dest=out/flavor/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(before)
for path in shared:
 (out/'current'/path).write_bytes((repo/path).read_bytes())
new=['server/GS/LuaFreshTable/New_TemporaryInputOwner.cs','server/GS/LuaFreshTable/Recovered_StdioUserdata.cs','server/GS/LuaFreshTable/Recovered_UserdataValue.cs','server/GS/LuaContextArrayOwned/Recovered_StdioInputInitialization.cs']
for path in new:
 dest=out/'current'/path;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes((repo/path).read_bytes())
for path in (repo/'tests/GsFoundation.LuaStdioInput').iterdir():
 if path.suffix in ['.cs','.csproj']:
  dest=out/'current'/path.relative_to(repo);dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(path.read_bytes())
print(json.dumps({'status':'SOURCE_VARIANTS_PREPARED','pins':len(baseline['files']),'shared':len(shared),'newProduction':len(new)}))
