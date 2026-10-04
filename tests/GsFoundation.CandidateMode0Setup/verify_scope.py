#!/usr/bin/env python3
"""Only the approved candidate partial/source-selector copy changes shared code."""
import argparse,hashlib,json,os
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/candidate-mode0-setup'
PATH='server/GS/SetupSendLinuxX64/NewLinuxAcceptCandidate.cs';PIN='f6cc245f2228cb9817f500c9afaf81310d1d97d50c4b0b301eb2c689f6354330'
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
def main():
 parser=argparse.ArgumentParser();parser.add_argument('--target',type=Path);a=parser.parse_args();base=json.loads((DOC/'baseline.json').read_text());deltas=json.loads((DOC/'exact-delta.json').read_text())['changes'];assert len(deltas)==1 and deltas[0]['path']==PATH;delta=deltas[0];unchanged=0
 for r in base['files']:
  path=r['path'];old=(DOC/'before'/path).read_bytes();new=(ROOT/path).read_bytes();assert hashlib.sha256(old).hexdigest()==r['beforeSha256']
  if path!=PATH:assert old==new,path;unchanged+=1;continue
  assert delta['beforeSha256']==r['beforeSha256']==PIN;assert delta['afterSha256']==hashlib.sha256(new).hexdigest();fwd=old.decode();rev=new.decode()
  for e in reversed(delta['edits']):
   i,j,k,l=e['beforeStart'],e['beforeEnd'],e['afterStart'],e['afterEnd'];assert fwd[i:j]==e['before'] and rev[k:l]==e['after'];fwd=fwd[:i]+e['after']+fwd[j:];rev=rev[:k]+e['before']+rev[l:]
  assert fwd.encode()==new and rev.encode()==old
 assert len(base['files'])==30 and unchanged==29
 if a.target:assert sha(a.target/PATH)==PIN
 old=(DOC/'before'/PATH).read_text();expected=old
 replacements=[
 ('NewLinuxAcceptedCandidate.Acquire(descriptor, out candidate, out nativeError, observation)','NewLinuxAcceptedCandidate.Acquire(descriptor, field18 ?? throw new InvalidOperationException("Unknown source setup mode."), out candidate, out nativeError, observation)'),
 ('public sealed class NewLinuxAcceptedCandidate : IDisposable','public sealed partial class NewLinuxAcceptedCandidate : IDisposable'),
 ('    private readonly NewAcceptCandidateProbe? observation;','    private readonly NewAcceptCandidateProbe? observation;\n    private readonly int sourceSetupMode;'),
 ('private NewLinuxAcceptedCandidate(NewAcceptCandidateProbe? observation) => this.observation = observation;','private NewLinuxAcceptedCandidate(int sourceSetupMode, NewAcceptCandidateProbe? observation)\n    { this.sourceSetupMode = sourceSetupMode; this.observation = observation; }'),
 ('internal static NewAcceptCandidateStatus Acquire(int listenerDescriptor, out NewLinuxAcceptedCandidate? published,','internal static NewAcceptCandidateStatus Acquire(int listenerDescriptor, int sourceSetupMode, out NewLinuxAcceptedCandidate? published,'),
 ('var owned = new NewLinuxAcceptedCandidate(observation);','var owned = new NewLinuxAcceptedCandidate(sourceSetupMode, observation);')]
 for before,after in replacements:assert expected.count(before)==1;expected=expected.replace(before,after)
 assert expected==(ROOT/PATH).read_text()
 start='                int descriptor = NewNativeAccept.Accept(listenerDescriptor, ref address, ref length);';end='                if (descriptor == -1)'
 def critical(t):return t[t.index(start):t.index(end,t.index(start))]
 assert critical(old)==critical(expected)
 native='\n'.join(p.read_text() for p in (ROOT/'server/GS/SetupSendLinuxX64').glob('*.cs'));assert native.count('[DllImport(')==6
 for name in ['poll','send','time','epoll_create','close','accept']:assert f'EntryPoint = "{name}"' in native
 for name in ['accept4','epoll_ctl','signal','sigaction','fcntl']:assert f'EntryPoint = "{name}"' not in native
 assert native.count('NativeLibrary.SetDllImportResolver(')==1
 assert 'AllowUnsafeBlocks' not in (ROOT/'server/Jianxia2.Server.csproj').read_text()
 current=(ROOT/'server/GS/SetupSendLinuxX64/NewLinuxCandidateMode0Setup.cs').read_text();assert current.count('NewLinuxProcessMode0Setup.Recovered_SetupMode0(socket, ref newSetupOutputs)')==1
 for bad in ['Func<','Action<','DllImport(','new Recovered_Mode0SetupProducer(','.Blocking =','NewLinuxSend44.Run(']:assert bad not in current,bad
 w=DOC/'whitelist.json'
 if w.exists():
  expectedFiles=set(json.loads(w.read_text())['files']);actual=set()
  for parent,dirs,files in os.walk(ROOT):
   dirs[:]=[d for d in dirs if d not in ['runtime','__pycache__','.git','bin','obj']]
   for f in files:actual.add(str((Path(parent)/f).relative_to(ROOT)))
  assert actual==expectedFiles,{'extra':sorted(actual-expectedFiles),'missing':sorted(expectedFiles-actual)}
 manifest=DOC/'PAYLOAD.sha256'
 if manifest.exists():
  for line in manifest.read_text().splitlines():
   h,path=line.split('  ',1);assert sha(ROOT/path)==h,path
 print('PASS30 before files;29 unchanged;one exact selector/partial delta;native acquire/install unchanged;no new import/provider;frozen scope/hash verified')
if __name__=='__main__':main()
