import pathlib,json,hashlib,os,xml.etree.ElementTree as ET,glob
R=pathlib.Path('recovery-2350'); B=R/'integration-guide-destination/stage';S=R/'client/ordinary-death-display/stage';O=R/'client/death-interaction-integration-review';A=R/'client/ordinary-death-display/archive-hp-candidate';sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
def files(root):
 result={}
 for d,dirs,names in os.walk(root):
  dirs[:]=[n for n in dirs if n not in {'.godot','bin','obj','.git'}]
  for n in names:
   p=pathlib.Path(d)/n;result[str(p.relative_to(root))]=sha(p)
 return result
b,s=files(B),files(S);diff=sorted(k for k in b.keys()|s.keys() if b.get(k)!=s.get(k));expected=['client/Business/NewAll31DeathInteractionGate.cs','client/World/ActorView.All31SourceMotion.cs','client/World/ActorView.cs','client/World/All31SourceMotionPresentation.cs'];assert diff==sorted(expected),diff
assert not A.resolve().is_relative_to(S.resolve())
for n in ['client/World/ActorView.OrdinaryDeath.cs','client/Business/NewOrdinaryDeathPlaybackState.cs']:assert not (S/n).exists()
for row in json.loads((A/'BIN_MANIFEST.json').read_text()):assert sha(A/'client-bin'/row['path'])==row['sha256']
embedded=[]
for project in [S/'client/Jianxia2.Client.csproj',*(S/'shared').rglob('*.csproj')]:
 for node in ET.parse(project).iter('EmbeddedResource'):
  inc=node.get('Include');assert inc and '$' not in inc
  matches=glob.glob(str(project.parent/inc),recursive=True);assert matches
  for match in matches:
   p=pathlib.Path(match);rel=p.resolve().relative_to(S.resolve());assert sha(p)==sha(B/rel);embedded.append(str(rel))
# Exact old natural signal/deferred handler and reconciliation body remain unchanged.
a=(B/'client/World/ActorView.All31SourceMotion.cs').read_text();z=(S/'client/World/ActorView.All31SourceMotion.cs').read_text()
old=a[a.index('internal bool PlayAll31TargetReceipt'):a.index('internal void CancelAll31SourceMotion')]
new=z[z.index('internal bool PlayAll31TargetReceipt'):z.index('// Reads existing receipt ownership')]
assert old.strip()==new.strip()
result={'result':'PASS_STATIC_FULL_STAGE','changes':[{'path':k,'sha256':s[k]} for k in diff],'unchangedFiles':sum(b.get(k)==v for k,v in s.items()),'embeddedExactCount':len(embedded),'embedded':embedded,'archiveOutsideStage':str(A),'archiveClosureFiles':len(json.loads((A/'BIN_MANIFEST.json').read_text())),'oldHP49Absent':True,'oldNaturalFinishedDeferredAndReconcileByteUnchanged':True,'runtimeExecuted':False}
(O/'AUDIT.json').write_text(json.dumps(result,indent=2)+'\n');print(json.dumps({k:v for k,v in result.items() if k not in ['changes','embedded']}))
