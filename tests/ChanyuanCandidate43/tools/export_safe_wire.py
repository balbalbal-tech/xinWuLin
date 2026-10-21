#!/usr/bin/env python3
"""Export only bounded, allowlisted gameplay wire. This derived export is never a complete/raw capture."""
from pathlib import Path
import argparse, base64, hashlib, json, re, sys

# Matches only known gameplay packet directions used by the frozen fixtures.
UPLOAD = {187, 47, 49, 98, 100, 2967}
DOWNLOAD = {82, 83, 85, 171, 172, 176, 188, 193, 194, 195, 197, 99, 101, 106, 417, 2968, 2969}
LEARNING = {2432, 2433, 2434}
MAX_FILES, MAX_BYTES, MAX_RECORDS, MAX_PAYLOAD, MAX_DEPTH = 16, 32 * 1024 * 1024, 100000, 1024 * 1024, 64


def need(ok, code):
    if not ok:
        raise ValueError(code)

def sha(raw):
    return hashlib.sha256(raw).hexdigest()

def sensitive_key(key):
    compact = re.sub('[^a-z0-9]', '', key.lower())
    return any(part in compact for part in ('token', 'password', 'secret', 'credential', 'session', 'nonce', 'username', 'account', 'authorization', 'payloadbase64'))

def inspect(value, secrets, depth=0):
    need(depth <= MAX_DEPTH, 'json_depth_exceeded')
    if isinstance(value, dict):
        for key, child in value.items():
            if sensitive_key(key):
                def collect(v, d):
                    need(d <= MAX_DEPTH, 'secret_depth_exceeded')
                    if isinstance(v, str) and v:
                        secrets.add(v.encode('utf-8'))
                    elif isinstance(v, dict):
                        for x in v.values():
                            collect(x, d + 1)
                    elif isinstance(v, list):
                        for x in v:
                            collect(x, d + 1)
                collect(child, depth + 1)
            inspect(child, secrets, depth + 1)
    elif isinstance(value, list):
        for child in value:
            inspect(child, secrets, depth + 1)

def prune(value):
    if isinstance(value, dict):
        return {k: prune(v) for k, v in value.items() if not sensitive_key(k)}
    if isinstance(value, list):
        return [prune(v) for v in value]
    return value

def encoded(value):
    return (json.dumps(value, ensure_ascii=False, separators=(',', ':')) + '\n').encode('utf-8')

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--wire', action='append', required=True, help='Explicit local raw JSONL input; repeat for separately captured files. Input paths are not copied into output.')
    p.add_argument('--output', required=True, help='Fresh directory for safe derived wire only. Never a runtime/save directory.')
    a = p.parse_args()
    need(0 < len(a.wire) <= MAX_FILES, 'bounded_input_count')
    output = Path(a.output).absolute()
    need(not output.exists(), 'fresh_export_required')
    sources, secrets, total, count = [], set(), 0, 0
    for source_index, name in enumerate(a.wire, 1):
        path = Path(name).absolute()
        need(path.is_file() and not path.is_symlink() and not output.resolve().is_relative_to(path.parent.resolve()), 'private_input_or_output_domain')
        need(path.stat().st_size <= MAX_BYTES, 'bounded_input_bytes')
        raw_file = path.read_bytes()
        total += len(raw_file)
        need(total <= MAX_BYTES, 'bounded_total_bytes')
        rows = []
        for line in raw_file.splitlines():
            if not line:
                continue
            count += 1
            need(count <= MAX_RECORDS and len(line) <= 2 * MAX_PAYLOAD, 'bounded_records')
            row = json.loads(line)
            need(isinstance(row, dict) and isinstance(row.get('Upload'), bool) and type(row.get('Timestamp')) is int and type(row.get('Opcode')) is int and isinstance(row.get('payloadBase64'), str), 'wire_shape')
            need(row['Timestamp'] >= 0 and 0 <= row['Opcode'] <= 65535, 'wire_scalar_domain')
            payload = base64.b64decode(row['payloadBase64'], validate=True)
            need(len(payload) <= MAX_PAYLOAD, 'bounded_payload')
            decoded = None
            try:
                decoded = json.loads(payload)
            except (UnicodeDecodeError, json.JSONDecodeError):
                pass
            if decoded is not None:
                inspect(decoded, secrets)
            rows.append((line, row, payload, decoded))
        sources.append((source_index, path, raw_file, rows))
    # Build all output in memory and scan against observed sensitive values before writing anything.
    pending, inputs, excluded, retained, derived = {}, [], {}, 0, 0
    for index, source_path, raw_file, rows in sources:
        binary, states = [], []
        for line, row, payload, decoded in rows:
            op, upload = row['Opcode'], row['Upload']
            if op in LEARNING:
                excluded[str(op)] = excluded.get(str(op), 0) + 1
                continue
            if op == 2961:
                need(not upload and isinstance(decoded, dict), 'state2961_shape')
                clean = prune(decoded)
                check = set()
                inspect(clean, check)
                need(not check, 'derived_sensitive_key_survived')
                states.append(encoded({'kind': 'DERIVED_JSON_NOT_ORIGINAL_RAW_PACKET', 'sourceRecordSha256': sha(line), 'sourcePayloadSha256': sha(payload), 'Upload': upload, 'Timestamp': row['Timestamp'], 'Opcode': op, 'payloadJsonWithoutSensitiveFields': clean}))
                derived += 1
                continue
            if op not in (UPLOAD if upload else DOWNLOAD):
                excluded[str(op)] = excluded.get(str(op), 0) + 1
                continue
            # Binary whitelisted packet cannot conceal an unexpected JSON secret-bearing payload.
            if decoded is not None:
                secret_here = set()
                inspect(decoded, secret_here)
                need(not secret_here, 'raw_allowlist_sensitive_json')
            need(all(secret not in payload for secret in secrets), 'known_secret_in_retained_payload')
            binary.append(encoded({'kind': 'ORIGINAL_PACKET_SUBSET_NOT_COMPLETE_CAPTURE', 'sourceRecordSha256': sha(line), 'Upload': upload, 'Timestamp': row['Timestamp'], 'Opcode': op, 'payloadBase64': base64.b64encode(payload).decode('ascii')}))
            retained += 1
        name = 'wire-%02d' % index
        pending[name + '-gameplay-subset.jsonl'] = b''.join(binary)
        pending[name + '-state2961-derived.jsonl'] = b''.join(states)
        inputs.append({'inputOrdinal': index, 'rawBytes': len(raw_file), 'rawSha256': sha(raw_file), 'rawIncluded': False})
    pending['DERIVATION.json'] = encoded({'status': 'SAFE_DERIVED_EXPORT_NOT_RAW_OR_FULL_CAPTURE', 'inputsHashOnly': inputs, 'excludedOpcodes': excluded, 'retainedBinarySubsetRecords': retained, 'derived2961Records': derived, 'sensitiveKeysRecursivelyRemoved': True, 'sourceGameplayRerun': False, 'noSaveAuthOrOriginalRawCopied': True})
    for raw in pending.values():
        need(all(secret not in raw for secret in secrets), 'known_secret_in_export')
    for index, source_path, raw_file, rows in sources:
        need(sha(source_path.read_bytes()) == sha(raw_file), 'original_raw_changed_before_export')
    output.mkdir(parents=True)
    try:
        for name, raw in pending.items():
            (output / name).write_bytes(raw)
        manifest = [{'path': name, 'bytes': len(raw), 'sha256': sha(raw)} for name, raw in sorted(pending.items())]
        (output / 'MANIFEST.json').write_bytes(encoded({'files': manifest, 'note': 'No caller-selected arbitrary evidence files are copied.'}))
    finally:
        # Best-effort lifetime reduction, not a claim of cryptographic memory erasure.
        secrets.clear()
    print('SAFE_DERIVED_WIRE_EXPORTED')

if __name__ == '__main__':
    try:
        main()
    except Exception as error:
        print(json.dumps({'stage': 'safe_wire_export', 'exceptionType': type(error).__name__, 'code': 'export_stopped_no_raw_fallback'}), file=sys.stderr)
        sys.exit(1)
