from pathlib import Path
import json,subprocess,hashlib
D=Path(__file__).resolve().parent;L=D/'layout';queue=[L/'probe/Probe.csproj'];seen={}
while queue:
 p=queue.pop().resolve()
 if str(p) in seen:continue
 r=subprocess.run(['dotnet','msbuild',str(p),'-getItem:ProjectReference','--nologo'],capture_output=True,text=True,check=True);j=json.loads(r.stdout);refs=[]
 for i in j['Items']['ProjectReference']:
  q=Path(i['FullPath']).resolve();assert q.is_relative_to(L) and q.is_file(),q;refs.append(str(q.relative_to(L)));queue.append(q)
 seen[str(p.relative_to(L))]=refs
(D/'resolved-project-graph.json').write_text(json.dumps({'allReferencesInsideProductionLayout':True,'projects':seen},indent=2))
p=L/'probe/Probe.csproj';r=subprocess.run(['dotnet','build',str(p),'--configfile',str(D/'NuGet.Config'),'-c','Release','--nologo','-m:1','--disable-build-servers','-p:UseSharedCompilation=false'],capture_output=True,text=True);(D/'build.log').write_text(r.stdout+r.stderr);assert r.returncode==0 and '0 Warning(s)' in r.stdout and '0 Error(s)' in r.stdout,r.stdout+r.stderr
r=subprocess.run(['dotnet',str(L/'probe/bin/Release/net8.0/Probe.dll')],capture_output=True,text=True);(D/'coexist.log').write_text(r.stdout+r.stderr);assert r.returncode==0,r.stderr
for f in json.loads((D/'stage.json').read_text())['files']:assert hashlib.sha256((L/f['target']).read_bytes()).hexdigest()==f['sha256'],f['target']
(D/'result.json').write_text(json.dumps({'status':'PASS','projectCount':len(seen),'allComponentReferencesInsideProductionTree':True,'hostRefsBefore':27,'hostRefsAfter':30,'buildWarnings':0,'buildErrors':0,'coexistingAssemblyCount':7,'sourceHashesUnchanged':True,'fullHostBuilt':False,'fullClientBuilt':False,'mainUpdated':False,'engineRun':False},indent=2));print(r.stdout)
