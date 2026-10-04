#!/usr/bin/env python3
"""Metadata-only inventory of an explicit already authorized input allowlist."""
import argparse,hashlib,json,sys,zipfile
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/atoi-runtime-contract/evidence'
DIRECTORIES=['analysis-inputs','inputs/gs-packages','inputs/gs-authority-source-texts','inputs/gs-script-registry-source']
ARCHIVES=['analysis-downloads/GS_Architecture_Static_Recovery.zip','analysis-downloads/GS_Combat_Static_Recovery.zip','inputs/db.zip','inputs/jianxia2-1099760.zip','inputs/xinWuLin-b6af484.zip']
def candidate(name):
 b=name.replace('\\','/').rsplit('/',1)[-1].lower()
 return b.startswith(('libc-','libc.','ld-linux','glibc')) or b.endswith(('.rpm','.deb'))
def fingerprint(rows):return hashlib.sha256(json.dumps(rows,ensure_ascii=True,separators=(',',':')).encode()).hexdigest()
def inspect(root):
 results=[]
 for rel in DIRECTORIES:
  p=root/rel
  if not p.is_dir():raise ValueError('Required known directory absent: '+rel)
  rows=sorted((str(x.relative_to(p)),x.stat().st_size)for x in p.rglob('*')if x.is_file())
  results.append(dict(path=rel,kind='directory file-name/size metadata',entries=len(rows),metadataSha256=fingerprint(rows),candidateNames=[n for n,size in rows if candidate(n)]))
 for rel in ARCHIVES:
  with zipfile.ZipFile(root/rel)as z:rows=sorted((x.filename,x.file_size,x.CRC)for x in z.infolist())
  results.append(dict(path=rel,kind='zip central-directory metadata only',entries=len(rows),metadataSha256=fingerprint(rows),candidateNames=[n for n,size,crc in rows if candidate(n)]))
 return dict(queryScope=results,contentExtractionPerformed=False,credentialDirectoriesInspected=False,allHostFilesSearched=False,
  limitation='Filename-pattern absence in these explicit inputs only. It does not exclude renamed/embedded/nested libraries or identify the original deployment runtime.')
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--input-root',type=Path,required=True);p.add_argument('--write',action='store_true');a=p.parse_args();result=inspect(a.input_root);path=E/'known-input-query.json'
 if a.write:path.write_text(json.dumps(result,indent=2)+'\n')
 elif json.loads(path.read_text())!=result:raise ValueError('Known input metadata changed; investigate, do not silently update evidence')
 print('PASS',len(result['queryScope']),'bounded metadata scopes; candidate runtime filenames:',sum(len(x['candidateNames'])for x in result['queryScope']))
