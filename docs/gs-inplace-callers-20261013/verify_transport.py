#!/usr/bin/env python3
"""Exercise the packaged split transport. No SDK, GS execution, or decoded files."""
import argparse,copy,hashlib,json,pathlib,shutil,tempfile
from fixture_transport import materialize_tree,verify
D=pathlib.Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--output',type=pathlib.Path,required=True);a=ap.parse_args()
manifest=json.loads((D/'TRANSPORT.json').read_text());results=[];positive=[]
with tempfile.TemporaryDirectory(prefix='integrated-transport-') as temp:
 root=pathlib.Path(temp)
 for number,row in enumerate(manifest['files']):
  rel=pathlib.Path(row['path']);frozen=row['freeze'];folder=D/rel.parent;descriptor=rel.name+'.parts.json';packed=json.loads((folder/descriptor).read_text());names=[x['file'] for x in packed['parts']];positive.append(verify(folder,frozen))
  originals={n:(folder/n).read_bytes() for n in names+[descriptor]};source=root/f'source{number}';source.mkdir();target=source/rel.parent;target.mkdir(parents=True,exist_ok=True)
  def reset():
   for p in target.iterdir():
    if p.is_file() or p.is_symlink():p.unlink()
   for n,b in originals.items():(target/n).write_bytes(b)
   (source/'TRANSPORT.json').write_text(json.dumps(dict(manifest,files=[row])))
  def change_manifest(fn):
   m=copy.deepcopy(packed);fn(m);(target/descriptor).write_text(json.dumps(m))
  def reject(label,fn):
   reset();fn();out=root/f'bad{number}'
   try:materialize_tree(source,out)
   except (ValueError,OSError,EOFError) as e:
    assert not out.exists(),'invalid transport created output';results.append({'file':row['path'],'case':label,'result':'REJECTED','reason':str(e)})
   else:raise AssertionError('accepted '+label)
  for i,name in enumerate(names):
   reject(f'missing-part-{i}',lambda n=name:(target/n).unlink())
   reject(f'empty-part-{i}',lambda n=name:(target/n).write_bytes(b''))
   reject(f'truncated-part-{i}',lambda n=name:(target/n).write_bytes(originals[n][:-1]))
   reject(f'corrupt-part-{i}',lambda n=name:(target/n).write_bytes(bytes([originals[n][0]^1])+originals[n][1:]))
  reject('reversed-order',lambda:change_manifest(lambda m:m['parts'].reverse()))
  reject('duplicate-entry',lambda:change_manifest(lambda m:m['parts'].__setitem__(1,copy.deepcopy(m['parts'][0]))))
  reject('extra-part',lambda:(target/(rel.name+'.part999')).write_bytes(b'extra'))
  reject('missing-descriptor',lambda:(target/descriptor).unlink())
  reject('changed-compressed-sha',lambda:change_manifest(lambda m:m.__setitem__('packed_sha256','0'*64)))
  reject('changed-decoded-sha',lambda:change_manifest(lambda m:m.__setitem__('decoded_sha256','0'*64)))
  reject('unsafe-part-name',lambda:change_manifest(lambda m:m['parts'][0].__setitem__('file','../part')))
  reject('ambiguous-monolith',lambda:(target/rel.name).write_bytes(b'extra'))
  reset();out=materialize_tree(source,root/f'good{number}');b=(out/rel).read_bytes();assert len(b)==frozen['gzip_bytes'] and hashlib.sha256(b).hexdigest()==frozen['gzip_sha256']
  assert materialize_tree(out,root/f'unused{number}')==out
  positive[-1]['materialized_exact']=True
result={'result':'PASS','losslessGzipFiles':len(positive),'failClosedCases':len(results),'files':positive,'cases':results,'sdkUsed':False,'decodedFilesPersisted':False};a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k not in ['files','cases']}))
