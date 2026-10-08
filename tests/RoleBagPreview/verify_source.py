import json,pathlib,hashlib
root=pathlib.Path(__file__).resolve().parents[2]
p=json.loads((root/'client/assets/ui/source/LegacyRoleBagForm.json').read_text())
b=(root/'docs/character-preview/source/RoleBagForm.prefab').read_bytes()
assert hashlib.sha256(b).hexdigest()==p['sha256']
assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()=='d490f22b543f42a71bbdbb0eb91602410e9de4de'
anchor=next(n for n in p['nodes'] if n['name']=='$RoleModel')
parent=next(n for n in p['nodes'] if n['transform']['_fileId']==str(anchor['transform']['m_Father']['fileID']))
assert anchor['id']=='1974285216377724'
assert parent['name']=='$RoleAttributeForm?'
assert next(c for c in anchor['components'] if c.get('kind')=='button')['serialized']['onClick']==[]
report={'verified':True,'sourceCommit':p['sourceCommit'],'sourcePath':p['source'],'sourceBlob':'d490f22b543f42a71bbdbb0eb91602410e9de4de','sourceSha256':p['sha256'],'sourceBytes':len(b),'anchor':anchor,'parentName':parent['name'],'parentId':parent['id'],'cameraInPrefab':False,'controllerGapEvidence':'analysis-inputs/ordinary-storage-ui-20261008/README.md and source-receipts.json','newAdapter':'Camera fit and click +30 degree rotation are NEW; collider geometry is not a renderer bound; equipment appearance unbound.'}
(root/'docs/character-preview/source-audit.json').write_text(json.dumps(report,ensure_ascii=False,indent=2))
print('SOURCE_AUDIT_PASS')
