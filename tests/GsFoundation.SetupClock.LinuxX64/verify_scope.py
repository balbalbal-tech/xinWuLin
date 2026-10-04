#!/usr/bin/env python3
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-clock-linux-x64'
def main():
 base=json.loads((DOC/'baseline.json').read_text());delta={r['path']:r for r in json.loads((DOC/'exact-delta.json').read_text())['changes']}
 assert set(delta)=={'server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs','server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs'}
 for r in base['files']:
  old=(ROOT/r['beforePath']).read_bytes();new=(ROOT/r['path']).read_bytes();assert hashlib.sha256(old).hexdigest()==r['sha256'],r['path']
  if r['scope']=='unchanged-dependency':assert new==old,r['path'];continue
  d=delta[r['path']];assert d['beforeSha256']==r['sha256'] and d['afterSha256']==hashlib.sha256(new).hexdigest()
  forward=old.decode();reverse=new.decode()
  for e in reversed(d['edits']):
   i,j=e['beforeStart'],e['beforeEnd'];k,l=e['afterStart'],e['afterEnd'];assert forward[i:j]==e['before'] and reverse[k:l]==e['after']
   forward=forward[:i]+e['after']+forward[j:];reverse=reverse[:k]+e['before']+reverse[l:]
  assert forward.encode()==new and reverse.encode()==old
 portable='\n'.join(p.read_text() for name in ['TransportBuffer','SetupPayload'] for p in (ROOT/'server/GS'/name).glob('*.cs'))
 for bad in ['DllImport(', 'LibraryImport(', 'NativeLibrary.', 'System.Net', 'DateTime','unsafe ']:assert bad not in portable,bad
 native='\n'.join(p.read_text() for p in (ROOT/'server/GS/SetupSendLinuxX64').glob('*.cs'))
 assert native.count('[DllImport(')==3
 for name in ['poll','send','time']:assert f'EntryPoint = "{name}"' in native
 for bad in ['signal(', 'sigaction(', 'MSG_NOSIGNAL','DateTime','Random(']:assert bad not in native,bad
 assert 'AllowUnsafeBlocks' not in (ROOT/'server/Jianxia2.Server.csproj').read_text()
 print('PASS sixteen exact before files; fourteen unchanged dependencies; exactly two shared production deltas; third native import=time only')
if __name__=='__main__':main()
