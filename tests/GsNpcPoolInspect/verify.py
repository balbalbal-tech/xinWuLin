import pathlib,hashlib,json,sys,re
root,base=map(pathlib.Path,sys.argv[1:]);out=root/'runtime/gs-foundation/npc-pool-cli/acceptance';j=json.loads((out/'dependencies.json').read_text());checks=0
for row in j['files']+j['unchangedCliTestsAndInputs']:
 for home in [base,root/'runtime/dependency-repo']:
  assert hashlib.sha256((home/row['path']).read_bytes()).hexdigest()==row['sha256'],row['path'];checks+=1
for mode in ['Debug','Release']:
 r=json.loads((out/f'cli-{mode}/full.json').read_text());assert r['Success'] and r['CleanupVerified'] and r['Cleanup']['ReleasedActualRoots']==1990 and r['ActualReservations']==1990 and r['ObservedFull'];checks+=1
 assert r['OriginalConfiguration']['SourceMaximum']==60000 and r['EffectiveConfiguration']['SourceMaximum']==2000 and not r['ServerReady'];checks+=1
 checks+=1;assert (out/f'cli-{mode}/cli-tests.json').is_file()
old=root/'runtime/dependency-repo/runtime/gs-config/owned-member-inspection/acceptance'
files=['bootstrap-regression.txt','bootstrap-cli-regression.txt','map-regression.txt','map-cli-regression.txt','npc-tests.txt','npc-cli-tests.txt','script-tests.txt','script-cli-tests.txt','point-tests.txt','point-cli-tests.txt','layout-tests.txt','layout-cli-tests.txt','owned-tests.txt','owned-cli-tests.txt','held-summary-oracle.txt','owned-oracle.txt']
for name in files:
 text=(old/name).read_text();assert 'PASS' in text.upper(),name;checks+=1
# Normalize explicitly supplied host fixture paths in old CLI regression transcripts for delivery.
import os
text=(out/'old-cli-modes.raw.txt').read_text()
for key in ['GS_PACKAGE_INI','GS_SETTINGS_PAK','GS_MAPS_PAK','GS_SERVERLIST_PAK','GS_NPC_TEMPLATES','GS_NPC_RESOURCES','GS_NPC_REPLACE_OLD','GS_NPC_REPLACE_NEW','GS_SCRIPT_INIT','GS_ELF']:
 if os.environ.get(key):text=text.replace(os.environ[key],'<'+key+'>')
text=text.replace(str(root),'<repo>').replace(str(base),'<baseline>');(out/'old-cli-modes.txt').write_text(text)
(out/'verification.json').write_text(json.dumps({'checks':checks,'dependencyAndOldModeHashesVerified':True,'oldModes':['Bootstrap','Map','Npc','Script','Point','Layout','OwnedMember'],'sameActualConfigAndPool':True,'finallyReleasedActualRoots':True,'inputsUnchanged':True,'ServerReady':False},indent=2)+'\n')
print('NPC_POOL_CLI_VERIFICATION_PASS checks='+str(checks))
