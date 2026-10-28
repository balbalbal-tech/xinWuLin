"""Read bytes/compare hashes and fixed source expressions; NEVER execute Lua.
No network fetch. Supply authorized files explicitly when outside scratch.
"""
import argparse,hashlib,json,re
from pathlib import Path
from fractions import Fraction

root=Path(__file__).resolve().parent;ws=root.parent
native=ws/'item-usable-initial-write-20261025/build-src/server-business/Online/CombatSkills/Resources/native'
p=argparse.ArgumentParser()
p.add_argument('--npc-script',type=Path,default=ws/'gs-ai-static-inputs-20261028/npcLua.original-bytes.data')
p.add_argument('--missles',type=Path,default=ws/'gs-ai-static-inputs-20261028/missles.original-bytes.data')
p.add_argument('--skills',type=Path,default=native/'skills.txt')
p.add_argument('--skill-functions',type=Path,default=native/'skillfunctions.lua')
p.add_argument('--npcs',type=Path,default=ws/'item-usable-initial-write-20261025/build-src/server-business/Online/CombatTestMap/Resources/npcs.original.txt')
a=p.parse_args()
entries=[('script/skill/普通攻击/npc普通攻击.lua',a.npc_script,936,'4960409a88bb3f69334567ae7d5e0c1b6547aec7'),
 ('settings/skill/missles.txt',a.missles,23463,'d25c89285a1a86bfbe222ca75333d10b6f28d59d'),
 ('settings/skill/skills.txt',a.skills,470245,'965d2b04a914b5aa486dfa7ddb920beb4487b56d'),
 ('script/skill/skillfunctions.lua',a.skill_functions,7016,'2df0ce373692db6a3e2b807351070e50c304bce7'),
 ('settings/npcs.txt',a.npcs,699994,'5e5d855977571fe3d577b615a24ab88ab1d15c57')]
pins=[];texts={}
for repo,path,size,blob in entries:
 b=path.read_bytes();assert len(b)==size
 actual=hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest();assert actual==blob
 pins.append({'repositoryPath':repo,'bytes':size,'gitBlob':blob,'sha256':hashlib.sha256(b).hexdigest()})
 texts[repo]=b.decode('gb18030')
lua=texts[entries[0][0]];helper=texts[entries[3][0]]
assert 'damage_factor_x={{1,50},{20,1000}}' in lua
assert 'magic="damage_life"' in lua
assert 'return (y2 - y1) * (x - x1)/(x2 - x1) + y1' in helper
assert 'points[i][3] = Line' in helper
assert 'value = floor(Link(nlevel,SKILL[sType][nIndex][MAGIC_FACTORS[i][1]]))' in helper
factors=re.findall(r'\{"((?:damage|probability)_factor_[a-z])",\s*(-?\d+)\}',helper)
assert factors==[(x, '100' if x in ['probability_factor_d','probability_factor_x']else '0')for x in
 ['damage_factor_'+c for c in 'abcdefmxyz']+['probability_factor_'+c for c in 'abcdx']]
assert len(re.findall(r'magic\s*=',lua))==1
# This is rational arithmetic over observed constants, not a Lua evaluator.
conditional=[]
for level in range(1,21):
 x=Fraction(1000-50)*(level-1)/19+50;assert x==50*level
 conditional.append({'level':level,'damage_factor_x':int(x)})
def row_by_id(text,id):
 lines=text.splitlines();head=lines[0].split('\t');matches=[]
 for n,line in enumerate(lines[1:],2):
  vals=line.split('\t')
  if vals[0]==str(id):matches.append((n,line,dict(zip(head,vals))))
 assert len(matches)==1
 n,line,fields=matches[0]
 return {'physicalLine':n,'rowSha256ExcludingNewline':hashlib.sha256(line.encode('gb18030')).hexdigest(),
         'nonemptyFields':{k:v for k,v in fields.items()if v}}
missle=row_by_id(texts[entries[1][0]],199);skill=row_by_id(texts[entries[2][0]],701)
assert skill['nonemptyFields']['MissleID']=='199'
assert skill['nonemptyFields']['LvlSetScript']=='\\script\\skill\\普通攻击\\npc普通攻击.lua'
assert missle['nonemptyFields']['Type']=='0'
linepins=[]
for repo,needles in [(entries[0][0],['magic="damage_life"','damage_factor_x=']),
 (entries[3][0],['function Line(','return (y2 - y1)','points[i][3] = Line','value = floor(Link(nlevel,SKILL[sType][nIndex][MAGIC_FACTORS','"damage_factor_x"','"probability_factor_d"','"probability_factor_x"'])]:
 for n,line in enumerate(texts[repo].splitlines(),1):
  if any(x in line for x in needles):linepins.append({'path':repo,'line':n,'sha256OfLineGbk':hashlib.sha256(line.encode('gb18030')).hexdigest(),'text':line.strip()})
out={'status':'PASS_SOURCE_BYTES_AND_CONDITIONAL_ARITHMETIC_ONLY',
 'repository':'balbalbal-tech/gs','revision':'5988037fa7f800370581c30c23d3b12a37655a9c',
 'sourcePins':pins,'sourceLinePins':linepins,'skill701':skill,'missle199':missle,
 'factorOrderAndDefaults':factors,'conditionalXByLevel':conditional,
 'conditionalLevel2Record':{'type':10,'damageFactorXOffset':'0x30','damageFactorX':100,
 'otherDamageFactors':0,'probabilityFactors':[0,0,0,100,100]},
 'meaning':'same-commit bytes and static source deduction; not observed loading or final damage',
 'luaExecuted':False,'originalExecuted':False,'originalTableCopiedToPublication':False,
 'unityIdJoinEstablished':False}
(root/'evidence/phase7-config-map.json').write_text(json.dumps(out,indent=2,ensure_ascii=False)+'\n')
print(json.dumps({'status':'PASS','exactOriginalByteFiles':len(pins),'conditionalArithmeticLevels':20,
                  'luaExecuted':False,'originalExecuted':False,'unityIdJoinEstablished':False}))
