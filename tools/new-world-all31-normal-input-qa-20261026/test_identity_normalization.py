import json,math
from pathlib import Path

def normalize(values):
 result=[]
 for value in values:
  assert type(value) in (int,float) and math.isfinite(value) and value==math.floor(value) and 1<=value<=4294967295,'uint32_identity'
  result.append(int(value))
 return sorted(result)
checks=[]
for label,value,ok in [('int',1,True),('JSON integral float',3758096385.0,True),('uint32max',4294967295.0,True),('zero',0,False),('negative',-1,False),('fractional',100013512.5,False),('NaN',float('nan'),False),('infinity',float('inf'),False),('overflow',4294967296,False),('string','100013512',False),('bool',True,False)]:
 try:normalize([value]);accepted=True
 except AssertionError:accepted=False
 checks.append({'name':label,'passed':accepted==ok})
q=Path(__file__).resolve().parent;source=(q/'qa/guide1203_acceptance.gd').read_text()
assert source.count('fixture_uint32_identity_before_normalization')==3 and source.count('fixture_uint32_readonly_identity_before_normalization')==1
fixture=json.loads((q/'coverage-fixture/expected-coverage.json').read_text())
for row in fixture['maps']:
 for key in ('expectedActorEntityIds','eligibleEntityIds','expectedPortalCarrierSpawnIds','readonlyEntityIds'):
  expected=normalize(row[key]);actual=normalize([float(x) for x in row[key]]);assert actual==expected
checks.append({'name':'all31fourIdentityLists_JSON_float_exact_integer_equivalence','passed':True})
assert normalize([1,1])==[1,1] # never deduplicate to conceal duplicates
assert all(x['passed'] for x in checks)
print(json.dumps({'status':'PASS','checks':checks,'duplicatesPreserved':True,'gameOrServerStarted':False},indent=2))
