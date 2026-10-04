#!/usr/bin/env python3
"""Compile isolated behavioral mutants; never modifies maintained source or original inputs."""
import json, os, shutil, subprocess
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2];DOTNET=os.environ.get('DOTNET','dotnet')
source=ROOT/'server/GS/Ingress/Recovered_RawIngressOwner.cs';base=source.read_text()
mutants={
 'cross_stream_guard':('if (!ReferenceEquals(found.Stream, expectedStream)) return Recovered_RawIngressIoStatus.CrossStreamLease;','if (false) return Recovered_RawIngressIoStatus.CrossStreamLease;'),
 'generation_guard':('_pool.Recovered_Read(lease.Handle, out _) != Recovered_LinkResult.Success','false'),
 'backpressure':('if (connection.Queue.Count != 0) return new(Recovered_RawIngressIoStatus.Backpressure, PendingUnverifiedEnvelopes: connection.Queue.Count);','if (false) return new(Recovered_RawIngressIoStatus.Backpressure, PendingUnverifiedEnvelopes: connection.Queue.Count);'),
 'parser_clear':('connection.Parser.Recovered_Reset();','/* mutant skips parser clear */'),
 'socket_close':('connection.Stream.Dispose();','/* mutant skips owned socket close */'),
 'authentication_flag':('public bool AuthenticationEstablished => false;','public bool AuthenticationEstablished => true;'),
 'raw_mode':('new(4, true)','new(2, true)'),
 'queue_bound':('connection.Queue.Count < Profile.QueuedEnvelopeLimit','connection.Queue.Count <= Profile.QueuedEnvelopeLimit'),
 'local_release':('_pool.Recovered_ReleaseSlot(lease.Handle, out _);','/* mutant skips local release */'),
 'origin':('new Recovered_OriginatedRawEnvelope(lease.Handle, envelope!)','new Recovered_OriginatedRawEnvelope(default, envelope!)'),
}
results=[]
for name,(old,new) in mutants.items():
    if old not in base:raise ValueError('missing mutant source '+name)
    root=ROOT/'runtime/gs-foundation/raw-ingress/mutants'/name
    if root.exists():shutil.rmtree(root)
    for relative in ['server/GS/Connections','server/GS/Transport','server/GS/Ingress','tests/GsFoundation.RawIngress']:
        shutil.copytree(ROOT/relative,root/relative)
    (root/'server/GS/Ingress/Recovered_RawIngressOwner.cs').write_text(base.replace(old,new))
    build=subprocess.run([DOTNET,'build',str(root/'tests/GsFoundation.RawIngress/GsFoundation.RawIngress.Tests.csproj'),'-c','Release','-p:UseSharedCompilation=false','-p:TreatWarningsAsErrors=false','-m:1'],capture_output=True,text=True,timeout=75)
    if build.returncode:raise RuntimeError('mutant did not compile '+name+'\n'+build.stdout+build.stderr)
    dll=root/'runtime/gs-foundation/raw-ingress/bin/tests/Release/net8.0/GsFoundation.RawIngress.Tests.dll'
    run=subprocess.run([DOTNET,str(dll)],capture_output=True,text=True,timeout=40)
    if run.returncode==0:raise RuntimeError('surviving mutant '+name)
    results.append(dict(mutant=name,compiled=True,rejected=True,exitCode=run.returncode,lastError=run.stderr.splitlines()[0] if run.stderr else 'none'))
    print('KILLED '+name,flush=True)
print(json.dumps(results,indent=2))
