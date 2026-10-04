#!/usr/bin/env python3
"""Exactly two allowed existing deltas, all other before files unchanged."""
import argparse,hashlib,json,os
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/accept-candidate'
A='server/GS/SetupSendLinuxX64/Recovered_KG_SocketServerAcceptor.cs';L='server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs'
ALLOWED={A:'e2b5ebfe12c6a01caafaa2aaed17f1ef95a8b0f9855b100f00f560504975494e',L:'deaac02b6b2bdcbdca04bc12de4685fbee5dcbd5c176a370635f128186300f33'}
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 p=argparse.ArgumentParser();p.add_argument('--target',type=Path);a=p.parse_args();base=json.loads((DOC/'baseline.json').read_text());delta={r['path']:r for r in json.loads((DOC/'exact-delta.json').read_text())['changes']};assert set(delta)==set(ALLOWED);unchanged=0
 for r in base['files']:
  path=r['path'];old=(DOC/'before'/path).read_bytes();new=(ROOT/path).read_bytes();assert hashlib.sha256(old).hexdigest()==r['beforeSha256']
  if path not in ALLOWED:assert old==new,path;unchanged+=1;continue
  d=delta[path];assert d['beforeSha256']==ALLOWED[path]==r['beforeSha256'];assert hashlib.sha256(new).hexdigest()==d['afterSha256'];fwd=old.decode();rev=new.decode()
  for e in reversed(d['edits']):
   i,j,k,l=e['beforeStart'],e['beforeEnd'],e['afterStart'],e['afterEnd'];assert fwd[i:j]==e['before'] and rev[k:l]==e['after'];fwd=fwd[:i]+e['after']+fwd[j:];rev=rev[:k]+e['before']+rev[l:]
  assert fwd.encode()==new and rev.encode()==old
  if a.target:assert sha(a.target/path)==ALLOWED[path],path
 assert len(base['files'])==27 and unchanged==25
 assert (ROOT/A).read_text()==(DOC/'before'/A).read_text().replace('public sealed class Recovered_KG_SocketServerAcceptor','public sealed partial class Recovered_KG_SocketServerAcceptor')
 native='\n'.join(p.read_text() for p in (ROOT/'server/GS/SetupSendLinuxX64').glob('*.cs'));assert native.count('[DllImport(')==6
 for name in ['poll','send','time','epoll_create','close','accept']:assert f'EntryPoint = "{name}"' in native
 for name in ['accept4','epoll_ctl','signal','sigaction','fcntl']:assert f'EntryPoint = "{name}"' not in native
 assert native.count('NativeLibrary.SetDllImportResolver(')==1
 assert 'AllowUnsafeBlocks' not in (ROOT/'server/Jianxia2.Server.csproj').read_text()
 candidate=(ROOT/'server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs').read_text()
 for bad in ['AcceptAsync(', 'SendAsync(', 'ReceiveAsync(', '.Blocking =', 'Recovered_SetupMode0(', 'NewLinuxProcessMode0Setup.']:assert bad not in candidate,bad
 whitelist=DOC/'whitelist.json'
 if whitelist.exists():
  expected=set(json.loads(whitelist.read_text())['files']);actual=set()
  for parent,dirs,files in os.walk(ROOT):
   dirs[:]=[x for x in dirs if x not in ['runtime','__pycache__','.git','bin','obj']]
   for f in files:actual.add(str((Path(parent)/f).relative_to(ROOT)))
  assert actual==expected,{'extra':sorted(actual-expected),'missing':sorted(expected-actual)}
 manifest=DOC/'PAYLOAD.sha256'
 if manifest.exists():
  for line in manifest.read_text().splitlines():
   h,path=line.split('  ',1);assert sha(ROOT/path)==h,path
 print('PASS 27 before files; 25 unchanged; only partial modifier and held-libc accept export deltas; frozen scope/hash verified')
if __name__=='__main__':main()
