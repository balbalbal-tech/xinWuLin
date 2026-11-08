#!/usr/bin/env python3
"""Read-only declared relation closure; never a prediction of skill execution."""
import argparse
import collections
import gzip
import hashlib
import json
from pathlib import Path

FORWARD = ('FollowingSkillID', 'NextSkillID', 'SubSkill1ID', 'SubSkill2ID')
FIELDS = ('FormerSkillID',) + FORWARD

def graph(document):
    columns = document['columns']
    if any(columns.count(name) != 1 for name in FIELDS):
        raise ValueError('Unique named relation columns required')
    rows = {}
    for row in document['skills']:
        sid = row['sourceSkillId']
        if type(sid) is not int or sid <= 0 or sid in rows:
            raise ValueError('Unique positive skill IDs required')
        cells = {}
        for cell in row['fields']:
            index = cell['columnIndex']
            if index in cells:
                raise ValueError('Duplicate column index')
            cells[index] = cell['raw']
        edges, unknown = [], []
        for kind in FIELDS:
            raw = cells[columns.index(kind)]
            if raw in ('', '0'):
                continue
            # Strict declaration parser, not native atoi or a runtime binding.
            if not isinstance(raw, str) or not raw.isascii() or not raw.isdecimal():
                unknown.append({'kind': kind, 'raw': raw})
                continue
            target = int(raw)
            if target <= 0 or target > 2147483647:
                unknown.append({'kind': kind, 'raw': raw})
            else:
                edges.append({'kind': kind, 'target': target})
        rows[sid] = {'sourceLine': row['sourceLine'], 'name': row['name'],
                     'edges': edges, 'uninterpreted': unknown}
    return rows

def closure(rows, root, include_former=False):
    queue = collections.deque([root]); paths = {root: []}; present = []; missing = []; unknown = []
    while queue:
        sid = queue.popleft()
        if sid not in rows:
            missing.append({'id': sid, 'path': paths[sid]}); continue
        present.append(sid)
        for cell in rows[sid]['uninterpreted']:
            if include_former or cell['kind'] != 'FormerSkillID':
                unknown.append({'id': sid, **cell})
        for edge in rows[sid]['edges']:
            if not include_former and edge['kind'] == 'FormerSkillID':
                continue
            target = edge['target']
            if target not in paths:
                paths[target] = paths[sid] + [{'from': sid, **edge}]
                queue.append(target)
    # Explicit iterative DFS detects back edges without recursion-limit risk.
    color = {}; cycles = []
    for start in sorted(present):
        if color.get(start): continue
        stack = [(start, 0)]; active = [start]; color[start] = 1
        while stack:
            sid, i = stack[-1]
            edges = [e for e in rows[sid]['edges'] if include_former or e['kind'] != 'FormerSkillID']
            if i == len(edges):
                color[sid] = 2; stack.pop(); active.pop(); continue
            stack[-1] = (sid, i + 1); edge = edges[i]; target = edge['target']
            if target not in rows: continue
            if color.get(target) == 1:
                cycles.append({'nodes': active[active.index(target):] + [target], 'closingKind': edge['kind']})
            elif not color.get(target):
                color[target] = 1; stack.append((target, 0)); active.append(target)
    return {'root': root, 'includeFormer': include_former, 'present': sorted(present),
            'nodes': [{'id': sid, 'sourceLine': rows[sid]['sourceLine'], 'name': rows[sid]['name'], 'path': paths[sid]} for sid in sorted(present)],
            'missing': missing, 'uninterpreted': unknown, 'cycleWitnesses': cycles}

def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('catalog', type=Path)
    parser.add_argument('--root', type=int, action='append', required=True)
    parser.add_argument('--include-former', action='store_true')
    args = parser.parse_args(); data = args.catalog.read_bytes()
    document = json.loads(gzip.decompress(data) if args.catalog.suffix == '.gz' else data)
    rows = graph(document)
    print(json.dumps({'scope': 'declared-resource-relations-not-execution-or-runtime-admission',
        'catalogSha256': hashlib.sha256(data).hexdigest(), 'catalogRows': len(rows),
        'closures': [closure(rows, root, args.include_former) for root in sorted(set(args.root))]}, ensure_ascii=False, indent=2))
if __name__ == '__main__': main()
