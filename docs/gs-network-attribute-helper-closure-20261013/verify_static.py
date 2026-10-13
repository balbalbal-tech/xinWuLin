#!/usr/bin/env python3
"""Verify this document bundle and original GS static evidence; never execute GS."""
import argparse,hashlib,json,pathlib,subprocess,sys
R=pathlib.Path(__file__).resolve().parent
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('--elf',type=pathlib.Path,required=True,help='Read-only original unpacked ELF. No GS execution or emulation.')
a=p.parse_args()
manifest=json.loads((R/'MANIFEST.json').read_text())
files=manifest['files'];expected={x['path'] for x in files}
actual={str(x.relative_to(R)) for x in R.rglob('*') if x.is_file() and x.name!='MANIFEST.json'}
assert actual==expected,{'missing':sorted(expected-actual),'extra':sorted(actual-expected)}
for entry in files:
 raw=(R/entry['path']).read_bytes()
 assert len(raw)==entry['bytes'] and hashlib.sha256(raw).hexdigest()==entry['sha256'],entry['path']
assert manifest['file_count']==len(files)
assert manifest['total_bytes']==sum(x['bytes'] for x in files)
results={}
for name,script in [('helpers','helpers/capture_verify.py'),('initialization','init/verify_static.py')]:
 result=subprocess.run([sys.executable,str(R/script),'--elf',str(a.elf.resolve())],check=True,capture_output=True,text=True)
 results[name]=json.loads(result.stdout)
print(json.dumps({'result':'PASS','scope':'Static files, ELF source bytes, control-flow/table/call-site evidence. No GS execution/emulation or SDK.','manifest_file_count':len(files),'manifest_total_bytes':manifest['total_bytes'],'source_elf_sha256':manifest['source_elf_sha256'],'checks':results},ensure_ascii=False,indent=2))
