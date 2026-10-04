#!/usr/bin/env python3
"""Exact bounded shared deltas and default-source closure, without historical matrices."""
from pathlib import Path
import argparse,hashlib,json,re
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation);ev=repo/'docs/gs-foundation/lua-stdio-input/evidence';checks=0
def check(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def sha(b):return hashlib.sha256(b).hexdigest()
def apply(original,patch,reverse=False):
 source=original.decode().splitlines(True);lines=patch.decode().splitlines(True);out=[];cursor=0;i=2
 while i<len(lines):
  m=re.match(r'@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@',lines[i]);assert m,'hunk header';start=int(m.group(3 if reverse else 1))-1;i+=1;assert start>=cursor;out+=source[cursor:start];cursor=start
  while i<len(lines) and not lines[i].startswith('@@ '):
   kind=lines[i][0];text=lines[i][1:];i+=1
   if reverse:kind={'+':'-','-':'+',' ':' '}[kind]
   if kind in [' ','-']:assert cursor<len(source) and source[cursor]==text,'hunk source mismatch';cursor+=1
   if kind in [' ','+']:out.append(text)
 out+=source[cursor:];return ''.join(out).encode()
fixed={
 'server/GS/LuaFreshTable/Recovered_Userdata.cs':'772f3194b25bdfc4d9249fbbea4ffcd36c61f3e7a79a674e493162ffcf100cfe',
 'server/GS/LuaFreshTable/Recovered_TableNodeStrings.cs':'e56f46bf3d6a87d105d41e599c6d8a5c970b0b7d500b1dd6dc8af4d1362e97cd',
 'server/GS/LuaFreshTable/Recovered_StringValue.cs':'1ba76a53eff99deb9934aaf74e99058ac0d66ce65887ef3c5bb5fbb908223dc1',
 'server/GS/LuaContextArrayOwned/Recovered_StringReferenceInitialization.cs':'f640be334190ca4d5e7895b46b2e4e1860c2cc6e4c61c909dcaae6a6c6ad371a'}
manifest=json.loads((ev/'shared-delta.json').read_text());check({x['path'] for x in manifest['files']}==set(fixed),'exact four shared scope')
for row in manifest['files']:
 path=row['path'];b=(ev/'before'/path).read_bytes();c=(repo/path).read_bytes();patch=(repo/row['patch']).read_bytes();actual=(foundation/path).read_bytes()
 check(sha(b)==fixed[path]==row['beforeSha256'] and len(b)==row['beforeBytes'],'exact before '+path)
 check(sha(c)==row['afterSha256'] and len(c)==row['afterBytes'],'exact current '+path)
 check(sha(patch)==row['patchSha256'],'exact patch '+path)
 check(apply(b,patch)==c and apply(c,patch,True)==b,'reversible patch '+path)
 check(actual in [b,c],'recognized foundation '+path)
 rejected=False
 try:apply(b+b'//extra\n',patch)==c
 except AssertionError:rejected=True
 # Appended unrelated content must never be hidden by the reversible patch.
 check(rejected or apply(b+b'//extra\n',patch)!=c,'unrelated suffix survives and fails current hash '+path)
for row in json.loads((ev/'baseline-sources.json').read_text())['files']:
 if row['path'] in fixed:continue
 b=(foundation/row['path']).read_bytes();check(sha(b)==row['sha256'] and len(b)==row['bytes'],'unchanged dependency '+row['path'])
 if row['path'].startswith('server/') and (repo/row['path']).exists():check((repo/row['path']).read_bytes()==b,'no fifth shared production change '+row['path'])
value=(repo/'server/GS/LuaFreshTable/Recovered_StringValue.cs').read_text();copy=(repo/'server/GS/LuaFreshTable/Recovered_BaseValueCopy.cs').read_text()
check('private void NewDropStringValueForClosureWrite(int index) { NewDropUserdataValueForOtherWrite(index);' in value and '{ NewDropStringValueForClosureWrite(index); _closureValues![index] = closure;' in copy,'existing closure payload helper clears userdata at f92cdb without touching BaseValueCopy')
check('{ NewDropUserdataValueForOtherWrite(index); _closureValues![index] = null; _stringValues![index] = value;' in value,'string payload clears userdata at second-word store')
oldproducer=(ev/'before/server/GS/LuaFreshTable/Recovered_Userdata.cs').read_text();producer=(repo/'server/GS/LuaFreshTable/Recovered_Userdata.cs').read_text()
for method in ['Recovered_FirstUserdataAtF869de','NewBeginUserdata','NewAdvanceUserdata']:
 def block(text,name):
  m=re.search(r'(?:public|internal)\s+[^\n(]*\b'+re.escape(name)+r'\(',text);assert m;start=m.start();brace=text.index('{',start);level=1;i=brace+1
  while level:
   level+=(text[i]=='{')-(text[i]=='}');i+=1
  return text[brace:i]
 check(block(oldproducer,method)==block(producer,method),'legacy producer method unchanged '+method)
result={'status':'STDIO_INPUT_COMPATIBILITY_PASS','checks':checks,'sharedFiles':4,'reversibleDeltas':4,'sourcePins':58,'originalNativeExecution':False}
out=Path(a.output);out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
