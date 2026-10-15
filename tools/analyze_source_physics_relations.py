#!/usr/bin/env python3
"""Derive serialized reference evidence from source physics metadata, never runtime physics."""
import argparse
import hashlib
import json
from pathlib import Path

ZERO = '0' * 32

def local_id(ref):
    if not isinstance(ref, dict) or ref.get('guid', ZERO) != ZERO:
        return None
    value = ref.get('fileID')
    return value if isinstance(value, int) and not isinstance(value, bool) else None

def analyze(data):
    if data.get('schemaVersion') != 1 or data.get('purpose') != 'serialized metadata only':
        raise ValueError('Expected source physics metadata schema1')
    docs = data['documents']
    def get(fid):
        return docs.get(str(fid), {})
    def fields(fid):
        return get(fid).get('fields', {})
    components = {}
    for key, doc in docs.items():
        go = local_id(doc['fields'].get('m_GameObject'))
        if go is not None and go != 0:
            components.setdefault(go, []).append(int(key))
    for ids in components.values():
        ids.sort()
    rows = []
    for col in data['colliders']:
        go = col['gameObject']
        chain, candidates, issues, visited = [], [], [], set()
        current = go
        reached_root = False
        while current is not None:
            if current in visited:
                issues.append('cycle in serialized parent chain')
                break
            visited.add(current)
            g = get(current)
            if g.get('classID') != 1:
                issues.append('missing or non-GameObject ancestor')
                break
            ids = components.get(current, [])
            ts = [i for i in ids if get(i).get('classID') in (4, 224)]
            if len(ts) != 1:
                issues.append('missing or ambiguous ancestor Transform')
                break
            tid = ts[0]
            for i in (current, tid):
                d = get(i)
                if d.get('stripped'):
                    issues.append('stripped object needs prefab expansion')
                ref = d['fields'].get('m_PrefabInstance')
                if ref is not None and local_id(ref) != 0:
                    issues.append('prefab instance overrides are unresolved')
            bodies = [i for i in ids if get(i).get('classID') in (54, 50)]
            candidates.extend(dict(id=i, gameObject=current, depth=len(chain),
                                   classID=get(i)['classID'], fields=fields(i)) for i in bodies)
            chain.append(dict(gameObject=current, transform=tid,
                              serializedActiveSelf=fields(current).get('m_IsActive'),
                              localPosition=fields(tid).get('m_LocalPosition'),
                              localRotation=fields(tid).get('m_LocalRotation'),
                              localScale=fields(tid).get('m_LocalScale')))
            parent = local_id(fields(tid).get('m_Father'))
            if parent == 0:
                reached_root = True
                break
            if get(parent).get('classID') not in (4, 224):
                issues.append('unresolved or non-Transform parent')
                break
            current = local_id(fields(parent).get('m_GameObject'))
            if current is None:
                issues.append('unresolved parent GameObject reference')
        if not reached_root:
            issues.append('serialized root not established')
        activity = None
        active_values = [entry['serializedActiveSelf'] for entry in chain]
        if reached_root and not issues and all(type(x) is int and x in (0, 1) for x in active_values):
            activity = all(x == 1 for x in active_values)
        else:
            issues.append('serialized hierarchy activity unknown')
        scripts = []
        for i in components.get(go, []):
            if get(i).get('classID') == 114:
                ref = fields(i).get('m_Script')
                scripts.append(dict(component=i, reference=ref,
                                    guid=ref.get('guid') if isinstance(ref, dict) else None,
                                    resolvedType=None, waterTriggerAssociation='unknown'))
        rows.append(dict(collider=col['id'], serializedAncestorChain=chain,
                         serializedHierarchyActive=activity,
                         serializedRigidbodyCandidates=candidates,
                         sameObjectScriptReferences=scripts,
                         runtimeRigidbodyOwner=None, runtimeActive=None,
                         runtimeWaterHeight=None,
                         unknown=sorted(set(issues + ['runtime state and script effects',
                             'engine rigidbody ownership', 'script GUID to type mapping']))))
    return dict(schemaVersion=1, sourceSha256=data['sourceSha256'],
                sourceGitBlob=data['sourceGitBlob'], sourcePath=data['sourcePath'],
                sourceCommit=data['sourceCommit'], runtimeActivation=False,
                completeCollisionWorld=False, purpose='serialized relationship evidence only',
                colliders=rows)

def main():
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument('--input', type=Path, required=True)
    ap.add_argument('--output', type=Path, required=True)
    a = ap.parse_args()
    if a.input.resolve() == a.output.resolve():
        ap.error('Output must not overwrite source metadata')
    raw = a.input.read_bytes()
    result = analyze(json.loads(raw))
    result['inputMetadataSha256'] = hashlib.sha256(raw).hexdigest()
    a.output.write_text(json.dumps(result, ensure_ascii=False, sort_keys=True,
                                  separators=(',', ':'), allow_nan=False) + '\n', encoding='utf-8')

if __name__ == '__main__':
    main()
