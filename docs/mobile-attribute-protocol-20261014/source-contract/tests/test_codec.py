import hashlib
import json
import pathlib
import random
import struct
import sys
import unittest

ROOT = pathlib.Path(__file__).resolve().parents[1]
sys.path.insert(0, str(ROOT))
from mobile_attribute_codec import (Guid8, SCHEMAS, Value, Update, ContractError,
    make_bulk, make_single, encode_body, decode_body, decode_prefix,
    encode_normal_frame, decode_normal_frame, signed_bits, project_hp_pairs)

G = Guid8(bytes.fromhex('443322110b00cdab'))

# Independent source formula: enumerate each property index, inspect its raw mask
# bit, then manually assemble little-endian integers. No codec helper dependency.
def source_formula(opcode, body, count):
    width = 4 if opcode in (84, 86) else 8
    if opcode in (84, 85):
        mask_size = (count >> 3) + (1 if count & 7 else 0)
        indices = [n for n in range(count) if (body[8 + (n >> 3)] >> (n & 7)) & 1]
        start = 8 + mask_size
    else:
        indices = [body[8] + body[9] * 256]
        start = 10
    result = []
    for i, index in enumerate(indices):
        raw = sum(body[start + i * width + k] * (256 ** k) for k in range(width))
        signed = raw if raw < 2 ** (width * 8 - 1) else raw - 2 ** (width * 8)
        result.append((index, raw, signed))
    events = [i + (1000 if opcode == 85 else 0) for i in indices] if opcode in (84, 85) else []
    return result, events, start + len(indices) * width


class CodecTests(unittest.TestCase):
    def test_source_identity(self):
        for item in json.loads((ROOT / 'source-index.json').read_text()):
            b = (ROOT / 'source' / item['path']).read_bytes()
            self.assertEqual(hashlib.sha256(b).hexdigest(), item['sha256'])
            self.assertEqual(hashlib.sha1(b'blob ' + str(len(b)).encode() + b'\0' + b).hexdigest(), item['git_blob_sha1'])
        for item in json.loads((ROOT / 'gs-source-index.json').read_text()):
            self.assertEqual(hashlib.sha256((ROOT / 'evidence/gs' / item['path']).read_bytes()).hexdigest(), item['sha256'])

    def test_guid_exact_union(self):
        self.assertEqual(G.components, (0x11223344, 11, 0xabcd))
        self.assertEqual(G.raw_u64_le, 0xabcd000b11223344)
        self.assertEqual(Guid8.from_components(0x11223344, 11, 0xabcd), G)
        for b in (b'\0' * 8, b'\xff' * 8, bytes(range(8))):
            g = Guid8(b)
            self.assertEqual(Guid8.from_components(*g.components).raw, b)
        for b in (b'', b'\0' * 7, b'\0' * 9):
            with self.assertRaises(ContractError): Guid8(b)
        self.assertNotEqual(G, Guid8.from_components(0x11223344, 11, 0))

    def test_handwritten_golden_bulk64(self):
        # HP=-1, maxHP=INT64_MIN, player 80 fields -> 10 mask bytes.
        golden = bytes.fromhex('26005500443322110b00cdab18000000000000000000ffffffffffffffff0000000000000080')
        packet = make_bulk(85, G, 11, [(4, 0x8000000000000000), (3, 0xffffffffffffffff)])
        self.assertEqual(encode_normal_frame(packet), golden)
        self.assertEqual(decode_normal_frame(golden, 11), packet)
        self.assertEqual(packet.callback_ids, (1003, 1004))
        self.assertEqual([v.signed(64) for v in packet.values], [-1, -(1 << 63)])

    def test_handwritten_golden_bulk32_floatbits(self):
        # Unit speed9 stores 1.0's float bits, not integer value1 conversion.
        golden = bytes.fromhex('15005400443322110b00cdab00020000000000803f')
        packet = make_bulk(84, G, 11, [(9, 0x3f800000)])
        self.assertEqual(encode_normal_frame(packet), golden)
        self.assertEqual(decode_normal_frame(golden, 11), packet)
        self.assertEqual(packet.callback_ids, (9,))

    def test_handwritten_golden_single(self):
        p86 = make_single(86, G, 11, 37, 0x80000000)
        p87 = make_single(87, G, 11, 79, 0xffffffffffffffff)
        self.assertEqual(encode_normal_frame(p86).hex(), '12005600443322110b00cdab250000000080')
        self.assertEqual(encode_normal_frame(p87).hex(), '16005700443322110b00cdab4f00ffffffffffffffff')
        self.assertEqual(p86.callback_ids, ())
        self.assertEqual(p87.callback_ids, ())

    def test_all_schema_boundaries(self):
        expected = {2:(4,3),3:(4,3),4:(4,3),6:(23,24),7:(23,21),8:(23,21),9:(24,24),10:(25,24),11:(38,80),12:(39,81),13:(38,80)}
        self.assertEqual(SCHEMAS, expected)
        for t, counts in expected.items():
            for opcode in (84,85,86,87):
                bits = 32 if opcode in (84,86) else 64
                count = counts[0 if bits == 32 else 1]
                for index in range(count):
                    for raw in (0,1,(1 << (bits-1))-1,1 << (bits-1),(1 << bits)-1):
                        p = make_bulk(opcode, G, t, [(index,raw)]) if opcode < 86 else make_single(opcode,G,t,index,raw)
                        b = encode_body(p)
                        self.assertEqual(decode_body(opcode,b,t),p)
                        ref,events,consumed = source_formula(opcode,b,count)
                        self.assertEqual(ref,[(index,raw,p.values[0].signed(bits))])
                        self.assertEqual(tuple(events),p.callback_ids)
                        self.assertEqual(consumed,len(b))

    def test_random_sparse_dense_and_raw_nan(self):
        rng = random.Random(0x20261014)
        for _ in range(4000):
            t = rng.choice(tuple(SCHEMAS)); opcode = rng.choice((84,85)); bits = 32 if opcode==84 else 64
            count = SCHEMAS[t][0 if bits==32 else 1]
            n = rng.randrange(count+1)
            indices = rng.sample(range(count), n)
            entries = [(i,rng.getrandbits(bits)) for i in indices]
            p = make_bulk(opcode,G,t,entries); b=encode_body(p)
            self.assertEqual(decode_body(opcode,b,t),p)
            actual,events,consumed=source_formula(opcode,b,count)
            self.assertEqual(actual,[(v.index,v.raw,v.signed(bits)) for v in p.values])
            self.assertEqual(events,list(p.callback_ids)); self.assertEqual(consumed,len(b))
        for raw in (0x7f800001,0x7fc01234,0xffc01234,0x80000000,0x7f800000):
            p=make_bulk(84,G,11,[(9,raw)])
            self.assertEqual(decode_body(84,encode_body(p),11).values[0].raw,raw)
        for raw in (0x7ff0000000000001,0x7ff8000000000123,0xfff8000000000123,0x8000000000000000):
            p=make_bulk(85,G,11,[(15,raw)])
            self.assertEqual(decode_body(85,encode_body(p),11).values[0].raw,raw)

    def test_padding_bits_preserved_and_not_values(self):
        for t,counts in SCHEMAS.items():
            for opcode in (84,85):
                count=counts[opcode-84]
                if count % 8 == 0: continue
                mask=bytearray((count+7)//8); mask[-1]=((1 << (8-count%8))-1) << (count%8)
                body=G.raw+bytes(mask)
                p=decode_body(opcode,body,t)
                self.assertEqual(p.values,()); self.assertEqual(encode_body(p),body)
                with self.assertRaises(ContractError): decode_body(opcode,body+b'\0'*8,t)

    def test_truncation_every_byte_and_trailing(self):
        for opcode in (84,85,86,87):
            p=make_bulk(opcode,G,11,[(0,1),(37 if opcode==84 else 79,2)]) if opcode<86 else make_single(opcode,G,11,0,1)
            b=encode_body(p)
            for i in range(len(b)):
                with self.assertRaises(ContractError): decode_body(opcode,b[:i],11)
            with self.assertRaises(ContractError): decode_body(opcode,b+b'X',11)
            parsed,n=decode_prefix(opcode,b+b'X',11)
            self.assertEqual(parsed,p); self.assertEqual(n,len(b))
            f=encode_normal_frame(p)
            with self.assertRaises(ContractError): decode_normal_frame(f+b'X',11)
            with self.assertRaises(ContractError): decode_normal_frame(f[:3],11)

    def test_bad_indices_masks_and_width(self):
        for op in (86,87):
            with self.assertRaises(ContractError): decode_body(op,G.raw+b'\xff\xff'+b'\0'*8,11)
            with self.assertRaises(ContractError): make_single(op,G,11,65535,0)
        with self.assertRaises(ContractError): make_bulk(84,G,11,[(3,1),(3,2)])
        with self.assertRaises(ContractError): make_bulk(84,G,11,[(38,1)])
        with self.assertRaises(ContractError): make_bulk(85,G,11,[(80,1)])
        with self.assertRaises(ContractError): make_bulk(84,G,11,[(0,-1)])
        with self.assertRaises(ContractError): make_bulk(84,G,11,[(0,1 << 32)])
        with self.assertRaises(ContractError): make_bulk(85,G,11,[(0,1 << 64)])
        with self.assertRaises(ContractError): make_bulk(84,G,5,[])
        with self.assertRaises(ContractError): decode_body(83,b'',11)
        with self.assertRaises(ContractError): encode_body(Update(84,G,11,(Value(1,1),),b'\1'*5))
        with self.assertRaises(ContractError): signed_bits(1<<31,32)
        self.assertEqual(signed_bits(-1,64),(1<<64)-1)

    def test_hp_projection_complete_join_and_order(self):
        for slot,hi,lo,index in ((1,0x12,0x13,3),(2,0x10,0x11,4)):
            for raw in (0,1,65535,65536,0x12345678,0x7fffffff):
                pairs=[(hi,raw>>16),(lo,raw&65535)]
                p=project_hp_pairs(G,11,slot,'self',pairs)
                self.assertEqual(p.unmapped_pairs,())
                self.assertEqual(len(p.updates),1)
                self.assertEqual(p.updates[0].values,(Value(index,raw),))
                self.assertEqual(p.updates[0].callback_ids,(1000+index,))
                self.assertEqual(decode_normal_frame(encode_normal_frame(p.updates[0]),11),p.updates[0])
        p=project_hp_pairs(G,11,1,'self',[(0x12,1),(0x13,2),(0x16,3),(0x17,4)])
        self.assertEqual(p.unmapped_pairs,((0x16,3),(0x17,4)))
        self.assertEqual(p.updates[0].values[0].raw,65538)
        p=project_hp_pairs(G,11,2,'self',[(0x18,0x1234),(0x19,0xabcd)])
        self.assertEqual(p.updates,());self.assertEqual(len(p.unmapped_pairs),2)

    def test_hp_projection_does_not_invent_semantics(self):
        bad=[(1,'aoi',[(0x12,0),(0x13,1)]),(0,'self',[(0x12,0),(0x13,1)]),
             (1,'self',[(0x12,0x8000),(0x13,0)]),(1,'self',[(0x12,0)]),
             (1,'self',[(0x13,1)]),(1,'self',[(0x12,0),(0x40,1),(0x13,2)]),
             (1,'self',[(0x12,0),(0x13,1),(0x12,0),(0x13,1)])]
        for slot,route,pairs in bad:
            with self.assertRaises(ContractError): project_hp_pairs(G,11,slot,route,pairs)
        with self.assertRaises(ContractError): project_hp_pairs(G,10,1,'self',[(0x12,0),(0x13,1)])
        # Consumed source pairs are not mutated, and unknown values are not discarded.
        pairs=[(0xa,1),(0xe,2),(0xf,3)]
        p=project_hp_pairs(G,11,1,'self',pairs)
        self.assertEqual(p.unmapped_pairs,tuple(pairs)); self.assertEqual(p.updates,())

if __name__ == '__main__': unittest.main(verbosity=2)
