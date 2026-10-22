#!/usr/bin/env python3
"""Copy explicit schema-2 startup data beside an exported client executable/PCK.
No schema-1 fallback, embedded-manifest fallback, compiler or gameplay changes.
"""
import argparse, json, pathlib
from runtime_skill_cost_manifest import read, digest, require
p=argparse.ArgumentParser();p.add_argument('--manifest',required=True,type=pathlib.Path);p.add_argument('--client-directory',required=True,type=pathlib.Path);a=p.parse_args()
require(a.client_directory.is_dir(),'exported-client-directory-missing')
raw,m=read(a.manifest);target=a.client_directory/'config/runtime-skill-costs.json'
require(not target.is_symlink() and not target.parent.is_symlink(),'exported-configuration-link')
target.parent.mkdir(exist_ok=True);target.write_bytes(raw)
print(json.dumps({'file':str(target),'sha256':digest(raw).upper(),'bytes':len(raw),'schemaVersion':2,'costs':len(m['rows']),'mode':'explicit-external-startup-data-not-embedded'}))
