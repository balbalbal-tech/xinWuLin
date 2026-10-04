#!/usr/bin/env python3
"""Verify the four approved shared deltas and frozen new candidate scope."""
import argparse,hashlib,json,os
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]; DOC=ROOT/'docs/gs-foundation/acceptor-startup'
ALLOWED={
 'server/GS/SocketStartup/Recovered_LinuxX64LoopbackListener.cs':'8cea8598ce3ba9ac30785e99c4a51a941c92eb98ba2a15c71cd2ba6f4b935b2f',
 'server/GS/SetupSendLinuxX64/NewPinnedSystemLibc.cs':'c1a1b5fa794cf98cd85a4927fc5e70886b1364730ab8e7920e726280f5f07803',
 'server/GS/SetupSendLinuxX64/GsFoundation.SetupSend.LinuxX64.csproj':'6379ba3f1f08f85494a9d55233eb3162ac0e0996a18ce09b49195ec0f6010e7d',
 'server/Jianxia2.Server.csproj':'92fac211bb460b582dd131ddd53cbeebdca15d6721649417e8da9e0a2d20d40f'}
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 p=argparse.ArgumentParser();p.add_argument('--target',type=Path);a=p.parse_args()
 base=json.loads((DOC/'baseline.json').read_text());delta={r['path']:r for r in json.loads((DOC/'exact-delta.json').read_text())['changes']};assert set(delta)==set(ALLOWED)
 unchanged=0
 for row in base['files']:
  path=row['path'];old=(DOC/'before'/path).read_bytes();new=(ROOT/path).read_bytes();assert hashlib.sha256(old).hexdigest()==row['beforeSha256']
  if path not in ALLOWED:assert old==new;unchanged+=1;continue
  d=delta[path];assert d['beforeSha256']==ALLOWED[path]==row['beforeSha256'];assert d['afterSha256']==hashlib.sha256(new).hexdigest()
  fwd=old.decode();rev=new.decode()
  for e in reversed(d['edits']):
   i,j,k,l=e['beforeStart'],e['beforeEnd'],e['afterStart'],e['afterEnd'];assert fwd[i:j]==e['before'] and rev[k:l]==e['after'];fwd=fwd[:i]+e['after']+fwd[j:];rev=rev[:k]+e['before']+rev[l:]
  assert fwd.encode()==new and rev.encode()==old
  if a.target:assert sha(a.target/path)==ALLOWED[path],path
 assert len(base['files'])==23 and unchanged==19
 native='\n'.join(p.read_text() for p in (ROOT/'server/GS/SetupSendLinuxX64').glob('*.cs'))
 assert native.count('[DllImport(')==5
 for name in ['poll','send','time','epoll_create','close']:assert f'EntryPoint = "{name}"' in native
 for name in ['epoll_ctl','accept','accept4','signal','sigaction']:assert f'EntryPoint = "{name}"' not in native
 assert native.count('NativeLibrary.SetDllImportResolver(')==1
 assert 'AllowUnsafeBlocks' not in (ROOT/'server/Jianxia2.Server.csproj').read_text()
 whitelist=DOC/'whitelist.json'
 if whitelist.exists():
  allowed=set(json.loads(whitelist.read_text())['files']);actual=set()
  for parent,dirs,files in os.walk(ROOT):
   dirs[:]=[d for d in dirs if d not in ['runtime','__pycache__','.git','bin','obj']]
   for f in files:actual.add(str((Path(parent)/f).relative_to(ROOT)))
  assert actual==allowed,{'extra':sorted(actual-allowed),'missing':sorted(allowed-actual)}
 manifest=DOC/'PAYLOAD.sha256'
 if manifest.exists():
  for line in manifest.read_text().splitlines():
   h,path=line.split('  ',1);assert sha(ROOT/path)==h,path
 print('PASS 23 before files; 19 unchanged dependencies; exactly four reversible permitted deltas; only five private native imports; frozen scope/hash verified')
if __name__=='__main__':main()
