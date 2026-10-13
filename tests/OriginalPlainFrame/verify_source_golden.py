#!/usr/bin/env python3
"""Source-layout arithmetic only; no parser, runtime codec, socket or SDK.

With --original-source-dir, verify pinned source hashes and decisive statements.
Without it, regenerate/check the same explicit vectors for repository portability.
"""
from pathlib import Path
import argparse
import hashlib
import json
import struct

HERE = Path(__file__).resolve().parent
REF = '28a9d045635b830e32b03ef55364de13c1c4f6d8'
SOURCE_HASHES = {
    'NetPacket.cs': '825320c589afd97ffd25ca48d16ade2c554439d1db48f2a09099b38a38d506c3',
    'NetBuffer.cs': '5abff502dc020ab65f53145f3f3dcf69fc392ae7bbeecab100bd3101e409e297',
    'KConnection.cs': '43b3aa2ae88c13bf138e0fb9371426f8b9becfd7095a19ebfd9728a4cf52cbfd',
    'SendDoubleBuffer.cs': '4e46d16d25cf03c471afbba20ada99cc6cbd9ab682f2edff0650b8a164267e4b',
    'Assembly-CSharp.csproj': 'a3517ee61e520bb0300d29145e77cbb86f1621cda48bd22654d041a402d63fad',
    'Session.cs': '73caa387b9b341d9fffa8f4ba04f06ead0d677e5badb2375dfb2ce1b89f98b12',
}
EXACT_LINES = {
    'NetPacket.cs': {10: 'public const int HEADER_SIZE = 4;', 12: 'public const int MAX_NET_PACKET_SIZE = 65535;',
        14: 'public const int MAX_BUFFER_SIZE = 65531;', 24: 'public int Opcode { get; set; }',
        62: 'Read(out size);', 63: 'Read(out opcode);', 64: 'if (size < 4)',
        72: 'if (size < 4 || size > 65535)', 76: 'Write((ushort)size);', 77: 'Write((ushort)opcode);'},
    'NetBuffer.cs': {157: 'InternalWrite(&value, 2);', 232: 'value = BitConverter.ToUInt16(m_buffer, InternalSkip(2));'},
    'Assembly-CSharp.csproj': {10: '<CheckForOverflowUnderflow>False</CheckForOverflowUnderflow>'},
    'KConnection.cs': {272: 'if (readableSpace < 4)', 279: 'if (readableSpace < size)',
        285: 'm_inBuffer.Remove(4);', 286: 'm_inBuffer.Read(netPacket.GetBuffer(), 0, netPacket.GetSize());'},
    'SendDoubleBuffer.cs': {137: 'WritePacketHeader(pck.Opcode, 4 + readableSize);',
        138: 'WriteData(pck.GetBuffer(), pck.GetPosition(), readableSize);',
        148: 'WritePacketHeader(pck.Opcode, 4 + readableSize + count);', 150: 'WriteData(data, offset, count);',
        160: 'WritePacketHeader(pck.Opcode, 4 + readableSize2 + readableSize);',
        162: 'WriteData(data.GetBuffer(), data.GetPosition(), readableSize);',
        172: 'WritePacketHeader(pck.Opcode, 8 + readableSize2 + readableSize);',
        174: 'WritePacketHeader(data.Opcode, 4 + readableSize);'},
    'Session.cs': {164: 'if (packet.Opcode != 65535)', 178: 'packet.Read(out uint value);'},
}


def make_vectors():
    rows = []
    # Independent literal/struct arithmetic from the source statements above.
    # This helper is only a finite fixture writer, never an incremental parser.
    def vector(name, opcode, body, frame, recipe=None):
        row = dict(name=name, opcode=opcode, frameSha256=hashlib.sha256(frame).hexdigest())
        if len(frame) < 100:
            row.update(bodyHex=body.hex(), frameHex=frame.hex())
        else:
            row.update(bodyLength=len(body), frameLength=len(frame), recipe=recipe)
        rows.append(row)
    for op in (0, 1, 0x1234, 65535):
        vector('empty_' + str(op), op, b'', struct.pack('<HH', 4, op))
    for name, op, body in [('binary_single', 1, b'\x00'), ('binary_aabbcc', 0x1234, bytes.fromhex('aabbcc')),
                          ('binary_mixed', 0x1234, bytes.fromhex('00ff807f00aabbcc01'))]:
        vector(name, op, body, struct.pack('<HH', 4 + len(body), op) + body)
    pattern = lambda n: bytes((i * 73 + 19) & 255 for i in range(n))
    body = pattern(65531)
    vector('max_pattern', 65535, body, bytes.fromhex('ffffffff') + body, 'body[i]=(i*73+19)&255; i=0..65530')
    p = bytes.fromhex('dead' 'aabbcc')[2:]
    vector('unread_base', 0x1234, p, bytes.fromhex('07003412') + p)
    a = bytes.fromhex('99ff005588')[1:4]
    vector('append_raw_slice', 0x1234, p+a, bytes.fromhex('0a003412') + p+a)
    a = bytes.fromhex('88ff0055')[1:]
    vector('append_buffer_unread', 0x1234, p+a, bytes.fromhex('0a003412') + p+a)
    inner = bytes.fromhex('09080001ff')[2:]
    nested_body = p + bytes.fromhex('07007856') + inner
    vector('nested_unread', 0x1234, nested_body, bytes.fromhex('0e003412') + nested_body)
    inner = pattern(65524)
    nested_body = bytes([1,2,3]) + struct.pack('<HH', 65528, 0x5678) + inner
    vector('nested_max_pattern', 0x1234, nested_body, bytes.fromhex('ffff3412') + nested_body,
           'P=010203; I[i]=(i*73+19)&255; |I|=65524; inner header=f8ff7856')
    assert len(nested_body) == 65531
    return dict(originalRef=REF, scope='LE Windows/Linux x64 source-derived layout; not a network capture or original executable result', vectors=rows)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--check', action='store_true')
    parser.add_argument('--original-source-dir', type=Path)
    args = parser.parse_args()
    checks = []
    if args.original_source_dir:
        for name, expected in SOURCE_HASHES.items():
            raw = (args.original_source_dir / name).read_bytes()
            assert hashlib.sha256(raw).hexdigest() == expected, name + ': source hash mismatch'
            lines = raw.decode('utf-8-sig').splitlines()
            for number, text in EXACT_LINES.get(name, {}).items():
                assert lines[number-1].strip() == text, f'{name}:{number}: source assertion'
                checks.append(f'{name}:{number}')
    expected = make_vectors()
    output = HERE / 'source-golden.json'
    if args.check:
        assert json.loads(output.read_text()) == expected, 'Golden fixtures differ from independent source arithmetic'
    else:
        output.write_text(json.dumps(expected, indent=2) + '\n')
    test_source = (HERE / 'Program.cs').read_text()
    for forbidden in ('FrameCodec.EncodeJson', 'FrameCodec.WriteJsonAsync', '.Json<', 'WireJson.'):
        assert forbidden not in test_source, 'Application JSON path entered test source: ' + forbidden
    project = (HERE / 'OriginalPlainFrame.csproj').read_text()
    assert 'WireJsonOutOfScope' not in project and not (HERE/'WireJsonOutOfScope.cs').exists()
    print(json.dumps(dict(passed=True, vectors=len(expected['vectors']),
        originalSourceHashesVerified=bool(args.original_source_dir), exactSourceChecks=checks,
        sourceJsonCallsiteExclusion=True, shimUsed=False,
        scope='Python source fingerprints and finite independent golden arithmetic only; not C# execution'), indent=2))

if __name__ == '__main__':
    main()
