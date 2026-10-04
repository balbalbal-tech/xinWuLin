#!/usr/bin/env python3
"""Inspect installed official managed IL only; create no Socket or accepted fd."""
import json,os,re,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/accept-candidate';DOTNET=os.environ.get('DOTNET','dotnet')
PINS={'System.Net.Sockets.dll':'28582b9c67b1fc870c4dee09dbabcf8f135e4ec9dc44dd91e625bd21331b8bea','System.Private.CoreLib.dll':'1f6ae40a2fa4e568b047960527056c5ff771dc3286c419f0a1082adb6e915740'}
VERSION='8.0.31+1219a42122cf5190c7f512850557e38c422430dc'
def main():
 build=subprocess.run([DOTNET,'build','tools/gs_accept_candidate_framework/Inspect.csproj','-c','Release','-m:1','-p:UseSharedCompilation=false'],cwd=ROOT,text=True,capture_output=True,timeout=120);assert build.returncode==0,build.stdout+build.stderr
 run=subprocess.run([DOTNET,'runtime/gs-foundation/accept-candidate/framework/bin/Release/net8.0/Inspect.dll'],cwd=ROOT,text=True,capture_output=True,timeout=30);assert run.returncode==0,run.stdout+run.stderr
 text=run.stdout;assemblies={}
 for name,h in PINS.items():
  lines=[l for l in text.splitlines() if l.startswith('ASSEMBLY ') and name in l];assert len(lines)==1 and VERSION in lines[0] and lines[0].endswith('SHA256='+h);assemblies[name]={'version':VERSION,'sha256':h}
 blocks={}
 for part in text.split('METHOD ')[1:]:
  name,body=part.split('\n',1);blocks[name]=body
 def method(prefix):
  b=[v for k,v in blocks.items() if k==prefix];assert len(b)==1,prefix;return b[0]
 ctor=method('System.Net.Sockets.SafeSocketHandle Void .ctor()')
 assert '0021 ldc.i4.1' in ctor and '0022 call Void .ctor(Boolean)' in ctor and '0028 ldc.i4.1' in ctor and '0029 stfld Boolean <OwnsHandle>k__BackingField' in ctor
 minus=method('Microsoft.Win32.SafeHandles.SafeHandleMinusOneIsInvalid Void .ctor(Boolean)');assert 'ldc.i4.m1' in minus and 'Void .ctor(IntPtr, Boolean)' in minus
 base=method('System.Runtime.InteropServices.SafeHandle Void .ctor(IntPtr, Boolean)');assert 'stfld IntPtr handle' in base and '0017 ldarg.2' in base and '0018 stfld Boolean _ownsHandle' in base
 invalid=method('Microsoft.Win32.SafeHandles.SafeHandleMinusOneIsInvalid Boolean get_IsInvalid()');assert 'ldc.i4.m1' in invalid and 'ceq' in invalid
 init=method('System.Runtime.InteropServices.Marshal Void InitHandle(System.Runtime.InteropServices.SafeHandle, IntPtr)');assert [l.split(' ',1)[1].strip() for l in init.splitlines() if l.strip()]==['ldarg.0','ldarg.1','callvirt Void SetHandle(IntPtr)','ret']
 setter=method('System.Runtime.InteropServices.SafeHandle Void SetHandle(IntPtr)');assert [l.split(' ',1)[1].strip() for l in setter.splitlines() if l.strip()]==['ldarg.0','ldarg.1','stfld IntPtr handle','ret']
 wrap=method('System.Net.Sockets.Socket Void .ctor(System.Net.Sockets.SafeSocketHandle, Boolean)');assert '0272 ldnull' in wrap and '0273 stfld System.Net.Sockets.SafeSocketHandle _handle' in wrap and '0279 call Void SuppressFinalize(System.Object)' in wrap and '027e rethrow' in wrap
 assert 'Dispose(' not in wrap and 'Close(' not in wrap
 load=method('System.Net.Sockets.Socket Void LoadSocketTypeFromHandle(System.Net.Sockets.SafeSocketHandle, System.Net.Sockets.AddressFamily ByRef, System.Net.Sockets.SocketType ByRef, System.Net.Sockets.ProtocolType ByRef, Boolean ByRef, Boolean ByRef, Boolean ByRef)');assert 'GetSocketType(' in load and 'GetIsNonBlocking(' in load and 'SetIsNonBlocking(' not in load
 release=method('System.Net.Sockets.SafeSocketHandle Boolean ReleaseHandle()');assert 'Boolean TryOwnClose()' in release and 'ldc.i4.1' in release and 'Boolean CloseHandle(Boolean, Boolean)' in release
 close=method('System.Net.Sockets.SafeSocketHandle Boolean CloseHandle(Boolean, Boolean)');assert 'Boolean OnHandleClose()' in close and 'get_OwnsHandle()' in close and 'DoCloseHandle(Boolean)' in close
 onclose=method('System.Net.Sockets.SafeSocketHandle Boolean OnHandleClose()');assert 'StopAndAbort()' in onclose
 actualclose=method('System.Net.Sockets.SafeSocketHandle System.Net.Sockets.SocketError DoCloseHandle(Boolean)');assert 'SetLingerOption(' in actualclose and 'CloseHandle(IntPtr)' in actualclose
 report={'assemblies':assemblies,'contracts':{'defaultOwning':True,'initialMinusOne':True,'zeroValid':True,'initHandleOnlyCallsSetHandle':True,'setHandleOnlyStoresField':True,'socketConstructorFailureClearsReferenceSuppressesFinalizerRethrows':True,'socketConstructorDoesNotClosePassedHandle':True,'socketMetadataReadsNativeBlocking':True,'owningSafeHandleReleaseSelectsAbortiveCleanup':True,'frameworkCloseAndLingerFailuresNotRuntimeObserved':True},'socketConstructed':False,'nativeAcceptCalled':False,'originalExecuted':False}
 (DOC/'evidence').mkdir(exist_ok=True);(DOC/'evidence/framework-contract.json').write_text(json.dumps(report,indent=2)+'\n')
 (DOC/'evidence/framework-il.txt').write_text(text.replace(str(Path(DOTNET).parent),'<official-sdk>'))
 print('PASS installed official '+VERSION+' ownership/installation/wrapper exception IL contracts')
if __name__=='__main__':main()
