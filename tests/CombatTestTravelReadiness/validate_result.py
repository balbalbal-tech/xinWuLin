import json
from pathlib import Path


def strict(raw):
    if len(raw) > 1024 * 1024:
        raise ValueError('result_size')
    def pairs(items):
        out = {}
        for key, value in items:
            if key in out:
                raise ValueError('duplicate_key')
            out[key] = value
        return out
    def bad(value):
        raise ValueError('nonfinite')
    return json.loads(raw.decode('utf-8', errors='strict'), object_pairs_hook=pairs, parse_constant=bad)


def validate(raw, contract):
    result = strict(raw)
    required = {'schema', 'passed', 'checks', 'labels', 'error'} | set(contract['scope'])
    if not isinstance(result, dict) or set(result) != required:
        raise ValueError('result_shape')
    if result['schema'] != contract['schema'] or result['passed'] is not True or result['error'] is not None:
        raise ValueError('result_failed')
    if type(result['checks']) is not int or result['checks'] != contract['expectedCount'] or result['labels'] != contract['labels']:
        raise ValueError('ordered_contract')
    if any(type(result[k]) is not bool or result[k] != v for k, v in contract['scope'].items()):
        raise ValueError('scope')
    return {'passed': True, 'checks': result['checks'], **contract['scope']}


if __name__ == '__main__':
    import argparse
    parser = argparse.ArgumentParser()
    parser.add_argument('result')
    args = parser.parse_args()
    with open(args.result, 'rb') as stream:
        raw = stream.read(1024 * 1024 + 1)
    contract = strict(Path(__file__).with_name('EXPECTED_RESULT.json').read_bytes())
    print(json.dumps(validate(raw, contract), sort_keys=True))
