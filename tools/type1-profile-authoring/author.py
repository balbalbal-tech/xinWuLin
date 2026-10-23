"""Offline pinned six-source L1 literal authoring. Never executes Lua or deploys."""
import argparse
import hashlib
import json
import os
from pathlib import Path
import re
import tempfile

LOCK_SHA = '2c07566b8e0e73465f987a8bbaf03439c4af3ed6aa24baa1a3b21d70f72e27a8'
IDS = (35, 36, 38, 39, 41, 46)
CATEGORIES = ('SKILL_LEVEL_BASE_ATTRIB', 'SKILL_LEVEL_COST_ATTRIB', 'SKILL_LEVEL_MISSLE_ATTRIB',
              'SKILL_MAGIC_DAMAGE_ATTRIB', 'SKILL_MAGIC_STATE_ATTRIB', 'SKILL_MAGIC_IMME_ATTRIB')
FACTORS = tuple('damage_factor_' + k for k in 'abcdefmxyz') + tuple('probability_factor_' + k for k in 'abcdx')
DEFAULTS = (0,) * 13 + (100, 100)
MAX_FILE, MAX_TOTAL, MAX_TOKENS, MAX_NODES, MAX_DEPTH = 1048576, 2097152, 20000, 10000, 16
COMPANION = 'damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100'


def require(ok, reason):
    if not ok:
        raise ValueError(reason)


def sha(b):
    return hashlib.sha256(b).hexdigest()


def strict_json(b):
    def pairs(items):
        d = {}
        for k, v in items:
            require(k not in d, 'duplicate_json_field')
            d[k] = v
        return d
    return json.loads(b, object_pairs_hook=pairs, parse_constant=lambda _: (_ for _ in ()).throw(ValueError('json_nonfinite')))


def regular_bytes(path, limit=MAX_FILE):
    # Refuse every symlink component, not merely a final resolved escape.
    p = Path(os.path.abspath(path))
    for part in (p, *p.parents):
        require(not part.is_symlink(), 'symlink_input')
    require(p.is_file(), 'regular_file_required')
    with p.open('rb') as f:
        b = f.read(limit + 1)
    require(len(b) <= limit, 'file_budget')
    return b


class Snapshot:
    def __init__(self, root):
        self.root = Path(os.path.abspath(root))
        require(self.root.is_dir(), 'source_root')
        for p in (self.root, *self.root.parents):
            require(not p.is_symlink(), 'symlink_root')
        self.total = 0
        self.seen = set()

    def read(self, pin):
        name = pin['localPath']
        require(isinstance(name, str) and '\\' not in name and ':' not in name and
                not name.startswith('/') and all(x not in ('', '.', '..') for x in name.split('/')), 'source_path')
        path = self.root / name
        require(path.resolve().is_relative_to(self.root.resolve()), 'source_escape')
        require(name not in self.seen, 'duplicate_input_path')
        self.seen.add(name)
        b = regular_bytes(path)
        self.total += len(b)
        require(self.total <= MAX_TOTAL, 'total_budget')
        require(type(pin['bytes']) is int and len(b) == pin['bytes'] and sha(b) == pin['sha256'] and
                hashlib.sha1(b'blob ' + str(len(b)).encode() + b'\0' + b).hexdigest() == pin['gitBlob'], 'source_pin')
        return b


class Table(list):
    pass


class Parser:
    """Complete restricted Lua literal syntax; not a Lua interpreter."""
    def __init__(self, text):
        self.tokens = []
        i = 0
        while i < len(text):
            if text[i].isspace():
                i += 1
                continue
            if text.startswith('--', i):
                require(not text.startswith('--[', i), 'long_comment_unsupported')
                while i < len(text) and text[i] not in '\r\n':
                    i += 1
                continue
            ch = text[i]
            if ch in '{}=,();':
                self.tokens.append((ch, ch)); i += 1
            elif ch == '"':
                i += 1
                s = ''
                while i < len(text) and text[i] != '"':
                    require(text[i] not in '\r\n', 'string_newline')
                    if text[i] == '\\':
                        i += 1
                        require(i < len(text) and text[i] in '\\"', 'string_escape')
                    s += text[i]; i += 1
                    require(len(s) <= 1024, 'string_budget')
                require(i < len(text), 'unterminated_string')
                i += 1
                self.tokens.append(('string', s))
            else:
                m = re.match(r'[A-Za-z_][A-Za-z_0-9]*|-?(?:0|[1-9][0-9]*)', text[i:])
                require(m is not None, 'unknown_token')
                value = m.group(); i += len(value)
                if value[0].isdigit() or value[0] == '-':
                    n = int(value)
                    require(-2147483648 <= n <= 2147483647, 'integer_domain')
                    self.tokens.append(('int', n))
                else:
                    self.tokens.append(('name', value))
            require(len(self.tokens) <= MAX_TOKENS, 'token_budget')
        self.i, self.nodes = 0, 0

    def peek(self, kind):
        return self.i < len(self.tokens) and self.tokens[self.i][0] == kind

    def take(self, kind, value=None):
        require(self.peek(kind), 'expected_' + kind)
        token = self.tokens[self.i]; self.i += 1
        require(value is None or token[1] == value, 'unexpected_literal')
        return token[1]

    def literal(self, depth=0):
        self.nodes += 1
        require(depth <= MAX_DEPTH and self.nodes <= MAX_NODES, 'literal_budget')
        if self.peek('int'):
            return self.take('int')
        if self.peek('string'):
            return self.take('string')
        self.take('{'); entries = Table(); keys = set()
        while not self.peek('}'):
            key = None
            if self.peek('name'):
                key = self.take('name'); self.take('=')
                require(key not in keys, 'duplicate_lua_field'); keys.add(key)
            entries.append((key, self.literal(depth + 1)))
            if self.peek('}'):
                break
            self.take(',')
        self.take('}')
        return entries

    def script(self):
        self.take('name', 'Include'); self.take('(')
        self.take('string', '\\script\\skill\\skillfunctions.lua'); self.take(')')
        if self.peek(';'):
            self.take(';')
        self.take('name', 'SKILL'); self.take('='); result = self.literal()
        if self.peek(';'):
            self.take(';')
        require(self.i == len(self.tokens), 'trailing_script')
        return result


def fields(t):
    require(isinstance(t, Table) and all(k is not None for k, _ in t), 'named_table')
    return dict(t)


def array(t):
    require(isinstance(t, Table) and all(k is None for k, _ in t), 'array_table')
    return [v for _, v in t]


def first_point(t):
    points = array(t)
    require(2 <= len(points) <= 32, 'curve_count')
    previous = 0
    for point in points:
        pair = array(point)
        require(len(pair) == 2 and all(type(v) is int for v in pair), 'literal_curve_pairs_only')
        require(previous < pair[0] <= 100, 'curve_levels')
        previous = pair[0]
    require(array(points[0])[0] == 1, 'curve_first_level_one')
    return array(points[0])[1]


def helper_defaults(b):
    # Entire helper bytes have already passed an immutable known-version pin.
    text = b.decode('gbk', errors='strict')
    require(text.count('MAGIC_FACTORS = {') == 1, 'helper_factor_block')
    body = text.split('MAGIC_FACTORS = {', 1)[1].split('\n\t\t}', 1)[0] + '\n}'
    p = Parser(body if body.lstrip().startswith('{') else '{' + body)
    t = p.literal(); require(p.i == len(p.tokens), 'helper_trailing')
    pairs = [array(x) for x in array(t)]
    require(all(len(x) == 2 for x in pairs) and tuple(x[0] for x in pairs) == FACTORS and
            tuple(x[1] for x in pairs) == DEFAULTS, 'helper15_identity')
    return dict(pairs)


def derive_damage(b, source, defaults):
    categories = fields(Parser(b.decode('gbk', errors='strict')).script())
    require(set(categories) == set(CATEGORIES), 'category_set')
    for key, category in categories.items():
        records = array(category)
        require(len(records) <= 64, 'category_budget')
        # All categories are syntax/data checked, but only DAMAGE is derived.
        for record in records:
            if key.startswith('SKILL_LEVEL_'):
                pair = array(record)
                require(len(pair) == 2 and isinstance(pair[0], str), 'level_record')
                first_point(pair[1])
            else:
                d = fields(record)
                require('magic' in d and isinstance(d['magic'], str) and set(d) <= {'magic', *FACTORS}, 'magic_fields')
                for field, curve in d.items():
                    if field != 'magic':
                        first_point(curve)
    records = array(categories['SKILL_MAGIC_DAMAGE_ATTRIB'])
    require(len(records) == (2 if source == 41 else 1), 'damage_count')
    output, provenance = [], []
    for index, record in enumerate(records, 1):
        d = fields(record); values = dict(defaults)
        for field, curve in d.items():
            if field != 'magic':
                values[field] = first_point(curve)
        nums = [values[k] for k in FACTORS]
        vector = d['magic'] + ',' + ','.join(str(v) for v in nums)
        if index == 1:
            require(d['magic'] == 'damage_life' and nums[:7] == [0] * 7 and nums[8] == 0 and
                    nums[7] >= 0 and nums[9] >= 0 and all(0 <= v <= 100 for v in nums[10:]), 'primary_profile')
        else:
            require(vector == COMPANION, 'companion_proof')
        output.append({'index': index, 'value': vector})
        provenance.append({'index': index, 'explicitFactors': [k for k in FACTORS if k in d],
                           'defaultFactors': [k for k in FACTORS if k not in d]})
    return output, provenance


def encode(value):
    return (json.dumps(value, ensure_ascii=False, indent=2) + '\n').encode('utf-8')


def generate(runtime_path, source_root):
    lock_bytes = regular_bytes(Path(__file__).with_name('pinned-inputs.json'))
    require(sha(lock_bytes) == LOCK_SHA, 'authoring_lock_changed')
    lock = strict_json(lock_bytes)
    raw = regular_bytes(runtime_path)
    require(sha(raw) == lock['runtimeConfigurationSha256'], 'runtime_configuration_pin')
    runtime = strict_json(raw)
    require(runtime['originalGsCommit'] == lock['originalGsCommit'] and runtime['table'] == lock['table'] and
            runtime['helper'] == lock['helper'], 'runtime_header')
    keys = [(r['sourceSkillId'], r['level']) for r in runtime['rows']]
    require(len(keys) == len(set(keys)), 'duplicate_runtime_tuple')
    snap = Snapshot(source_root)
    table = snap.read(lock['table']); defaults = helper_defaults(snap.read(lock['helper']))
    lines = table.split(b'\n'); lines = [x[:-1] if x.endswith(b'\r') else x for x in lines]
    headers = lines[0].decode('gbk').split('\t')
    for name in ('ID', 'MaxLevel', 'LvlSetScript'):
        require(headers.count(name) == 1, 'table_header')
    entries, report = [], []
    require(tuple(e['sourceSkillId'] for e in lock['entries']) == IDS, 'lock_domain')
    for expected in lock['entries']:
        source = expected['sourceSkillId']
        row = next(r for r in runtime['rows'] if r['sourceSkillId'] == source and r['level'] == 1)
        require({k: row[k] for k in expected} == expected, 'runtime_row_identity')
        line = row['tableLine']; require(type(line) is int and 1 < line <= len(lines), 'table_line')
        raw_row = lines[line - 1]; require(sha(raw_row) == row['tableLineSha256'], 'table_line_pin')
        cols = raw_row.decode('gbk').split('\t')
        require(len(cols) == len(headers) and cols[headers.index('ID')] == str(source) and
                int(cols[headers.index('MaxLevel')]) >= 1 and
                cols[headers.index('LvlSetScript')] == '\\' + row['source']['upstreamPath'].replace('/', '\\'), 'table_row_identity')
        damage, proof = derive_damage(snap.read(row['source']), source, defaults)
        entries.append({'sourceSkillId': source, 'level': 1, 'displaySkillId': row['displaySkillId'],
                        'profileKind': 'type1-xz-existing-defense-proof-v1' if source == 41 else 'type1-xz-primary-v1',
                        'tableLine': line, 'tableLineSha256': row['tableLineSha256'], 'source': row['source'], 'damageRecords': damage})
        report.append({'sourceSkillId': source, 'sourcePin': row['source'], 'records': proof})
    result = {'schemaVersion': 1, 'purpose': 'parameters-only-existing-type1-primary-no-execution-authority',
              'originalGsCommit': lock['originalGsCommit'], 'table': lock['table'], 'helper': lock['helper'], 'entries': entries}
    receipt = {'schemaVersion': 1, 'method': 'pinned-literal-L1-first-knot-only', 'runtimeConfigurationSha256': sha(raw),
               'authoringLockSha256': LOCK_SHA, 'generatorSha256': sha(regular_bytes(__file__)), 'outputSha256': sha(encode(result)),
               'originalGsCommit': lock['originalGsCommit'], 'tablePin': lock['table'], 'helperPin': lock['helper'],
               'sourceBytesRead': snap.total, 'helper15Order': FACTORS, 'entries': report,
               'luaExecuted': False, 'compiled': False, 'deployed': False}
    return result, receipt


def atomic_new(path, b):
    path = Path(os.path.abspath(path)); parent = path.parent
    require(parent.is_dir(), 'output_parent_missing')
    for p in (parent, *parent.parents):
        require(not p.is_symlink(), 'output_symlink')
    # Hard-link publish is an atomic no-replace operation, unlike POSIX rename.
    fd, temp = tempfile.mkstemp(prefix='.type1-', dir=parent)
    try:
        with os.fdopen(fd, 'wb') as f:
            f.write(b); f.flush(); os.fsync(f.fileno())
        os.link(temp, path)
    finally:
        os.unlink(temp)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--runtime-config', required=True); p.add_argument('--source-root', required=True)
    p.add_argument('--check'); p.add_argument('--output', help='New candidate file only; never overwrites')
    a = p.parse_args(); result, receipt = generate(a.runtime_config, a.source_root); b = encode(result)
    if a.check:
        expected = regular_bytes(a.check)
        require(strict_json(expected) == result, 'expected_json_mismatch')
        require(expected == b, 'expected_bytes_mismatch')
        receipt['checkBytesEqual'] = True
    if a.output:
        atomic_new(a.output, b)
    print(json.dumps(receipt, ensure_ascii=False, indent=2))


if __name__ == '__main__':
    main()
