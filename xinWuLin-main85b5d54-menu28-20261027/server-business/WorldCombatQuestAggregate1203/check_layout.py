from pathlib import Path
import subprocess,json
D=Path(__file__).resolve().parent;L=D/'production-layout';queue=[L/'coexist/Coexist.csproj'];seen={}
while queue:
 p=queue.pop().resolve()
 if str(p) in seen:continue
 r=subprocess.run(['dotnet','msbuild',str(p),'-getItem:ProjectReference','--nologo'],capture_output=True,text=True,check=True);j=json.loads(r.stdout);seen[str(p)]=j
 for i in j['Items']['ProjectReference']:
  q=Path(i['FullPath']).resolve();assert q.is_relative_to(L) and q.is_file(),str(q);queue.append(q)
(D/'results/production-references.json').write_text(json.dumps({'allInsideLayout':True,'projects':seen},indent=2));print('PASS',len(seen),'transitive projects all inside layout')
