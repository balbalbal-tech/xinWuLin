"""Coverage-seal guard. No SDK. Expected identities are fixed independently of manifest input."""
import hashlib,json,pathlib,sys
BASE=pathlib.Path(__file__).parent
EXPECTED_MANIFEST='07753b5f521b4194121a2907ef5790a9929f6b0df1ffb304c34972f01bfeec48'
EXPECTED_WRITER='d40c6af8620b64fb07f2fbab369e5a3b233a3e628d0d7751c3f05a00ab6a953c'
EXPECTED_NAMES=[f'{kind}_{variant}' for kind in ['creature','player','hero'] for variant in ['minimal','rich']]+[f'item_bit_{bit}' for bit in [0,1,2,3,4,8,10,11,13,14,15,17,16,20,21,18,19,22,23]]+[f'quest_bit_{bit}_{suffix}' for bit in [17,18,19,20,21] for suffix in ['parent','no_parent']]+['enter_map','leave_map','load_map','load_map_finish','remove_object','character_login','character_login_success','character_list','hello','hello_response','mmorpg_login','mmorpg_login_response','character_create','character_create_success','character_create_success_no_area','character_list_request','character_logout','character_queue']
def validate_manifest(data,check_hash=True):
 if check_hash and hashlib.sha256(data).hexdigest()!=EXPECTED_MANIFEST:raise ValueError('Frozen manifest hash changed')
 manifest=json.loads(data);cases=manifest['fixtures'];names=[x['name'] for x in cases]
 if names!=EXPECTED_NAMES or len(set(names))!=53:raise ValueError('Exact 53-case collection/order changed')
 if manifest['ref']!='28a9d045635b830e32b03ef55364de13c1c4f6d8':raise ValueError('Source ref changed')
 return cases
def main():
 data=(BASE/'fixtures/manifest.json').read_bytes();cases=validate_manifest(data)
 if hashlib.sha256((BASE/'freeze_source_fixtures.py').read_bytes()).hexdigest()!=EXPECTED_WRITER:raise ValueError('Independent fixture writer changed')
 for case in cases:
  if case['file']!=case['name']+'.bin':raise ValueError('Fixture path changed')
  raw=(BASE/'fixtures'/case['file']).read_bytes()
  if len(raw)!=case['bytes'] or hashlib.sha256(raw).hexdigest()!=case['sha256']:raise ValueError('Fixture bytes changed: '+case['name'])
 mutation_results={}
 parsed=json.loads(data)
 for mode in ['delete_case','duplicate_case','rename_case','reorder_cases','change_expected_hash']:
  mutation=json.loads(data)
  if mode=='delete_case':mutation['fixtures'].pop(6)
  elif mode=='duplicate_case':mutation['fixtures'][6]=mutation['fixtures'][7]
  elif mode=='rename_case':mutation['fixtures'][6]['name']='unapproved'
  elif mode=='reorder_cases':mutation['fixtures'][6],mutation['fixtures'][7]=mutation['fixtures'][7],mutation['fixtures'][6]
  else:mutation['fixtures'][6]['sha256']='0'*64
  b=(json.dumps(mutation,indent=2)+'\n').encode()
  try:validate_manifest(b)
  except ValueError:mutation_results[mode]='rejected_by_frozen_hash'
  else:raise AssertionError('Mutation accepted: '+mode)
  if mode!='change_expected_hash':
   try:validate_manifest(b,check_hash=False)
   except ValueError:mutation_results[mode]+='+exact_case_collection'
   else:raise AssertionError('Case collection mutation accepted: '+mode)
 print(json.dumps({'passed':True,'frozen_cases':53,'frozen_manifest_sha256':EXPECTED_MANIFEST,'negative_tests':mutation_results},indent=2))
if __name__=='__main__':main()
