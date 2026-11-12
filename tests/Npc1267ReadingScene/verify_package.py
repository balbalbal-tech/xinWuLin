"""Verify16 source bytes and small pages; no SDK/Godot launch."""
from pathlib import Path
import argparse,json,hashlib,ast
D=Path(__file__).resolve().parent

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--repo',type=Path,required=True);a=ap.parse_args();s=json.loads((D/'source-contract.json').read_text());assert len(s['sources'])==16
 for r in s['sources']:
  p=a.repo/r['repo_path']if r['source']=='repository'else D/r['project_path'];b=p.read_bytes();assert len(b)==r['bytes']and hashlib.sha256(b).hexdigest()==r['sha256'],str(p)
  if 'git_blob'in r:assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==r['git_blob']
 p=D/'fixture-data/SourcePages.json';r=next(r for r in s['dependencies']if r['name']==p.name);assert p.stat().st_size==r['bytes']and hashlib.sha256(p.read_bytes()).hexdigest()==r['sha256']
 for p in D.glob('*.py'):ast.parse(p.read_text())
 print('PACKAGING_ONLY: 16 originals and page bytes verified; no SDK or native execution')
if __name__=='__main__':main()
