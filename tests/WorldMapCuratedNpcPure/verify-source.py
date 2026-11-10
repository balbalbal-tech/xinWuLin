from pathlib import Path
import json
p=Path(__file__).resolve().parent;r=p.parents[1]
source=json.loads((p/'source-mapnpcshow.json').read_text());table=source['rows'];by={x['Id']:x for x in table};assert len(by)==len(table)==754
export=json.loads((r/'server/data/unity_npcs.json').read_text());assert export['provenance']['worlddbSha256']==source['worlddbSha256']
expected=[]
for npc in export['npcs']:
 s=npc['spawn'];proto=npc['prototype'];show=by.get(s['entry'])
 if s['map_id']==25 and not s['flags']['isPlaceholder'] and proto['charTypeId']==s['entry'] and proto['charFlags']['isShowMinimap'] and show and show['show']:
  expected.append({'MapId':25,'SpawnId':s['spawnId'],'PrototypeId':s['entry'],'Name':npc['name'],'X':s['x'],'Z':s['z'],'Inorder':show['inorder'],'IgnoredSourceMapid':show['mapid']})
expected.sort(key=lambda x:(x['Inorder'],x['SpawnId']))
assert len(expected)==51 and expected==json.loads((p/'source-candidates.json').read_text())['rows']
print('ORIGINAL_JOIN51_REGENERATED_FROM754_AND68_SOURCE_ROWS')
