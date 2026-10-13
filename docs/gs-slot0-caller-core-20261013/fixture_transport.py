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

def materialize(source,output):
 source=pathlib.Path(source).resolve();output=pathlib.Path(output).resolve()
 require(output!=source and source not in output.parents,'materialize outside the frozen source directory')
 freezes=[json.loads((source/name).read_text()) for name in ['ORACLE_FREEZE.json','CHAIN_FREEZE.json']]
 result=[verify(source,m) for m in freezes]
 output.mkdir(parents=True,exist_ok=True)
 for m in freezes:
  fd,tmp=tempfile.mkstemp(prefix='.'+m['gzip_file']+'.',dir=output);temp=pathlib.Path(tmp)
  try:
   h=hashlib.sha256();size=0
   with os.fdopen(fd,'wb') as f:
    for b in chunks(source,layout(source,m)):f.write(b);h.update(b);size+=len(b)
   require(size==m['gzip_bytes'] and h.hexdigest()==m['gzip_sha256'],'materialized compressed identity mismatch')
   temp.replace(output/m['gzip_file'])
  finally:
   if temp.exists():temp.unlink()
 # Preserve the existing independent review CLI without changing reviewer logic.
 for name in ['ORACLE_FREEZE.json','CHAIN_FREEZE.json','spec_oracle.py']:shutil.copy2(source/name,output/name)
 return result

if __name__=='__main__':
 parser=argparse.ArgumentParser(description=__doc__);parser.add_argument('--source',type=pathlib.Path,default=HERE/'source');parser.add_argument('--materialize',type=pathlib.Path);args=parser.parse_args()
 rows=materialize(args.source,args.materialize) if args.materialize else [verify(args.source,json.loads((args.source/n).read_text())) for n in ['ORACLE_FREEZE.json','CHAIN_FREEZE.json']]
 print(json.dumps({'result':'PASS','files':rows,'decoded_json_written':False,'production_and_test_csharp_changed':False},indent=2))
