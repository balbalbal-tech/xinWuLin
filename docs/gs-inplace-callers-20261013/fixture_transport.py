#!/usr/bin/env python3
"""Lossless transport only. Original freeze, gzip and decoded identities stay authoritative.
Parts are consecutive bytes of ONE original gzip, not separate gzip members.
Never executes GS or uses the SDK; never writes decoded JSON.
"""
import argparse,contextlib,gzip,hashlib,io,json,os,pathlib,shutil,tempfile
HERE=pathlib.Path(__file__).resolve().parent
BLOCK=65536

def require(ok,message):
 if not ok:raise ValueError(message)

def layout(source,freeze):
 source=pathlib.Path(source);name=freeze['gzip_file']
 require(pathlib.Path(name).name==name,'logical gzip must be a basename')
 descriptor=source/(name+'.parts.json');plain=source/name
 if not descriptor.exists():
  require(not list(source.glob(name+'.part*')),'parts require their descriptor')
  require(plain.is_file(),'missing frozen gzip: '+name)
  return [{'file':name,'bytes':freeze['gzip_bytes'],'sha256':freeze['gzip_sha256']}]
 require(not plain.exists(),'ambiguous monolith and segmented transport')
 m=json.loads(descriptor.read_text())
 require(set(m)=={'schema','logical_file','packed_bytes','packed_sha256','decoded_bytes','decoded_sha256','part_bytes','parts'},'transport descriptor fields')
 require(m['schema']=='gs-lossless-gzip-parts-v1' and m['logical_file']==name,'transport schema or name')
 for key,frozen in [('packed_bytes','gzip_bytes'),('packed_sha256','gzip_sha256'),('decoded_bytes','uncompressed_bytes'),('decoded_sha256','uncompressed_sha256')]:
  require(m[key]==freeze[frozen],'descriptor differs from original freeze: '+key)
 require(type(m['part_bytes']) is int and 0<m['part_bytes']<=1048576,'part size limit')
 rows=m['parts'];expected=(freeze['gzip_bytes']+m['part_bytes']-1)//m['part_bytes']
 require(isinstance(rows,list) and len(rows)==expected and expected>0,'part count')
 for i,row in enumerate(rows):
  require(set(row)=={'file','bytes','sha256'},'part descriptor fields')
  require(row['file']==name+f'.part{i:03d}','part order/name')
  require(row['bytes']==min(m['part_bytes'],freeze['gzip_bytes']-i*m['part_bytes']),'part byte count')
  require(isinstance(row['sha256'],str) and len(row['sha256'])==64,'part digest shape')
 actual={p.name for p in source.glob(name+'.part*')}
 require(actual=={descriptor.name}|{r['file'] for r in rows},'exact transport path set')
 return rows

def chunks(source,rows):
 for row in rows:
  p=pathlib.Path(source)/row['file'];require(p.is_file() and not p.is_symlink(),'missing or symbolic transport file: '+row['file'])
  h=hashlib.sha256();size=0
  with p.open('rb') as f:
   while b:=f.read(BLOCK):size+=len(b);h.update(b);yield b
  require(size==row['bytes'] and h.hexdigest()==row['sha256'],'part identity mismatch: '+row['file'])

class PartsReader(io.RawIOBase):
 def __init__(self,source,rows):
  super().__init__();self.iterator=iter(chunks(source,rows));self.pending=b''
 def readable(self):return True
 def readinto(self,target):
  if not self.pending:
   self.pending=next(self.iterator,b'')
   if not self.pending:return 0
  count=min(len(target),len(self.pending));target[:count]=self.pending[:count];self.pending=self.pending[count:];return count
 def close(self):
  self.iterator.close();super().close()

@contextlib.contextmanager
def open_packed(source,freeze):
 with io.BufferedReader(PartsReader(source,layout(source,freeze))) as stream:yield stream

def verify(source,freeze):
 rows=layout(source,freeze);h=hashlib.sha256();size=0
 for b in chunks(source,rows):h.update(b);size+=len(b)
 require(size==freeze['gzip_bytes'] and h.hexdigest()==freeze['gzip_sha256'],'complete frozen gzip identity mismatch')
 rawhash=hashlib.sha256();rawsize=0
 with open_packed(source,freeze) as packed,gzip.GzipFile(fileobj=packed,mode='rb') as decoded:
  while b:=decoded.read(BLOCK):
   rawsize+=len(b);require(rawsize<=freeze['uncompressed_bytes'],'decoded size exceeds original freeze');rawhash.update(b)
 require(rawsize==freeze['uncompressed_bytes'] and rawhash.hexdigest()==freeze['uncompressed_sha256'],'complete decoded identity mismatch')
 return {'file':freeze['gzip_file'],'gzip_bytes':size,'gzip_sha256':h.hexdigest(),'uncompressed_bytes':rawsize,'uncompressed_sha256':rawhash.hexdigest(),'transport_parts':len(rows)}

def read_packed(source,freeze):
 verify(source,freeze)
 return b''.join(chunks(source,layout(source,freeze)))


def materialize_tree(source,output):
 source=pathlib.Path(source).resolve();raw_output=pathlib.Path(output).absolute()
 require(not any(p.is_symlink() for p in [raw_output,*raw_output.parents]),'symbolic output path')
 output=raw_output.resolve()
 manifest=json.loads((source/'TRANSPORT.json').read_text())
 require(manifest['schema']=='gs-integrated-lossless-gzip-v1','integrated transport schema')
 for row in manifest['files']:
  rel=pathlib.PurePosixPath(row['path']);require(not rel.is_absolute() and '..' not in rel.parts,'unsafe logical path')
  require(rel.name==row['freeze']['gzip_file'],'logical basename mismatch')
  verify(source/rel.parent,row['freeze'])
 # A materialized view remains fully verified, including during fail-closed tests.
 if all((source/row['path']).is_file() for row in manifest['files']):return source
 require(output!=source and source not in output.parents and output not in source.parents,'output must be disjoint from frozen source')
 hidden=set()
 for row in manifest['files']:
  path=pathlib.Path(row['path']);hidden.add(str(path)+'.parts.json')
  hidden.update(str(path.parent/r['file']) for r in layout(source/path.parent,row['freeze']))
 # Verify every split first; no unchanged or reconstructed file is used prematurely.
 # A previous healthy view must never mask a now-missing unsplit source file.
 # Only this dedicated tool-owned output (with its transport marker) is rebuilt.
 if output.exists():
  require(output.is_dir() and not output.is_symlink(),'unsafe existing materialized output')
  marker=output/'.gs-materialized-view.json'
  require(marker.is_file() and not marker.is_symlink(),'refuse to replace unowned output')
  require(json.loads(marker.read_text())=={'schema':'gs-owned-materialized-view-v1','source':str(source),'transport_sha256':hashlib.sha256((source/'TRANSPORT.json').read_bytes()).hexdigest()},'output owner or frozen identity mismatch')
  shutil.rmtree(output)
 output.mkdir(parents=True,exist_ok=True)
 for p in source.rglob('*'):
  if not p.is_file() or '__pycache__' in p.parts:continue
  rel=p.relative_to(source)
  if rel.as_posix() in hidden:continue
  require(not p.is_symlink(),'symbolic source artifact')
  q=output/rel;q.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,q)
 for row in manifest['files']:
  rel=pathlib.Path(row['path']);q=output/rel;q.parent.mkdir(parents=True,exist_ok=True)
  fd,tmp=tempfile.mkstemp(prefix='.'+q.name+'.',dir=q.parent);tmp=pathlib.Path(tmp)
  try:
   digest=hashlib.sha256();size=0
   with os.fdopen(fd,'wb') as target:
    for b in chunks(source/rel.parent,layout(source/rel.parent,row['freeze'])):target.write(b);digest.update(b);size+=len(b)
   require(size==row['freeze']['gzip_bytes'] and digest.hexdigest()==row['freeze']['gzip_sha256'],'materialized identity mismatch')
   tmp.replace(q)
  finally:
   if tmp.exists():tmp.unlink()
 (output/'.gs-materialized-view.json').write_text(json.dumps({'schema':'gs-owned-materialized-view-v1','source':str(source),'transport_sha256':hashlib.sha256((source/'TRANSPORT.json').read_bytes()).hexdigest()},sort_keys=True)+'\n')
 return output

def dependency_transports(root,output,manifest,paths):
 root=pathlib.Path(root);output=pathlib.Path(output)
 for row in manifest.get('transportFiles',[]):
  rel=pathlib.Path(row['path']);source=root/rel.parent;freeze=row['freeze'];verify(source,freeze)
  dst=output/rel;dst.parent.mkdir(parents=True,exist_ok=True)
  for item in manifest['files']:
   other=pathlib.Path(item['path'])
   if other.parent==rel.parent and '.part' not in other.name:
    shutil.copy2(root/other,dst.parent/other.name)
  data=read_packed(source,freeze);dst.write_bytes(data);paths[row['path']]=dst
 return paths
