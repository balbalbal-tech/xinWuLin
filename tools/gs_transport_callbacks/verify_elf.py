#!/usr/bin/env python3
"""Static callback-contract witnesses only. Never execute/load GS or inspect runtime secret state."""
import argparse
import hashlib
import importlib.util
import json
import os
import struct
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PIN = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
SYMBOLS = {
    '_Z13KSG_DecodeBufmPhPj': (0x4ad130, 54, '1d4d3d0c49f26bd15afc4d11e1b842295e9ab244dcd8d7a59ca33dc114d07373'),
    '_Z13KSG_EncodeBufmPhPj': (0x4ad166, 54, '1d4d3d0c49f26bd15afc4d11e1b842295e9ab244dcd8d7a59ca33dc114d07373'),
    '_Z22KSG_VerifyIdentifyCodePhPj': (0x4ad3a6, 165, '64e6a40114b40b842a75f8d001adc02468e49f10b02c4defa95d537d83fe8eaf'),
}
# Reviewed executable instructions only. No constructor state literals, handshake
# producer body/payload, raw memory state, log-format string or nearby data dumps.
CHECKS = {
    0x4ad138: ('48897de8488975e0488955d8', 'decode saves length, payload pointer, uint32-state pointer'),
    0x4ad144: ('488b45d88b008945fc488d55fc488b4de0', 'decode reads pointed state into a local and prepares its address'),
    0x4ad155: ('488b45e84889ce4889c79090909090c9c3', 'decode loads length, prepares arguments, then five NOPs and returns'),
    0x4ad3c4: ('48837de800740748837de0007509c745f401000000eb6b', 'verify null pointer rejection returns 1'),
    0x4ad3ea: ('ba350000000fafc283c0058845fb0fb655fb89d001c001d0f7d883e86389c20fb645fb31d08845fb', 'derive one-byte expected marker from supplied state; literals are arithmetic coefficients'),
    0x4ad412: ('488b45e80fb6003a45fb7409c745f402000000eb1f', 'compare exactly one received byte; mismatch returns 2 before state write'),
    0x4ad42d: ('69c00d9298008d9005840808', '32-bit multiply/add recurrence with fixed arithmetic coefficients'),
    0x4ad439: ('488b45e08910c745f4000000008b45f4c9c3', 'only match path writes state and returns 0'),
    0x4aac30: ('8b407c8945c8488b8558ffffff8b401c8945cc', 'Recv snapshots decode and identify state values; values themselves are not read by this audit'),
    0x4ab05b: ('488d481c', 'identify second argument is address of stream+0x1c'),
    0x4ab077: ('4889ce4889c7ffd28945bc837dbc00745c', 'identify argument registers and zero-is-success check'),
    0x4ab102: ('be00000000', 'query receive direction, not outbound'),
    0x4ab10f: ('85c0750c488b8558ffffff8b407ceb038b45cc488b9558ffffff89427c', 'with identify present, decode state receives pre-call identify snapshot'),
    0x4ab141: ('4c8d687c', 'decode third argument points at stream+0x7c'),
    0x4ab18e: ('89c04c89ea4c89e64889c7ffd38945bc837dbc007410', 'payload size zero-extended to 64 bits; pointer/state argument order; decode zero is failure'),
    0x4ab1a2: ('7410c745b801000000', 'successful generic receive records 1'),
    0x4ab20b: ('8b55cc89501c488b8558ffffff8b55c889507c', 'restore identify and decode snapshots on generic failure'),
    0x4abcda: ('488b40104885c00f95c00fb6c0c9c3', 'receive-identify presence helper tests callback pointer only'),
    0x4ab5eb: ('488d4dbc488d55c08b5d808b45d089de89c7e8fcc1ffff', 'accept helper supplies two output-state addresses to setup boundary'),
    0x4ab69d: ('8b75bc448b4dc0', 'load two setup-produced states for async initialization'),
    0x4ab6d0: ('89342489de4889c7e8edebffff', 'second state passes in first stack argument to initializer'),
    0x4aa377: ('8b55cc895078488b45e88b551089507c', 'initializer writes outgoing/receive transform state from arguments'),
    0x4aa38b: ('8b4dcc8b551089ce4889c7e86f180000', 'same state pair supplied to identify-state setter'),
    0x4abc1c: ('8b55f4895018488b45f88b55f089501c', 'setter copies arguments into +0x18/+0x1c'),
    0x4a786a: ('488d4dd0488b55a8488b5db08b45b84889de89c7e848fdffff', 'setup forwards two state outputs and an opaque buffer output to unsupported producer'),
    0x4a78ca: ('48836de8028345e402488b45e88b55e4668910', 'setup buffer is prefixed by a two-byte total; contents omitted'),
}
CALLS = {0x4ab10a: 0x4abcb2, 0x4ab5fd: 0x4a77fe, 0x4ab6d8: 0x4aa2ca,
         0x4aa396: 0x4abc0a, 0x4a787e: 0x4a75cb, 0x4a78f5: 0x4a7244}
BINDINGS = {0x1e8e3f8: '_Z13KSG_DecodeBufmPhPj', 0x1e8c8d8: '_Z22KSG_VerifyIdentifyCodePhPj'}


def build(elf_path, parser_path):
    spec = importlib.util.spec_from_file_location('gs_callback_elf_reader', parser_path)
    reader = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(reader)
    reader.require(reader.PIN == PIN, 'ELF reader pin changed')
    e = reader.Elf(elf_path)
    require = reader.require
    functions = []
    for name, (address, size, fingerprint) in SYMBOLS.items():
        symbol = e.named(name)
        require((symbol['address'], symbol['size']) == (address, size), 'original callback symbol mismatch')
        actual = hashlib.sha256(e.read(address, size)).hexdigest()
        require(actual == fingerprint, 'bounded callback code hash mismatch')
        functions.append({'symbol': name, 'address': address, 'size': size, 'codeSha256': actual})
    for address, (expected, _) in CHECKS.items():
        require(e.read(address, len(bytes.fromhex(expected))).hex() == expected, f'instruction mismatch {address:x}')
    for address, target in CALLS.items():
        b = e.read(address, 5)
        require(b[0] == 0xe8 and address + 5 + struct.unpack('<i', b[1:])[0] == target, f'call mismatch {address:x}')
    bindings = []
    for address, name in BINDINGS.items():
        relocation = e.relocations[address]
        require(relocation['type'] == 6 and relocation['addend'] == 0 and relocation['symbol'] == name, 'callback relocation mismatch')
        bindings.append({'got': address, 'symbol': name, 'address': relocation['address']})
    # These two operands are demonstrably recurrence coefficients in arithmetic
    # instructions, not a state initializer, embedded key, or observed session value.
    multiplier = struct.unpack('<I', e.read(0x4ad42f, 4))[0]
    increment = struct.unpack('<I', e.read(0x4ad435, 4))[0]
    result = {
        'schemaVersion': 1, 'authority': 'PINNED_GS_STATIC_ELF_ONLY', 'elfSha256': PIN,
        'functions': functions, 'relocationBindings': bindings,
        'instructionChecks': [{'address': a, 'bytes': b, 'meaning': m} for a, (b, m) in CHECKS.items()],
        'directCalls': [{'address': a, 'target': b} for a, b in CALLS.items()],
        'verifyIdentifyContract': {
            'parameters': ['unsigned char* one-byte marker', 'unsigned int* mutable uint32 state'],
            'explicitLengthArgument': False, 'payloadInspected': False,
            'resultCodes': {'nullPointer': 1, 'markerMismatch': 2, 'markerMatch': 0},
            'nullOrMismatchWritesState': False, 'writesThroughFirstPointer': False,
            'matchWritesState': True, 'arithmeticOnlyConstants': {'byteMultiplier': 53, 'byteAddend': 5, 'mixMultiplier': -3, 'mixAddend': -99, 'stateMultiplier': multiplier, 'stateAddend': increment},
            'identityAuthenticationEstablished': False, 'runtimeStateValuesCollected': False},
        'decodeBufContract': {
            'parameters': ['unsigned long byteCount', 'unsigned char* payload', 'unsigned int* state'],
            'readsPointedStateWithoutNullGuard': True, 'copiesStateToLocal': True,
            'payloadReadOrWriteInPinnedBody': False, 'pointedStateWriteInPinnedBody': False,
            'nestedDecodeCallInPinnedBody': False, 'nopRange': [0x4ad15f, 0x4ad164],
            'observedReturnRegister': 'RAX retains byteCount; caller tests low32 EAX for nonzero',
            'bodyMatchesEncodeWrapper': True, 'intendedTransform': 'UNSUPPORTED: no transform is present in this body',
            'nopOriginOrIntent': 'UNKNOWN; do not invent a replacement call or a success stub'},
        'recvStateContract': {
            'snapshotIdentifyOffset': 0x1c, 'snapshotDecodeOffset': 0x7c,
            'identifySuccessConvention': 'zero', 'decodeSuccessConvention': 'nonzero low32',
            'order': ['snapshot both states', 'extract/copy payload and consume whole envelope', 'identify if installed', 'choose decoder state', 'decode if installed', 'success or release output and restore both state snapshots'],
            'decodeStateWhenIdentifyInstalled': 'pre-call identify snapshot, not newly advanced identify state',
            'decodeStateWithoutIdentify': 'existing decode state',
            'failureRewindsReceiveCursor': False, 'authenticationOrDispatchAuthorized': False},
        'setupStateBoundary': {
            'acceptEntry': 0x4ab4e6, 'setupEntry': 0x4a77fe, 'unsupportedStateAndBufferProducer': 0x4a75cb,
            'initEntry': 0x4aa2ca, 'outgoingStateOffsets': [0x78, 0x18], 'receiveStateOffsets': [0x7c, 0x1c],
            'source': 'two uint32 caller locals passed by address to setup, then read as initializer arguments; producer write/generation semantics unaudited',
            'valuesOrPayloadInspected': False, 'peerSynchronizationOrTrustEstablished': False,
            'handshakeImplementationStatus': 'UNSUPPORTED'},
        'boundaries': {'nativeCodeExecuted': False, 'portsOpened': False, 'callbacksImplemented': False,
                       'runtimeBindingsAdded': False, 'realKeysPasswordsTokensCollected': False,
                       'handshakeProducerBodyDumped': False, 'alwaysTrueChecksAdded': False,
                       'allManagedEnvelopeOutputsRemainUnverified': True}
    }
    return json.dumps(result, ensure_ascii=False, indent=2) + '\n'


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--elf', type=Path, default=os.environ.get('GS_ELF'))
    p.add_argument('--network-verifier', type=Path, default=os.environ.get('GS_NETWORK_VERIFIER', ROOT / 'tools/gs_network/verify_elf.py'))
    p.add_argument('--write', action='store_true')
    args = p.parse_args()
    if args.elf is None:
        p.error('--elf or GS_ELF required')
    report = build(args.elf, args.network_verifier)
    output = ROOT / 'docs/gs-foundation/transport-callback-contract/evidence/callback-contract.json'
    if args.write:
        output.write_text(report)
    elif output.read_text() != report:
        raise ValueError('callback contract artifact mismatch')
    print(f'PASS pinned ELF: {len(SYMBOLS)} original symbols/code hashes, {len(CHECKS)} instruction witnesses, {len(CALLS)} call targets, {len(BINDINGS)} callback relocations; no callback execution or secret-state reads')


if __name__ == '__main__':
    main()
