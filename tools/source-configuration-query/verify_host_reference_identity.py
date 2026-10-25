#!/usr/bin/env python3
"""Verify the explicit Host reference contract after building the read-only adapter.
Usage: verify_host_reference_identity.py HOST_DLL READER_OUTPUT_DIRECTORY
No assemblies or diagnostic environment dumps are executed/read.
"""
import hashlib,json,sys,xml.etree.ElementTree as ET
from pathlib import Path
host,output=map(Path,sys.argv[1:]);project=Path(__file__).with_name("HostReader.csproj")
expected="{HintPathFromItem};{TargetFrameworkDirectory};{RawFileName}"
assert ET.parse(project).findtext(".//AssemblySearchPaths")==expected,"reader_reference_search_contract"
def digest(path):
    assert path.stat().st_size<=128*1024*1024,"host_file_budget"
    h=hashlib.sha256()
    with path.open("rb") as f:
        for block in iter(lambda:f.read(65536),b""):h.update(block)
    return h.hexdigest()
a=digest(host);b=digest(output/"Jianxia2.BusinessHost.dll")
assert a==b,"reader_copied_host_identity"
print(json.dumps({"status":"PASS","hostSha256":a,"candidateAssemblyFilesEnabled":False,"assembliesExecuted":False}))
