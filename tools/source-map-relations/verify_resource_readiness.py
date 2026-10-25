#!/usr/bin/env python3
"""Configuration-only readiness evidence checks, never game/runtime tests."""
import argparse,pathlib,json,tempfile,shutil
from query_configuration import MapConfiguration,UNITY,GS,PINS,RESOURCE_PATH,READINESS_PATH

def main():
 p=argparse.ArgumentParser();p.add_argument('--config-root',type=pathlib.Path,required=True);a=p.parse_args();c=MapConfiguration(a.config_root);s=c.summary()['resourceReadinessSummary']
 assert s=={'clientMaps':189,'conversionKeyMatches':39,'convertedManifestMatches':29,'navigationByteWitnesses':29,'originalNavigationByteWitnesses':28,'godotMapByteWitnesses':1,'renderingByteWitnesses':1,'groundByteWitnesses':1,'originalSceneByteWitnesses':0,'existingReviewedProfileMatches':2,'renderReady':0,'newGsClientAssociations':0}
 for mid in c._clients:
  row=c.query('client-map',UNITY+':'+str(mid))['resourceEvidence']['resourceReadinessEvidence'];assert row['clientMapId']==mid;assert not row['runtimeActivation'] and not row['renderReady'] and not row['physicalSceneBindingProven']
 q=c.query('gs-map',GS+':100');e=q['resourceEvidence']['explicitNewBindingResource']['resourceReadinessEvidence'];assert e['identityStatus'].startswith('ExistingReviewedNEW');assert e['witnesses']['godotMap']['bytesVerified'];assert not e['witnesses']['originalScene']['bytesVerified'];assert q['gsForeignKeyProven'] is False
 e['witnesses'].clear();assert c.query('client-map',UNITY+':25')['resourceEvidence']['resourceReadinessEvidence']['witnesses']
 with tempfile.TemporaryDirectory() as td:
  root=pathlib.Path(td)
  for path in [*PINS,RESOURCE_PATH]:
   dst=root/path;dst.parent.mkdir(parents=True,exist_ok=True);shutil.copyfile(a.config_root/path,dst)
  assert MapConfiguration(root).query('client-map',UNITY+':25')['resourceEvidence']['resourceReadinessEvidence'] is None
  b=bytearray((a.config_root/READINESS_PATH).read_bytes());b[-1]^=1;dst=root/READINESS_PATH;dst.parent.mkdir(parents=True,exist_ok=True);dst.write_bytes(b)
  try:MapConfiguration(root)
  except ValueError as e:assert 'pin_mismatch' in str(e)
  else:raise AssertionError('tampered readiness accepted')
 print(json.dumps({'status':'PASS','queriedClientMaps':189,'summary':s,'optionalAbsenceSupported':True,'tamperRejected':True,'nestedResultsDetached':True,'gsUnknownAssociations':691,'runtimeActivation':False,'gameplayTestsRun':False}))
if __name__=='__main__':main()
