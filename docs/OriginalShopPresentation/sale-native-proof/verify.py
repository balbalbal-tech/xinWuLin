#!/usr/bin/env python3
"""Verify archived evidence against explicitly supplied bytes. Never execute ELF."""
import argparse
import hashlib
import json
import struct
from pathlib import Path


def sha(data):
    return hashlib.sha256(data).hexdigest()


def bounded(path, limit):
    with path.open('rb') as f:
        data = f.read(limit + 1)
    if len(data) > limit:
        raise ValueError('input exceeds evidence budget')
    return data


def verify(source_dir, unpacked):
    here = Path(__file__).resolve().parent
    proof = json.loads((here / 'native-evidence.json').read_text())
    stock = json.loads((here / 'sale30-source-rows.json').read_text())
    original = bounded(source_dir / 'SO2GameSvrD', 5 * 1024 * 1024)
    if sha(original) != proof['decoderProof']['sourceSha256']:
        raise ValueError('original executable pin')
    binary = bounded(unpacked, 27 * 1024 * 1024)
    if len(binary) != proof['unpackedBytes'] or sha(binary) != proof['unpackedSha256']:
        raise ValueError('unpacked executable pin')
    for b in proof['decoderProof']['blocks']:
        start = int(b['outputOffset'], 16)
        if sha(binary[start:start+b['uncompressedBytes']]) != b['sha256']:
            raise ValueError('decoded block pin')
    for s in proof['slices']:
        expected = bytes.fromhex(s['hex'])
        start = int(s['fileOffset'], 16)
        if binary[start:start+len(expected)] != expected or sha(expected) != s['sha256']:
            raise ValueError('instruction slice pin')
    r = proof['registration']
    if binary[int(r['stringFileOffset'],16):int(r['stringFileOffset'],16)+5] != b'Sale\0':
        raise ValueError('registration name')
    if struct.unpack_from('<QQ', binary, int(r['pairFileOffset'],16)) != (int(r['stringVirtualAddress'],16),int(r['functionVirtualAddress'],16)):
        raise ValueError('registration function')
    v = proof['tabIntegerVtable']
    if struct.unpack_from('<Q', binary, int(v['vtableVirtualAddress'],16)-0x600000+v['objectVptrOffset']+v['slot'])[0] != int(v['target'],16):
        raise ValueError('table vtable slot')
    inputs = {}
    for name, p in proof['sources'].items():
        data = bounded(source_dir / name, 1024 * 1024)
        blob = hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()
        if len(data) != p['bytes'] or sha(data) != p['sha256'] or blob != p['gitBlob']:
            raise ValueError('source pin: '+name)
        inputs[name] = data
    rows = inputs['buysell.txt'].splitlines(keepends=True)
    goods = inputs['goods.txt'].splitlines(keepends=True)
    row = rows[stock['saleArgument']]
    if stock['nativeShopIndex'] != stock['saleArgument']-1 or stock['buysellPhysicalLine'] != stock['saleArgument']+1:
        raise ValueError('shop indexing')
    if row.hex() != stock['buysellRowWithTerminatorHex'] or sha(row) != stock['buysellRowWithTerminatorSha256']:
        raise ValueError('stock source row')
    slots = row.rstrip(b'\r\n').split(b'\t')
    positive = [(i,int(v)) for i,v in enumerate(slots) if v]
    if len(slots) != stock['columnCount'] or len(positive) != stock['nonemptySourceSlots'] or len(positive) != len(stock['stockSlots']):
        raise ValueError('stock coverage')
    for (slot, ref), entry in zip(positive, stock['stockSlots']):
        if ref <= 0 or (entry['slotIndex'],entry['sourceGoodsReference'],entry['nativeGoodsArrayIndex'],entry['goodsPhysicalLine']) != (slot,ref,ref-1,ref+1):
            raise ValueError('goods indexing')
        raw = goods[ref]
        cells = raw.rstrip(b'\r\n').decode('gbk').split('\t')
        if raw.hex() != entry['rowWithTerminatorHex'] or sha(raw) != entry['rowWithTerminatorSha256'] or cells != entry['cells']:
            raise ValueError('goods source row')
        if entry['quantityWasDefaulted'] != (cells[6]=='') or entry['quantityFromColumn7'] != (1 if cells[6]=='' else int(cells[6])):
            raise ValueError('quantity default')
    return {'sourceRowsVerified':len(positive),'canTransact':False,'originalExecuted':False,'unpackedExecuted':False}


if __name__ == '__main__':
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source-dir',type=Path,required=True)
    parser.add_argument('--unpacked',type=Path,required=True)
    args=parser.parse_args()
    print(json.dumps(verify(args.source_dir,args.unpacked),ensure_ascii=False))
