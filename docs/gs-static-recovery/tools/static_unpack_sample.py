#!/usr/bin/env python3
"""Data-only decoder for exactly one authorized GS input; never loads/runs it.

Reconstructed from the preserved five-block static-unpack manifest. This is
not a general UPX implementation. The output and all blocks are hash checked.
"""
import argparse
import hashlib
import json
import lzma
from pathlib import Path
import struct


def unpack(source, destination):
    root = Path(__file__).resolve().parents[1]
    metadata = json.loads((root / 'provenance/static-unpack-original.json').read_text())
    data = source.read_bytes()
    if hashlib.sha256(data).hexdigest() != metadata['sourceSha256']:
        raise ValueError('Input is not the pinned sample')
    if source.resolve() == destination.resolve():
        raise ValueError('Refusing to overwrite the input')
    if destination.exists():
        raise ValueError('Choose a new output path; existing files are not overwritten')
    output = bytearray(metadata['outputSize'])
    for block in metadata['blocks']:
        pos = int(block['packedHeaderOffset'], 16)
        size, compressed, method, filt, _, _ = struct.unpack_from('<IIBBBB', data, pos)
        if (size, compressed, method, filt) != (block['uncompressedBytes'], block['compressedBytes'], 14, 0):
            raise ValueError('Unexpected block header')
        payload = data[pos + 12:pos + 12 + compressed]
        decoder = lzma.LZMADecompressor(format=lzma.FORMAT_RAW, filters=[{
            'id': lzma.FILTER_LZMA1, 'dict_size': 1 << 26,
            'lc': block['lc'], 'lp': block['lp'], 'pb': block['pb']}])
        decoded = decoder.decompress(payload[2:], max_length=size)
        if len(decoded) != size or hashlib.sha256(decoded).hexdigest() != block['sha256']:
            raise ValueError('Decoded block does not match preserved evidence')
        start = int(block['outputOffset'], 16)
        output[start:start + size] = decoded
    if hashlib.sha256(output).hexdigest() != metadata['outputSha256']:
        raise ValueError('Output fingerprint differs')
    if hashlib.sha256(source.read_bytes()).hexdigest() != metadata['sourceSha256']:
        raise ValueError('Input changed while reading')
    with destination.open('xb') as stream:
        stream.write(output)
    print(metadata['outputSha256'], destination)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('source', type=Path)
    parser.add_argument('destination', type=Path)
    args = parser.parse_args()
    unpack(args.source, args.destination)
