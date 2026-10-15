#!/usr/bin/env python3
"""Read-only Unity serialized physics inventory; never a runtime collision world.
Requires PyYAML. No layer/activity filter, geometry cooking, prefab expansion,
height clamping, script execution or implicit runtime activation is performed.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import yaml

HEADER = re.compile(r'^--- !u!(\d+) &(-?\d+)( stripped)?\s*$', re.M)
COLLIDERS = {64, 65, 135, 136, 143, 146, 154}

def documents(raw):
    text = raw.decode('utf-8-sig')
    matches = list(HEADER.finditer(text))
    if not matches:
        raise ValueError('No Unity serialized documents; empty inputs are not evidence')
    result = {}
    for index, match in enumerate(matches):
        end = matches[index + 1].start() if index + 1 < len(matches) else len(text)
        value = yaml.safe_load(text[match.end():end])
        if not isinstance(value, dict) or len(value) != 1:
            raise ValueError('Expected one Unity root per document')
        kind, fields = next(iter(value.items()))
        fid = int(match[2])
        if fid in result or not isinstance(fields, dict):
            raise ValueError('Duplicate ID or malformed Unity document')
        result[fid] = dict(classID=int(match[1]), type=kind,
                           stripped=bool(match[3]), fields=fields)
    return result

def file_id(value):
    # A nonzero GUID denotes an external object, never a local fileID alias.
    if not isinstance(value, dict) or value.get('guid', '0' * 32) != '0' * 32:
        return None
    return value.get('fileID')

def export(raw, source_path, source_commit):
    docs = documents(raw)
    by_go = {}
    for fid, doc in docs.items():
        go = file_id(doc['fields'].get('m_GameObject'))
        if go is not None:
            by_go.setdefault(go, []).append(fid)
    transforms = {go: [i for i in ids if docs[i]['classID'] in (4, 224)]
                  for go, ids in by_go.items()}
    records = []
    for fid, doc in sorted(docs.items()):
        if doc['classID'] not in COLLIDERS and not doc['type'].endswith('Collider') and not doc['type'].endswith('Collider2D'):
            continue
        fields = doc['fields']
        go_id = file_id(fields.get('m_GameObject'))
        go = docs.get(go_id)
        gf = go['fields'] if go and go['classID'] == 1 else {}
        chain, bodies, unknown, seen = [], [], [], set()
        cursor = go_id
        while cursor is not None:
            if cursor in seen:
                unknown.append('transform cycle')
                break
            seen.add(cursor)
            ids = by_go.get(cursor, [])
            # Preserve every same/ancestor serialized candidate; do not infer engine ownership.
            bodies.extend(i for i in ids if docs[i]['classID'] in (54, 50))
            ts = transforms.get(cursor, [])
            if len(ts) != 1:
                unknown.append('missing or ambiguous transform')
                break
            tid = ts[0]
            chain.append(tid)
            if docs[tid]['stripped']:
                unknown.append('stripped transform requires prefab resolution')
                break
            parent = file_id(docs[tid]['fields'].get('m_Father'))
            if parent == 0:
                break
            if parent is None or parent not in docs:
                unknown.append('unresolved parent transform')
                break
            cursor = file_id(docs[parent]['fields'].get('m_GameObject'))
            if cursor is None:
                unknown.append('unresolved parent game object')
        if not gf:
            unknown.append('unresolved game object')
        records.append(dict(id=fid, classID=doc['classID'], type=doc['type'],
            gameObject=go_id, serializedLayer=gf.get('m_Layer'),
            serializedTag=gf.get('m_TagString'), serializedActiveSelf=gf.get('m_IsActive'),
            serializedStaticEditorFlags=gf.get('m_StaticEditorFlags'),
            serializedEnabled=fields.get('m_Enabled'), serializedIsTrigger=fields.get('m_IsTrigger'),
            serializedFields=fields, transformChain=chain,
            serializedRigidbodyCandidates=bodies,
            sameObjectScripts=[i for i in by_go.get(go_id, []) if docs[i]['classID'] == 114],
            unknown=sorted(set(unknown + ['runtime layer/activity/trigger state',
                'effective engine shape and cooked geometry', 'runtime rigidbody ownership',
                'script type resolution and trigger behavior', 'runtime water height']))))
    return dict(schemaVersion=1, sourceCommit=source_commit, sourcePath=source_path,
        sourceSha256=hashlib.sha256(raw).hexdigest(),
        sourceGitBlob=hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest(),
        purpose='serialized metadata only', runtimeActivation=False, completeCollisionWorld=False,
        layerFilter=None, activityFilter=None,
        unknown=['external prefab references are not expanded',
                 'external mesh/material/script GUIDs are not resolved',
                 'runtime additions, removals and overrides are not evaluated'],
        colliders=records,
        # Full raw documents preserve collider kinds not known to this version, script
        # reference edges, materials, terrain references, tags and serialized transforms.
        documents={str(i): d for i, d in sorted(docs.items())})

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--input', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--source-path', required=True)
    parser.add_argument('--source-commit', required=True)
    args = parser.parse_args()
    if args.input.resolve() == args.output.resolve():
        parser.error('Output must not overwrite source input')
    raw = args.input.read_bytes()
    data = export(raw, args.source_path, args.source_commit)
    args.output.write_text(json.dumps(data, ensure_ascii=False, sort_keys=True,
                                      separators=(',', ':'), allow_nan=False) + '\n', encoding='utf-8')

if __name__ == '__main__':
    main()
