"""Offline pinned GS literal cost audit. Never imports or executes Lua/GS."""
import argparse
import hashlib
import json
import math
from pathlib import Path
import re

HELPER_SHA = '1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818'
MANIFEST_SHA = 'be4f1c3bce68addcb45b3d560d80962013ffed6d9f3b50972cc6f3a93ee67f3c'
GS_COMMIT = '5988037fa7f800370581c30c23d3b12a37655a9c'

class Blocked(ValueError):
    pass

def require(condition, reason):
    if not condition:
        raise Blocked(reason)

def reviewed_manifest(manifest):
    # localPath is a relocatable input locator, never source authority.
    def canonical(value):
        if isinstance(value, dict):
            return {k: canonical(v) for k, v in value.items() if k != 'localPath'}
        if isinstance(value, list):
            return [canonical(v) for v in value]
        return value
    content = json.dumps(canonical(manifest), ensure_ascii=True, sort_keys=True, separators=(',', ':')).encode()
    require(hashlib.sha256(content).hexdigest() == MANIFEST_SHA, 'unreviewed manifest identity')

def pinned(root, pin):
    path = (root / pin['localPath']).resolve()
    require(path.is_relative_to(root.resolve()), 'source path escape')
    data = path.read_bytes()
    require(len(data) == pin['bytes'], 'source length')
    require(hashlib.sha256(data).hexdigest() == pin['sha256'], 'source SHA256')
    require(hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest() == pin['gitBlob'], 'source Git blob')
    return data

class LiteralParser:
    # Entire script must be a single known Include plus literal SKILL table.
    # No function bodies, arithmetic, calls, indexing, loops or assignments after it.
    token = re.compile(r'\s+|--[^\r\n]*|"[^"\r\n]*"|[A-Za-z_][A-Za-z_0-9]*|[0-9]+|[{}(),=\-]')
    def __init__(self, source):
        self.tokens = []
        at = 0
        while at < len(source):
            match = self.token.match(source, at)
            require(match is not None, 'unsupported script token')
            value = match.group()
            require(re.match(r'--\[=*\[', value) is None, 'block comments unsupported')
            at = match.end()
            if not value.isspace() and not value.startswith('--'):
                self.tokens.append(value)
        self.index = 0
    def peek(self):
        return self.tokens[self.index] if self.index < len(self.tokens) else None
    def take(self, expected=None):
        value = self.peek()
        require(value is not None and (expected is None or value == expected), 'literal syntax')
        self.index += 1
        return value
    def value(self, depth=0):
        require(depth < 16, 'table nesting')
        token = self.peek()
        if token == '{':
            self.take('{')
            array, named = [], {}
            while self.peek() != '}':
                require(self.peek() is not None, 'unterminated table')
                if self.index + 1 < len(self.tokens) and self.tokens[self.index + 1] == '=':
                    key = self.take()
                    require(re.fullmatch(r'[A-Za-z_][A-Za-z_0-9]*', key) and key not in named, 'duplicate/invalid field')
                    self.take('=')
                    named[key] = self.value(depth + 1)
                else:
                    array.append(self.value(depth + 1))
                if self.peek() != '}':
                    self.take(',')
            self.take('}')
            require(not (array and named), 'mixed literal table')
            return named if named else array
        if token and token.startswith('"'):
            value = self.take()[1:-1]
            require('\\' not in value, 'escaped literal outside include')
            return value
        sign = -1 if token == '-' else 1
        if sign == -1:
            self.take('-')
        number = self.take()
        require(re.fullmatch(r'[0-9]+', number) is not None, 'non-literal value or curve function')
        require(len(number) <= 7, 'numeric bound')
        return sign * int(number)
    def skill(self):
        for token in ('Include', '(', r'"\\script\\skill\\skillfunctions.lua"', ')', 'SKILL', '='):
            self.take(token)
        skill = self.value()
        require(self.peek() is None and isinstance(skill, dict), 'script tail or non-table SKILL')
        return skill

def points_from_script(data):
    skill = LiteralParser(data.decode('gbk')).skill()
    cost = skill.get('SKILL_LEVEL_COST_ATTRIB')
    require(isinstance(cost, list) and len(cost) == 1, 'exactly one cost required')
    require(isinstance(cost[0], list) and len(cost[0]) == 2 and cost[0][0] == 'cost_mana_point', 'MP cost shape')
    points = cost[0][1]
    require(isinstance(points, list) and len(points) >= 2, 'at least two points')
    for point in points:
        require(isinstance(point, list) and len(point) == 2 and all(type(n) is int for n in point), 'implicit Line integer pairs only')
        require(1 <= point[0] <= 1000 and 0 <= point[1] <= 1000000, 'point bounds')
    for left, right in zip(points, points[1:]):
        require(left[0] < right[0] or left == right, 'unordered or unequal duplicate point')
    return points

def level_cost(points, level, maximum):
    require(type(level) is int and type(maximum) is int and 1 <= level <= maximum <= 1000, 'outside MaxLevel')
    # Match pinned Link's lower/upper branches, then first inclusive interval.
    if level < points[0][0]:
        left, right = points[:2]
    elif level > points[-1][0]:
        left, right = points[-2:]
    else:
        intervals = [(a, b) for a, b in zip(points, points[1:]) if a[0] <= level <= b[0]]
        require(bool(intervals), 'no interval')
        left, right = intervals[0]
    x1, y1 = left
    x2, y2 = right
    # Preserve Line's constant short circuit before division, including singleton duplicates.
    value = y2 if y1 == y2 else (y2 - y1) * (level - x1) / (x2 - x1) + y1
    result = math.floor(value)
    require(0 <= result <= 1000000, 'derived cost bounds')
    return result

def audit(manifest_path, root):
    manifest = json.loads(manifest_path.read_text())
    reviewed_manifest(manifest)
    require(manifest['originalGsCommit'] == GS_COMMIT, 'unreviewed GS revision')
    require(manifest['helper']['sha256'] == HELPER_SHA, 'unreviewed helper semantics')
    pinned(root, manifest['helper'])
    table = pinned(root, manifest['table']).splitlines()
    headers = table[0].decode('gbk').split('\t')
    rows = manifest['rows']
    require(len(rows) == 26 and all(r['level'] == 1 for r in rows), 'expected 26 L1 baseline rows')
    require(len({r['sourceSkillId'] for r in rows}) == 26, 'duplicate skill ID')
    report, excluded = [], []
    for row in rows:
        line = table[row['tableLine'] - 1]
        require(hashlib.sha256(line).hexdigest() == row['tableLineSha256'], 'table line identity')
        fields = dict(zip(headers, line.decode('gbk').split('\t')))
        require(int(fields['ID']) == row['sourceSkillId'], 'table skill identity')
        require(fields['LvlSetScript'].replace('\\', '/').lstrip('/') == row['source']['upstreamPath'], 'table script identity')
        source = pinned(root, row['source'])
        if row['cost']['consumerKind'] != 'mp':
            excluded.append({'sourceSkillId': row['sourceSkillId'], 'consumerKind': row['cost']['consumerKind'], 'reason': 'separate table-default resource, not MP curve'})
            continue
        require(row['cost']['sourceKind'] == 'lua-level-cost' and row['cost']['sourceField'] == 'cost_mana_point', 'MP owner mismatch')
        points = points_from_script(source)
        maximum = int(fields['MaxLevel'])
        require(1 <= maximum <= 1000, 'invalid MaxLevel')
        values = [level_cost(points, level, maximum) for level in range(1, maximum + 1)]
        require(values[0] == row['cost']['amount'], 'L1 mismatch')
        report.append({'sourceSkillId': row['sourceSkillId'], 'maxLevel': maximum, 'points': points, 'amountsByLevel': values, 'sourceSha256': row['source']['sha256']})
    require(len(report) == 18 and len(excluded) == 8, 'expected MP/gas separation')
    return {'mode': 'offline static audit; no runtime ability granted', 'originalGsCommit': GS_COMMIT, 'helperSha256': HELPER_SHA, 'tableSha256': manifest['table']['sha256'], 'baselineRows': 26, 'mpL1Matches': len(report), 'mpLevelPairs': sum(len(r['amountsByLevel']) for r in report), 'skills': report, 'excluded': excluded}

if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--manifest', type=Path, required=True)
    parser.add_argument('--sources', type=Path, required=True)
    args = parser.parse_args()
    print(json.dumps(audit(args.manifest, args.sources), ensure_ascii=False, indent=2))
