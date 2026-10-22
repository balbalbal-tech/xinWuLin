from pathlib import Path
import hashlib,json,re
COSTS={46:11,2374:4,2367:13}
def change(config,source_root):
 config=Path(config);source_root=Path(source_root);doc=json.loads(config.read_bytes())
 doc['sourceProfile']='NEW-test-variant';doc['description']='NEW synthetic MP test profile. Only 46=11, 2374=4, 2367=13 differ; not original GS values. Existing mechanics, damage, targets, primary gains and child limits unchanged.'
 for r in doc['rows']:
  if r['sourceSkillId'] not in COSTS:continue
  p=source_root/r['source']['localPath'];before=p.read_bytes();amount=COSTS[r['sourceSkillId']]
  # Duplicate level-one knots must agree; never modify another source category.
  after,n=re.subn(rb'("cost_mana_point",)([^\r\n]+)',lambda m:m[1]+re.sub(rb'(\{1,)\d+',lambda point:point[1]+str(amount).encode(),m[2]),before)
  assert n==1,(r['sourceSkillId'],n)
  p.write_bytes(after);r['manaCost']=amount;r['source']['bytes']=len(after);r['source']['sha256']=hashlib.sha256(after).hexdigest();r['source']['gitBlob']=hashlib.sha1(b'blob '+str(len(after)).encode()+b'\0'+after).hexdigest()
 config.write_text(json.dumps(doc,ensure_ascii=False,indent=2)+'\n')
 return doc
if __name__=='__main__':
 import sys
 change(sys.argv[1],sys.argv[2])
