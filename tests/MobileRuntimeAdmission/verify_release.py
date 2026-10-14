#!/usr/bin/env python3
"""Verify immutable source/evaluation evidence. No SDK, network or GS execution."""
import argparse, hashlib, json, sys, zipfile
from pathlib import Path, PurePosixPath

DOC = 'docs/mobile-runtime-admission-20261014'
BUNDLE_SHA256 = '6680c1d8a24d82d2fc9b39280128fcc482da1c5483678321215e0d6bb9e965ed'
RECOVERY_REFERENCE_SHA256 = '2e8c2a5e06afee976ab0ba2a046f47258528ef47bb9017d4561aeabc62a5efc2'
def require(condition, message):
    if not condition: raise ValueError(message)
def sha(data): return hashlib.sha256(data).hexdigest()
def safe(root, path):
    p=PurePosixPath(path)
    require(isinstance(path,str) and path and not p.is_absolute() and '..' not in p.parts and '\\' not in path, 'unsafe repository path')
    q=(root/path).resolve()
    require(q.is_relative_to(root.resolve()), 'path escapes repository')
    return q
def identity(data, row):
    require(len(data)==row['bytes'] and sha(data)==row['sha256'], 'input identity mismatch: '+row['path'])
    if 'gitBlobSha1' in row:
        actual=hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()
        require(actual==row['gitBlobSha1'], 'Git object mismatch: '+row['path'])
def load_bundle(repo):
    raw=safe(repo,DOC+'/INPUTS_AND_RESULTS.json').read_bytes()
    require(sha(raw)==BUNDLE_SHA256, 'consolidated evidence hash mismatch')
    return json.loads(raw)
def normalize_raw(raw, expected):
    project=expected['project']; full=raw['Properties']['MSBuildProjectFullPath']
    require(full.endswith('/'+project), 'raw project identity mismatch')
    prefix=full[:-len(project)]
    def rel(value):
        require(value.startswith(prefix), 'raw item outside tested repository')
        return value[len(prefix):]
    return {'project':rel(full),'target':rel(raw['Properties']['TargetPath']),
            'compile':[rel(x['FullPath']) for x in raw['Items']['Compile']],
            'project_references':[rel(x['FullPath']) for x in raw['Items']['ProjectReference']]}
def verify_archive(repo,bundle,archive):
    ref_bytes=safe(repo,DOC+'/RECOVERY_REFERENCE.json').read_bytes()
    require(sha(ref_bytes)==RECOVERY_REFERENCE_SHA256,'recovery reference identity mismatch')
    ref=json.loads(ref_bytes)
    require(ref['originalManifestSha256']==bundle['originalPublicationManifestSha256'],'archive/bundle original manifest mismatch')
    data=archive.read_bytes()
    require(len(data)==ref['archiveBytes'] and sha(data)==ref['archiveSha256'],'recovery archive identity mismatch')
    with zipfile.ZipFile(archive) as z:
        require(len(z.namelist())==159 and len(set(z.namelist()))==159 and z.testzip() is None,'archive entries/CRC mismatch')
        manifest=z.read(ref['originalManifestEntry'])
        require(sha(manifest)==ref['originalManifestSha256'],'original manifest mismatch')
        old=json.loads(manifest)
        require(old['files']==ref['originalFiles'],'original inventory mismatch')
        for row in old['files']: identity(z.read('repo/'+row['path']),row)
        def original(name): return json.loads(z.read('repo/'+DOC+'/'+name))
        for key,name in [('evaluatedCompileBindings','EVALUATED_COMPILE_BINDINGS.json'),('actualOutputDlls','ACTUAL_OUTPUT_DLLS.json'),('validation','VALIDATION.json'),('frozenCandidateVerification','FROZEN_CANDIDATE_VERIFICATION.json')]:
            require(bundle[key]==original(name),'consolidation differs: '+key)
        require([{k:f[k] for k in ('path','sha256','bytes')} for f in bundle['effectiveInputs']]==original('EFFECTIVE_INPUTS.json'),'effective inputs differ')
        require(bundle['originalFinalReport']==z.read('repo/'+DOC+'/REPORT.md').decode(),'final report differs')
        for row in bundle['raw72EquivalenceAudit']['evaluations_proof']:
            raw=z.read('repo/'+row['raw_file']); require(sha(raw)==row['raw_sha256'],'raw evaluation hash mismatch')
            e=next(x for x in bundle['evaluatedCompileBindings'] if x['project']==row['project'] and x['configuration']==row['configuration'])
            normalized=normalize_raw(json.loads(raw),e)
            require(normalized=={'project':e['project'],'target':e['target'],'compile':[x['path'] for x in e['compile']],'project_references':e['project_references']},'raw evaluation semantic mismatch')
        for row in bundle['validation']['builds']:
            raw=z.read('repo/'+DOC+'/logs/'+row['log'])
            require(sha(raw)==row['sha256'] and b'0 Warning(s)' in raw and b'0 Error(s)' in raw,'final build log mismatch')
    return 155
def verify(repo, archive=None):
    repo=Path(repo).resolve(); bundle=load_bundle(repo)
    effective={x['path']:x for x in bundle['effectiveInputs']}
    require(len(effective)==749 and len(bundle['effectiveInputs'])==749,'effective input count')
    evaluations=bundle['evaluatedCompileBindings']
    require(len(evaluations)==72 and len({(x['project'],x['configuration']) for x in evaluations})==72,'evaluation count/duplicates')
    paths=set(); source=set(); count=0
    for e in evaluations:
        paths.add(e['project'])
        require(e['configuration'] in ('Debug','Release'),'unexpected configuration')
        for f in e['compile']:
            count+=1; source.add(f['path']);paths.add(f['path'])
            require(f['sha256']==effective[f['path']]['sha256'],'evaluated input differs from effective input')
        for ref in e['project_references']:
            require(any(x['project']==ref and x['configuration']==e['configuration'] for x in evaluations),'incomplete evaluated graph')
    require(count==698 and len(source)==347 and len(paths)==383,'evaluated input totals mismatch')
    rows=bundle['requiredRepositoryInputs']
    require(len(rows)==396 and len({f['path'] for f in rows})==396 and paths<={f['path'] for f in rows},'required closure mismatch')
    for row in rows: identity(safe(repo,row['path']).read_bytes(),row)
    require(len(bundle['frozenSourceFiles'])==16,'source freeze count')
    for row in bundle['frozenSourceFiles']: identity(safe(repo,row['path']).read_bytes(),row)
    validation=bundle['validation'];require(validation['status']=='PASS' and len(validation['builds'])==8,'final validation state')
    for c in validation['configurations']:
        require(c['status']=='PASS' and c['assertions']==87182 and len(c['groups'])==10,'admission result mismatch')
        require((c['static_host_checks'],c['static_cli_checks'],c['source_sampler_cases'],c['source_sampler_extra'])==(37,104,24,18),'regression totals mismatch')
    archived=verify_archive(repo,bundle,Path(archive)) if archive else None
    return {'status':'PASS_STATIC_IDENTITY_ONLY','requiredRepositoryInputs':396,'frozenSourceFiles':16,'effectiveInputProvenance':749,'evaluatedConfigurations':72,'userCompileOccurrences':698,'uniqueUserCompilePaths':347,'archiveOriginalFilesVerified':archived,'sdkExecuted':False}
def main():
    p=argparse.ArgumentParser();p.add_argument('--repo-root',type=Path,default=Path(__file__).resolve().parents[2]);p.add_argument('--recovery-zip',type=Path)
    a=p.parse_args();print(json.dumps(verify(a.repo_root,a.recovery_zip),indent=2))
if __name__=='__main__':
    try: main()
    except (OSError,ValueError,KeyError,zipfile.BadZipFile,StopIteration) as e: sys.exit('Verification failed: '+str(e))
