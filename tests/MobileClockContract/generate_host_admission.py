#!/usr/bin/env python3
"""Extract actual host allowlist predicates only; this is not host execution."""
import argparse,hashlib,json
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('source',type=Path);p.add_argument('output',type=Path);a=p.parse_args();s=a.source.read_text();methods=[]
for name in ['MobileControlInbound','MobileOutboundAllowed']:
 start=s.index('    private static bool '+name);end=s.index(';',start)+1;methods.append(s[start:end])
a.output.write_text('using Jianxia2.Shared;\ninternal static class HostClockAdmission\n{\n'+ '\n'.join(methods)+'\n internal static bool Inbound(ushort op)=>MobileControlInbound(op);\n internal static bool Outbound(ushort op,bool metric)=>MobileOutboundAllowed(op,metric);\n}\n')
print(json.dumps({'source':str(a.source),'source_sha256':hashlib.sha256(a.source.read_bytes()).hexdigest(),'generated_sha256':hashlib.sha256(a.output.read_bytes()).hexdigest(),'scope':'two exact host predicates with public test wrappers; no server execution'}))
