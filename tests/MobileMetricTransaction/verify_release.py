#!/usr/bin/env python3
"""Portable source and final-record verification, without SDK/engine execution."""
import argparse,hashlib,json,sys
from pathlib import Path,PurePosixPath
DOC='docs/mobile-metric-one-path-20261014'
BUNDLE_SHA256='578e4d79eff34f9068c9aa4596a3dfd3e713cf1bb8356f379a1c100ba9c360a4'
def require(ok,msg):
    if not ok:raise ValueError(msg)
def safe(root,path):
    require(isinstance(path,str) and path and '\\' not in path,'invalid path')
    p=PurePosixPath(path);require(not p.is_absolute() and '..' not in p.parts,'unsafe path')
    q=(root/path).resolve();require(q.is_relative_to(root.resolve()),'path escapes root');return q
def sha(b):return hashlib.sha256(b).hexdigest()
def check(root,row):
    b=safe(root,row['path']).read_bytes();require(len(b)==row['bytes'] and sha(b)==row['sha256'],'identity mismatch: '+row['path'])
    if 'gitBlobSha1' in row:require(hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()==row['gitBlobSha1'],'Git identity mismatch')
def bundle(root):
    b=safe(root,DOC+'/VALIDATION_BUNDLE.json').read_bytes();require(sha(b)==BUNDLE_SHA256,'bundle identity mismatch');return json.loads(b)
def verify(root,evidence=None):
    root=Path(root).resolve();d=bundle(root)
    require(len(d['sourceFiles'])==86 and sum(f['delta'] for f in d['sourceFiles'])==59,'source delta count')
    require(len(d['requiredRepositoryInputs'])==1075,'required input count')
    pins={f['path']:f for f in d['requiredRepositoryInputs']}
    require(len(pins)==1075,'duplicate input path')
    for f in list(pins.values())+d['sourceFiles']:check(root,f)
    for name,expected_count,expected_compile in [('coreEvaluatedBindings',102,806),('godotEvaluatedBindings',6,1382)]:
        rows=d[name];require(len(rows)==expected_count and len({(r['project'],r['configuration']) for r in rows})==expected_count,'evaluation keys')
        require(sum(len(r['compile']) for r in rows)==expected_compile,'Compile occurrence count')
        for r in rows:
            require(r['project'] in pins,'unbound project')
            for f in r['compile']:require(pins[f['path']]['sha256']==f['sha256'],'evaluated source mismatch')
            for ref in r['project_references']:require(any(x['project']==ref and x['configuration']==r['configuration'] for x in rows),'project graph gap')
    require(d['finalValidation']['status']=='PASS' and len(d['finalValidation']['builds'])==38,'final validation')
    require(d['godotDurableProof']['checks']==20 and d['godotDurableProof']['visual_acceptance'] is False,'Godot scope')
    for c in ['Debug','Release']:
        r=d['selectedResults']['final-MobileMetricTransaction-'+c+'/RESULT.json']
        require(r['status']=='PASS' and r['assertions']==66572 and len(r['groups'])==11,'metric final result')
    raw_count=None
    if evidence:
        evidence=Path(evidence).resolve();files=d['safeRawEvidenceIndex']['files']
        for f in files:check(evidence,f)
        raw_count=len(files)
    return {'status':'PASS_STATIC_PACKAGE_IDENTITIES','sourcePins':86,'sourceDelta':59,'requiredRepositoryInputs':1075,'coreEvaluations':102,'coreUserCompileOccurrences':806,'godotEvaluations':6,'godotUserCompileOccurrences':1382,'optionalRawRecordsVerified':raw_count,'sdkOrEngineExecuted':False}
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--repo-root',type=Path,default=Path(__file__).resolve().parents[2]);p.add_argument('--evidence-root',type=Path);a=p.parse_args()
    try:print(json.dumps(verify(a.repo_root,a.evidence_root),indent=2))
    except (OSError,KeyError,ValueError) as e:sys.exit('Verification failed: '+str(e))
