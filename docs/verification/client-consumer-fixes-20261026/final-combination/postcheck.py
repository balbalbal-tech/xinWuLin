from pathlib import Path
import hashlib,json,xml.etree.ElementTree as ET,datetime
root=Path('/workspace/scratch/82170c2f696a'); out=root/'client-consumer-fixes-20261026/final-combination'; proj=root/'npc-configured-click-reach-20261026/client-build/Client.csproj'; binpath=proj.parent/'.godot/mono/temp/bin/Release'
sha=lambda p:hashlib.sha256(Path(p).read_bytes()).hexdigest()
read=lambda n:json.loads((out/n).read_text())
write=lambda n,o:(out/n).write_text(json.dumps(o,indent=2)+'\n')
assert (out/'client-build.exit').read_text().strip()=='0'
assert (out/'pdb-audit.exit').read_text().strip()=='0'
log=(out/'client-build.log').read_text(); assert '0 Warning(s)' in log and '0 Error(s)' in log and 'Build succeeded.' in log
for r in read('source-inputs.before.json'): assert sha(r['path'])==r['sha256'],r['path']
current=read('client-source-inputs.json'); assert len(current)==1113
for r in current: assert sha(r['path'])==r['sha256'],r['path']
assert proj.read_bytes()==(out/'Client.final.csproj.txt').read_bytes()
xml=ET.parse(proj).getroot(); refs=[]
for r in xml.findall('.//Reference'):
 p=Path(r.findtext('HintPath') or r.attrib['Include']); refs.append({'include':r.attrib['Include'],'path':str(p),'sha256':sha(p)})
resources=[{'include':r.attrib['Include'],'logicalName':r.attrib['LogicalName'],'sha256':sha(r.attrib['Include'])} for r in xml.findall('.//EmbeddedResource')]
state={'references':refs,'embeddedResources':resources,'verificationOnlyFriendMetadata':[x.attrib['Include'] for x in xml.findall('.//InternalsVisibleTo')],'noProjectReferences':not xml.findall('.//ProjectReference')}
assert state==read('references-resources.before.json')
write('references-resources.after.json',state)
for r in refs: assert sha(binpath/Path(r['path']).name)==r['sha256'],r['path']
for m in read('frozen-packet-manifests.json'): assert sha(m['path'])==m['sha256'],m['path']
# Audit frozen component manifests without altering any of their files or outputs.
verified=[]
def check(p,d):
 assert sha(p)==d,(str(p),'frozen-packet mismatch')
 verified.append({'path':str(p),'sha256':d})
for name in ['verify-combat-reply-route-20261026']:
 p=root/name; m=json.loads((p/'manifest.json').read_text())
 for f in m['files']:check(p/'overlay'/f['path'],f['sha256'])
 for rel,d in m['proofs'].items():check(p/rel,d)
p=root/'task-mobile-menu-lifetime-20261026';m=json.loads((p/'manifest.json').read_text())
for f in m['files']:check(p/'overlay'/f['path'],f['sha256'])
for name in ['repair-equipment-presentation-revised-20261026','repair-equipment-presentation-20261026']:
 p=root/name;m=json.loads((p/'manifest.json').read_text())
 for f in m['productionFiles']:check(f['overlayPath'],f['overlaySha256'])
 for f in m['evidence']:check(p/f['path'],f['sha256'])
write('frozen-component-files-verified.json',verified)
after=[]; serverUnchanged=[]
for r in read('artifact-hashes.before.json'):
 p=Path(r['path']); v={'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p),'beforeSha256':r['sha256'],'unchanged':sha(p)==r['sha256']};after.append(v)
 if '/semantic-integration-20261025/' in str(p):assert v['unchanged'],str(p);serverUnchanged.append(str(p))
write('artifact-hashes.after.json',after)
# GodotSharp comes from SDK packages, not the server directory; its output copy must remain unchanged.
godot=[r for r in after if Path(r['path']).name=='GodotSharp.dll'];assert len(godot)==1 and godot[0]['unchanged']
pdb=read('client-pdb-summary.json'); assert pdb['assemblyPdbIdentityMatches']; assert pdb['explicitInputs']==1113 and pdb['verifiedPhysicalDocuments']==1116 and pdb['physicalCompilerGeneratedDocuments']==3 and pdb['mismatches']==0
prior=json.loads((root/'npc-configured-click-reach-20261026/final-combination/client-pdb.json').read_text());assert pdb['assemblyReferences']==prior['assemblyReferences']
server=root/'semantic-integration-20261025/src/server-business/Online/bin/Release/net8.0'
serverDlls={p.stem for p in server.glob('*.dll')}; allowed={'Jianxia2.Shared','MobileAttributeProtocol','MobileWorldProtocol','GodotSharp'}
extra=serverDlls-allowed-{'Jianxia2.BusinessHost'}
assert not extra.intersection(pdb['assemblyReferences'])
assert not {p.stem for p in binpath.glob('*.dll')}.intersection(extra)
restorePath=proj.parent/'.godot/mono/temp/obj/Client.csproj.nuget.dgspec.json'; restore=json.loads(restorePath.read_text())['projects'][str(proj)]['restore']
assert restore['restoreAuditProperties']['enableAudit']=='true'
assert restore['warningProperties']['allWarningsAsErrors'] is True
write('restore-audit-evidence.json',{'path':str(restorePath),'sha256':sha(restorePath),'restoreAuditProperties':restore['restoreAuditProperties'],'warningProperties':restore['warningProperties'],'packagesPath':restore['packagesPath'],'outputPath':restore['outputPath'],'projectReferences':restore['frameworks']['net8.0']['projectReferences']})
write('source-inputs.after.json',current)
result={'status':'PASS_FINAL_COMBINATION','utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'baselineCommit':'1f4baef58a2667223cb5ad471fe42f804093b292','priorExplicitSourceInputsVerifiedBefore':1112,'priorOriginalSourceFilesUnchangedAfter':1112,'candidateInputsVerifiedBeforeAndAfter':4,'unchangedRetainedExplicitInputs':1109,'replacedCompileIncludes':3,'addedCompileIncludes':1,'clientSources':1113,'physicalPdbDocuments':1116,'physicalCompilerGeneratedPdbDocuments':3,'virtualGodotGeneratedPdbDocuments':pdb['virtualGodotGeneratedDocuments'],'virtualGeneratedHashesIndependentlyVerified':False,'pdbMismatches':0,'assemblyPdbIdentityMatches':True,'clientBuildWarnings':0,'clientBuildErrors':0,'nugetAuditEnabled':True,'nugetAuditMode':restore['restoreAuditProperties']['auditMode'],'warningsSuppressedOrDemotedByBuildCommand':False,'runtimeCopiedReferenceAssembliesMatchInputs':True,'assemblyReferenceNamesUnchanged':True,'extraServerDllsExcludedFromClientReferencesAndOutput':sorted(extra),'serverAssembliesUnchanged':serverUnchanged,'clientVerificationOnlyFriendMetadata':pdb['verificationOnlyFriendMetadata'],'clientNotDistributionBinary':True,'clientDllSha256':sha(binpath/'Jianxia2.Client.dll'),'clientPdbSha256':sha(binpath/'Jianxia2.Client.pdb'),'clientReferenceDllSha256':sha(proj.parent/'.godot/mono/temp/obj/Release/ref/Jianxia2.Client.dll'),'clientProjectSha256':sha(proj),'rootHostSha256':sha(server/'Jianxia2.BusinessHost.dll'),'rootSharedSha256':sha(server/'Jianxia2.Shared.dll'),'frozenSourcePacketsPreserved':True,'frozenComponentProofFilesVerified':len(verified),'componentBehaviorChecksRerun':False,'scope':'Actual full-client compile + source/PDB/assembly-reference integrity; component behavior evidence inherited unchanged, not rerun. No engine/UI/game-network/Host/Lua/GS/save/deploy/Git action. Verification-only project and evidence changed; no product source or project changed.','thirdIconTextureBoundary':'Repository metadata only; PNG not materialized, pixel SHA/dimensions not locally measured, no render claim.','historicalTwoAliasPacketPreservedAndNotUsed':True,'initialPreparationGuardFailure':'Preserved prepare.initial.log and prepare.initial.py.txt. Insignificant XML tail-whitespace comparison failed before project write; corrected to structural comparison. No compiler failure occurred.'}
write('RESULT.json',result)
print(json.dumps(result,indent=2))
