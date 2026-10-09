#!/usr/bin/env python3
"""Read-only bounded GS36 source, original-resource and historical-proof verifier.

No candidate fallback, Git writes, native processes, builds, network or caches.
The checkout is caller-supplied and every required file is explicit.
"""
import argparse
import hashlib
import json
from pathlib import Path

MAX_RECORDS = 5000
MAX_FILE = 64 * 1024 * 1024
MAX_TOTAL = 384 * 1024 * 1024

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, required=True)
    args = parser.parse_args()
    root = args.root.resolve()
    prefix = 'docs/JiayeSecondLesson/'
    seen = {}
    checks = 0
    total = 0
    def require(value, name):
        nonlocal checks
        if not value:
            raise ValueError(name)
        checks += 1
    def safe(rel):
        p = Path(rel)
        require(isinstance(rel, str) and not p.is_absolute() and '..' not in p.parts, 'unsafe_relative_path')
        q = root / p
        require(q.resolve().is_relative_to(root), 'path_escapes_checkout')
        require(all(not (root / Path(*p.parts[:i])).is_symlink() for i in range(1, len(p.parts)+1)), 'symlink_dependency')
        require(q.is_file() and q.stat().st_size <= MAX_FILE, 'missing_or_unbounded_file:' + rel)
        return q
    def read_json(rel):
        q = safe(rel)
        require(q.stat().st_size <= 10 * 1024 * 1024, 'unbounded_manifest')
        return json.loads(q.read_text())
    def verify(row):
        nonlocal total
        rel = row['path']
        require(len(seen) < MAX_RECORDS or rel in seen, 'too_many_files')
        if rel in seen:
            require(seen[rel] == row['sha256'], 'conflicting_binding:' + rel)
            return
        data = safe(rel).read_bytes()
        require(len(data) == row['bytes'], 'size_mismatch:' + rel)
        require(hashlib.sha256(data).hexdigest() == row['sha256'], 'sha256_mismatch:' + rel)
        if 'gitBlobSha1' in row:
            require(hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest() == row['gitBlobSha1'], 'git_blob_mismatch:' + rel)
        total += len(data)
        require(total <= MAX_TOTAL, 'unbounded_total_bytes')
        seen[rel] = row['sha256']
    files = read_json(prefix + 'FILES.json')
    require(files['schema'] == 'gs36-flat-public-files-v1', 'files_schema')
    require(len(files['files']) <= MAX_RECORDS, 'file_manifest_bound')
    for row in files['files']:
        verify(row)
    inputs = read_json(prefix + 'INPUTS.json')
    require(len(inputs['files']) == inputs['fileCount'] == 2342, 'bounded_input_count')
    for row in inputs['files']:
        verify(row)
    binding = read_json(prefix + 'server-evidence/source-bindings.json')
    require(binding['historicalInputCount'] == 820 and len(binding['inputs']) == 819, 'server_input_projection')
    for row in binding['inputs']:
        verify(row)
    pdb = read_json(prefix + 'CLIENT_PDB_SOURCE_BINDING.json')
    require(pdb['historicalPhysicalDocuments'] == 279 and len(pdb['documents']) == 276 and pdb['omittedGeneratedPhysicalDocuments'] == 3, 'pdb_projection_counts')
    for row in pdb['documents']:
        require(row['matches'] and row['pdbChecksum'] == row['currentChecksum'], 'pdb_source_mismatch')
        verify({'path':row['path'],'bytes':row['bytes'],'sha256':row['currentChecksum']})
    server = read_json(prefix + 'SERVER_VALIDATION.json')
    for row in server['evidence']:
        verify(row)
    index = read_json(prefix + 'server-evidence/PER_RUN_EXECUTION_INDEX.json')
    require(len(index['runs']) == 17 and index['sourceBindingCount'] == 820, 'historical_server_run_count')
    for run in index['runs']:
        execution = read_json(run['execution'])
        data = safe(run['result']).read_bytes()
        require(execution['phase'] == 'after-execution' and execution['exitCode'] == 0, 'historical_run_failed')
        require(execution['canonicalHostSha256'] == server['hostSha256'], 'historical_host_binding')
        require(execution['testHostSha256'] in [None, server['hostSha256']], 'historical_copied_host_binding')
        require(execution['before'] == execution['after'] and execution['unchangedDuringRun'], 'historical_run_changed')
        require(execution['native']['historicalBeforeAfterHashEqualityVerified'] and not execution['native']['hashAndInstanceValuesPublished'], 'native_alias_projection')
        require(execution['result']['sha256'] == hashlib.sha256(data).hexdigest() and execution['result']['bytes'] == len(data), 'historical_result_binding')
    source = read_json(prefix + 'SOURCE_MANIFEST.json')
    for row in source['scripts']:
        verify(row)
    inherited = read_json('docs/active-skill/gs35-source/source-manifest.json')
    require(len(inherited) == 11, 'inherited_original_manifest_count')
    for row in inherited:
        verify({'path':'docs/active-skill/gs35-source/original/'+row['path'],'bytes':row['bytes'],'sha256':row['sha256'],'gitBlobSha1':row['git_blob']})
    original = read_json('client/SkillVisual/JiayeSource/provenance.json')
    for row in original['original']:
        verify({'path':'client/SkillVisual/JiayeSource/'+row['packagedPath'],'bytes':row['bytes'],'sha256':row['sha256'],'gitBlobSha1':row['gitBlob']})
    execution_inputs = read_json(prefix + 'CLIENT_PUBLIC_EXECUTION_BINDING.json')
    require(execution_inputs['historicalFullInputCount'] == 5063 and len(execution_inputs['inputs']) == 1611, 'client_execution_projection_count')
    require(execution_inputs['publicBeforeAfterIdentical'] and execution_inputs['historicalAll5063InputsIdentical'], 'client_historical_input_equality')
    for row in execution_inputs['inputs']:
        require(row['beforeSha256'] == row['afterSha256'], 'client_execution_source_changed')
        verify({'path':row['path'],'bytes':row['bytes'],'sha256':row['beforeSha256']})
    client = read_json(prefix + 'CLIENT_VALIDATION.json')
    require(client['boundFinalRepeat']['inputCount'] == 5063 and client['boundFinalRepeat']['allInputsIdentical'], 'historical_client_binding')
    require(not client['delivery']['audioAudibleOutputVerified'] and not client['visualPolicy']['nativeUnityParityClaimed'], 'scope_limits')
    prep = read_json(prefix + 'PUBLIC_PREPARATION.json')
    require(not prep['published'] and prep['publicationBlockedPendingExactApproval'], 'publication_status')
    print(json.dumps({'passed':True,'checks':checks,'uniqueFiles':len(seen),'bytes':total,'portableInputFiles':2342,
                      'historicalServerRuns':17,'historicalClientInputCount':5063,'publicAuthoredPdbDocuments':276,
                      'programsLaunched':False,'networkUsed':False,'gitWrites':False,'executionEvidenceReplayed':False,
                      'scope':'Read-only bounded checkout/source/proof integrity. Historical runtime evidence is not rerun.'}))

if __name__ == '__main__':
    main()
