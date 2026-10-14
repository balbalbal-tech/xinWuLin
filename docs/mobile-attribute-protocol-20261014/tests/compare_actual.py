"""Compare C# output to independently frozen source fixtures, with pinned coverage."""
import hashlib
import json
import pathlib
import sys

ROOT = pathlib.Path(__file__).resolve().parents[1]
EXPECTED_CASE_COUNT = 6557
EXPECTED_FIXTURE_BYTES = 2737656
EXPECTED_FIXTURE_SHA256 = '807f644f517d03d1afdfb69bc19bdd4c23ebbb71ad3cb9fde255330e0657355c'
EXPECTED_IDS = tuple(f'c{i:05d}' for i in range(EXPECTED_CASE_COUNT))


class CoverageError(ValueError):
    """Fixture identity, expected coverage, or actual coverage changed."""


def require(condition, message):
    # Explicit checks remain enabled under Python -O.
    if not condition:
        raise CoverageError(message)


def compare_files(fixture_path, manifest_path, actual_path):
    fixture_bytes = pathlib.Path(fixture_path).read_bytes()
    metadata = json.loads(pathlib.Path(manifest_path).read_text())
    require(len(fixture_bytes) == EXPECTED_FIXTURE_BYTES, 'Pinned fixture byte count mismatch')
    require(hashlib.sha256(fixture_bytes).hexdigest() == EXPECTED_FIXTURE_SHA256,
            'Pinned fixture SHA256 mismatch')
    require(metadata.get('sha256') == EXPECTED_FIXTURE_SHA256,
            'Manifest does not name the pinned source fixture')
    require(metadata.get('count') == EXPECTED_CASE_COUNT,
            'Manifest case count differs from pinned coverage')
    require(metadata.get('bytes') == EXPECTED_FIXTURE_BYTES,
            'Manifest byte count differs from pinned source fixture')
    expected = [json.loads(line) for line in fixture_bytes.decode().splitlines()]
    require(len(expected) == EXPECTED_CASE_COUNT, 'Expected case coverage is incomplete')
    require(tuple(row.get('id') for row in expected) == EXPECTED_IDS,
            'Expected IDs must be c00000 through c06556 in exact order')

    actual_bytes = pathlib.Path(actual_path).read_bytes()
    actual = [json.loads(line) for line in actual_bytes.decode().splitlines()]
    require(len(actual) == EXPECTED_CASE_COUNT, 'Actual case coverage is incomplete')
    require(tuple(row.get('id') for row in actual) == EXPECTED_IDS,
            'Actual IDs must be c00000 through c06556 in exact order')
    for source_row, actual_row in zip(expected, actual):
        expected_row = {key: value for key, value in source_row.items() if key != 'has_padding_bits'}
        require(expected_row == actual_row, f"Actual field mismatch for {source_row['id']}")
    return {
        'status': 'PASS',
        'source_fixture_sha256': EXPECTED_FIXTURE_SHA256,
        'actual_sha256': hashlib.sha256(actual_bytes).hexdigest(),
        'cases': EXPECTED_CASE_COUNT,
        'ordered_ids': 'c00000..c06556',
        'coverage_hard_pinned': True,
        'comparison': 'every source fixture field, decoded raw values, signed views, callbacks, preserved mask, exact encoded body, canonical built body',
    }


def main():
    if len(sys.argv) != 2:
        raise SystemExit('Usage: compare_actual.py actual.jsonl')
    result = compare_files(ROOT / 'fixtures/source-cases.jsonl',
                           ROOT / 'fixtures/SOURCE_FIXTURE_MANIFEST.json', sys.argv[1])
    print(json.dumps(result, indent=2))


if __name__ == '__main__':
    main()
