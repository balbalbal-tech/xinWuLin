#!/usr/bin/env python3
from pathlib import Path
import argparse,hashlib,json,re
p=argparse.ArgumentParser();p.add_argument('--foundation',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];foundation=Path(a.foundation);e=repo/'docs/gs-foundation/lua-stdio-output-aliases/evidence';checks=0
def ck(ok,label):
 global checks
 checks+=1
 if not ok:raise AssertionError(label)
def sha(b):return hashlib.sha256(b).hexdigest()
def apply(raw,patch,reverse=False):
 source=raw.decode().splitlines(True);lines=patch.decode().splitlines(True);out=[];cursor=0;i=2
 while i<len(lines):
  m=re.match(r'@@ -(\d+)(?:,(\d+))? \+(\d+)(?:,(\d+))? @@',lines[i]);assert m;start=int(m.group(3 if reverse else 1))-1;i+=1;assert start>=cursor;out+=source[cursor:start];cursor=start
  while i<len(lines)and not lines[i].startswith('@@ '):
   kind=lines[i][0];text=lines[i][1:];i+=1
   if reverse:kind={'+':'-','-':'+',' ':' '}[kind]
   if kind in [' ','-']:assert source[cursor]==text;cursor+=1
   if kind in [' ','+']:out.append(text)
 out+=source[cursor:];return ''.join(out).encode()
fixed={'server/GS/LuaFreshTable/New_TemporaryInputOwner.cs':'b11eb2447ae2c23c499d2b7f0e0315cd06ea264ae04669a84de05e5ab2e11678','server/GS/LuaFreshTable/Recovered_StdioUserdata.cs':'8b18826ad92fec7c25043cd6fe50a04ae97b441713c851dd71c94170faf595b4','server/GS/LuaContextArrayOwned/Recovered_StdioInputInitialization.cs':'4868906f2341ff58c4e152158b7a61917cc8f8cfc0529020efeabb39e4785da9'}
deltas=json.loads((e/'shared-delta.json').read_text())['files'];ck({x['path']for x in deltas}==set(fixed),'exact shared3')
for row in deltas:
 path=row['path'];before=(e/'before'/path).read_bytes();current=(repo/path).read_bytes();patch=(repo/row['patch']).read_bytes();actual=(foundation/path).read_bytes();ck(sha(before)==row['beforeSha256']==fixed[path],'before '+path);ck(sha(current)==row['afterSha256'],'current '+path);ck(sha(patch)==row['patchSha256'],'patch '+path);ck(apply(before,patch)==current and apply(current,patch,True)==before,'reversible '+path);ck(actual in [before,current],'recognized '+path)
for row in json.loads((e/'baseline-sources.json').read_text())['files']:
 if row['path']in fixed:continue
 b=(foundation/row['path']).read_bytes();ck(sha(b)==row['sha256']and len(b)==row['bytes'],'unchanged dependency '+row['path'])
 if row['path'].startswith('server/')and(repo/row['path']).exists():ck((repo/row['path']).read_bytes()==b,'no fourth shared '+row['path'])
def method(text,name):
 m=re.search(r'(?:public|private|internal)\s+[^\n(]*\b'+re.escape(name)+r'\(',text);assert m;begin=text.index('{',m.start());n=1;i=begin+1
 while n:n+=(text[i]=='{')-(text[i]=='}');i+=1
 return text[begin:i]
old=(e/'before/server/GS/LuaContextArrayOwned/Recovered_StdioInputInitialization.cs').read_text();new=(repo/'server/GS/LuaContextArrayOwned/Recovered_StdioInputInitialization.cs').read_text()
for name in ['Run','NewCompleteGlobal','Dispose']:ck(method(old,name)==method(new,name),'first input boundary unchanged '+name)
old=(e/'before/server/GS/LuaFreshTable/New_TemporaryInputOwner.cs').read_text();new=(repo/'server/GS/LuaFreshTable/New_TemporaryInputOwner.cs').read_text()
for name in ['NewAcquireLease','Release','Cleanup','NewBeforeAllocation','NewBorrowFor','Dispose']:ck(method(old,name)==method(new,name),'repaired lease/count/lifetime path preserved '+name)
for path in ['server/GS/LuaFreshTable/New_TemporaryInputOwner.cs','server/GS/LuaFreshTable/Recovered_OutputUserdata.cs','server/GS/LuaContextArrayOwned/Recovered_StdioOutputAliases.cs']:
 text=(repo/path).read_text();ck(not any(x in text for x in ['DllImport','LibraryImport','Console.OpenStandard','Stream.Null','NativeLibrary.Load','Marshal.Read','fclose(']),'no native/standard-resource substitution '+path)
 if 'TemporaryInputOwner'not in path:ck(not any(x in text for x in ['new FileStream','File.Open','.Read(','.Write(','ReadAll','WriteAll']),'initializer zero resource content I/O '+path)
result={'status':'OUTPUT_ALIASES_COMPATIBILITY_PASS','checks':checks,'sourcePins':57,'sharedFiles':3,'reversibleDeltas':3,'originalNativeExecution':False};out=Path(a.output);out.parent.mkdir(parents=True,exist_ok=True);out.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result))
