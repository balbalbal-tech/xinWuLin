#!/usr/bin/env python3
"""Decode bounded proof transport for human scope review, without executing source data."""
import argparse,gzip,hashlib,io,json,re
from pathlib import Path
from chunked_evidence import read_logical,unique
LIMIT=8*1024*1024
URL=re.compile(r'(?i)(?:https?|ftp)://|(?:sig|token|access_token)=|-----BEGIN (?:RSA |OPENSSH |EC )?PRIVATE KEY-----|gh[pousr]_[A-Za-z0-9]{20,}')
SECRET_KEYS={'password','passwd','authorization','access_token','refresh_token','private_key','client_secret','download_url'}
def inspect(bundle):
 rows=[];objects={}
 for name in ('closure.v1.json.gz','source-witnesses.v1.json.gz','converted-texture-witnesses.v1.json'):
  logical=read_logical(bundle/name)
  if name.endswith('.gz'):
   with gzip.GzipFile(fileobj=io.BytesIO(logical)) as stream:decoded=stream.read(LIMIT+1)
   if len(decoded)>LIMIT:raise ValueError('decoded inspection budget')
  else:decoded=logical
  text=decoded.decode('utf-8');obj=json.loads(text,object_pairs_hook=unique)
  if URL.search(text):raise ValueError('URL or credential marker in evidence')
  def walk(value):
   if isinstance(value,dict):
    if SECRET_KEYS.intersection(k.lower() for k in value):raise ValueError('credential-bearing key in evidence')
    for v in value.values():walk(v)
   elif isinstance(value,list):
    for v in value:walk(v)
  walk(obj);objects[name]=obj
  rows.append({'logicalName':name,'logicalBytes':len(logical),'logicalSha256':hashlib.sha256(logical).hexdigest(),'decodedBytes':len(decoded),'decodedSha256':hashlib.sha256(decoded).hexdigest(),'topLevelType':type(obj).__name__,'recordCount':len(obj['rows']) if isinstance(obj,dict) else len(obj),'urlAndCredentialMarkerScan':'PASS'})
 closure=objects['closure.v1.json.gz'];sources=objects['source-witnesses.v1.json.gz'];converted=objects['converted-texture-witnesses.v1.json']
 if closure.get('kind')!='NEW-full-static-render-source-dependency-audit-v1' or closure.get('version')!=1:raise ValueError('closure schema')
 for r in closure['rows']:
  if any(r.get(k) for k in ('renderReady','runtimeActivation','physicalSceneBindingProven')):raise ValueError('unexpected admission claim')
 for r in sources:
  if set(r)!={'path','bytes','sha256','gitBlob','verified'} or not r['verified'] or not r['path'].startswith(('Assets/','ProjectSettings/')):raise ValueError('source receipt schema/scope')
 for r in converted:
  if not r['path'].startswith('client/assets/maps/textures/') or not r['path'].endswith('.png') or not r['decodedBytesVerified']:raise ValueError('converted receipt scope')
 return {'schema':'static-closure-decoded-scope-inspection-v1','clientMapIds':[r['clientMapId'] for r in closure['rows']],'records':rows,'sourceReceiptFiles':len(sources),'convertedPngReceipts':len(converted),'scope':'JSON identity receipts and static dependency graph only; no original payload bytes or executable source','scanScope':'URL syntax, explicit credential keys and known credential/private-key markers; not a universal secret detector','sourceAuditRederiveExpectedSha256':rows[0]['decodedSha256'],'renderReady':False,'runtimeActivation':False}
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--bundle',type=Path,required=True);p.add_argument('--output',type=Path);a=p.parse_args();s=json.dumps(inspect(a.bundle),indent=2)+'\n'
 if a.output:a.output.write_text(s)
 else:print(s,end='')
if __name__=='__main__':main()
