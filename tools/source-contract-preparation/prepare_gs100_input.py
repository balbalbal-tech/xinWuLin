"""Explicit GS100 NEW recipe, not runtime code or a C# plan-hash generator.

Produces a preparation envelope only. The production .NET preparation CLI must
validate it and calculate both derived expected plan hashes before launch.
"""
from pathlib import Path
import argparse, hashlib, json, os, shutil, struct, tempfile
REVISION='5988037fa7f800370581c30c23d3b12a37655a9c'
PAK='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585'
NAV='ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293'
EVIDENCE='021cf57347dea3732d40286243ae0d9b869173ac53e50af480083c21a411e90b'
def sha(b):return hashlib.sha256(b).hexdigest()
def strict(pairs):
 d={}
 for k,v in pairs:
  if k in d:raise ValueError('duplicate_json_field')
  d[k]=v
 return d
def read(path,limit):
 if path.is_symlink() or not path.is_file() or not 0<path.stat().st_size<=limit:raise ValueError('input_file_budget_or_type')
 b=path.read_bytes()
 if len(b)>limit:raise ValueError('input_file_budget')
 return b
def obj(b):return json.loads(b,object_pairs_hook=strict,parse_constant=lambda _:(_ for _ in ()).throw(ValueError('nonfinite_json')))
def encode(v):return (json.dumps(v,ensure_ascii=False,indent=2,allow_nan=False)+'\n').encode()
def string(s):
 b=s.encode();n=len(b);r=bytearray()
 while n>=128:r.append((n&127)|128);n>>=7
 return bytes(r)+bytes([n])+b
def source_path(root,virtual):
 if root.is_symlink() or not root.is_dir():raise ValueError('source_root')
 parts=virtual.replace('\\','/').lstrip('/').split('/')
 if any(p in ('','.','..') or ':' in p for p in parts):raise ValueError('source_path')
 target=root
 for p in parts:
  target=target/p
  if target.is_symlink():raise ValueError('source_symlink')
 target.resolve().relative_to(root.resolve())
 return target

POLICY_PROFILE='NEW-explicit-fixed-visual-source-selection-v1'
SOURCE_FIELDS={'sourceGsMapId','sourceTemplateKey','sourceTemplateLookupHash','sourceRevisionSha1','templateTableSha256','templateRowSha256','templatePhysicalLine','rawRowIncludingNewlineSha256','npcResType'}
def hexpin(v,n):
 return type(v) is str and len(v)==n and all(c in '0123456789abcdef' for c in v)
def source_identity(v):
 if type(v) is not dict or set(v)!=SOURCE_FIELDS:raise ValueError('visual_policy_source_fields')
 if type(v['sourceGsMapId']) is not int or v['sourceGsMapId']!=100:raise ValueError('visual_policy_source_map')
 if type(v['sourceTemplateLookupHash']) is not int or not 0<=v['sourceTemplateLookupHash']<=0xffffffff or type(v['templatePhysicalLine']) is not int or v['templatePhysicalLine']<1:raise ValueError('visual_policy_source_integer')
 if v['sourceRevisionSha1']!=REVISION or not all(hexpin(v[k],64) for k in ['templateTableSha256','templateRowSha256','rawRowIncludingNewlineSha256']):raise ValueError('visual_policy_source_pin')
 if any(type(v[k]) is not str or not 1<=len(v[k])<=512 or any(ord(c)<32 for c in v[k]) for k in ['sourceTemplateKey','npcResType']):raise ValueError('visual_policy_source_text')
 return json.dumps(v,ensure_ascii=False,sort_keys=True,separators=(',',':'))
def select_visual_sources(catalog_bytes,evidence_bytes,policy_bytes=None,policy_pin=None):
 catalog=obj(catalog_bytes)
 if (policy_bytes is None)!=(policy_pin is None):raise ValueError('visual_policy_pair_required')
 if policy_bytes is None:
  # Exact legacy recipe path. No default expansion or new output fields.
  if sha(evidence_bytes)!=EVIDENCE or catalog['evidenceSha256']!=EVIDENCE:raise ValueError('fixed_evidence_pin')
  if len(catalog['mappings'])!=1 or catalog['mappings'][0]['source']['sourceGsMapId']!=100:raise ValueError('fixed_mapping_scope')
  return EVIDENCE,None
 if not 0<len(policy_bytes)<=65536:raise ValueError('visual_policy_budget')
 if not hexpin(policy_pin,64) or sha(policy_bytes)!=policy_pin:raise ValueError('visual_policy_pin')
 policy=obj(policy_bytes)
 if type(policy) is not dict or set(policy)!={'version','profile','authority','reason','catalogSha256','evidenceSha256','allowedSources'}:raise ValueError('visual_policy_fields')
 if type(policy['version']) is not int or policy['version']!=1 or policy['profile']!=POLICY_PROFILE or policy['authority']!='NEW-temporary-placeholder-not-historical-foreign-key':raise ValueError('visual_policy_profile')
 if type(policy['reason']) is not str or not 1<=len(policy['reason'])<=512 or any(ord(c)<32 for c in policy['reason']):raise ValueError('visual_policy_reason')
 if not hexpin(policy['catalogSha256'],64) or sha(catalog_bytes)!=policy['catalogSha256']:raise ValueError('visual_policy_catalog_pin')
 pin=policy['evidenceSha256']
 if not hexpin(pin,64) or sha(evidence_bytes)!=pin or catalog.get('evidenceSha256')!=pin:raise ValueError('visual_policy_evidence_pin')
 allowed=policy['allowedSources'];mappings=catalog.get('mappings')
 if type(allowed) is not list or not 1<=len(allowed)<=32 or type(mappings) is not list or not 1<=len(mappings)<=32:raise ValueError('visual_policy_source_budget')
 expected=[source_identity(v) for v in allowed]
 actual=[source_identity(v.get('source')) if type(v) is dict else source_identity(None) for v in mappings]
 if len(set(expected))!=len(expected) or len(set(actual))!=len(actual):raise ValueError('visual_policy_duplicate_source')
 if len({(v['sourceGsMapId'],v['sourceTemplateLookupHash']) for v in allowed})!=len(allowed):raise ValueError('visual_policy_duplicate_source')
 if sorted(expected)!=sorted(actual):raise ValueError('visual_policy_source_membership')
 return pin,dict(profile=policy['profile'],authority=policy['authority'],sha256=policy_pin,allowedSourceCount=len(allowed))

def generate(a):
 target=a.output.absolute()
 if target.exists() or target.is_symlink() or not target.parent.is_dir():raise ValueError('output_must_be_new_directory')
 pak=read(a.maps,128*1024*1024);nav=read(a.navigation,16*1024*1024)
 if sha(pak)!=PAK or sha(nav)!=NAV:raise ValueError('gs100_package_navigation_pin')
 inventory_bytes=read(a.inventory,2*1024*1024);inventory=obj(inventory_bytes)
 if inventory['sourceGsMapId']!=100 or inventory['stem']!='江南区\\泉州' or inventory['fixedRecordCount']!=38:raise ValueError('gs100_inventory_scope')
 files=inventory['files'];seen=set();actual=[]
 for f in files:
  v=f['virtualPath']
  if v in seen:raise ValueError('duplicate_source_path')
  seen.add(v);b=pak if v=='data/maps_s.pak' else read(source_path(a.source_snapshot,v),16*1024*1024)
  if len(b)!=f['bytes'] or sha(b)!=f['sha256'] or hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()!=f['gitBlob']:raise ValueError('source_bytes_changed')
  actual.append(f)
 actual.sort(key=lambda f:f['virtualPath'].encode('utf-16-be'))
 binary=string('source-map-v1')+string(REVISION)+struct.pack('<i',100)+string(inventory['stem'])+struct.pack('<i',len(actual))
 for f in actual:binary+=string(f['virtualPath'])+string(f['sha256'])+struct.pack('<q',f['bytes'])
 inventory_sha=sha(binary)
 if inventory_sha!=inventory['sourceInventoryCandidateSha256']:raise ValueError('inventory_model_changed')
 fixed_catalog_bytes=read(a.fixed_catalog,1024*1024);fixed_evidence_bytes=read(a.fixed_evidence,1024*1024)
 catalog=obj(fixed_catalog_bytes);evidence=obj(fixed_evidence_bytes)
 policy_path=getattr(a,'fixed_visual_policy',None);policy_pin=getattr(a,'fixed_visual_policy_sha256',None)
 if (policy_path is None)!=(policy_pin is None):raise ValueError('visual_policy_pair_required')
 evidence_pin,visual_policy=select_visual_sources(fixed_catalog_bytes,fixed_evidence_bytes,None if policy_path is None else read(policy_path,65536),policy_pin)
 dynamic_evidence=dict(evidence,sourceTemplates=[],clientDescriptors=[])
 dynamic_evidence_bytes=encode(dynamic_evidence)
 dynamic_catalog=dict(catalog,adapterId='NEW-gs100-empty-dynamic-fixed-world-v2',mappings=[],evidenceSha256=sha(dynamic_evidence_bytes))
 bindings=obj(read(a.binding_template,32768))
 if bindings['version']!=1 or bindings['policyId']!='NEW-explicit-source-runtime-map-binding-v1' or {b['sourceGsMapId'] for b in bindings['bindings']}!={100,105}:raise ValueError('binding_template')
 bindings.update(version=2,policyId='NEW-explicit-source-runtime-affine-binding-v2',sourceDisplayBindingKey='gs100-map25-selected-new-display')
 policy='NEW-gs100-map25-affine-fixed-display-v1'
 # Exact BinaryWriter domain, int32, bool and IEEE754 double sequence from
 # NewSourceSpawnDisplayProjection.ExplicitAffine. Not a JSON hash, and not
 # evidence that C# has executed. The production binding compiler recomputes it.
 affine_hash=sha(string('new-affine-display-v1')+string(policy)+struct.pack('<ii?ii4d',100,25,True,51424,95040,125.55599975585938,52.40060043334961,.32,-.16))
 for row in bindings['bindings']:
  if row['sourceGsMapId']==100:
   row.update(key=bindings['sourceDisplayBindingKey'],admission='ValidatedDisplayPlan',projectionState='ApprovedNewPolicy',projectionPolicyId=policy,projectionIdentitySha256=affine_hash,affine=dict(nativeAnchorX=51424,nativeAnchorY=95040,metricAnchorX=125.55599975585938,metricAnchorZ=52.40060043334961,metricUnitsPerScriptX=.32,metricUnitsPerScriptY=-.16))
  else:
   row.update(admission='IdentityOnly',projectionState='Unknown',projectionPolicyId=None,projectionIdentitySha256=None)
   row.pop('affine',None)
 binding_bytes=encode(bindings)
 required=['\\maps\\map_list.ini','\\settings\\npcs.txt','\\settings\\npc\\npc_replace_name_old.txt','\\settings\\npc\\npc_replace_name_new.txt']
 bypath={f['virtualPath']:f for f in actual}
 loose=[dict(virtualPath=v,path=str(source_path(a.source_snapshot,v).absolute()),gzip=False,sha256=bypath[v]['sha256']) for v in required]
 inputs=dict(version=1,profile='NEW-GS105-source-display-v1',sourceRevisionSha1=REVISION,sourceInventorySha256=inventory_sha,mapsPackageSha256=PAK,navigationSha256=NAV,
  visualCatalogPath=str(target/'empty-dynamic-catalog.v2.json'),visualEvidencePath=str(target/'empty-dynamic-evidence.v2.json'),visualEvidenceSha256=sha(dynamic_evidence_bytes),looseFiles=loose,
  launchSchemaVersion=2,runtimeMapBinding=dict(configurationPath=str(target/'runtime-bindings.v2.json'),configurationSha256=sha(binding_bytes),definitionInputsRoot=str(a.definition_root.absolute())),
  fixedPopulation=dict(version=1,maximumRecords=38,visualCatalogPath=str(a.fixed_catalog.absolute()),visualEvidencePath=str(a.fixed_evidence.absolute()),visualEvidenceSha256=evidence_pin,initialization=dict(profile='NEW-fixed-noncombat-display-v1',internalLevel=1,internalHp=1,acceptedSourceKinds=[6],reason='Explicit NEW display-only engine initialization; source Level and HP remain unknown, no combat or movement, no combat UI.')),
  planVersion=2,populationLimits=dict(maximumDynamicAttempts=400,maximumFixedRecords=38,maximumAnchors=200,poolAdmissionBudgetBytes=536870912),dynamicCatalogMode='fixed-world-v2',inputPinMode='explicit-source-v2')
 envelope=dict(version=1,kind='NEW-source-world-contract-preparation-v1',inputs=inputs)
 assert 'expectedPlanSha256' not in inputs and 'expectedPlanSha256' not in inputs['fixedPopulation'] and 'populationCatalog' not in inputs
 outputs={'runtime-bindings.v2.json':binding_bytes,'empty-dynamic-evidence.v2.json':dynamic_evidence_bytes,'empty-dynamic-catalog.v2.json':encode(dynamic_catalog),'prepare-envelope.json':encode(envelope)}
 receipt=dict(kind='GS100-preparation-input-candidate',csharpExecuted=False,worldReady=False,sourceFilesVerified=len(actual),sourceFixedRecords=38,visualTemplates=len(catalog['mappings']),readyCount=None,
  sourceInventoryIdentityAuthority='Python exact BinaryWriter-format mirror; production recomputation mandatory',affineIdentityAuthority='Python exact BinaryWriter-format mirror; production recomputation mandatory',
  sourceInventoryCandidateSha256=inventory_sha,projectionCandidateSha256=affine_hash,inventoryEvidenceSha256=sha(inventory_bytes),fixedCatalogSha256=sha(fixed_catalog_bytes),fixedEvidenceSha256=evidence_pin,
  mapsPath=str(a.maps.absolute()),navigationPath=str(a.navigation.absolute()),outputSha256={k:sha(v) for k,v in outputs.items()},
  limitations=['Not a runnable launch. Run the real .NET preparation CLI then normal Startup.Load revalidation.','GS100 to Unity model is explicitly NEW, not a historical foreign key.','Unmapped source records remain individually blocked; capacity 38 does not imply 38 ready.','Definition input pins and C# resource/nav loader admission remain for the production preparation pass.','Legacy dynamic wire profile name is unchanged for compatibility; map identity is explicit in source and binding.'])
 if visual_policy is not None:receipt['visualSelectionPolicy']=visual_policy
 outputs['INPUT_RECEIPT.json']=encode(receipt)
 stage=Path(tempfile.mkdtemp(prefix='.'+target.name+'-',dir=target.parent))
 try:
  for name,b in outputs.items():
   with (stage/name).open('xb') as f:f.write(b);f.flush();os.fsync(f.fileno())
  # A concurrent target creation must not be overwritten, including an empty directory.
  target.mkdir()
  try:
   for name in outputs:os.link(stage/name,target/name)
  except BaseException:
   for name in outputs:
    p=target/name
    if p.exists() and os.path.samefile(p,stage/name):p.unlink()
   target.rmdir();raise
 finally:
  shutil.rmtree(stage)
 return receipt

def main():
 p=argparse.ArgumentParser(description=__doc__)
 for n in ['maps','navigation','inventory','source-snapshot','fixed-catalog','fixed-evidence','definition-root','binding-template','output']:p.add_argument('--'+n,type=Path,required=True)
 p.add_argument('--fixed-visual-policy',type=Path);p.add_argument('--fixed-visual-policy-sha256')
 a=p.parse_args();r=generate(a);print(json.dumps(dict(sourceFilesVerified=r['sourceFilesVerified'],sourceFixedRecords=38,readyCount=None,csharpExecuted=False)))
if __name__=='__main__':main()
