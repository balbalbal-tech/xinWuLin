"""Run actual pinned-byte reproduction plus bounded parser/filesystem rejection tests."""
import argparse
import copy
import hashlib
import json
from pathlib import Path
import tempfile
import author as a


def main():
    p = argparse.ArgumentParser()
    p.add_argument('--runtime-config', required=True); p.add_argument('--source-root', required=True)
    p.add_argument('--expected', required=True)
    args = p.parse_args(); checks = 0

    def ok(value):
        nonlocal checks
        assert value
        checks += 1

    def reject(call):
        nonlocal checks
        try:
            call()
        except (ValueError, OSError, UnicodeError):
            checks += 1
        else:
            raise AssertionError('expected rejection')

    result, receipt = a.generate(args.runtime_config, args.source_root)
    expected = a.regular_bytes(args.expected)
    ok(a.strict_json(expected) == result); ok(a.encode(result) == expected)
    ok(receipt['luaExecuted'] is False and receipt['compiled'] is False)
    lock = a.strict_json(a.regular_bytes(Path(a.__file__).with_name('pinned-inputs.json')))
    by_id = {x['sourceSkillId']: x for x in lock['entries']}
    b = a.regular_bytes(Path(args.source_root) / by_id[35]['source']['localPath'])
    text = b.decode('gbk'); defaults = dict(zip(a.FACTORS, a.DEFAULTS))
    derive = lambda s: a.derive_damage(s.encode('gbk'), 35, defaults)
    for suffix in ['\nSKILL={}', '\nprint("bad")', '\nInclude("bad")', '\n;evil=1']:
        reject(lambda suffix=suffix: derive(text + suffix))
    for old, new in [
        ('Include(', 'Run('), ('SKILL =', 'OTHER ='),
        ('damage_life', 'unknown_handler'), ('damage_factor_x=', 'unknown_factor='),
        ('damage_factor_x=', 'damage_factor_x={{1,1},{2,2}},damage_factor_x='),
        ('{1,95}', '{1,95,Conic}'), ('{1,95}', '{2,95}'),
        ('{1,95}', '{1,95+1}'), ('{1,95}', '{1,2147483648}'),
        ('{1,95}', '{1,95.0}'), ('{1,95}', '{1,1e2}'),
        ('SKILL_MAGIC_DAMAGE_ATTRIB', 'UNKNOWN_CATEGORY'),
        ('magic="damage_life"', 'magic="damage_life",magic="damage_life"'),
        ('probability_factor_b=', 'damage_factor_m={{1,1},{7,1}},probability_factor_b=')]:
        ok(old in text)
        reject(lambda old=old, new=new: derive(text.replace(old, new, 1)))
    reject(lambda: a.Parser('--[[comment]]\n' + text).script())
    reject(lambda: a.Parser('{' * 18 + '}' * 18).literal())
    reject(lambda: a.Parser('1,' * (a.MAX_TOKENS + 1)))
    reject(lambda: a.first_point(a.Table([(None, a.Table([(None, 1), (None, 2)]))])))
    reject(lambda: a.first_point(a.Parser('{{1,2},{1,3}}').literal()))
    reject(lambda: a.strict_json('{"a":1,"a":2}'))
    reject(lambda: a.strict_json('{"a":NaN}'))
    b41 = a.regular_bytes(Path(args.source_root) / by_id[41]['source']['localPath'])
    t41 = b41.decode('gbk')
    reject(lambda: a.derive_damage(b41, 35, defaults))
    reject(lambda: a.derive_damage(t41.replace('{1,2}', '{1,3}').encode('gbk'), 41, defaults))
    d41, _ = a.derive_damage(b41, 41, defaults)
    ok(len(d41) == 2 and d41[1]['value'] == a.COMPANION)
    ok(a.FACTORS[6] == 'damage_factor_m' and len(a.FACTORS) == 15)
    helper = a.regular_bytes(Path(args.source_root) / lock['helper']['localPath'])
    ok(a.helper_defaults(helper) == defaults)
    reject(lambda: a.helper_defaults(helper.replace(b'"damage_factor_m"', b'"damage_factor_q"')))
    with tempfile.TemporaryDirectory(prefix='type1-authoring-check-') as temporary:
        temp = Path(temporary)
        path = temp / 'result.json'; a.atomic_new(path, expected)
        ok(path.read_bytes() == expected)
        reject(lambda: a.atomic_new(path, b'different'))
        ok(path.read_bytes() == expected)
        reject(lambda: a.atomic_new(path, expected))
        ok(not list(temp.glob('.type1-*')))
        source = temp / 'source'; source.mkdir(); (source / 'data').write_bytes(b'abc')
        pin = {'localPath': 'data', 'bytes': 3, 'sha256': a.sha(b'abc'),
               'gitBlob': hashlib.sha1(b'blob 3\0abc').hexdigest()}
        ok(a.Snapshot(source).read(pin) == b'abc')
        for name in ['../data', '/data', 'a/../data', './data', 'a//b', 'a\\b', 'C:/data']:
            reject(lambda name=name: a.Snapshot(source).read(dict(pin, localPath=name)))
        (source / 'link').symlink_to(source / 'data')
        reject(lambda: a.Snapshot(source).read(dict(pin, localPath='link')))
        (source / 'escape').symlink_to(temp, target_is_directory=True)
        reject(lambda: a.Snapshot(source).read(dict(pin, localPath='escape/result.json')))
        (temp / 'root-link').symlink_to(source, target_is_directory=True)
        reject(lambda: a.Snapshot(temp / 'root-link'))
        reject(lambda: a.Snapshot(source).read(dict(pin, sha256='0' * 64)))
        reject(lambda: a.Snapshot(source).read(dict(pin, gitBlob='0' * 40)))
        reject(lambda: a.Snapshot(source).read(dict(pin, bytes=4)))
        snap = a.Snapshot(source); snap.read(pin)
        reject(lambda: snap.read(pin))
        snap = a.Snapshot(source); snap.total = a.MAX_TOTAL
        reject(lambda: snap.read(pin))
        (source / 'large').write_bytes(b'x' * (a.MAX_FILE + 1))
        reject(lambda: a.regular_bytes(source / 'large'))
        bad_config = temp / 'runtime.json'; bad_config.write_bytes(a.regular_bytes(args.runtime_config) + b' ')
        reject(lambda: a.generate(bad_config, args.source_root))
        # Negative fixtures alter only temporary synthetic files, never actual original sources.
    print(json.dumps({'checks': checks, 'reproducedOutputSha256': a.sha(expected),
                      'luaExecuted': False, 'compiled': False, 'gameTested': False}))


if __name__ == '__main__':
    main()
