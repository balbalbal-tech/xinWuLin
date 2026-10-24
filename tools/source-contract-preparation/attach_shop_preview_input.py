"""Attach audited source-only preview inputs to a preparation envelope, never a launch."""
import argparse, ctypes, errno, hashlib, json, os, re, shutil, tempfile
from pathlib import Path
REVISION='5988037fa7f800370581c30c23d3b12a37655a9c'
PROFILE='GS-ecc28850-static-sale-index-v1'
TERMINAL_RETURN_PROFILE='GS-ecc28850-static-sale-terminal-return-v2'
PINS={'buySell':'73d8b0c48bccb5b234cd17662d1b84452055e29e61c159e862cf982780a32bee','goods':'b368949e7c9bbfacaea258cc0ee4f74e9c11e5fe7130548892f29516d4535a56'}
def sha(b):return hashlib.sha256(b).hexdigest()
def pairs(rows):
 d={}
 for k,v in rows:
  if k in d:raise ValueError('duplicate_field')
  d[k]=v
 return d
def read(p,limit):
 if p.is_symlink() or not p.is_file() or not 0<p.stat().st_size<=limit:raise ValueError('file_type_or_budget')
 b=p.read_bytes()
 if len(b)>limit:raise ValueError('file_budget')
 return b
def parse(b):return json.loads(b,object_pairs_hook=pairs,parse_constant=lambda _:(_ for _ in ()).throw(ValueError('nonfinite')))
def fields(o,names):
 if not isinstance(o,dict) or set(o)!=set(names.split()):raise ValueError('fields')
def digest(v):
 if not isinstance(v,str) or re.fullmatch('[0-9a-f]{64}',v) is None:raise ValueError('digest')
def inside(root,relative):
 if not isinstance(relative,str) or not relative or '\\' in relative or relative.startswith('/') or ':' in relative:raise ValueError('relative_path')
 parts=relative.split('/')
 if any(p in ('','.','..') or any(ord(c)<32 for c in p) for p in parts):raise ValueError('relative_path')
 target=root
 for p in parts:
  target=target/p
  if target.is_symlink():raise ValueError('symlink')
 target.resolve().relative_to(root)
 return target

def prepare(envelope_bytes,spec_bytes,source_root,mode):
 if not 0<len(envelope_bytes)<=65536 or not 0<len(spec_bytes)<=256*1024:raise ValueError('input_budget')
 if mode!='paired-new-server-v1':raise ValueError('explicit_paired_new_server_required')
 envelope=parse(envelope_bytes);fields(envelope,'version kind inputs')
 if type(envelope['version']) is not int or envelope['version']!=1 or envelope['kind']!='NEW-source-world-contract-preparation-v1':raise ValueError('preparation_envelope_only')
 inputs=envelope['inputs']
 if not isinstance(inputs,dict) or type(inputs.get('planVersion')) is not int or type(inputs.get('launchSchemaVersion')) is not int or inputs.get('planVersion')!=2 or inputs.get('launchSchemaVersion')!=2 or not isinstance(inputs.get('fixedPopulation'),dict):raise ValueError('fixed_v2_required')
 if 'shopPreview' in inputs or 'expectedPlanSha256' in inputs or 'expectedPlanSha256' in inputs['fixedPopulation']:raise ValueError('already_configured_or_derived')
 spec=parse(spec_bytes);fields(spec,'version sourceRevisionSha1 nativeSemantics buySell goods bindings')
 if type(spec['version']) is not int or (spec['version'],spec['nativeSemantics']) not in ((1,PROFILE),(2,TERMINAL_RETURN_PROFILE)) or spec['sourceRevisionSha1']!=REVISION or inputs.get('sourceRevisionSha1')!=REVISION:raise ValueError('source_profile')
 if source_root.is_symlink() or not source_root.is_dir():raise ValueError('source_root')
 # Reject symlink ancestors too; only canonical explicit root is accepted.
 root=source_root.absolute()
 if root!=root.resolve():raise ValueError('source_root_not_canonical')
 proof=[]
 def pinned(o,limit,required=None):
  fields(o,'relativePath sha256');digest(o['sha256'])
  if required is not None and o['sha256']!=required:raise ValueError('audited_table_pin')
  p=inside(root,o['relativePath']);b=read(p,limit)
  if sha(b)!=o['sha256']:raise ValueError('source_bytes_changed')
  proof.append(dict(relativePath=o['relativePath'],sha256=sha(b),bytes=len(b)))
  return dict(path=str(p),sha256=sha(b))
 config={k:spec[k] for k in ('version','sourceRevisionSha1','nativeSemantics')}
 for name in PINS:config[name]=pinned(spec[name],1024*1024,PINS[name])
 bindings=spec['bindings']
 if not isinstance(bindings,list) or not 1<=len(bindings)<=64:raise ValueError('bindings_budget')
 seen=set();out=[]
 for row in bindings:
  fields(row,'originIdentitySha256 scriptVirtualPath script saleArgument');digest(row['originIdentitySha256'])
  if row['originIdentitySha256'] in seen:raise ValueError('duplicate_origin')
  seen.add(row['originIdentitySha256'])
  path=row['scriptVirtualPath']
  if not isinstance(path,str) or not path.startswith('\\script\\') or '/' in path or ':' in path or any(ord(c)<32 for c in path) or any(p in ('','.','..') for p in path[1:].split('\\')):raise ValueError('script_virtual_path')
  if type(row['saleArgument']) is not int or not 1<=row['saleArgument']<=2147483647:raise ValueError('sale_argument')
  out.append(dict(row,script=pinned(row['script'],65536)))
 config['bindings']=out;inputs['shopPreview']=config
 receipt=dict(kind='source-shop-preview-preparation-input',pairedVersionMode=mode,inputEnvelopeSha256=sha(envelope_bytes),specSha256=sha(spec_bytes),sourceFiles=proof,csharpExecuted=False,capabilityReady=False,canTransact=False,derivedIdentitiesGenerated=False)
 return envelope,receipt

def publish(stage,target):
 # Atomic directory publication with no replacement, including an empty target.
 if os.name=='nt':os.rename(stage,target);return
 libc=ctypes.CDLL(None,use_errno=True);rename=getattr(libc,'renameat2',None)
 if rename is None:raise OSError(errno.ENOTSUP,'atomic no-replace directory publish unavailable')
 rename.argtypes=[ctypes.c_int,ctypes.c_char_p,ctypes.c_int,ctypes.c_char_p,ctypes.c_uint];rename.restype=ctypes.c_int
 if rename(-100,os.fsencode(stage),-100,os.fsencode(target),1)!=0:raise OSError(ctypes.get_errno(),'atomic no-replace publish failed')
def generate(a):
 target=a.output.absolute()
 if target.exists() or target.is_symlink() or not target.parent.is_dir():raise ValueError('new_output_directory_required')
 envelope,receipt=prepare(read(a.envelope,65536),read(a.spec,256*1024),a.source_root,a.paired_version)
 encode=lambda o:(json.dumps(o,ensure_ascii=False,indent=2,allow_nan=False)+'\n').encode()
 payload=encode(envelope)
 if len(payload)>65536:raise ValueError('output_envelope_budget')
 receipt['outputEnvelopeSha256']=sha(payload)
 stage=Path(tempfile.mkdtemp(prefix='.'+target.name+'-',dir=target.parent))
 try:
  for name,b in [('prepare-envelope.json',payload),('PREVIEW_INPUT_RECEIPT.json',encode(receipt))]:
   with (stage/name).open('xb') as f:f.write(b);f.flush();os.fsync(f.fileno())
  publish(stage,target)
 finally:
  if stage.exists():shutil.rmtree(stage)
 return receipt
if __name__=='__main__':
 p=argparse.ArgumentParser(description=__doc__)
 for n in ('envelope','spec','source-root','output'):p.add_argument('--'+n,type=Path,required=True)
 p.add_argument('--paired-version',choices=['paired-new-server-v1'],required=True)
 print(json.dumps(generate(p.parse_args()),ensure_ascii=False))
