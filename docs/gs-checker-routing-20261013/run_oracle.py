#!/usr/bin/env python3
from pathlib import Path
import argparse,gzip,hashlib,json,subprocess
p=argparse.ArgumentParser();p.add_argument('--dotnet',required=True);p.add_argument('--harness',required=True);p.add_argument('--fixtures',type=Path,required=True);p.add_argument('--out',type=Path,required=True);a=p.parse_args()
f=a.fixtures;o=a.out;o.mkdir(parents=True,exist_ok=True)
archive=json.loads((f/'MANIFEST.json').read_text())
for entry in archive['files']:
 path=f/entry['path'];assert path.stat().st_size==entry['bytes'] and hashlib.sha256(path.read_bytes()).hexdigest()==entry['sha256'],f'frozen source archive changed {path}'
freeze=json.loads((f/'SPLIT_FREEZE.json').read_text())
for name,d in freeze.items():
 packed=(f/name).read_bytes();assert len(packed)==d['bytes'] and hashlib.sha256(packed).hexdigest()==d['gzip_sha256'],f'frozen compressed fixture changed {name}'
 raw=gzip.decompress(packed);assert hashlib.sha256(raw).hexdigest()==d['raw_sha256'],f'frozen raw fixture changed {name}'
 assert len(raw.splitlines())==d['rows']>0,f'frozen row count changed {name}'
output=o/'source.actual.jsonl.gz'
subprocess.run([a.dotnet,a.harness,str(f/'source.inputs.jsonl.gz'),str(output),freeze['source.inputs.jsonl.gz']['gzip_sha256']],check=True)
subprocess.run(['python3',str(Path(__file__).with_name('compare_actual.py')),str(f/'source.expected.jsonl.gz'),str(output),'--output',str(o/'source.comparison.json')],check=True)
