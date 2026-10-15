import hashlib,json,pathlib,re
P=pathlib.Path(__file__).resolve().parent
D=json.loads((P/'raw-commit-pages.json').read_text()); T=[x for x in D['tree']['tree'] if x['type']=='blob']; idx=[];target=[];names=[];access=[];dynamic=[]
api=re.compile(r'\b(Get[SF](?:32|64)Value|Set[SF](?:32|64)Value|HasFlag|HasOneOfFlag|SetFlag|RemoveFlag)\s*\(([^,)]*)')
constant=re.compile(r'\b(?:OBJECT_FIELD_FLAGS|UNIT_FIELD_FLAGS|OBJECT64_FIELD_FLAGS|LOBJ64_FIELD_FLAGS|UNIT64_FIELD_FLAGS|CREATURE64_FIELD_FLAGS)\b')
for t in T:
 rel=pathlib.PurePosixPath(t['path']);assert not rel.is_absolute() and '..' not in rel.parts and t['mode']=='100644'
 f=P/'cache'/rel;assert not f.is_symlink();b=f.read_bytes();assert len(b)==t['size'];assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==t['sha']
 idx.append({'path':str(rel),'git_blob':t['sha'],'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b)})
 if f.suffix!='.cs':continue
 for n,l in enumerate(b.decode().splitlines(),1):
  hit={'path':str(rel),'line':n,'text':l.strip()}
  if constant.search(l):names.append(hit)
  if api.search(l):access.append(hit)
  for m in api.finditer(l):
   arg=m[2].strip();v=re.fullmatch(r'(\d+)[uUlL]*',arg)
   if v:
    if int(v[1]) in ({0,1,2,20} if '64' in m[1] else {0,3}):target.append(hit)
   else: dynamic.append(hit)
idx.sort(key=lambda x:x['path']);raw=json.dumps(idx,ensure_ascii=False,separators=(',',':')).encode();(P/'FULL_INDEX.json').write_bytes(raw)
keys=['ObjectDef.cs','ObjectProperty.cs','ObjectValue32.cs','ObjectValue64.cs','CREATURE_FLAG.cs','Creature.cs','CreatureController.cs','UnitController.cs','PlayerController.cs','GameSessionHandler.cs','Unit.cs','Player.cs','PotentialType.cs','CurrencyType.cs','UnitIcon2D.cs','MainBehaviour.cs','HotfixBehaviour.cs','PropertyReference.cs','EventDelegate.cs','CutSceneManager.cs','JsonDataSaveTool.cs','Utils.cs','SpellDetail.cs']
pins=[x for x in idx if x['path'] in keys];(P/'KEY_SOURCE_PINS.json').write_text(json.dumps({'commit':D['tree']['sha'],'sources':pins},indent=2))
result={'commit':D['tree']['sha'],'tree_truncated':D['tree']['truncated'],'blob_count':len(idx),'cs_count':sum(x['path'].endswith('.cs') for x in idx),'total_bytes':sum(x['bytes'] for x in idx),'all_git_blob_and_size_equal':True,'all_regular_paths':True,'full_index_sha256':hashlib.sha256(raw).hexdigest(),'constant_hits':names,'direct_target_accesses':target,'api_matching_lines':len(access),'nonliteral_api_lines':dynamic}
(P/'SEARCH_RESULTS.json').write_text(json.dumps(result,ensure_ascii=False,indent=2));print({k:v for k,v in result.items() if not isinstance(v,list)})
