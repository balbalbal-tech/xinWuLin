#!/usr/bin/env python3
"""Copy an explicitly selected immutable manifest to an existing exported client.
The path is external beside the executable/PCK. Never hide it in the assembly.
"""
import argparse,hashlib,json,pathlib,shutil
p=argparse.ArgumentParser();p.add_argument('--manifest',required=True,type=pathlib.Path);p.add_argument('--client-directory',required=True,type=pathlib.Path);a=p.parse_args()
if not a.client_directory.is_dir():raise SystemExit('exported-client-directory-missing')
raw=a.manifest.read_bytes()
if len(raw)>65536 or json.loads(raw)['schemaVersion']!=1:raise SystemExit('manifest-size-or-schema')
target=a.client_directory/'config/runtime-skill-costs.json';target.parent.mkdir(exist_ok=True);target.write_bytes(raw)
print(json.dumps({'file':str(target),'sha256':hashlib.sha256(raw).hexdigest().upper(),'bytes':len(raw),'mode':'explicit-external-startup-data-not-embedded'}))
