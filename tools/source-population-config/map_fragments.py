"""Explicit v2 fixed-record continuation format. v1 generation is unchanged for normal maps."""
from pathlib import Path
import hashlib, json, re
LIMIT=128*1024
BUDGET=64*1024*1024
FORMAT='NEW-source-population-text-shards-v2'
def encode(value): return json.dumps(value,ensure_ascii=False,separators=(',',':'),allow_nan=False).encode()
def sha(raw): return hashlib.sha256(raw).hexdigest()
def chain(mid,header_hash,total,parts):
    return sha(('NEW-population-map-fragments-v2\n'+str(mid)+'\n'+header_hash+'\n'+str(total)+'\n'+''.join(p['sha256']+'\n' for p in parts)).encode('ascii'))
def unique(pairs):
    d={}
    for k,v in pairs:
        if k in d:raise ValueError('fragment_duplicate_json')
        d[k]=v
    return d

def write_large_catalog(catalog,output):
    if len(catalog['maps'])>10000:raise ValueError('map_budget')
    output.mkdir(parents=True,exist_ok=False);total_bytes=0
    def put(name,value):
        nonlocal total_bytes
        raw=encode(value);total_bytes+=len(raw)
        if len(raw)>LIMIT or total_bytes>BUDGET:raise ValueError('fragment_bytes_budget')
        (output/name).write_bytes(raw)
        return {'path':name,'bytes':len(raw),'sha256':sha(raw)}
    def shards(prefix,values):
        parts=[];batch=[]
        for row in values:
            if len(encode([row]))>LIMIT:raise ValueError('single_record_shard_budget')
            if batch and len(encode(batch+[row]))>LIMIT:
                parts.append({**put(f'{prefix}-{len(parts):03}.json',batch),'records':len(batch)});batch=[]
            batch.append(row)
        if batch:parts.append({**put(f'{prefix}-{len(parts):03}.json',batch),'records':len(batch)})
        return parts
    normal=[];large=[];seen=set()
    for row in catalog['maps']:
        mid=row['gsMapId']
        if type(mid) is not int or mid<=0 or mid in seen:raise ValueError('map_identity')
        seen.add(mid)
        if len(encode(row))+1<=LIMIT:normal.append(row);continue
        header={k:v for k,v in row.items() if k!='fixedRecords'};records=row['fixedRecords']
        header_ref=put(f'map-{mid}-header.json',header)
        # Reserve worst-case envelope space so digit growth cannot overflow the final shard.
        chunks=[];batch=[];size=512
        for record in records:
            n=len(encode(record))+1
            if n+512>LIMIT:raise ValueError('fixed_record_shard_budget')
            if batch and size+n>LIMIT:chunks.append(batch);batch=[];size=512
            batch.append(record);size+=n
        if batch:chunks.append(batch)
        if not chunks:raise ValueError('oversize_map_not_fixed_records')
        parts=[];offset=0
        for i,chunk in enumerate(chunks):
            part={'gsMapId':mid,'partIndex':i,'partCount':len(chunks),'recordOffset':offset,'totalRecords':len(records),'records':chunk}
            parts.append(put(f'map-{mid}-fixed-{i:04}.json',part));offset+=len(chunk)
        large.append({'gsMapId':mid,'header':header_ref,'fixedRecordCount':len(records),'parts':parts,'mapSha256':chain(mid,header_ref['sha256'],len(records),parts)})
    manifest={'schemaVersion':2,'format':FORMAT,'metadata':{k:v for k,v in catalog.items() if k not in ('maps','sourceTemplateCatalog')},
      'templateMetadata':{k:v for k,v in catalog['sourceTemplateCatalog'].items() if k!='templates'},
      'mapShards':shards('maps',normal),'templateShards':shards('templates',catalog['sourceTemplateCatalog']['templates']),'largeMaps':large}
    raw=encode(manifest)
    if len(raw)>256*1024:raise ValueError('manifest_budget')
    (output/'source-populations-v2.manifest.json').write_bytes(raw)
    return {'schemaVersion':2,'configurationFile':'source-populations-v2.manifest.json','bytes':len(raw),'sha256':sha(raw),
      'shards':len(manifest['mapShards'])+len(manifest['templateShards'])+sum(1+len(m['parts']) for m in large),'coverage':catalog['coverage'],'gameplayAcceptanceRun':False}

def read_v2(path):
    raw=path.read_bytes()
    if len(raw)>256*1024:raise ValueError('manifest_budget')
    manifest=json.loads(raw,object_pairs_hook=unique)
    if manifest['schemaVersion']!=2 or manifest['format']!=FORMAT:raise ValueError('fragment_version')
    seen=set();total_bytes=0
    def get(ref,pattern):
        nonlocal total_bytes
        name=ref['path']
        if not re.fullmatch(pattern,name) or name in seen:raise ValueError('fragment_path')
        seen.add(name);p=path.parent/name
        if p.is_symlink():raise ValueError('fragment_symlink')
        if p.stat().st_size>LIMIT:raise ValueError('fragment_bytes_budget')
        data=p.read_bytes();total_bytes+=len(data)
        if total_bytes>BUDGET or len(data)!=ref['bytes'] or sha(data)!=ref['sha256']:raise ValueError('fragment_bytes')
        return json.loads(data,object_pairs_hook=unique)
    def group(name,prefix):
        result=[]
        if len(manifest[name])>1024:raise ValueError('shard_count_budget')
        for ref in manifest[name]:
            rows=get(ref,prefix+r'-[0-9]{3}\.json')
            if not isinstance(rows,list) or len(rows)!=ref['records']:raise ValueError('shard_records')
            result+=rows
        return result
    maps=group('mapShards','maps');templates=group('templateShards','templates');ids={m['gsMapId'] for m in maps}
    if len(ids)!=len(maps) or len(maps)+len(manifest['largeMaps'])>10000:raise ValueError('map_budget_or_duplicate')
    for entry in manifest['largeMaps']:
        mid=entry['gsMapId'];parts=entry['parts'];count=entry['fixedRecordCount']
        if type(mid)is not int or mid<=0 or mid in ids or not 0<len(parts)<=1024 or type(count)is not int or count<1:raise ValueError('large_map_identity')
        ids.add(mid);header=get(entry['header'],f'map-{mid}-header'+r'\.json')
        if header['gsMapId']!=mid or 'fixedRecords'in header:raise ValueError('large_map_header')
        records=[]
        for i,ref in enumerate(parts):
            part=get(ref,f'map-{mid}-fixed-{i:04}'+r'\.json')
            if part['gsMapId']!=mid or part['partIndex']!=i or part['partCount']!=len(parts) or part['recordOffset']!=len(records) or part['totalRecords']!=count or not part['records']:raise ValueError('large_map_sequence')
            records+=part['records']
            if len(records)>count:raise ValueError('large_map_count')
        if len(records)!=count or chain(mid,entry['header']['sha256'],count,parts)!=entry['mapSha256']:raise ValueError('large_map_digest_or_count')
        maps.append({**header,'fixedRecords':records})
    result={**manifest['metadata'],'maps':sorted(maps,key=lambda m:m['gsMapId']),'sourceTemplateCatalog':{**manifest['templateMetadata'],'templates':templates}}
    if len(encode(result))>BUDGET:raise ValueError('decoded_budget')
    return result
