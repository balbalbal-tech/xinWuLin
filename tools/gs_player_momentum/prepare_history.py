#!/usr/bin/env python3
"""Materialize exact unchanged previous manifests, finding saved before bytes by their pinned hash."""
import argparse,hashlib,json,shutil,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
def sha(b):return hashlib.sha256(b).hexdigest()
def prepare(output):
 output.resolve().relative_to((ROOT/'runtime').resolve())
 if output.exists():raise ValueError('fresh historical output required')
 blobs={}
 for directory in ['server','tests','tools','docs']:
  for p in (ROOT/directory).rglob('*'):
   if p.is_file() and 'bin' not in p.parts and 'obj' not in p.parts:
    b=p.read_bytes();blobs.setdefault(sha(b),p)
 records=[]
 for name in ['ini-file-load','momentum-owned-reader','momentum-specified']:
  rel=f'docs/gs-foundation/{name}/evidence/delivery-whitelist.json';manifest=json.loads((ROOT/rel).read_text());root=output/name;rows={r['path']:r.get('sha256',r.get('newSha256')) for k in ['newFiles','changedFiles','dependencies'] for r in manifest.get(k,[])};rows[rel]=sha((ROOT/rel).read_bytes());bridges=[]
  for path,pin in rows.items():
   if pin not in blobs:raise ValueError('saved before bytes unavailable '+name+' '+path+' '+pin)
   source=ROOT/path if (ROOT/path).is_file() and sha((ROOT/path).read_bytes())==pin else blobs[pin];q=root/path;q.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(source,q)
   if source!=ROOT/path:bridges.append(dict(path=path,fromFile=str(source.relative_to(ROOT)),sha256=pin))
  tool='gs_'+name.replace('-','_');c=subprocess.run([sys.executable,'-B',str(root/'tools'/tool/'check_whitelist.py'),'--published-root',str(root)],text=True,capture_output=True)
  if c.returncode:raise ValueError(name+' strict checker\n'+c.stdout+c.stderr)
  print(name+f': {len(rows)} exact historical files; '+c.stdout.strip(),flush=True);records.append(dict(stage=name,files=len(rows),manifestSha256=rows[rel],restored=bridges))
 (output/'bridges.json').write_text(json.dumps(records,indent=2)+'\n');return records
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--output',required=True,type=Path);a=p.parse_args();prepare(a.output.resolve())
