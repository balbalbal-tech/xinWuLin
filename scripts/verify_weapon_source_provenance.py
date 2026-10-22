#!/usr/bin/env python3
"""Read-only check of a locally imported original weapon table against pinned Git blob and GS schema."""
import argparse,hashlib,json,pathlib
import generate_weapon_source_templates as generator
PROVENANCE='config/ordinary/weapon-source-provenance.v1.json'
def verify(root,source_path=None):
 p=json.loads((root/PROVENANCE).read_bytes(),object_pairs_hook=generator.nodup)
 if p.get('schemaVersion')!=1 or p.get('encoding')!='gbk':raise ValueError('weapon_provenance_schema')
 # Provenance is data, never a URL to fetch, a shell command, or code to execute.
 if p.get('localPath')!=generator.SOURCE:raise ValueError('weapon_provenance_local_path')
 b=(source_path or root/generator.SOURCE).read_bytes()
 blob=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
 if len(b)!=p['bytes'] or hashlib.sha256(b).hexdigest()!=p['sha256'] or blob!=p['blobSha1']:raise ValueError('weapon_provenance_bytes')
 d,rows=generator.load((root/generator.CONFIG).read_bytes(),b)
 return {'result':'PASS','repository':p['repository'],'commit':p['commit'],'path':p['path'],'blobSha1':blob,'bytes':len(b),'sha256':p['sha256'],'mappedRows':len(rows),'networkFetchPerformed':False}
if __name__=='__main__':
 a=argparse.ArgumentParser(description=__doc__);a.add_argument('--root',type=pathlib.Path,default=pathlib.Path(__file__).resolve().parents[1]);a.add_argument('--source',type=pathlib.Path,help='Optional independently downloaded raw GBK table to check, never executed or copied automatically');x=a.parse_args();print(json.dumps(verify(x.root,x.source),ensure_ascii=False,indent=2))
