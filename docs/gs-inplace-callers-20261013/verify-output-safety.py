#!/usr/bin/env python3
"""Non-SDK regressions for materialized-view ownership, path safety and stale files."""
import argparse,gzip,hashlib,json,pathlib,tempfile
from fixture_transport import materialize_tree
P=pathlib.Path(__file__).resolve().parent
ap=argparse.ArgumentParser();ap.add_argument('--output',type=pathlib.Path,required=True);a=ap.parse_args()
h=lambda b:hashlib.sha256(b).hexdigest();results=[]
with tempfile.TemporaryDirectory(prefix='gs-transport-paths-') as temp:
 root=pathlib.Path(temp);source=root/'source';source.mkdir();name='fixture.json.gz';decoded=bytes(range(256))*40;packed=gzip.compress(decoded,mtime=0);parts=[]
 for i,start in enumerate(range(0,len(packed),64)):
  piece=packed[start:start+64];n=name+f'.part{i:03d}';(source/n).write_bytes(piece);parts.append({'file':n,'bytes':len(piece),'sha256':h(piece)})
 freeze={'gzip_file':name,'gzip_bytes':len(packed),'gzip_sha256':h(packed),'uncompressed_bytes':len(decoded),'uncompressed_sha256':h(decoded)}
 (source/(name+'.parts.json')).write_text(json.dumps({'schema':'gs-lossless-gzip-parts-v1','logical_file':name,'packed_bytes':len(packed),'packed_sha256':h(packed),'decoded_bytes':len(decoded),'decoded_sha256':h(decoded),'part_bytes':64,'parts':parts}))
 (source/'TRANSPORT.json').write_text(json.dumps({'schema':'gs-integrated-lossless-gzip-v1','files':[{'path':name,'freeze':freeze}]}))
 original={p.name:p.read_bytes() for p in source.iterdir()}
 def reject(label,target):
  try:materialize_tree(source,target)
  except (ValueError,OSError) as e:results.append({'case':label,'result':'REJECTED','error':str(e)})
  else:raise AssertionError('unsafe output accepted: '+label)
  assert {p.name:p.read_bytes() for p in source.iterdir() if p.is_file()}==original
 reject('output-is-source',source);reject('output-inside-source',source/'nested');reject('output-ancestor-of-source',root)
 unowned=root/'unowned';unowned.mkdir();(unowned/'sentinel').write_text('preserve');reject('existing-unowned-directory',unowned);assert (unowned/'sentinel').read_text()=='preserve'
 owned=materialize_tree(source,root/'owned');snapshot={p.name:p.read_bytes() for p in owned.iterdir()}
 link=root/'link';link.symlink_to(owned,target_is_directory=True);reject('symbolic-output',link);assert {p.name:p.read_bytes() for p in owned.iterdir()}==snapshot
 nestedlink=root/'nestedlink';nestedlink.symlink_to(root,target_is_directory=True);reject('symbolic-parent-component',nestedlink/'owned')
 marker=owned/'.gs-materialized-view.json';marker.write_text(json.dumps({'schema':'gs-owned-materialized-view-v1','source':str(root/'other'),'transport_sha256':h((source/'TRANSPORT.json').read_bytes())}));reject('wrong-view-source-owner',owned)
 marker.write_text(json.dumps({'schema':'gs-owned-materialized-view-v1','source':str(source),'transport_sha256':'0'*64}));reject('wrong-view-transport-identity',owned)
 marker.write_bytes(snapshot[marker.name]);(source/'sidecar.txt').write_text('healthy');materialize_tree(source,owned);assert (owned/'sidecar.txt').read_text()=='healthy';(source/'sidecar.txt').unlink();materialize_tree(source,owned);assert not (owned/'sidecar.txt').exists();assert (owned/name).read_bytes()==packed;results.append({'case':'prewarmed-view-does-not-mask-missing-source-sidecar','result':'PASS'})
result={'result':'PASS','helperSha256':h((P/'fixture_transport.py').read_bytes()),'testSha256':h(pathlib.Path(__file__).read_bytes()),'cases':results,'sdkUsed':False};a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(result,indent=2)+'\n');print('PASS',len(results),'output ownership/path/stale-view checks')
