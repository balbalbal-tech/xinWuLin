"""Source boundary assertions; these do not claim engine or transport execution."""
import json,re,pathlib,sys
root=pathlib.Path(sys.argv[1] if len(sys.argv)>1 else pathlib.Path(__file__).resolve().parents[2])
rows=json.loads((pathlib.Path(__file__).resolve().parent/'guards.json').read_text())
for row in rows:
 text=(root/row['path']).read_text();match=re.search(r'private (?:async )?(?:void|bool) '+row['method']+r'\([^\n]*\)\s*\{\s*([^\n]+)',text)
 assert match and match.group(1).strip()==row['guard'],row
allow={row['method'] for row in rows}|{'Send'}; found=[]
for path in (root/'client/Business').glob('BusinessMain*.cs'):
 current=''
 for line in path.read_text().splitlines():
  match=re.match(r'\s*(?:private|public|internal) (?:async )?\S+ (\w+)\(',line)
  if match:current=match.group(1)
  if re.search(r'_connection\.Send(?:Async|PathAsync|PacketAsync)\(',line):
   assert current in allow,(path.name,current);found.append({'path':path.name,'method':current})
assert len(found)==15,found
main=(root/'client/Business/BusinessMain.cs').read_text()
assert re.search(r'private void Send\([^\n]+\)\s*\{\s*if \(!LegacyGameplayEnabled\) return;',main)
assert re.search(r'private void Handle\([^\n]+\)\s*\{\s*if \(!LegacyGameplayEnabled\) return;',main)
print(json.dumps({'status':'PASS','guardedNewEntries':len(rows),'directLegacyWriterSites':len(found),'writers':found},indent=2))
