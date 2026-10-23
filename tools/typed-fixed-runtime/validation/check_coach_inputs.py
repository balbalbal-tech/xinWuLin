"""Read-only verification. Original inputs are supplied locally, never downloaded or executed."""
from pathlib import Path
import argparse,hashlib,importlib.util,json,math,re,struct,sys

def sha(b):return hashlib.sha256(b).hexdigest()
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def row_hash(x):return sha(json.dumps(x,ensure_ascii=False,sort_keys=True,separators=(',',':')).encode())
def main():
 p=argparse.ArgumentParser();p.add_argument('--assets-root',type=Path,required=True);p.add_argument('--worlddb',type=Path,required=True);p.add_argument('--unity-source',type=Path,required=True);p.add_argument('--decoder',type=Path,required=True);p.add_argument('--evidence',type=Path,required=True);a=p.parse_args();e=json.loads(a.evidence.read_bytes());checks=0
 def check(ok,code):
  nonlocal checks
  if not ok:raise ValueError(code)
  checks+=1
 for f in e['verifiedFiles']:
  b=(a.assets_root/f['path']).read_bytes();check(len(b)==f['byteCount'] and sha(b)==f['sha256'] and blob(b)==f['gitBlob'],'asset_pin:'+f['path'])
 for path,pin in e['readerPins'].items():
  b=(a.unity_source/'Assets/Scripts/Assembly-CSharp'/path).read_bytes();check(sha(b)==pin['sha256'] and blob(b)==pin['gitBlob'],'schema_pin')
 check(sha(a.decoder.read_bytes())==e['decoderSha256'],'decoder_pin')
 spec=importlib.util.spec_from_file_location('pinned_worlddb_decoder',a.decoder);m=importlib.util.module_from_spec(spec);sys.modules[spec.name]=m;spec.loader.exec_module(m)
 b=a.worlddb.read_bytes();check(sha(b)==e['worlddbSha256'],'worlddb_pin');schema=m.Schemas(a.unity_source);blocks={x['name']:x for x in m.indexed_blocks(b)};selected={}
 for table,key,ids in [('char_prototype','charTypeId',[2301,2302]),('auto_resource_model','Id',[4063])]:
  block=blocks[table];rows,v=m.decode_table(block['data'],schema.tables[table],schema,table);check(sha(block['data'])==e['tables'][table]['storedSha256'] and v==e['tables'][table]['validation'],'table_validation')
  selected[table]=[next(x for x in rows if x[key]==identity) for identity in ids]
 first,second=selected['char_prototype'];model=selected['auto_resource_model'][0]
 check([k for k in first if first[k]!=second[k]]==['charTypeId'],'prototype_difference');check(first['modelId']==second['modelId']==model['Id']==4063 and model['strFile']=='npc_10033','client_model_chain')
 check(all(row_hash(x)==e['prototypeRowHashes'][str(x['charTypeId'])] for x in [first,second]) and row_hash(model)==e['modelRowHash'],'decoded_row_hash')
 root=a.assets_root/'client/assets/characters';g=json.loads((root/'npc_10033.gltf').read_bytes());data=(root/'npc_10033.bin').read_bytes()
 check(g['buffers']==[{'byteLength':128768,'uri':'npc_10033.bin'}] and len(data)==128768,'buffer');check(len(g['images'])==1 and g['images'][0]['uri']=='textures/6b7365de804883ef.png','texture')
 check(len(g['animations'])==1 and g['animations'][0]['name']=='idle' and len(g['animations'][0]['channels'])==len(g['animations'][0]['samplers'])==93,'idle')
 for v in g['bufferViews']:check(v.get('buffer',0)==0 and v.get('byteOffset',0)>=0 and v['byteLength']>0 and v.get('byteOffset',0)+v['byteLength']<=len(data),'buffer_view')
 for x in g['accessors']:
  v=g['bufferViews'][x['bufferView']];w={5120:1,5121:1,5122:2,5123:2,5125:4,5126:4}[x['componentType']]*{'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[x['type']];check(x['count']>0 and x.get('byteOffset',0)+v.get('byteStride',w)*(x['count']-1)+w<=v['byteLength'],'accessor')
 for s in g['animations'][0]['samplers']:
  x=g['accessors'][s['input']];v=g['bufferViews'][x['bufferView']];check(x['type']=='SCALAR' and x['componentType']==5126,'time_type');times=struct.unpack_from('<'+'f'*x['count'],data,v.get('byteOffset',0)+x.get('byteOffset',0));check(all(math.isfinite(t) and t>=0 for t in times) and list(times)==sorted(times),'times')
 for meta,consumer in [('Assets/Material/npc_10033.mat.meta','Assets/AssetUse/NPC/npc_10033.prefab'),('Assets/Mesh/npc_10033_1.asset.meta','Assets/AssetUse/NPC/npc_10033.prefab'),('Assets/Resources/stand_188.anim.meta','Assets/AssetUse/NPC/npc_10033.prefab'),('Assets/Texture2D/npc_10033.png.meta','Assets/Material/npc_10033.mat')]:
  guid=re.search(r'^guid: (\w+)',(a.assets_root/meta).read_text(),re.M).group(1);check(guid in (a.assets_root/consumer).read_text(),'guid_link')
 check((a.assets_root/'Assets/Texture2D/npc_10033.png').read_bytes()==(root/'textures/6b7365de804883ef.png').read_bytes(),'same_texture')
 print(json.dumps({'checks':checks,'originalClientChainVerified':True,'gsHistoricalForeignKeyVerified':False,'gameRun':False}))
if __name__=='__main__':main()
