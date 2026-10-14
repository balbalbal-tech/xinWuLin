import re,hashlib,json,sys
from pathlib import Path
mobile,base,out=map(Path,sys.argv[1:]);parts=[]
sets=[(mobile,['ApplyMobileBootstrap','MobileCurrent','LoadMobileGeometry','MobilePosition','FailMobilePresentation','DropMobileBootstrapActors','RetireMobileBootstrapBinding']),(base,['Clear','DropHeld','ForgetMeshes','ReleaseScene','_ExitTree'])]
for path,names in sets:
 s=path.read_text()
 for name in names:
  m=re.search(r'^    (?:private|internal|public)(?: static| async| override)* [\w<>?]+ '+name+r'\(',s,re.M);assert m,name
  start=m.start();body=s.find('{',m.end());arrow=s.find('=>',m.end());semi=s.find(';',m.end())
  if arrow!=-1 and arrow<semi and (body==-1 or arrow<body):end=semi+1
  else:
   depth=1;end=body+1
   while depth:
    if s[end]=='{':depth+=1
    elif s[end]=='}':depth-=1
    end+=1
  parts.append(s[start:end]+'\n')
# Preserve actor-finally cleanup verbatim, without repeating its already-fixed catch.
s=mobile.read_text();start=s.index('    private async Task LoadMobileActor');start=s.index('        finally',start);brace=s.index('{',start);depth=1;end=brace+1
while depth:
 if s[end]=='{':depth+=1
 elif s[end]=='}':depth-=1
 end+=1
parts.append('    private void FinishActorForTest(ActorView? candidate, bool entered, ObjGuid guid, MobileActorLoad pending) {\n'+s[brace+1:end-1]+'\n}\n')
out.write_text('using Godot;\nusing Jianxia2.Shared;\nusing Jianxia2.MobileWorldProtocol;\nusing Jianxia2.Client.Networking.MobileBootstrap;\nnamespace Jianxia2.Client.Business;\ninternal partial class AdventureView\n{\n'+''.join(parts)+'}\n')
print(json.dumps({'sources':{str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in [mobile,base]},'outputSha256':hashlib.sha256(out.read_bytes()).hexdigest(),'methods':[n for _,ns in sets for n in ns]+['LoadMobileActor.finally'],'scope':'verbatim production control flow with synthetic Godot/asset boundaries; no rendering'}))
