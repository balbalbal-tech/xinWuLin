#!/usr/bin/env python3
"""Offline source proof only. The runtime does not hash JSON/text resource bytes."""
from pathlib import Path
import configparser, hashlib, json, math, re, sys
root=Path(sys.argv[1]).resolve();res=root/'server-business/Online/FactionTravel/Resources'
contract=json.loads((res/'source-contract.json').read_text()); checks=0
def ck(value):
 global checks
 assert value
 checks+=1
for row in contract['originalGsFiles']:
 b=(res/'original'/row['path']).read_bytes()
 ck(len(b)==row['bytes']);ck(hashlib.sha256(b).hexdigest()==row['sha256']);ck(hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['gitBlob'])
def text(p):return (res/'original'/p).read_bytes().decode('gb18030')
faction=text('script/task/faction/faction_head.lua')
ck('{"少林",{204,1501,3328},1,1}' in faction)
ck('NewWorld(nMapID,nMapX,nMapY);' in faction and 'SetFightState(nFightState);' in faction)
money=faction.split('function moneygo()',1)[1].split('end;',1)[0]
active='\n'.join(line.split('--',1)[0] for line in money.splitlines());ck(active.strip()=='return 1')
ck('list_content(1);' in text('script/江南区/泉州/npc/门派接引人.lua'))
ck('NPC_NAME = "<color=green>玄慈<color>："' in text('script/中原一区/少林/npc/少林方丈.lua'))
ck('204=中原一区\\少林' in text('maps/map_list.ini'))
c=configparser.ConfigParser(strict=False);c.read_string(text('settings/npc_search.ini'))
ck(c['204']['1cn']=='少林方丈' and c['204']['1pos']=='1599,3182')
a=json.loads((res/'shaolin-npc-semantic-anchors.json').read_text())['anchors'];by={x['name'].split('（')[0]:x for x in a};by['少林方丈']=by['玄慈']
expected=json.loads((res/'semantic-anchor-projection.json').read_text());out=[]
for key,value in c['204'].items():
 if key.endswith('cn') and value in by:
  gx,gy=map(int,c['204'][key[:-2]+'pos'].split(','));p=by[value];px=102.88800048828125+(gx-1599)*.32;pz=70.89469909667969+(gy-3182)*-.16
  out.append(dict(name=value,gs=[gx,gy],unity=[p['x'],p['z']],projection=[px,pz],distance=math.hypot(p['x']-px,p['z']-pz)))
ck(out==expected and len(out)==13);ck(abs(max(x['distance'] for x in out)-1.7269767559537879)<1e-12)
s=json.loads((res/'shaolin-worlddb.json').read_text());ck(s['map']['Id']==s['scene']['sceneId']==s['creatureSpawn']['map_id']==7)
ck(s['map']['strName']=='少林' and s['scene']['strSceneFile']=='worlds/maincity/10007_shaolin')
ck(s['npcName']['Id']==s['creatureSpawn']['entry']==1252 and s['creatureSpawn']['spawnId']==15280)
ck(s['resourceModel']['strFile']=='npc_10018' and s['charPrototype']['interactiveBestDist']==1)
ck(hashlib.sha256((res/'shaolin-navigation.json.gz').read_bytes()).hexdigest()==contract['runtimeBinaryNavigationExactHash'])
print(json.dumps({'passed':True,'checks':checks,'gsRawFiles':len(contract['originalGsFiles']),'matchedAnchors':len(out),'maxError':max(x['distance'] for x in out),'runtimeGsExecuted':False,'originalCoordinateEquivalenceProven':False},ensure_ascii=False))
