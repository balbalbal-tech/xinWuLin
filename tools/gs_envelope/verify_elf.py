#!/usr/bin/env python3
"""Verify raw-envelope rules against the pinned GS ELF as data. Never load/execute it."""
import argparse
import hashlib
import importlib.util
import json
import os
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
CHECKS = {
    0x4aabb0: ('4883f804', 'width equals 4'),
    0x4aabcb: ('4883f802', 'width equals 2'),
    0x4aabdf: ('488b40104885c0', 'receive identify callback presence'),
    0x4aabee: ('b805000000', '4-byte length plus identify header is 5'),
    0x4aabf5: ('b803000000', '2-byte length plus identify header is 3'),
    0x4aac03: ('488b8090000000', 'without identify, header equals width'),
    0x4aaca7: ('8b4070', 'read consumed offset'),
    0x4aacaa: ('89d129c189c88945c0', 'available = received minus consumed'),
    0x4aacb3: ('8b45b43b45c00f872f010000', 'wait for entire header before length read'),
    0x4aacdf: ('488d0402', 'length address is storage plus consumed'),
    0x4aaceb: ('8b00', 'unsigned 32-bit native little-endian load'),
    0x4aad1e: ('0fb7000fb7c0', 'unsigned 16-bit native little-endian load'),
    0x4aad5f: ('8b45b43b45c47236', 'require unsigned total strictly greater than header'),
    0x4aada4: ('8b40603b45c47336', 'require unsigned total at most capacity'),
    0x4aade2: ('8b45c43b45c00f8643010000', 'require complete total before extracting'),
    0x4aae02: ('39c2757a', 'native compacts only when received equals capacity'),
    0x4aae5d: ('c7407000000000', 'compaction resets consumed'),
    0x4aae6b: ('8b407089c20355c0', 'compaction computes received from remaining bytes'),
    0x4aae7a: ('895074', 'store compacted received'),
    0x4aaf29: ('895074e965fdffff', 'store received then recheck availability'),
    0x4aaf55: ('488945d0', 'save 32-bit-prefix frame start before cursor advancement'),
    0x4aaf83: ('488945d8', 'save 16-bit-prefix frame start before cursor advancement'),
    0x4aaf87: ('8b45b42945c4', 'payload length = total minus complete header'),
    0x4aaf94: ('8b50708b45b401c2', 'advance consumed by header'),
    0x4aafa3: ('895070', 'commit header cursor before native allocation'),
    0x4aafcd: ('8b5dc4', 'copy count uses payload length'),
    0x4aafe2: ('8b407089c04c8d2402', 'copy source begins after complete header'),
    0x4ab023: ('8b407089c20355c4', 'advance consumed by payload'),
    0x4ab032: ('895070', 'commit payload cursor before callbacks'),
    0x4ab065: ('488b45d04883c004', 'identify address = saved 32-bit frame start + 4'),
    0x4ab06f: ('488b45d84883c002', 'identify address = saved 16-bit frame start + 2'),
    0x4ab077: ('4889ce4889c7ffd2', 'pass identify byte address, then call verification'),
    0x4ab09c: ('0fb64004', 'diagnostic reads one identify byte at offset 4'),
    0x4ab0a9: ('0fb64002', 'diagnostic reads one identify byte at offset 2'),
    0x4ab0d8: ('c745b8fdffffff', 'native identify failure result -3'),
    0x4ab199: ('ffd3', 'decoder call occurs after cursor commit and identify'),
    0x4ab204: ('488b8558ffffff8b55cc89501c488b8558ffffff8b55c889507c', 'native failure restores opaque callback state, not consumed cursor'),
}
CALLS = {0x4aae51: 0x44b028, 0x4aaece: 0x44be38, 0x4aafab: 0x4a2e48, 0x4ab017: 0x44bfc8}
RECV_SLOT = 0x4aab84


def build(elf_path, parser_path):
    spec = importlib.util.spec_from_file_location('gs_envelope_elf_reader', parser_path)
    reader = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(reader)
    e = reader.Elf(elf_path)
    require = reader.require
    vt = e.named('_ZTV20KG_AsyncSocketStream')
    require((vt['address'], vt['size']) == (0x1c20780, 128), 'original async vtable mismatch')
    require(struct.unpack('<Q', e.read(vt['address'] + 16 + 0x38, 8))[0] == RECV_SLOT, 'receive vtable slot mismatch')
    for address, (code, _) in CHECKS.items():
        require(e.read(address, len(bytes.fromhex(code))).hex() == code, f'instruction mismatch {address:x}')
    for address, target in CALLS.items():
        b = e.read(address, 5)
        require(b[0] == 0xe8 and address + 5 + struct.unpack('<i', b[1:])[0] == target, f'call mismatch {address:x}')
    diagnostics = {0x135d4d4: 'Recv', 0x135d400: 'uPackSize > (unsigned int)(PackHeaderLen)', 0x135d430: 'uPackSize <= m_uRecvBufferSize'}
    for address, label in diagnostics.items():
        require(e.read(address, len(label) + 1) == label.encode() + b'\0', 'diagnostic mismatch')
    widths = [e.read(0x4aabce, 1)[0], e.read(0x4aabb3, 1)[0]]
    identify_offsets = [e.read(0x4ab076, 1)[0], e.read(0x4ab06c, 1)[0]]
    require(widths == identify_offsets == [2, 4], 'identify offset/width disagreement')
    result = {
        'schemaVersion': 1, 'authority': 'GS_STATIC_ELF_ONLY', 'elfSha256': PIN,
        'originalClassSymbol': vt['symbol'], 'vtableAddress': vt['address'],
        'recv': {'entry': RECV_SLOT, 'diagnostic': 'Recv', 'virtualOffset': 0x38,
                 'exactDynamicMethodSymbols': [s['symbol'] for s in e.symbols if s['address'] == RECV_SLOT],
                 'codeEndExclusive': 0x4ab22f,
                 'codeSha256': hashlib.sha256(e.read(RECV_SLOT, 0x4ab22f - RECV_SLOT)).hexdigest()},
        'instructionChecks': [{'address': a, 'bytes': b, 'meaning': m} for a, (b, m) in CHECKS.items()],
        'directCalls': [{'address': a, 'target': b} for a, b in CALLS.items()],
        'diagnostics': [{'address': a, 'text': b} for a, b in diagnostics.items()],
        'envelopeRules': {'lengthFieldBytes': widths, 'identifyOffsetsByWidth': identify_offsets,
                          'byteOrder': 'little-endian', 'lengthIncludesFullHeader': True,
                          'optionalIdentifyByteCount': 1, 'requiresCompleteHeaderBeforeLengthCheck': True,
                          'minimumTotal': 'headerBytes + 1', 'maximumTotal': 'actual receive capacity',
                          'payloadOffset': 'headerBytes', 'consumedIncrement': 'headerBytes + payloadLength = total',
                          'nativeCallbackFailureRollsBackConsumedCursor': False},
        'managedNewPolicies': ['explicit caller mode, no negotiation', '16 MiB capacity budget',
                              'single-owner serialized use', 'partial append reports copied count',
                              'early compaction when contiguous tail space is insufficient',
                              'sticky invalid-length fault until explicit reset',
                              'empty and unfaulted buffer required for mode change',
                              'allocate owned raw-envelope output before cursor commit',
                              'reset discards bytes; no cryptographic or session state exists'],
        'boundaries': {'rawUnverifiedOutputOnly': True, 'nativeCodeExecuted': False, 'portsOpened': False,
                       'decoderImplemented': False, 'identifyVerificationImplemented': False,
                       'applicationValidationOrDispatchImplemented': False, 'authenticationImplemented': False,
                       'keysPasswordsTokensExtracted': False, 'fullNativeRecvEquivalenceClaimed': False}
    }
    return json.dumps(result, ensure_ascii=False, indent=2) + '\n'


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', type=Path, default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier', type=Path, default=os.environ.get('GS_NETWORK_VERIFIER', ROOT / 'tools/gs_network/verify_elf.py'))
    p.add_argument('--write', action='store_true')
    a = p.parse_args()
    if a.elf is None:
        p.error('--elf or GS_ELF required')
    report = build(a.elf, a.network_verifier)
    path = ROOT / 'docs/gs-foundation/envelope/evidence/envelope-evidence.json'
    if a.write:
        path.write_text(report)
    elif path.read_text() != report:
        raise ValueError('envelope evidence artifact mismatch')
    print(f'PASS pinned ELF: {len(CHECKS)} instruction sites, {len(CALLS)} direct calls, original async receive vtable, identify position and cursor rules; static only')


if __name__ == '__main__':
    main()
