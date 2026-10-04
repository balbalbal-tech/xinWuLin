#!/usr/bin/env python3
"""Compile isolated single-defect managed mutants. All executed network tests remain own-loopback only."""
import json,os,shutil,subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOTNET=os.environ.get('DOTNET','dotnet')
PATH=Path('server/GS/SocketStartup/Recovered_LinuxX64LoopbackListener.cs');source=(ROOT/PATH).read_text()
mutants={
 'mapped_enum_broadens_port_sharing':('owned.SetRawSocketOption(1, 2, [1, 0, 0, 0]);','owned.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.ReuseAddress, true);'),
 'unspecified_metadata':('SocketType.Stream, ProtocolType.Tcp','SocketType.Stream, ProtocolType.Unspecified'),
 'blocking_listener':('owned.Blocking = false;','owned.Blocking = true;'),
 'wrong_backlog':('SourceListenBacklogArgument = 8','SourceListenBacklogArgument = 7'),
 'wrong_actual_listen_argument':('owned.Listen(SourceListenBacklogArgument);','owned.Listen(32);'),
 'reuse_disabled':('owned.SetRawSocketOption(1, 2, [1, 0, 0, 0]);','owned.SetRawSocketOption(1, 2, [0, 0, 0, 0]);'),
 'linger_disabled':('socket.SetRawSocketOption(1, 13, [1, 0, 0, 0, 0, 0, 0, 0])','socket.SetRawSocketOption(1, 13, [0, 0, 0, 0, 0, 0, 0, 0])'),
 'missing_close':('finally { socket.Dispose(); }','finally { /* mutant retains descriptor */ }'),
 'close_before_linger':('try { socket.SetRawSocketOption(1, 13,','try { socket.Dispose(); socket.SetRawSocketOption(1, 13,'),
 'missing_failure_cleanup':('if (owned is not null) CloseOwnedSocket(owned, newBeforeCloseObserver);','/* mutant skips failed-candidate cleanup */'),
 'all_interface_guard':('if (octets[0] != 127)','if (false)'),
 'port_range_guard':('if (port < 0 || port > ushort.MaxValue)','if (false)'),
 'post_dispose_borrow':('ObjectDisposedException.ThrowIf(_disposed, this);','/* mutant returns stale borrowing */'),
}
results=[]
for name,(before,after) in mutants.items():
    if before not in source:raise ValueError(name+' source pattern absent')
    destination=ROOT/'runtime/gs-foundation/listener-startup/mutants'/name
    if destination.exists():shutil.rmtree(destination)
    for path in ['server/GS/SocketStartup','tests/GsFoundation.SocketStartup']:shutil.copytree(ROOT/path,destination/path)
    (destination/PATH).write_text(source.replace(before,after))
    build=subprocess.run([DOTNET,'build',str(destination/'tests/GsFoundation.SocketStartup/GsFoundation.SocketStartup.Tests.csproj'),'-c','Release','-p:UseSharedCompilation=false','-p:TreatWarningsAsErrors=false','-m:1'],capture_output=True,text=True,timeout=90)
    if build.returncode:raise RuntimeError(name+' failed to compile\n'+build.stdout+build.stderr)
    run=subprocess.run([DOTNET,str(destination/'runtime/gs-foundation/listener-startup/bin/tests/Release/net8.0/GsFoundation.SocketStartup.Tests.dll')],capture_output=True,text=True,timeout=30)
    if run.returncode==0:raise RuntimeError('surviving mutant '+name)
    results.append(dict(mutant=name,compiled=True,rejected=True,exitCode=run.returncode,error=run.stderr.splitlines()[0] if run.stderr else 'none'))
    print('KILLED '+name,flush=True)
print(json.dumps(results,indent=2))
