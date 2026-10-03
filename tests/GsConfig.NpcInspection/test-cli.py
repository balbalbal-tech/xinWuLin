#!/usr/bin/env python3
"""Actual explicit-source CLI profiles, retaining compact NPC evidence only."""
import hashlib,json,os,pathlib,subprocess,sys
cli=pathlib.Path(sys.argv[1]);out=pathlib.Path(sys.argv[2]);fixtures=out/'npc-cli-fixtures';fixtures.mkdir(exist_ok=True);checks=[]
def check(ok,label):
 if not ok:raise AssertionError(label)
 checks.append(label)
def run(args):
 p=subprocess.run([os.environ['DOTNET'],str(cli),*map(str,args)],text=True,capture_output=True,timeout=90)
 return p.returncode,json.loads(p.stdout)
selection=['--map-id','100','--server-count','1','--effective-server-indices','1','--npc-definitions']
base=['--package-config',os.environ['GS_PACKAGE_INI']]
for name,env in [('settings_s.pak','GS_SETTINGS_PAK'),('maps_s.pak','GS_MAPS_PAK'),('serverlist.pak','GS_SERVERLIST_PAK')]:base+=['--pak',('\\data\\'+name).encode().hex(),os.environ[env]]
paths=['5c73657474696e67735c6e7063732e747874','5c73657474696e67735c6e70637265735cc6d5cda86e7063d7cad4b42e747874','5c73657474696e67735c6e70635c6e70635f7265706c6163655f6e616d655f6f6c642e747874','5c73657474696e67735c6e70635c6e70635f7265706c6163655f6e616d655f6e65772e747874']
envs=['GS_NPC_TEMPLATES','GS_NPC_RESOURCES','GS_NPC_REPLACE_OLD','GS_NPC_REPLACE_NEW']
original_hashes={os.environ[n]:hashlib.sha256(pathlib.Path(os.environ[n]).read_bytes()).hexdigest() for n in ['GS_PACKAGE_INI','GS_SETTINGS_PAK','GS_MAPS_PAK','GS_SERVERLIST_PAK',*envs]}
loose=[]
for path,env in zip(paths,envs):loose+=['--npc-loose',path,os.environ[env]]
rc,r=run(['--npc-definitions']);check(rc==64 and 'explicit runtime' in r['Error'],'NPC option requires explicit runtime map selection')
rc,r=run(['--npc-loose',paths[0],fixtures/'missing']);check(rc==64 and '--npc-definitions' in r['Error'],'NPC loose bindings never auto-enable feature')
rc,r=run([*selection,'--npc-loose',b'/settings/unreviewed.txt'.hex(),fixtures/'missing']);check(rc==64 and 'four audited' in r['Error'],'unknown table denied before host read')
rc,r=run([*selection,'--npc-selector-sha256','bad']);check(rc==64 and 'expected selector hash' in r['Error'],'invalid expected selector hash rejected')
for virtual,size,name in [(b'/settings/xx_config.ini',65537,'oversize-selector.ini'),(b'/settings/npcs.txt',2*1024*1024+1,'oversize-table.txt')]:
 f=fixtures/name
 with f.open('wb') as stream:stream.truncate(size)
 rc,r=run([*selection,'--npc-loose',virtual.hex(),f]);check(rc==64 and 'bounded' in r['Error'],'NPC input cap applied before content allocation '+name)
many=[]
for virtual in [*paths,b'/settings/xx_config.ini'.hex(),b'/SETTINGS/NPCS.TXT'.hex()]:many+=['--npc-loose',virtual,str(fixtures/'missing')]
rc,r=run([*selection,*many]);check(rc==64 and 'At most5' in r['Error'],'sixth NPC loose binding rejected before first file read')
profiles=[]
for use_loose in (False,True):
 rc,r=run([*base,*selection,*(loose if use_loose else [])]);n=r['Report']['NpcDefinitionInspection'];m=r['Report']['MapInspection']
 check(rc==0 and n['NpcInspectionSucceeded'] and not r['Report']['ServerReady'],'actual profile CLI success is not server/NPC readiness')
 check(n['FixedRecordCount']==38 and n['UniqueTemplateHashes']==20 and n['UniqueResourceKeys']==20,'actual runtime Map10038 records/20 keys')
 check(n['ReplacementMatches']==38 and n['NamesChanged']==(0 if use_loose else 38),'pack and loose replacement results remain distinct')
 check(n['SourceProfile']==('all_four_selected_from_explicit_loose' if use_loose else 'all_four_selected_from_mounted_packages'),'source profile comes from real selected origins')
 check(m['CandidateCount']==540 and m['ReadableRegionMembers']==301 and m['AbsentRegionMembers']==239,'upstream map query remains actual')
 profiles.append(n)
# Change a real loose template's NpcResType cell to another observed valid key.
source=pathlib.Path(os.environ['GS_NPC_TEMPLATES']).read_bytes();lines=source.splitlines(keepends=True)
a=profiles[1]['CandidateGroups'][0]['Candidates'][0]
b=next(g['Candidates'][0] for g in profiles[1]['CandidateGroups'] if g['Candidates'][0]['NpcResTypeHex']!=a['NpcResTypeHex'])
row=a['SourceRow']-1;line=lines[row];ending=b'\r\n' if line.endswith(b'\r\n') else b'\n' if line.endswith(b'\n') else b'\r' if line.endswith(b'\r') else b''
body=line[:-len(ending)] if ending else line;cells=body.split(b'\t');check(cells[0].hex().upper()==a['RawNameHex'],'edited row checked against live template name, not cached ID')
cells[10]=bytes.fromhex(b['NpcResTypeHex']);lines[row]=b'\t'.join(cells)+ending;edited=fixtures/'explicit-NEW-npcs.txt';edited.write_bytes(b''.join(lines))
edited_loose=['--npc-loose',paths[0],str(edited),*loose[3:]]
rc,r=run([*base,*selection,*edited_loose]);n=r['Report']['NpcDefinitionInspection'];changed=next(c for g in n['CandidateGroups'] for c in g['Candidates'] if c['SourceRow']==a['SourceRow'])
check(rc==0 and changed['NpcResTypeHex']==b['NpcResTypeHex'] and changed['ResourceRow']==b['ResourceRow'],'explicit loose template edit changes runtime resource reference')
check(n['Tables'][0]['File']['Sha256']==hashlib.sha256(edited.read_bytes()).hexdigest() and n['Tables'][0]['File']['Sha256']!=profiles[1]['Tables'][0]['File']['Sha256'],'modified template hash/origin reflected, not report cache')
# Explicit new selector requires its own expected hash and remains unsupported when it requests transformation.
selector=fixtures/'explicit-NEW-xx_config.ini';selector.write_bytes(b'[Main]\nSwitch=1\nHidden=NEVER_EXPORT_SELECTOR_BODY\n[FilePath_X]\nCount=1\nX_1=\\settings\\npcs.txt\n')
hash_=hashlib.sha256(selector.read_bytes()).hexdigest();selector_args=['--npc-loose',b'\\settings\\xx_config.ini'.hex(),selector]
rc,r=run([*base,*selection,*selector_args]);check(rc==2 and 'hash' in r['Report']['NpcDefinitionInspection']['Status'],'changed selector without explicit expected hash is rejected')
rc,r=run([*base,*selection,*selector_args,'--npc-selector-sha256',hash_]);u=r['Report']['NpcDefinitionInspection']
check(rc==2 and u['Tables'][0]['Status']=='UnsupportedTransform' and not u['CandidateGroups'],'approved explicit selector does not bypass unsupported transformation')
check('NEVER_EXPORT_SELECTOR_BODY' not in json.dumps(r) and b'NEVER_EXPORT_SELECTOR_BODY'.hex() not in json.dumps(r).lower(),'selector projection never exports unrelated body fields as text or hex')
check(u['Selector']['ExpectedHashBasis']=='caller_supplied_expected_hash_not_original_authority','explicit selector hash does not claim original version')
for path,hash_ in original_hashes.items():check(hashlib.sha256(pathlib.Path(path).read_bytes()).hexdigest()==hash_,'original input unchanged '+pathlib.Path(path).name)
summary={'passed':True,'checks':len(checks),'assertions':checks,'profileSummaries':[{'sourceProfile':p['SourceProfile'],'fixedRecords':p['FixedRecordCount'],'uniqueTemplateHashes':p['UniqueTemplateHashes'],'uniqueResourceKeys':p['UniqueResourceKeys'],'replacementMatches':p['ReplacementMatches'],'namesChanged':p['NamesChanged'],'tableSources':p['Tables'],'selector':p['Selector'],'mapRawDigest':p['RuntimeMapRawRecordDigest']} for p in profiles],
 'sourceEdit':{'sourceRow':a['SourceRow'],'before':a,'after':changed,'beforeTemplateSha256':profiles[1]['Tables'][0]['File']['Sha256'],'afterTemplateSha256':n['Tables'][0]['File']['Sha256']},'unsupportedSelector':u,'originalGsExecuted':False}
(out/'npc-cli-results.json').write_text(json.dumps(summary,indent=2)+'\n')
print('GS_NPC_INSPECTION_CLI PASS checks='+str(len(checks)))
