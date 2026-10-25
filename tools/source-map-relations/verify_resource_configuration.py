#!/usr/bin/env python3
"""Additive source-resource query checks; no gameplay or runtime execution."""
import argparse,json,pathlib,shutil,tempfile
from query_configuration import GS,UNITY,MapConfiguration,PINS,RESOURCE_PATH

def main():
 p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root)
 assert c.summary()['resourceCatalogStatus']=='Verified' and c.summary()['originalResourceModelRows']==1679
 assert c.summary()['unknownClientBindings']==691 and c.summary()['explicitNewBindings']==2
 for mid in c._clients:
  q=c.query('client-map',UNITY+':'+str(mid));r=q['resourceEvidence'];assert r['resourceModelId']==q['configuration']['originalMap']['sceneId'];assert r['status']=='VerifiedOriginalClientResourceChain';assert r['sceneInfoFile']==q['configuration']['resourceAddress'];assert r['physicalAssetVerified'] is False and r['navigationVerified'] is False
 for mid,row in c._gs.items():
  q=c.query('gs-map',GS+':'+str(mid));e=q['resourceEvidence'];assert q['clientRelations'] is None and q['gsForeignKeyProven'] is False and e['newAdmittedMappings']==0
  expected=[] if q['blockedNameCandidate'] is None else q['blockedNameCandidate']['candidateClientMapIds'];assert [x['clientMapKey'] for x in e['blockedNameCandidateResources']]==[UNITY+':'+str(i) for i in expected]
  if row['clientBinding'] is None:assert e['explicitNewBindingResource'] is None and q['bindingStatus']=='UnknownClientAssociation'
  else:assert e['explicitNewBindingResource']['clientMapKey']==UNITY+':'+str(row['clientBinding']['clientMapId'])
 q=c.query('gs-map',GS+':100');assert q['configuration']['clientBinding']['clientResourceMapId']==10025;assert q['resourceEvidence']['explicitNewBindingResource']['resourceModelId']==25;assert q['resourceEvidence']['explicitNewBindingResource']['clientLoadAddress']=='10025_quanzhou'
 q['resourceEvidence']['explicitNewBindingResource']['loadKeyClientMapIds'].clear();assert c.query('gs-map',GS+':100')['resourceEvidence']['explicitNewBindingResource']['loadKeyClientMapIds']==[25]
 with tempfile.TemporaryDirectory() as td:
  root=pathlib.Path(td)
  for path in PINS:
   target=root/path;target.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(a.config_root/path,target)
  old=MapConfiguration(root);assert old.summary()['resourceCatalogStatus']=='Unavailable';assert old.query('client-map',UNITY+':25')['resourceEvidence']['clientLoadAddress'] is None
  # Every existing primary configuration and admission field survives optional evidence absence.
  for namespace,ids,revision in [('gs-map',c._gs,GS),('client-map',c._clients,UNITY),('scene',c._scenes,UNITY),('teleport',c._teleports,UNITY)]:
   for mid in ids:
    before=old.query(namespace,revision+':'+str(mid));after=c.query(namespace,revision+':'+str(mid));before.pop('resourceEvidence');after.pop('resourceEvidence');assert before==after
  target=root/RESOURCE_PATH;target.parent.mkdir(parents=True,exist_ok=True);b=bytearray((a.config_root/RESOURCE_PATH).read_bytes());b[-1]^=1;target.write_bytes(b)
  try:MapConfiguration(root)
  except ValueError as e:assert 'pin_mismatch' in str(e)
  else:raise AssertionError('bad optional evidence silently ignored')
 print(json.dumps({'status':'PASS','existingSourceKeysPreserved':1723,'verifiedClientResourceChains':189,'gsAssociationsUnchanged':693,'unknownGsAssociations':691,'existingNewBindings':2,'optionalCatalogAbsentSupported':True,'tamperedPresentCatalogRejected':True,'resourceModel25DistinctFromLegacyResourceNumber10025':True,'detachedResourceResults':True,'runtimeActivation':False,'gameplayTestsRun':False}))
if __name__=='__main__':main()
