"""Cross-platform test reference, NOT a claim that PowerShell was executed.
No network. Test fixtures only unless the caller explicitly supplies local files.
"""
from pathlib import Path,PurePosixPath
import hashlib,math,zipfile,uuid,datetime,json
MAX_ZIP_BYTES=24*1024*1024
POINTER=b'version https://git-lfs.github.com/spec/v1'
def sha(data):return hashlib.sha256(data).hexdigest()
def select(catalog,maps):
 chosen=set(maps)
 if not chosen or not chosen<=set(catalog['mapIds']):raise ValueError('unknown_or_empty_map_scope')
 rows=[dict(r) for r in catalog['files'] if chosen&set(r['maps'])]
 assert len({r['path'].lower() for r in rows})==len(rows)
 for r in rows:
  p=PurePosixPath(r['path'])
  if p.is_absolute() or any(x in ('.','..') for x in r['path'].split('/')) or '\\' in r['path'] or ':' in r['path']:raise ValueError('unsafe_relative_path')
  if r['bytes']<1 or len(r['sha256'])!=64:raise ValueError('bad_metadata')
 return rows
def budget(row):return row['bytes']+(math.ceil(row['bytes']/65535)+2)*5+1024+2*len(row['path'].encode())
def partitions(rows,limit=MAX_ZIP_BYTES):
 groups=[]
 for row in sorted(rows,key=lambda r:(-r['bytes'],r['path'])):
  b=budget(row)
  if b+4096>limit:raise ValueError('single_file_exceeds_budget')
  chosen=next((g for g in groups if g['budget']+b<=limit),None)
  if chosen is None:chosen={'budget':4096,'rows':[]};groups.append(chosen)
  chosen['budget']+=b;chosen['rows'].append(row)
 return groups
def source_check(root,row):
 root=Path(root).absolute();p=root/row['path'];out=dict(row,status='NOT_CHECKED',actualBytes=None,actualSha256=None)
 if any(c.is_symlink() for c in [p,*p.parents]):out['status']='REPARSE_POINT_REFUSED';return out
 try:
  with p.open('rb') as f:
   out['actualBytes']=p.stat().st_size;prefix=f.read(512).removeprefix(b'\xef\xbb\xbf');f.seek(0)
   if prefix.startswith(POINTER):out['status']='LFS_POINTER_NOT_PAYLOAD';return out
   if out['actualBytes']!=row['bytes']:out['status']='SIZE_MISMATCH';return out
   out['actualSha256']=hashlib.file_digest(f,'sha256').hexdigest()
   out['status']='VERIFIED_PAYLOAD' if out['actualSha256']==row['sha256'] else 'SHA256_MISMATCH_DIFFERENT_VERSION_OR_CORRUPT'
 except FileNotFoundError:out['status']='MISSING'
 except PermissionError:out['status']='ACCESS_DENIED'
 return out
def verify_zip(path,rows,limit=MAX_ZIP_BYTES):
 path=Path(path)
 if path.stat().st_size>limit:raise ValueError('actual_zip_exceeds_budget')
 expected={r['path']:r for r in rows}
 with zipfile.ZipFile(path) as z:
  names=z.namelist()
  if len(names)!=len(set(names)) or set(names)!=set(expected):raise ValueError('zip_entry_set')
  for name,row in expected.items():
   i=z.getinfo(name)
   if i.file_size!=row['bytes']:raise ValueError('zip_entry_size')
   with z.open(i) as f:
    if hashlib.file_digest(f,'sha256').hexdigest()!=row['sha256']:raise ValueError('zip_entry_hash')
 return {'bytes':path.stat().st_size,'sha256':sha(path.read_bytes()),'everyEntryHashReadBack':True}
def write_fixture_archives(root,output_parent,rows,limit=MAX_ZIP_BYTES):
 root=Path(root).resolve();parent=Path(output_parent).resolve()
 if parent==root or root in parent.parents:raise ValueError('output_inside_source')
 out=parent/('jx2-bundles-'+datetime.datetime.now(datetime.timezone.utc).strftime('%Y%m%dT%H%M%S%fZ')+'-'+uuid.uuid4().hex);out.mkdir(exist_ok=False)
 results=[source_check(root,r) for r in rows];good=[r for r in rows if next(x for x in results if x['path']==r['path'])['status']=='VERIFIED_PAYLOAD'];archives=[]
 for no,g in enumerate(partitions(good,limit),1):
  partial=out/f'bundles-{no:02}.zip.partial'
  with zipfile.ZipFile(partial,'x',compression=zipfile.ZIP_STORED) as z:
   for row in g['rows']:
    # Python reference uses ZIP_STORED, whereas .NET NoCompression may use
    # stored-deflate blocks; production script checks its actual ZIP length.
    z.write(root/row['path'],row['path'])
  checked=verify_zip(partial,g['rows'],limit);final=partial.with_suffix('');partial.rename(final);archives.append({'name':final.name,**checked})
 result={'status':'ALL_SELECTED_PAYLOADS_VERIFIED_AND_ZIP_READBACK_PASSED' if len(good)==len(rows) else 'PARTIAL_VERIFIED_PAYLOADS_COLLECTED' if good else 'NO_VERIFIED_PAYLOADS_COLLECTED','files':results,'archives':archives,'referenceOnly':True}
 (out/'collection-manifest.json').write_text(json.dumps(result,indent=2)+'\n');return out,result
