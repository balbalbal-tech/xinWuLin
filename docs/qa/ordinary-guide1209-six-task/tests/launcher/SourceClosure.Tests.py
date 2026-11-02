"""Read-only source assertion; no Host/launcher execution, no credential access."""
import pathlib,sys,json,hashlib
root=pathlib.Path(sys.argv[1]); out=pathlib.Path(sys.argv[2]); checks=[]
def read(p):return (root/p).read_text()
def check(x,name):
 assert x,name
 checks.append(name)
p='next-guide1209-host/overlay/'
launch=read(p+'scripts/Start-ConfiguredWorld.ps1'); entry=read(p+'server-business/Online/New_ConfiguredWorldEntry.cs'); startup=read(p+'server-business/Online/DefaultGenericQuest/NewDefaultGenericQuestStartup.cs')
ns='ordinary-training-damage-careers-v3-guides1206-1209'
check("$TokenDirectory = if ($CharacterDirectory) { Join-Path $SaveDirectory '"+ns+"' } else { $SaveDirectory }" in launch,'launcher token path new namespace')
check('string child=Path.Combine(parent,"'+ns+'");' in entry,'Host child directory matches token namespace')
check("'runtime/characters-ordinary-guides1206-1209-named-v3'" in launch,'new default parent save directory')
check('NewDefaultGenericQuestStartup.LoadGuides1206And1209(' in entry,'entry selects reviewed six source loader')
check('ordinary-guide1206-1209-source-deployment.v2.json' in startup,'six config filename in actual startup')
check('ordinary-guide1206-source-deployment.v1.json' not in startup,'default does not choose old five source')
contract=read('qa-current/careers-v2-candidate/shared/New_OrdinaryCharacterDirectoryContract.cs')
check('NEW-ordinary-fresh-careers-1-2-3-v2' in contract,'creation policy v2 remains intentional')
wire=read('next-guide1209-shared/overlay/shared/New_ConfiguredGuide1206Protocol.cs'); journal=read('next-guide1209-shared/overlay/shared/New_RecordedQuestLogProtocol.cs')
check('NEW-configured-source-guides1206-1209-fresh-v2' in wire,'reviewed Guide wire mode')
check('NEW-ordinary-recorded-quest-log-readonly-v2' in journal,'six-task journal mode')
result={'status':'PASS_STATIC_SOURCE_CLOSURE_NOT_WINDOWS_OR_RUNTIME','checks':checks,'externalProcessesLaunched':0,'credentialFilesRead':0,'credentialFilesWritten':0}
out.write_text(json.dumps(result,indent=2)+'\n');print('PASS',len(checks),'static source checks')
