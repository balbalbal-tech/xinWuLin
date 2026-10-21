#!/usr/bin/env python3
"""Read-only complete field diff. Private values never enter public summary."""
import collections, hashlib, json, pathlib, sys
if len(sys.argv) != 3:
    raise SystemExit('usage: inspect-projections.py FRESH_OUTPUT REPORT_DIRECTORY')
source, output = map(pathlib.Path, sys.argv[1:])
output.mkdir(parents=True, exist_ok=False)
names = ('before-stop', 'after-stop', 'durable-stop', 'after-load')
raw = {n: (source / ('cold-' + n + '.private.json')).read_bytes() for n in names}
values = {n: json.loads(b) for n, b in raw.items()}
def escape(part):
    return str(part).replace('~', '~0').replace('/', '~1')
def diffs(a, b, path=()):
    if type(a) is not type(b):
        yield {'path': list(path), 'kind': 'type', 'before': a, 'after': b}
    elif isinstance(a, dict):
        for key in sorted(a.keys() | b.keys()):
            if key not in a:
                yield {'path': [*path, key], 'kind': 'added', 'after': b[key]}
            elif key not in b:
                yield {'path': [*path, key], 'kind': 'removed', 'before': a[key]}
            else:
                yield from diffs(a[key], b[key], (*path, key))
    elif isinstance(a, list):
        for i in range(max(len(a),len(b))):
            if i >= len(a):
                yield {'path': [*path, i], 'kind': 'added', 'after': b[i]}
            elif i >= len(b):
                yield {'path': [*path, i], 'kind': 'removed', 'before': a[i]}
            else:
                yield from diffs(a[i], b[i], (*path, i))
    elif a != b:
        yield {'path': list(path), 'kind': 'value', 'before': a, 'after': b}
def safe_path(path):
    # Do not disclose the key under Accounts (synthetic login) in the summary.
    p = list(path)
    if len(p)>1 and p[0]=='Accounts': p[1] = '[account]'
    return '/' + '/'.join(map(escape,p))
summary = {'scope':'New diagnostic only. No differences classified as valid by this tool.',
           'inputSha256':{n:hashlib.sha256(b).hexdigest() for n,b in raw.items()},
           'comparisons':[]}
for before,after in [('before-stop','after-stop'),('after-stop','durable-stop'),('durable-stop','after-load'),('before-stop','after-load')]:
    records = list(diffs(values[before], values[after]))
    name=before+'--'+after
    (output/(name+'.private.json')).write_text(json.dumps(records,indent=2,ensure_ascii=False)+'\n')
    summary['comparisons'].append({'before':before,'after':after,'completeStructuralEqual':not records,
       'rawBytesEqual':raw[before]==raw[after], 'differenceCount':len(records),
       'topLevelDifferenceCounts':dict(collections.Counter(str(x['path'][0]) if x['path'] else '/' for x in records)),
       'differences':[{'path':safe_path(x['path']),'kind':x['kind']} for x in records]})
(output/'projection-diff-summary.json').write_text(json.dumps(summary,indent=2,ensure_ascii=False)+'\n')
print(json.dumps(summary,indent=2,ensure_ascii=False))
