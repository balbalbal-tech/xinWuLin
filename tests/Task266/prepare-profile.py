#!/usr/bin/env python3
"""Materialize an isolated task266 profile. Never writes canonical game resources."""
import argparse, hashlib, json, pathlib, shutil, tempfile
here=pathlib.Path(__file__).resolve().parent
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--output',required=True,help='Fresh isolated output directory; must not exist')
args=parser.parse_args(); output=pathlib.Path(args.output).resolve()
repo=here.parents[1]; canonical=repo/'server-business/Online/StarterStory/Resources'
if output.exists(): raise SystemExit('Output already exists; use a fresh test directory')
if output==canonical or canonical in output.parents: raise SystemExit('Refusing canonical-resource output')
rows=json.loads((here/'profile-pins.json').read_text())['files']
inputs=[]
for row in rows:
 relative=pathlib.PurePosixPath(row['path'])
 if relative.is_absolute() or '..' in relative.parts: raise SystemExit('Invalid profile relative path')
 source=(canonical if row['source']=='canonical' else here/'profile-overrides')/relative
 data=source.read_bytes()
 if len(data)!=row['bytes'] or hashlib.sha256(data).hexdigest()!=row['sha256']: raise SystemExit('Profile input mismatch: '+row['path'])
 inputs.append((relative,data))
output.parent.mkdir(parents=True,exist_ok=True)
stage=pathlib.Path(tempfile.mkdtemp(prefix='.task266-',dir=output.parent))
try:
 for relative,data in inputs:
  dest=stage/relative;dest.parent.mkdir(parents=True,exist_ok=True);dest.write_bytes(data)
 stage.rename(output)
except BaseException:
 shutil.rmtree(stage);raise
print('Prepared isolated task266 profile:',output)
