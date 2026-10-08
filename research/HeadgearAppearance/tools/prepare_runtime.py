#!/usr/bin/env python3
"""Assemble an isolated runtime from a repository checkout, verifying every input.

Never modifies production files. Output must be new and outside the repository.
No download, installation, Godot import, build, rendering or network operation.
"""
from pathlib import Path
import argparse,hashlib,json,shutil,sys
sys.dont_write_bytecode=True
HERE=Path(__file__).resolve().parents[1]
sys.path.insert(0,str(HERE/'tools'))
import convert_headgear

def prepare(repository,output):
 repository=Path(repository).resolve();output=Path(output).resolve()
 if output.exists():raise ValueError('fresh runtime directory required')
 if output==repository or repository in output.parents:raise ValueError('runtime must be outside the repository')
 dependencies=json.loads((HERE/'DEPENDENCIES.json').read_text())
 loaded={}
 for f in dependencies['files']:
  p=repository/f['path'];raw=p.read_bytes()
  if p.is_symlink() or len(raw)!=f['bytes'] or hashlib.sha256(raw).hexdigest()!=f['sha256']:raise ValueError('dependency mismatch: '+f['path'])
  loaded[f['path']]=raw
 # Validate the source slice before making a runtime directory.
 convert_headgear.configure(repository,output)
 convert_headgear.extract()
 output.mkdir(parents=True)
 for p in (HERE/'client').rglob('*'):
  if p.is_file():
   dst=output/p.relative_to(HERE/'client');dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(p.read_bytes())
 for relative,raw in loaded.items():
  if not relative.startswith('client/assets/characters/'):continue
  dst=output/relative.removeprefix('client/');dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(raw)
 generated=convert_headgear.payloads()
 for relative,raw in generated.items():
  dst=output/relative;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(raw)
 expected=json.loads((HERE/'acceptance/runtime-inputs.json').read_text())['files']
 actual=[]
 for p in sorted(output.rglob('*')):
  if not p.is_file():continue
  raw=p.read_bytes();actual.append({'path':str(p.relative_to(output)),'bytes':len(raw),'sha256':hashlib.sha256(raw).hexdigest()})
 if actual!=expected:raise ValueError('assembled runtime differs from the accepted engine inputs')
 return {'passed':True,'files':len(actual),'generatedFiles':len(generated),'matchesAcceptedRuntime':True,'engineExecuted':False}

if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--repo-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
 print(json.dumps(prepare(a.repo_root,a.output),indent=2))
