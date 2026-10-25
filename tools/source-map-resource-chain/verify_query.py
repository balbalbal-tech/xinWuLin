#!/usr/bin/env python3
"""Bounded configuration-only query integrity; no game assembly is executed."""
import pathlib,sys,tempfile,json
import chain
p=pathlib.Path(sys.argv[1]);d=chain.consume(p);assert len(d['resources'])==1679 and len(d['maps'])==189
resources={x['Id']:x for x in d['resources']};assert len(resources)==1679
for row in d['maps']:
 assert row['resourceModelId']==row['sceneId'] and row['resourceModelId'] in resources
 assert row['sourceResourceFile']==resources[row['resourceModelId']]['strFile']
 assert row['sceneInfoBasenameMatches'] and row['gsMapKey'] is None and row['nativeProjection'] is None
 assert not any(row[k] for k in ['physicalAssetVerified','navigationVerified','runtimeActivation'])
for number in [8,9,25,100,105,108]:
 q=chain.query(p,'client-map',chain.UNITY+':'+str(number));assert q['map']['mapId']==number
for number in [d['resources'][0]['Id'],d['resources'][-1]['Id']]:
 assert chain.query(p,'resource',chain.UNITY+':'+str(number))['originalResourceModel']==resources[number]
rejected=0
for key in ['25',chain.UNITY+':025','0'*40+':25',chain.UNITY+':-1',chain.UNITY+':99999999999999']:
 try:chain.query(p,'client-map',key)
 except ValueError:rejected+=1
 else:raise AssertionError('bad key accepted')
with tempfile.TemporaryDirectory() as td:
 bad=pathlib.Path(td)/'bad.gz';b=bytearray(p.read_bytes());b[-1]^=1;bad.write_bytes(b)
 try:chain.consume(bad)
 except ValueError:rejected+=1
 else:raise AssertionError('tamper accepted')
print(json.dumps({'status':'PASS','resourceRows':1679,'mapRows':189,'all189ResourceForeignKeysResolved':True,'all189BasenameConsistencyChecks':True,'sampleQueries':8,'rejections':rejected,'newGsClientAssociations':0,'runtimeActivation':False}))
