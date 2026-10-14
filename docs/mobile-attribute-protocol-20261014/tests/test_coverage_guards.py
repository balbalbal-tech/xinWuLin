"""Pure Python coverage-tamper tests; frozen inputs and C# output stay unchanged."""
import copy
import hashlib
import importlib.util
import json
import pathlib
import tempfile

ROOT = pathlib.Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location('attribute_compare_actual', ROOT / 'tests/compare_actual.py')
module = importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
fixture = ROOT / 'fixtures/source-cases.jsonl'
manifest = ROOT / 'fixtures/SOURCE_FIXTURE_MANIFEST.json'
healthy_actual = ROOT / 'artifacts/actual-release-final.jsonl'
original_hashes = {p: hashlib.sha256(p.read_bytes()).hexdigest() for p in (fixture, manifest, healthy_actual)}
source_rows = [json.loads(line) for line in fixture.read_text().splitlines()]
actual_rows = [json.loads(line) for line in healthy_actual.read_text().splitlines()]
metadata = json.loads(manifest.read_text())
results = []


def blob(rows):
    return ''.join(json.dumps(row, separators=(',', ':')) + '\n' for row in rows).encode()


def expect_reject(name, mutate_expected=None, mutate_actual=None, mutate_meta=None):
    # Every probe has its own temporary test files. It never edits frozen expected or real actual.
    with tempfile.TemporaryDirectory(prefix='attribute-coverage-negative-') as temp:
        root = pathlib.Path(temp)
        expected = copy.deepcopy(source_rows)
        actual = copy.deepcopy(actual_rows)
        meta = copy.deepcopy(metadata)
        if mutate_expected is not None:
            mutate_expected(expected)
            expected_bytes = blob(expected)
            # Simulate tampering with expected plus synchronizing all mutable manifest fields.
            meta.update(count=len(expected), bytes=len(expected_bytes), sha256=hashlib.sha256(expected_bytes).hexdigest())
            # Also align actual with the corrupt expected, to ensure equality alone is insufficient.
            actual = [{k: v for k, v in row.items() if k != 'has_padding_bits'} for row in expected]
        else:
            expected_bytes = fixture.read_bytes()
        if mutate_actual is not None:
            mutate_actual(actual)
        if mutate_meta is not None:
            mutate_meta(meta)
        (root / 'expected.jsonl').write_bytes(expected_bytes)
        (root / 'manifest.json').write_text(json.dumps(meta))
        (root / 'actual.jsonl').write_bytes(blob(actual))
        try:
            module.compare_files(root / 'expected.jsonl', root / 'manifest.json', root / 'actual.jsonl')
        except module.CoverageError as error:
            results.append({'name': name, 'rejected': True, 'reason': str(error)})
        else:
            raise RuntimeError(f'Coverage mutation was accepted: {name}')


def swap_first_two(rows):
    rows[0], rows[1] = rows[1], rows[0]


for name, mutate in (
    ('zero_expected_sync_meta', lambda rows: rows.clear()),
    ('deleted_expected_sync_meta', lambda rows: rows.pop()),
    ('duplicate_expected_sync_meta', lambda rows: rows.__setitem__(1, copy.deepcopy(rows[0]))),
    ('reordered_expected_sync_meta', swap_first_two),
    ('changed_expected_sync_meta', lambda rows: rows[0]['notifications'].__setitem__(0, 1)),
):
    expect_reject(name, mutate_expected=mutate)
for name, mutate in (
    ('zero_actual', lambda rows: rows.clear()),
    ('deleted_actual', lambda rows: rows.pop()),
    ('duplicate_actual', lambda rows: rows.__setitem__(1, copy.deepcopy(rows[0]))),
    ('reordered_actual', swap_first_two),
    ('changed_actual_value', lambda rows: rows[0]['values'][0].__setitem__('raw_hex', '0000000000000001')),
    ('changed_actual_id', lambda rows: rows[0].__setitem__('id', 'c99999')),
):
    expect_reject(name, mutate_actual=mutate)
expect_reject('manifest_count_changed_only', mutate_meta=lambda meta: meta.__setitem__('count', 0))
expect_reject('manifest_hash_changed_only', mutate_meta=lambda meta: meta.__setitem__('sha256', '0' * 64))
expect_reject('manifest_bytes_changed_only', mutate_meta=lambda meta: meta.__setitem__('bytes', 0))
healthy = module.compare_files(fixture, manifest, healthy_actual)
for p, expected_hash in original_hashes.items():
    if hashlib.sha256(p.read_bytes()).hexdigest() != expected_hash:
        raise RuntimeError(f'Protected source/output was modified: {p}')
print(json.dumps({'status': 'PASS', 'negative_cases': len(results), 'all_rejected': True,
                  'results': results, 'healthy_final_actual': healthy,
                  'protected_inputs_unchanged': True, 'sdk_used': False, 'csharp_changed': False}, indent=2))
