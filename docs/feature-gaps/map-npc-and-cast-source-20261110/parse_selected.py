import sys,json,hashlib
from pathlib import Path
sys.dont_write_bytecode=True
p=Path(__file__).resolve().parent
sha=lambda b:hashlib.sha256(b).hexdigest()
for x in json.loads((p/'parse-input-pins.json').read_text()):
 assert sha((p/x['path']).read_bytes())==x['sha256'],x['path']
import pinned_decoder as d
expected={t['name']:t for t in json.loads((p/'expected-catalogue.json').read_text())['tables']}
names={'auto_map_npcshow','auto_Spell_Cast','spell_level_info','spell_level_effect_info'}
schemas=d.Schemas(p/'schema');raw=(p/'worlddb.bin').read_bytes();out={};evidence=[]
for block in d.indexed_blocks(raw):
 n=block['name']
 if n not in names:continue
 e=expected[n];assert block['offset']==e['offset'] and len(block['data'])==e['storedBytes'] and sha(block['data'])==e['storedSha256'],n
 assert schemas.tables[n].source_sha256==e['sourceSha256'],n
 rows,meta=d.decode_table(block['data'],schemas.tables[n],schemas,n)
 for k in ('decodedBytes','decodedSha256','decodedRows','declaredRows','duplicateKeys','unreadBytes'):assert meta[k]==e[k],(n,k)
 evidence.append({'name':n,'storedSha256':e['storedSha256'],**meta})
 if n=='auto_map_npcshow':out[n]=rows
 elif n=='auto_Spell_Cast':out[n]=[r for r in rows if r['id']==11971]
 elif n=='spell_level_info':out[n]=[r for r in rows if r['spellLevelID']==11989]
 else:out[n]=[r for r in rows if r['spellLevelID']==11989]
assert set(out)==names
assert len(out['auto_map_npcshow'])==754 and len(out['auto_Spell_Cast'])==len(out['spell_level_info'])==1
result={'scope':'Four pinned tables statically decoded; only NPC754 plus cast11971/level11989/effect11989 selected; no source execution','worlddbSha256':sha(raw),'tableEvidence':evidence,'rows':out}
b=json.dumps(result,ensure_ascii=False,indent=2).encode();assert len(b)<512*1024
(p/'selected-source-rows.json').write_bytes(b)
print('PASS static selected decode', {k:len(v) for k,v in out.items()}, 'outputBytes',len(b))
