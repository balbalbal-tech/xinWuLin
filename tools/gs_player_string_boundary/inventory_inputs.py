#!/usr/bin/env python3
"""Filename/ZIP-central-directory-only provider search; no member payloads are opened."""
import argparse,hashlib,json,re,zipfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
PAT=re.compile(r'libstdc|libgcc|\.so(?:[./0-9]|$)|\.(rpm|deb|tar|tgz|gz|bz2|xz|7z|zip)$',re.I)
ARCHIVES=['inputs/jianxia2-1099760.zip','inputs/xinWuLin-b6af484.zip','analysis-downloads/GS_Architecture_Static_Recovery.zip','analysis-downloads/GS_Combat_Static_Recovery.zip']
DIRS=['inputs','analysis-inputs','inputs/gs-packages','analysis-downloads']
def build(root):
 archives=[]
 for rel in ARCHIVES:
  p=root/rel
  with zipfile.ZipFile(p) as z:
   infos=z.infolist();matches=[dict(name=x.filename,uncompressedBytes=x.file_size,crc32=x.CRC) for x in infos if PAT.search(x.filename)]
   # ZIP only parses metadata; hashing starts at the central directory, not file bodies.
   with p.open('rb') as f:f.seek(z.start_dir);central=f.read()
   archives.append(dict(path=rel,archiveBytes=p.stat().st_size,centralDirectoryOffset=z.start_dir,centralDirectoryThroughEofSha256=hashlib.sha256(central).hexdigest(),entryCount=len(infos),matches=matches,providerNameMatches=[x['name'] for x in matches if re.search(r'libstdc|libgcc',x['name'],re.I)]))
 directories=[]
 for rel in DIRS:
  entries=list((root/rel).iterdir())
  directories.append(dict(path=rel,depth=1,entryCount=len(entries),libraryNameMatches=sorted(p.name for p in entries if re.search(r'libstdc|libgcc',p.name,re.I))))
 if any(a['providerNameMatches'] for a in archives) or any(d['libraryNameMatches'] for d in directories):raise ValueError('provider candidate discovered; review required')
 if any(re.search(r'\.(rpm|deb|tar|tgz|gz|bz2|xz|7z|zip)$',x['name'],re.I) for a in archives for x in a['matches']):raise ValueError('nested archive candidate discovered; review required')
 if sum(a['entryCount'] for a in archives)!=195695:raise ValueError('archive metadata entry count changed')
 return dict(schemaVersion=1,authority='SUPPLIED_INPUT_METADATA_ONLY',archiveMemberPayloadsRead=False,directories=directories,archives=archives,
  excluded=['inputs/db.zip','inputs/runtime-db/**','inputs/browser-state/**','auth/**','all system-library paths'],
  result='No libstdc++ or libgcc filename in these four archive central directories or four depth-one directories. This does not prove absence elsewhere or inside opaque, renamed, encrypted or unscanned data.',
  nestedProviderArchiveCandidates=0)
def main():
 p=argparse.ArgumentParser(description=__doc__);p.add_argument('--input-root',required=True,type=Path);p.add_argument('--write',action='store_true');a=p.parse_args();out=json.dumps(build(a.input_root),indent=2)+'\n';dest=ROOT/'docs/gs-foundation/player-string-boundary/evidence/input-inventory.json'
 if a.write:dest.write_text(out)
 elif dest.read_text()!=out:raise ValueError('input inventory changed')
 print('PASS: 195695 ZIP entries inventoried as metadata only; no libstdc++/libgcc provider filename in the stated scope')
if __name__=='__main__':main()
