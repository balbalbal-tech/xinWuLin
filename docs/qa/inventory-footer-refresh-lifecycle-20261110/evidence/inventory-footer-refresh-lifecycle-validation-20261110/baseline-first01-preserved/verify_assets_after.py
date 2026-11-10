from pathlib import Path
import json,hashlib,os,sys
p=Path(__file__).resolve().parent;original=int(sys.argv[1]);results=[];errors=[]
for row in json.loads((p/'resource-closure.json').read_text())['resources']:
 s=Path(row['source']);t=p/row['relative'];item={'source':str(s),'target':str(t),'expected_sha256':row['sha256']}
 try:
  item['source_sha256']=hashlib.sha256(s.read_bytes()).hexdigest();item['target_sha256']=hashlib.sha256(t.read_bytes()).hexdigest();item['separate_inode']=not os.path.samefile(s,t)
  assert item['source_sha256']==row['sha256'] and item['target_sha256']==row['sha256'] and item['separate_inode'] and not t.is_symlink()
 except Exception as error:errors.append({'relative':row['relative'],'error':str(error)})
 results.append(item)
(p/'asset-postcheck.json').write_text(json.dumps({'original_exit':original,'ok':not errors,'results':results,'errors':errors},indent=2))
print('SOURCE_ASSET_POSTCHECK_'+('OK' if not errors else 'FAILED')+' original_exit='+str(original))
raise SystemExit(0 if not errors else 99)
