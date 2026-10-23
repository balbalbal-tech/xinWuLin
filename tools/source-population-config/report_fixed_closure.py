"""Read-only configuration-gap report. Never substitutes for production Startup.Load or activates a map."""
from pathlib import Path
import argparse,hashlib,json,re,struct

def unique(pairs):
    result={}
    for key,value in pairs:
        if key in result:raise ValueError('duplicate JSON key: '+key)
        result[key]=value
    return result

def read(path,budget):
    if not 0<path.stat().st_size<=budget:raise ValueError('file budget: '+str(path))
    data=path.read_bytes()
    if not 0<len(data)<=budget:raise ValueError('file budget: '+str(path))
    return data,json.loads(data,object_pairs_hook=unique)

def maps_from(manifest_path):
    raw,manifest=read(manifest_path,1024*1024)
    if manifest.get('format')!='NEW-source-population-text-shards-v1':raise ValueError('unsupported catalog format; no guessed fragment reconstruction')
    root=manifest_path.resolve().parent;seen=set();maps=[];total=0
    for shard in manifest['mapShards']:
        name=shard['path']
        if not re.fullmatch(r'maps-[0-9]{3}\.json',name):raise ValueError('shard path')
        p=root/name
        if p.is_symlink() or p.resolve().parent!=root:raise ValueError('shard escape')
        data,rows=read(p,128*1024);total+=len(data)
        if total>64*1024*1024 or len(data)!=shard['bytes'] or hashlib.sha256(data).hexdigest()!=shard['sha256']:raise ValueError('shard hash/budget')
        if not isinstance(rows,list):raise ValueError('map array')
        for row in rows:
            mid=row['gsMapId']
            if type(mid) is not int or mid in seen:raise ValueError('duplicate/bad map')
            seen.add(mid);maps.append(row)
    if len(maps)>10000:raise ValueError('map budget')
    return hashlib.sha256(raw).hexdigest(),manifest,maps

def verify_record(record):
    key=bytes.fromhex(record['templateKeyHex']);name=bytes.fromhex(record['nameHex']);script=bytes.fromhex(record['scriptHex'])+b'\0'
    if len(key)>31 or len(name)>31 or len(script)>65535:raise ValueError('record bounds')
    raw=key.ljust(32,b'\0')+name.ljust(32,b'\0')+struct.pack('<iiHHHH',record['x'],record['y'],record['raw72'],record['raw74'],record['raw76'],len(script))+script
    if hashlib.sha256(raw).hexdigest()!=record['recordSha256']:raise ValueError('record reconstruction hash')

def resolve_limits(value):
    defaults={'maximumDynamicAttempts':400,'maximumFixedRecords':20,'maximumAnchors':200,'poolAdmissionBudgetBytes':536870912}
    if value is None:return defaults
    if not isinstance(value,dict):raise ValueError('population limits object required')
    if set(value)!=set(defaults):raise ValueError('population limits required_fields or unknown fields')
    limits=value.copy()
    for key,maximum in [('maximumDynamicAttempts',10000),('maximumFixedRecords',10000),('maximumAnchors',100000),('poolAdmissionBudgetBytes',536870912)]:
        value=limits.get(key)
        if type(value) is not int or value<0 or value>maximum:raise ValueError('population limits field: '+key)
    if limits['poolAdmissionBudgetBytes']==0:raise ValueError('pool budget zero')
    return limits

def report(manifest_path,selected=None,launch_path=None):
    digest,manifest,maps=maps_from(manifest_path);launch=None
    if launch_path is not None:_,launch=read(launch_path,65536)
    if launch is not None and not isinstance(launch,dict):raise ValueError('launch object required')
    limits=resolve_limits(None if launch is None else launch.get('populationLimits'))
    results=[]
    for item in maps:
        mid=item['gsMapId']
        if selected and mid not in selected:continue
        source=item['sourceEntry'];records=[x['record'] for x in item['fixedRecords']]
        for record in records:verify_record(record)
        binding=item.get('runtimeBinding');kinds={};blockers=[]
        for record in records:
            rows=record.get('sourceTemplateRows',[])
            if len(rows)!=1:continue
            kind=rows[0]['cells'][1];kinds[kind]=kinds.get(kind,0)+1
        if len(records)<source.get('fixedRecordsDecoded',0):blockers.append('fixed_records_not_all_recovered')
        if source.get('regionFilesUnresolved',0):blockers.append('source_regions_unresolved')
        if not binding:blockers.append('runtime_map_binding_missing')
        elif binding.get('projectionState')!='ApprovedNewPolicy':blockers.append('projection_unknown')
        if len(records)>limits['maximumFixedRecords']:blockers.append('fixed_population_capacity_exceeded')
        fixed=(launch or {}).get('fixedPopulation')
        if not launch:blockers.append('launch_configuration_missing')
        if not fixed:blockers.extend(['fixed_visual_catalog_and_evidence_not_supplied','explicit_initialization_policy_missing'])
        else:
            # Presence is not a proof: production loader must verify source identity, full pin and closure.
            for key in ['visualCatalogPath','visualEvidencePath','visualEvidenceSha256','expectedPlanSha256']:
                if not fixed.get(key):blockers.append('fixed_configuration_missing:'+key)
            if not fixed.get('initialization'):blockers.append('explicit_initialization_policy_missing')
            if fixed.get('maximumRecords',-1)<len(records):blockers.append('fixed_maximum_records_exceeded')
        blockers.extend(['source_inventory_and_region_bytes_require_production_revalidation','navigation_requires_verified_bytes_and_point_admission','visual_resource_mapping_requires_production_validation'])
        results.append({'gsMapId':mid,'sourceStem':source['stem'],'importedFixedRecords':len(records),'historicallyDeclaredDecodedRecords':source.get('fixedRecordsDecoded',0),'reconstructedRecordHashesMatched':len(records),'distinctTemplateKeys':len({r['templateKey'] for r in records}),'sourceKinds':kinds,'sourceDynamicSortRecords':source.get('dynamicSortRecords',0),'sourceRegionFilesMissing':source.get('regionFilesMissing',0),'sourceRegionFilesUnresolved':source.get('regionFilesUnresolved',0),'runtimeBinding':binding,'fixedCapacity':limits['maximumFixedRecords'],'fixedOnlyModeRequired':source.get('dynamicSortRecords',0)==0,'confirmedProductionReady':0,'runtimeReadyNotComputed':True,'blockers':blockers})
    if selected and {r['gsMapId'] for r in results}!=set(selected):raise ValueError('requested map missing')
    return {'schema':'NEW-fixed-configuration-gap-report-v1','catalogManifestSha256':digest,'scope':'read-only static inputs; not Startup.Load, native allocation or game verification','confirmedProductionReady':0,'runtimeReadyNotComputed':True,'poolAdmissionNotComputed':True,'maps':results}
if __name__=='__main__':
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--catalog',type=Path,required=True);p.add_argument('--map-id',type=int,action='append');p.add_argument('--launch',type=Path);p.add_argument('--output',type=Path,required=True);a=p.parse_args();result=report(a.catalog,a.map_id,a.launch)
    with a.output.open('x',encoding='utf-8') as f:json.dump(result,f,ensure_ascii=False,indent=2);f.write('\n')
    print('Static closure report written; no runtime-ready claim and no game started.')
