"""Read-only verification. Original inputs are supplied locally, never downloaded or executed."""
from pathlib import Path
import argparse,hashlib,json,math,re,struct,sys,types,tempfile
from fixed_body_input_contract import load_evidence,read_bounded,DECODER_SHA,WORLDDB_SHA

def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def row_hash(x):return sha(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode())
def main():
 p=argparse.ArgumentParser();p.add_argument('--assets-root',type=Path,required=True);p.add_argument('--worlddb',type=Path,required=True);p.add_argument('--unity-source',type=Path,required=True);p.add_argument('--decoder',type=Path,required=True);p.add_argument('--evidence',type=Path,required=True);p.add_argument('--evidence-sha256',required=True);a=p.parse_args();e=load_evidence(a.evidence,a.evidence_sha256);descriptor=e['descriptor'];prototype_ids=sorted(int(x) for x in e['prototypeRowHashes']);model_id=descriptor['modelId'];resource=descriptor['resourceName'];checks=0
 def check(ok,code):
  nonlocal checks
  if not ok:raise ValueError(code)
  checks+=1
 snapshots={}
 for f in e['verifiedFiles']:
  b=read_bounded(a.assets_root/f['path'],2097152);snapshots[f['path']]=b;check(len(b)==f['byteCount'] and sha(b)==f['sha256'] and blob(b)==f['gitBlob'],'asset_pin:'+f['path'])
 schemas={}
 for path,pin in e['readerPins'].items():
  b=read_bounded(a.unity_source/'Assets/Scripts/Assembly-CSharp'/path,1048576);schemas[path]=b;check(sha(b)==pin['sha256'] and blob(b)==pin['gitBlob'],'schema_pin')
 decoder=read_bounded(a.decoder,262144);check(sha(decoder)==DECODER_SHA,'decoder_pin')
 worlddb=read_bounded(a.worlddb,4194304);check(sha(worlddb)==WORLDDB_SHA,'worlddb_pin')
 # All schema, resource, worlddb and decoder snapshots verified before trusted code runs.
 m=types.ModuleType('pinned_worlddb_decoder');m.__file__=str(a.decoder);sys.modules[m.__name__]=m
 exec(compile(decoder,str(a.decoder),'exec'),m.__dict__)
 with tempfile.TemporaryDirectory(prefix='fixed-body-schemas-') as tmp:
  for path,data in schemas.items():
   target=Path(tmp)/'Assets/Scripts/Assembly-CSharp'/path;target.parent.mkdir(parents=True,exist_ok=True);target.write_bytes(data)
  schema=m.Schemas(Path(tmp))
 blocks={x['name']:x for x in m.indexed_blocks(worlddb)};selected={}
 for table,key,ids in [('char_prototype','charTypeId',prototype_ids),('auto_resource_model','Id',[model_id])]:
  block=blocks[table];rows,v=m.decode_table(block['data'],schema.tables[table],schema,table);check(sha(block['data'])==e['tables'][table]['storedSha256'] and v==e['tables'][table]['validation'],'table_validation')
  selected[table]=[next(x for x in rows if x[key]==identity) for identity in ids]
 prototypes=selected['char_prototype'];first=next(x for x in prototypes if x['charTypeId']==e['prototypeChoice']);model=selected['auto_resource_model'][0]
 check(all([k for k in first if first[k]!=x[k]]==([] if x==first else ['charTypeId']) for x in prototypes),'prototype_difference');check(all(x['modelId']==model_id for x in prototypes) and model['Id']==model_id and model['strFile']==resource,'client_model_chain')
 check(all(row_hash(x)==e['prototypeRowHashes'][str(x['charTypeId'])] for x in prototypes) and row_hash(model)==e['modelRowHash'],'decoded_row_hash')
 root=a.assets_root/'client/assets/characters';g=json.loads(snapshots['client/assets/characters/'+resource+'.gltf']);data=snapshots['client/assets/characters/'+resource+'.bin']
 check(g['buffers']==[{'byteLength':descriptor['bufferByteLength'],'uri':resource+'.bin'}] and len(data)==descriptor['bufferByteLength'],'buffer');check(len(g['images'])==1 and g['images'][0]['uri']==descriptor['texturePath'].removeprefix('res://assets/characters/'),'texture')
 check(len(g['animations'])==1 and g['animations'][0]['name']=='idle' and len(g['animations'][0]['channels'])==len(g['animations'][0]['samplers'])==e['manifestRow']['animations']['idle']['tracks'],'idle')
 for v in g['bufferViews']:check(v.get('buffer',0)==0 and v.get('byteOffset',0)>=0 and v['byteLength']>0 and v.get('byteOffset',0)+v['byteLength']<=len(data),'buffer_view')
 for x in g['accessors']:
  v=g['bufferViews'][x['bufferView']];w={5120:1,5121:1,5122:2,5123:2,5125:4,5126:4}[x['componentType']]*{'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[x['type']];check(x['count']>0 and x.get('byteOffset',0)+v.get('byteStride',w)*(x['count']-1)+w<=v['byteLength'],'accessor')
 for s in g['animations'][0]['samplers']:
  x=g['accessors'][s['input']];v=g['bufferViews'][x['bufferView']];check(x['type']=='SCALAR' and x['componentType']==5126,'time_type');times=struct.unpack_from('<'+'f'*x['count'],data,v.get('byteOffset',0)+x.get('byteOffset',0));check(all(math.isfinite(t) and t>=0 for t in times) and list(times)==sorted(times),'times')
 refs={x['role']:x['path'] for x in descriptor['originalResources']}
 for role in ['material','mesh','animation:idle','texture']:
  meta=refs[role]+'.meta';consumer=refs['material'] if role=='texture' else refs['prefab'];guid=re.search(r'^guid: (\w+)',snapshots[meta].decode('utf-8'),re.M).group(1);check(guid in snapshots[consumer].decode('utf-8'),'guid_link')
 check(snapshots[refs['texture']]==snapshots['client/assets/characters/'+g['images'][0]['uri']],'same_texture')
 print(json.dumps({'checks':checks,'originalClientChainVerified':True,'gsHistoricalForeignKeyVerified':False,'gameRun':False}))
if __name__=='__main__':main()
