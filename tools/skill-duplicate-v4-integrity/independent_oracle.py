"""Independent, source-specific arithmetic oracle; not a Lua parser or executor."""
from pathlib import Path
from fractions import Fraction
import base64,hashlib,json,sys
inputs={x['upstreamPath']:x for x in json.loads(Path(sys.argv[1]).read_bytes())}
new=json.loads(Path(sys.argv[2]).read_bytes());assert len(new)==2
pins={1793:('4dc7f27a48b63db8c6fe51080e15bf323904695a','19c7cdc7d5db41afe9e56c367be032815e242886c471b0aee0f3f93ab386ee15'),30023:('75c774107c05d7be52b209ec4ec20525c38d0267','31c8a2634f7da82854c81dc67d8f103e6a2c101a847be4bda414cf123050a8aa')}
count=levels=0
for item in new:
 src=inputs[item['source']];raw=base64.b64decode(src['base64']);id=src['sourceSkillIds'][0]
 assert (hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest(),hashlib.sha256(raw).hexdigest())==pins[id]
 assert len(item['levels'])==20
 for l in item['levels']:
  n=l['level'];expected=[]
  def add(cat,i,value):expected.append(dict(category=cat,index=i,value=value))
  if id==1793:
   # Both duplicated root IMME fields are empty; six missile rows survive unchanged.
   for i,(key,value) in enumerate([('missle_collide_range_h',1),('missle_collide_range_w',1),('missle_vanish_after_collide',1),('missle_damage_interval',18),('missle_life_time',36),('missle_vanish_skill_id',1791)],1):add('SKILL_LEVEL_MISSLE_ATTRIB',i,f'{key},{value}')
  else:
   # Four record entries fit one native31-field batch: first magic wins, while
   # distinct X and Z keys are both assigned. Do not split into two magic records.
   add('SKILL_LEVEL_BASE_ATTRIB',1,'skill_cast_interval,3');add('SKILL_LEVEL_MISSLE_ATTRIB',1,'skill_param1,100')
   x=100+int(Fraction(400*((n-1) if n<=10 else (n-11)),9))
   factors=[0]*15;factors[7]=x;factors[9]=2;factors[13]=factors[14]=100
   add('SKILL_MAGIC_DAMAGE_ATTRIB',1,','.join(['damage_knockdown']+list(map(str,factors))))
  assert expected==l['records'],(id,n,expected,l['records']);count+=len(expected);levels+=1
print(json.dumps(dict(status='SOURCE_SPECIFIC_INDEPENDENT_ORACLE_PASS',levels=levels,records=count,luaExecuted=False)))
