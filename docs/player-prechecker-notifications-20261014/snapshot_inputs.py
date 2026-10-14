from pathlib import Path
import hashlib,json,xml.etree.ElementTree as ET
R=Path(__file__).resolve().parent;S=R/'source';rows=[]
for p in sorted(S.rglob('*')):
 if not p.is_file() or any(x in ('bin','obj') for x in p.relative_to(S).parts):continue
 if p.suffix not in ('.cs','.csproj') and p.name!='NuGet.Config':continue
 b=p.read_bytes();x={'path':str(p.relative_to(S)),'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest(),'gitBlobSha1':hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()}
 if p.suffix=='.csproj':x['projectReferences']=[n.get('Include') for n in ET.parse(p).iter('ProjectReference')];x['explicitCompileIncludes']=[n.get('Include') for n in ET.parse(p).iter('Compile')]
 rows.append(x)
assert len(rows)==52,len(rows)
(R/'before-final-build.json').write_text(json.dumps(rows,indent=2)+'\n');print('snapshotted',len(rows),'final inputs')
