#!/usr/bin/env python3
"""Bounded read-only import of explicitly unlinked source records."""
import gzip, hashlib, io, json, pathlib, sys
sys.path.insert(0,str(pathlib.Path(__file__).resolve().parents[1]/'source-monster-authoring'))
from verify_configuration import import_configuration, load, unique

def verify(root, file, receipt):
    root=pathlib.Path(root); file=pathlib.Path(file); receipt=json.loads(pathlib.Path(receipt).read_text())
    import_configuration(root)
    if file.is_symlink() or not file.is_file() or file.stat().st_size > 32*1024*1024:raise ValueError('encoded_budget_or_type')
    data=file.read_bytes()
    if len(data)!=receipt['encodedBytes'] or hashlib.sha256(data).hexdigest()!=receipt['encodedSha256']:raise ValueError('encoded_pin')
    if not 0<receipt['decodedBytes']<=32*1024*1024:raise ValueError('decoded_budget')
    with gzip.GzipFile(fileobj=io.BytesIO(data)) as stream: raw=stream.read(receipt['decodedBytes']+1)
    if len(raw)!=receipt['decodedBytes'] or hashlib.sha256(raw).hexdigest()!=receipt['decodedSha256']:raise ValueError('decoded_pin')
    doc=json.loads(raw,object_pairs_hook=unique)
    if doc['schemaVersion']!=1 or doc['kind']!='NEW-source-monster-unlinked-components' or doc['runtimeEnabledMaps']!=0:raise ValueError('schema_or_activation')
    coverage=load(root/'coverage.json.gz');blocked={m['sourceGsMapId'] for m in coverage['maps'] if m['status']=='BLOCKED_STRICT_SOURCE_PARSE'}
    if {m['sourceGsMapId'] for m in doc['maps']}!=blocked:raise ValueError('blocked_map_set')
    template_keys={r['templateKey'] for p in root.glob('templates-*.json.gz') for r in load(p)['templates']}
    origins=set();dyn=pts=fixed=0
    for m in doc['maps']:
        if m['sourceMapKey']!=doc['sourceRevisionSha1']+':'+str(m['sourceGsMapId']) or m['runtimeEnabled'] or m['status']!='UNLINKED_SOURCE_RECORDS':raise ValueError('map_identity_or_activation')
        for row in m['dynamicRecords']+m['fixedRecords']:
            if row['runtimeEnabled'] or row['status']!='UNLINKED_SOURCE_RECORDS':raise ValueError('record_activation')
            if any(k not in template_keys for k in row['template']['candidateTemplateKeys']):raise ValueError('template_reference')
            origin=f"gs:{m['sourceGsMapId']}:{hashlib.sha256(row['sourceVirtualPath'].encode('gbk')).hexdigest()}:{row['sourceSha256']}:{row['fileOffset']}:{row['index']}"
            if row['originKey']!=origin or origin in origins:raise ValueError('origin_key')
            origins.add(origin)
        for row in m['dynamicRecords']:
            dyn+=1
            for point in row['nativeCandidateAnchors']:
                if type(point['x'])is not int or type(point['y'])is not int:raise ValueError('native_point')
                pts+=1
        for row in m['fixedRecords']:
            fixed+=1
            if type(row['nativeX'])is not int or type(row['nativeY'])is not int:raise ValueError('fixed_point')
    if (dyn,pts,fixed)!=(doc['dynamicRecords'],doc['nativeCandidateAnchors'],doc['fixedRecords']):raise ValueError('count_integrity')
    return dict(valid=True,unlinkedMaps=len(blocked),dynamicRecords=dyn,nativeCandidateAnchors=pts,fixedRecords=fixed,runtimeEnabledMaps=0)
if __name__=='__main__':
    if len(sys.argv)!=4:raise SystemExit('usage: base-gzip-config unlinked.gz receipt.json')
    print(json.dumps(verify(*sys.argv[1:]),indent=2))
