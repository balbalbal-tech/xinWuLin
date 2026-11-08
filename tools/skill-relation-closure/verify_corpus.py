"""Independent fixed-point oracle and reproducible NPC-root resource inventory."""
import gzip
import hashlib
import json
from pathlib import Path
from audit import graph, closure

rows = graph(json.load(gzip.open('config/skill-configuration/all-source-skills.v1.json.gz', 'rt')))
for former in [False, True]:
    for root in rows:
        expected = {root}
        while True:
            expanded = expected | {e['target'] for sid in expected if sid in rows
                for e in rows[sid]['edges'] if former or e['kind'] != 'FormerSkillID'}
            if expanded == expected: break
            expected = expanded
        got = closure(rows, root, former)
        assert set(got['present']) | {m['id'] for m in got['missing']} == expected
raw = Path('server-business/Online/CombatTestMap/Resources/npcs.original.txt').read_bytes()
ids = set()
for line in raw.splitlines()[1:]:
    cells = line.split(b'\t')
    if len(cells) != 54: continue
    for i in [25, 28, 31, 34]:
        if cells[i].isdigit() and int(cells[i]) > 0: ids.add(int(cells[i]))
closures = [closure(rows, sid) for sid in sorted(ids)]
print(json.dumps({'oracleComparisons': len(rows)*2, 'npcSha256': hashlib.sha256(raw).hexdigest(),
    'npcSeedPolicy': 'strict positive ASCII decimal raw IDs, no native narrowing or runtime admission',
    'npcRoots': len(ids), 'npcRootsWithForwardRelations': [x for x in closures if len(x['present']) > 1],
    'missingRootIds': [x['root'] for x in closures if not x['present']]}, ensure_ascii=False, indent=2))
