from pathlib import Path
import hashlib,json,xml.etree.ElementTree as ET,difflib,datetime
root=Path('/workspace/scratch/82170c2f696a'); out=root/'client-consumer-fixes-20261026/final-combination'; proj=root/'npc-configured-click-reach-20261026/client-build/Client.csproj'
sha=lambda p: hashlib.sha256(Path(p).read_bytes()).hexdigest()
write=lambda n,o:(out/n).write_text(json.dumps(o,indent=2)+'\n')
snapshot=out/'Client.before.csproj.txt'
if snapshot.exists():
    assert snapshot.read_bytes()==proj.read_bytes(),'project differs from preserved snapshot; refusing restart'
else:
    snapshot.write_bytes(proj.read_bytes())
baseline_path=root/'npc-configured-click-reach-20261026/final-combination/client-source-inputs.json'; baseline=json.loads(baseline_path.read_text())
assert len(baseline)==1112
xml=ET.fromstring(proj.read_text()); comps=xml.findall('.//Compile'); assert len(comps)==1112
expected={x['link']:x for x in baseline}; assert len(expected)==1112
checked=[]
for c in comps:
    link=c.attrib['Link']; path=c.attrib['Include']; e=expected[link]
    assert path==e['path'],(link,'changed include',path,e['path'])
    actual=sha(path); assert actual==e['sha256'],(link,'source drift',actual,e['sha256'])
    checked.append({'link':link,'path':path,'sha256':actual})
assert set(expected)==set(c.attrib['Link'] for c in comps)
changes={
'Business/BusinessMain.CombatTestClickAttack.cs':('verify-combat-reply-route-20261026/overlay/client/Business/BusinessMain.CombatTestClickAttack.cs','4e774af4eb7d6ca485e832201eaec3f34f641c28bbb2a32c91c533d8118f53a9'),
'Networking/MobileBootstrap/MobileBootstrapClient.Starter261.cs':('task-mobile-menu-lifetime-20261026/overlay/client/Networking/MobileBootstrap/MobileBootstrapClient.Starter261.cs','0ff3b19dd444cbe6c3fa2c860df7816e5f4a4d4cd941e5dfe0f013d11ded6ba3'),
'Business/CombatTestItemIconCatalog.cs':('repair-equipment-presentation-revised-20261026/overlay/client/Business/CombatTestItemIconCatalog.cs','12b0349f1acd67e677e6b6f4b08f069bcc554c07843b99f13048bd90f087f6ac'),
'Networking/MobileBootstrap/MobileStarter261SessionLifetime.cs':('task-mobile-menu-lifetime-20261026/overlay/client/Networking/MobileBootstrap/MobileStarter261SessionLifetime.cs','f2ea6b088921f879d3e539ed7538d25bf46a5663921f12ea2e71d74e6f73005e')}
for link,(rel,digest) in changes.items(): assert sha(root/rel)==digest,(rel,'candidate drift')
assert sha(root/'task-mobile-menu-lifetime-20261026/manifest.json')=='7ac4e36d672d6a167644eff001d5a7823b24682ca33ddae2c8da4e0478f88c85'
server=root/'semantic-integration-20261025/src/server-business/Online/bin/Release/net8.0'
assert sha(server/'Jianxia2.BusinessHost.dll')=='4454662de4971a03082bbce6bf3b9c0df6a953aaa569daad6521680ff9402150'
assert sha(server/'Jianxia2.Shared.dll')=='a20377f24af6425b9001384339c4531e4fc1aafe223ff06c84d89d88b9ac6ae8'
assert not xml.findall('.//ProjectReference')
refs=[]
for r in xml.findall('.//Reference'):
    p=Path(r.findtext('HintPath') or r.attrib['Include']); assert p.is_file()
    refs.append({'include':r.attrib['Include'],'path':str(p),'sha256':sha(p)})
assert len(refs)==3 and {Path(r['path']).name for r in refs}=={'Jianxia2.Shared.dll','MobileWorldProtocol.dll','MobileAttributeProtocol.dll'}
resources=[{'include':r.attrib['Include'],'logicalName':r.attrib['LogicalName'],'sha256':sha(r.attrib['Include'])} for r in xml.findall('.//EmbeddedResource')]
friend=[c.attrib['Include'] for c in xml.findall('.//InternalsVisibleTo')]; assert friend==['Jianxia2.BusinessHost.Tests']
artifacts=list(server.glob('Jianxia2.*.dll'))+list(server.glob('Jianxia2.*.pdb'))
for d in ['bin/Release','obj/Release','obj/Release/ref','obj/Release/refint']:
    path=proj.parent/'.godot/mono/temp'/d
    artifacts.extend(p for p in path.glob('*') if p.is_file() and p.suffix in {'.dll','.pdb','.json'})
write('artifact-hashes.before.json',[{'path':str(p),'bytes':p.stat().st_size,'sha256':sha(p)} for p in sorted(set(artifacts))])
write('source-inputs.before.json',checked)
write('references-resources.before.json',{'references':refs,'embeddedResources':resources,'verificationOnlyFriendMetadata':friend,'noProjectReferences':True})
manifests=['verify-combat-reply-route-20261026/manifest.json','task-mobile-menu-lifetime-20261026/manifest.json','repair-equipment-presentation-revised-20261026/manifest.json','repair-equipment-presentation-20261026/manifest.json','npc-configured-click-reach-20261026/final-combination/manifest.json']
write('frozen-packet-manifests.json',[{'path':str(root/p),'sha256':sha(root/p)} for p in manifests])
write('preflight.json',{'status':'PASS','utc':datetime.datetime.now(datetime.timezone.utc).isoformat(),'baselineInventorySha256':sha(baseline_path),'originalProjectSha256':sha(proj),'priorInputsVerified':len(checked),'candidateInputsVerified':len(changes),'sourceHashExemptionsUsed':0,'serverAssembliesPinned':True,'serverFolderDllNames':[p.name for p in sorted(server.glob('*.dll'))],'onlyThreeExplicitClientReferences':True,'candidateChanges':[{'link':link,'path':str(root/rel),'sha256':digest,'previous':expected.get(link)} for link,(rel,digest) in changes.items()]})
# Do not reserialize the project: replace only Include paths for the three existing links.
before=proj.read_text(); after=before
for link,(rel,digest) in changes.items():
    if link not in expected: continue
    old=f'<Compile Include="{expected[link]["path"]}" Link="{link}" />'; new=f'<Compile Include="{root/rel}" Link="{link}" />'
    assert after.count(old)==1; after=after.replace(old,new,1)
link='Networking/MobileBootstrap/MobileStarter261SessionLifetime.cs'; rel=changes[link][0]
assert link not in expected
anchor='  </ItemGroup>'
assert after.count(anchor)==0 # Existing project has final inline closing ItemGroup.
assert after.count('</ItemGroup>')==1
after=after.replace('</ItemGroup>',f'\n    <Compile Include="{root/rel}" Link="{link}" />\n  </ItemGroup>',1)
newxml=ET.fromstring(after); assert len(newxml.findall('.//Compile'))==1113
canonical=lambda c:(c.tag,dict(c.attrib),(c.text or '').strip(),[canonical(x) for x in c])
for tag in ['PropertyGroup','Reference','EmbeddedResource','InternalsVisibleTo']:
    assert [canonical(c) for c in xml.findall('.//'+tag)]==[canonical(c) for c in newxml.findall('.//'+tag)],tag
proj.write_text(after); (out/'Client.final.csproj.txt').write_bytes(proj.read_bytes())
(out/'project.diff').write_text(''.join(difflib.unified_diff(before.splitlines(True),after.splitlines(True),fromfile='Client.before.csproj',tofile='Client.final.csproj')))
write('client-source-inputs.json',[{'link':c.attrib['Link'],'path':c.attrib['Include'],'sha256':sha(c.attrib['Include'])} for c in newxml.findall('.//Compile')])
print(json.dumps({'status':'PASS_PREFLIGHT_AND_LINKS','priorSources':1112,'candidateSources':4,'resultSources':1113,'unmodifiedPriorSources':1109,'projectSha256':sha(proj),'references':refs,'friend':friend},indent=2))
