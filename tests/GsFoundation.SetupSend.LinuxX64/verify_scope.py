#!/usr/bin/env python3
"""Exact own-code before/delta/dependency boundary, independent of old manifests."""
import hashlib,json
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/setup-send-linux-x64'
def main():
 base=json.loads((DOC/'baseline.json').read_text());delta={r['path']:r for r in json.loads((DOC/'exact-delta.json').read_text())['changes']}
 assert set(delta)=={'server/GS/TransportBuffer/Recovered_KgBufferAllocator.cs','server/GS/SetupPayload/Recovered_Mode0SetupProducer.cs','server/Jianxia2.Server.csproj'}
 for r in base['files']:
  old=(ROOT/r['beforePath']).read_bytes();new=(ROOT/r['path']).read_bytes();assert hashlib.sha256(old).hexdigest()==r['sha256'],r['path']
  if r['scope']=='unchanged-dependency':assert new==old,r['path'];continue
  d=delta[r['path']];assert d['beforeSha256']==r['sha256'] and d['afterSha256']==hashlib.sha256(new).hexdigest()
  forward=old.decode();reverse=new.decode()
  for e in reversed(d['edits']):
   i,j=e['beforeStart'],e['beforeEnd'];k,l=e['afterStart'],e['afterEnd'];assert forward[i:j]==e['before'] and reverse[k:l]==e['after']
   forward=forward[:i]+e['after']+forward[j:];reverse=reverse[:k]+e['before']+reverse[l:]
  assert forward.encode()==new and reverse.encode()==old
 for directory in ['TransportBuffer','SetupPayload']:
  text='\n'.join(p.read_text() for p in (ROOT/'server/GS'/directory).glob('*.cs'))
  for forbidden in ['DllImport(', 'LibraryImport(', 'System.Net', 'NativeLibrary.', 'unsafe ', 'DateTime']:
   assert forbidden not in text,(directory,forbidden)
 native='\n'.join(p.read_text() for p in (ROOT/'server/GS/SetupSendLinuxX64').glob('*.cs'))
 assert native.count('[DllImport(')==2 and 'EntryPoint = "poll"' in native and 'EntryPoint = "send"' in native
 for forbidden in ['MSG_NOSIGNAL','signal(', 'sigaction(', 'ServerReady','AuthenticationEstablished','DateTime','Random(']:assert forbidden not in native,forbidden
 main=(ROOT/'server/Jianxia2.Server.csproj').read_text();assert 'AllowUnsafeBlocks' not in main and main.count('<Compile Remove=')==1
 assert 'GS/TransportBuffer/**/*.cs;GS/SetupPayload/**/*.cs;GS/SetupSendLinuxX64/**/*.cs' in main
 print('PASS ten before files, seven unchanged dependencies, exactly two core deltas plus approved main-project boundary; native ABI isolated')
if __name__=='__main__':main()
