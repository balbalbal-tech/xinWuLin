#!/usr/bin/env python3
"""Bounded static consumer inventory. Does not execute GS or change runtime data."""
import argparse, hashlib, json
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--root',type=Path,required=True);p.add_argument('--output',type=Path,required=True);p.add_argument('--check',action='store_true');a=p.parse_args();root=a.root.resolve()
source=root/'server-business/Online/CombatTestMap/Resources/npcs.original.txt';b=source.read_bytes();sha=hashlib.sha256(b).hexdigest()
if len(b)!=699994 or sha!='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47':raise SystemExit('GS source fingerprint mismatch')
lines=b.decode('gbk',errors='strict').split('\r\n');rows=[x.split('\t') for x in lines[:-1]]
assert len(rows)==4953 and all(len(x)==54 for x in rows)
header=rows[0];records=rows[1:];out=a.output.resolve()
if out==source.resolve() or out.is_relative_to(root):raise SystemExit('report must be outside audited source tree')
def proof(path,anchor):
 text=(root/path).read_text();found=[i for i,line in enumerate(text.splitlines(),1) if anchor in line]
 if not found:raise SystemExit('missing evidence: '+path+' '+anchor)
 return {'path':path,'lines':found,'anchor':anchor,'sha256':hashlib.sha256((root/path).read_bytes()).hexdigest()}
P='server-business/Online/';N='server/GS/'
evidence={
 'ordinaryAdapter':proof(P+'OrdinaryGsTemplateAdapters.cs','var row=source.RequireUniqueSpawnTemplate(key)'),
 'ordinaryNativeHp':proof(P+'New_CanonicalCreatureState.cs','int initialGsHp='),
 'ordinaryDisplayLevel':proof(P+'New_CanonicalCreatureState.cs','I(4,s.Configuration.SourceTemplateLevel)'),
 'ordinaryNewMovement':proof(P+'New_CanonicalCreatureState.cs','movement=new('),
 'ordinaryFlags':proof(P+'New_CanonicalCreatureState.cs','Pvp: 0, PkMode: 0'),
 'fullSourceRetention':proof(P+'CombatTestMap/GsNpcTemplateCatalog.cs','rows[i-1]=new(i+1,cells,rawLines[i])'),
 'combatParser':proof(P+'CombatTestMap/CombatTestMapCatalog.cs','definitions.Add(new(sort,template,name'),
 'combatSpawn':proof(P+'CombatTest/CombatTestCombatService.cs','Hp=s.Definition.MaxHp'),
 'combatDamage':proof(P+'CombatTest/CombatTestCombatService.cs','raw-Math.Max(0,target.OuterDefense)'),
 'combatRetaliation':proof(P+'CombatTest/CombatTestCombatService.cs','target.PhysicalMin+target.PhysicalMax'),
 'combatVisualNew':proof(P+'CombatTest/CombatTestCombatService.cs','private static string VisualResource'),
 'combatRespawnNew':proof(P+'CombatTest/CombatTestCombatService.Respawn.cs','CombatTestDeployment.FieldRespawnDelayMs'),
 'ordinary540Construction':proof(N+'NpcFreshConstruction/New_OrdinaryGsHealthInitialization.cs','540u'),
 'ordinary540Boundary':proof(N+'WalkStep/NewOrdinaryNpcRuntime.PracticeRespawn.cs','delay!=540'),
 'nativeDeadline':proof(N+'WalkStep/FiniteOrdinaryDeath.cs','int deadline=unchecked(delay+(int)frame)'),
 'nativeStrictBoundary':proof(N+'WalkStep/FiniteOrdinaryDeath.cs','if(unchecked((int)frame)<=expires)'),
 'sourceFrameRate':proof(N+'Lifecycle/Lifecycle.cs','DefaultFramesPerSecond = 18'),
 'ordinaryFrozenDefense':proof(P+'New_CanonicalCreatureState.DaxumiDefense.cs','template.PrototypeId,template.ModelId,4,3,3)'),
 'basicFrozenLevel':proof(P+'MobileBasicAttackPolicy.cs','target.TargetLevel!=9'),
 'oldLoaderSchemaConflict':proof(N+'Npcs/Recovered_NpcDefinitions.cs','_defaultScript = Cell(table, row, 48)'),
}
parsed={0,1,4,9,10,12,14,15,16,18,19,20,21,23,25,26,39}
active={0:'template join / deployment identity',1:'must-be-combat type validation only',4:'native-independent CombatTest HP / maxHP',15:'NEW retaliation formula physical range',18:'NEW damage formula flat outer defense',20:'stored/validated field; no inner damage formula found',39:'NEW retaliation formula level'}
ordinary={0:('ACTIVE_GS','explicit NEW display-key adapter', ['ordinaryAdapter']),4:('ACTIVE_GS_BOUNDED','native HP; v1 equality / health-v2 captured domain', ['ordinaryNativeHp']),5:('NEW_FIXED_NOT_GS','stationary0 or supported walk/wander/chase4; GS8 not converted', ['ordinaryNewMovement']),9:('V1_AND_261_V2_FIXED','540 literal; source-native frame semantics established but table not yet consumed', ['ordinary540Construction','ordinary540Boundary','nativeDeadline']),39:('CLIENT_EXTRACTED_NOT_GS','82 level comes from canonical SourceTemplateLevel; not damage-level migration', ['ordinaryDisplayLevel']),47:('UNKNOWN_SCHEMA_CONFLICT','GS header BodyRadius; recovered older loader calls column48 script. Do not alias or activate.', ['oldLoaderSchemaConflict'])}
for i in [18,19,21]:
 ordinary[i]=('LEGACY_FIXED_NOT_GS','Separate v1 defense snapshot4/3/3 is NOT a GS column reader; GS internal percent column22 is4, not3. Do not silently reinterpret historic policy.', ['ordinaryFrozenDefense'])
ordinary[39]=('DISPLAY_EXTRACTED_COMBAT_FIXED_NOT_GS','82 uses client-extracted SourceTemplateLevel; basic target-level9 is separately fixed. Matching GS9 is not a source link.', ['ordinaryDisplayLevel','basicFrozenLevel'])
columns=[]
for i,h in enumerate(header):
 status,note,refs=ordinary.get(i,('RETAINED_INERT_OR_OTHER_FROZEN_DOMAIN','No read of this GS cell feeding ordinary runtime established in audited consumer chain',['fullSourceRetention']))
 columns.append({'oneBasedColumn':i+1,'header':h,'ordinary261':{'status':status,'note':note,'evidence':refs},'combatTest':{'status':'CONSUMED_OR_STORED' if i in active else 'PARSED_ONLY' if i in parsed else 'RETAINED_INERT','effect':active.get(i,'No runtime consumption proven; parsing is not activation'),'evidence':['combatParser']+(['combatSpawn','combatDamage','combatRetaliation'] if i in active else [])},'originalCellsRetained':True})
candidates=[]
for key in ['无赖','小白兔','小灰兔']:
 matches=[(i+2,r) for i,r in enumerate(records) if r[0]==key];assert len(matches)==1
 line,r=matches[0];candidates.append({'gsTemplateKey':key,'physicalLineNotId':line,'hp':r[4],'respawnFrames':r[9],'level':r[39],'resourceType':r[10],'rawRowSha256':hashlib.sha256(b.split(b'\r\n')[line-1]).hexdigest(),'ordinaryVisualEvidence':'existing explicit NEW1183/4058 binding' if key=='无赖' else 'NO approved ordinary mapping; no rabbit asset in candidate; offline fixture only','rawCells':r})
report={'schema':'NEW-gs-npc-consumer-inventory-262','baseline':'validated261, not yet formal publication','source':{'repo':'balbalbal-tech/gs','commit':'5988037fa7f800370581c30c23d3b12a37655a9c','path':'settings/npcs.txt','sha256':sha,'bytes':len(b),'rows':len(records),'columns':54},'scope':'Named production Host/native consumers only; NOT proof that every recovered or unreachable symbol executes. No original binary run. Current source Spawn provenance stays UNKNOWN.','columns':columns,'candidates':candidates,'evidence':evidence,'timing':{'unit':'accepted GS core frame, not seconds','defaultFramesPerSecond':18,'540NominalSeconds':30,'deadlineStarts':'action5 to action6 command9 transition, NOT lethal hit time','dueComparison':'strict frame > deadline','recreation':'NEW Host retire83/create82 after source pause; NOT full original template-reset/script respawn'}}
data=json.dumps(report,ensure_ascii=False,indent=2)+'\n'
if a.check:
 if a.output.read_text()!=data:raise SystemExit('inventory differs')
else:
 a.output.parent.mkdir(parents=True,exist_ok=True)
 with a.output.open('x') as f:f.write(data)
print('PASS 54 fields / 4952 complete GS rows / 3 unique source candidates; no runtime writes')
