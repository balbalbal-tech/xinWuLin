"""Pinned data-only LZMA reconstruction. Never load, execute or emulate GS.

This is not a generic UPX unpacker. The exact source, headers, decoded blocks,
ELF layout and final bytes are mandatory. No network, install or shell command.
"""
from pathlib import Path
import argparse, hashlib, json, lzma, struct

PACKED_SHA = '882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884'
PACKED_BLOB = 'dc8bf07d56e203fba4999f2c08d2f87ad8c903cc'
DERIVED_SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
BUILD_ID = '89802bf6f9431c8a89b21b19955acd50bf4a07c7'
# Packed header, decoded size, compressed size, destination (None = not in ELF), SHA.
BLOCKS = [
    (0x100, 568, 171, 0, 'a23ad7d866b7b5eeb58ecd728ba388f5604327ba581982b90f4e3ed9efbb317b'),
    (0x1b7, 23184630, 3992091, 568, '9d3103b444d8e957e45e09353e4ff73672cc47ebbc3401a559258d03e81fd53a'),
    (0x3cebde, 3401728, 941774, 0x161c740, 'b0ff1f4a91fb2f13e26f242258a39d98bc9f6baa0f7980bc847ec66d9f39f589'),
    (0x4b56c5, 3089, 2022, None, 'ed43deb298a5116961e362455d09e1c7106784da8e36e92652cfef7a37e4bedc'),
    (0x4b5ecd, 3016, 793, 0x195af40, '2dc13cab435b9de3e81145ad336866bfbd3ec7f0a265af93d07d7679431dc797'),
]
sha = lambda b: hashlib.sha256(b).hexdigest()

def main():
    if not __debug__:
        raise RuntimeError('optimized Python unsupported: required verification assertions disabled')
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--packed', type=Path, required=True)
    parser.add_argument('--existing', type=Path, help='Compare an already materialized ELF as data')
    parser.add_argument('--output', type=Path, help='Create a new 0400 data file; never overwrite')
    args = parser.parse_args()
    packed = args.packed.read_bytes()
    assert len(packed) == 4940324 and sha(packed) == PACKED_SHA
    blob = hashlib.sha1(b'blob ' + str(len(packed)).encode() + b'\0' + packed).hexdigest()
    assert blob == PACKED_BLOB
    output = bytearray(26589960)
    receipts = []
    for position, size, compressed, destination, expected in BLOCKS:
        assert struct.unpack_from('<IIBBBB', packed, position) == (size, compressed, 14, 0, 0, 0)
        assert packed[position+12:position+14] == bytes.fromhex('1a03')
        decoder = lzma.LZMADecompressor(format=lzma.FORMAT_RAW, filters=[{
            'id': lzma.FILTER_LZMA1, 'dict_size': 1 << 26, 'lc': 3, 'lp': 0, 'pb': 2}])
        decoded = decoder.decompress(packed[position+14:position+12+compressed], max_length=size)
        assert len(decoded) == size and sha(decoded) == expected
        if destination is not None:
            assert 0 <= destination <= len(output)-size
            output[destination:destination+size] = decoded
        receipts.append(dict(packedHeaderOffset=hex(position), uncompressedBytes=size,
            compressedBytes=compressed, outputOffset=None if destination is None else hex(destination),
            method=14, filter=0, lc=3, lp=0, pb=2, sha256=expected))
    assert len(output) == 26589960 and sha(output) == DERIVED_SHA
    assert output[:6] == b'\x7fELF\x02\x01'
    elf_type, machine = struct.unpack_from('<HH', output, 16)
    entry, phoff, shoff = struct.unpack_from('<QQQ', output, 24)
    phsize, phcount, shsize, shcount = struct.unpack_from('<HHHH', output, 54)
    assert (elf_type, machine, entry, phoff, shoff, phsize, phcount, shsize, shcount) == (
        2, 62, 0x44c2f0, 64, 0x195b148, 56, 9, 64, 39)
    segments = [struct.unpack_from('<IIQQQQQQ', output, phoff+i*phsize) for i in range(phcount)]
    loads = [(offset, size) for kind, flags, offset, va, pa, size, memsize, align in segments if kind == 1]
    assert loads == [(0, 0x161c72e), (0x161c740, 0x33e800)]
    assert output[0x161c72e:0x161c740] == bytes(18)
    assert loads[-1][0]+loads[-1][1] == BLOCKS[-1][3]
    build_ids = []
    for i in range(shcount):
        section = struct.unpack_from('<IIQQQQIIQQ', output, shoff+i*shsize)
        if section[1] != 7:  # SHT_NOTE
            continue
        offset, length = section[4:6]
        cursor, end = offset, offset+length
        while cursor < end:
            namesize, descsize, kind = struct.unpack_from('<III', output, cursor)
            cursor += 12
            name = output[cursor:cursor+namesize]
            cursor += (namesize+3) & ~3
            desc = output[cursor:cursor+descsize]
            cursor += (descsize+3) & ~3
            assert cursor <= end
            if name == b'GNU\0' and kind == 3:
                build_ids.append(desc.hex())
    assert build_ids == [BUILD_ID]
    if args.existing:
        assert args.existing.read_bytes() == output
    if args.output:
        with args.output.open('xb') as stream:
            stream.write(output)
        args.output.chmod(0o400)
    print(json.dumps(dict(status='PASS_EXACT_STATIC_RECONSTRUCTION',
        source=dict(repository='balbalbal-tech/gs', revision='5988037fa7f800370581c30c23d3b12a37655a9c',
                    path='SO2GameSvrD', bytes=len(packed), sha256=PACKED_SHA, gitBlob=blob),
        derived=dict(bytes=len(output), sha256=DERIVED_SHA, gnuBuildId=BUILD_ID,
                     elfClass=64, endian='little', machine='x86-64', entry=hex(entry)),
        blocks=receipts, allFivePackedBlocksDecoded=True, originalFileBlocksPlaced=4,
        extraDecodedBlockNotAssignedOriginalFileOffset=True, zeroFilledAlignmentGapBytes=18,
        existingBytesCompared=bool(args.existing), outputCreated=bool(args.output),
        originalExecuted=False, originalCodeEmulated=False), indent=2))

if __name__ == '__main__':
    main()
