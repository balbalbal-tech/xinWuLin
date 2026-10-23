#!/usr/bin/env python3
"""Offline integer instruction model. Never loads or executes the original ELF."""
import argparse
import json
from pathlib import Path
import random

MASK = (1 << 32) - 1

def s32(value):
    value &= MASK
    return value - (1 << 32) if value & (1 << 31) else value

def div10000_instruction(eax):
    # signed imul edx (EDX:EAX), sar edx,12, subtract original sign word.
    eax = s32(eax)
    signed_product = eax * 0x68DB8BAD
    edx = s32((signed_product & ((1 << 64) - 1)) >> 32)
    return s32((edx >> 12) - (eax >> 31))

def instruction(attributes):
    hp, mp, ha, ma, hr, mr = attributes
    if hp > 200000:  # signed cmp/setg
        ebx = s32(div10000_instruction(hp) * hr)
    else:
        ebx = div10000_instruction(s32(hp * hr))
    life = s32(ebx + ha)  # lea low 32 bits
    if hr > 0 and life == 0:
        life = 1
    neili = s32(div10000_instruction(s32(mp * mr)) + ma)
    if mr > 0 and neili == 0:
        neili = 1
    return [life, neili]

def trunc(value):
    return (abs(value) // 10000) * (-1 if value < 0 else 1)

def expression(attributes):
    hp, mp, ha, ma, hr, mr = attributes
    h = s32(s32(trunc(hp) * hr) + ha) if hp > 200000 else s32(trunc(s32(hp * hr)) + ha)
    m = s32(trunc(s32(mp * mr)) + ma)
    return [1 if hr > 0 and h == 0 else h, 1 if mr > 0 and m == 0 else m]

def cases():
    named = [
        ('zero', [0,0,0,0,0,0]),
        ('absolute-only', [100,100,7,9,0,0]),
        ('positive-tiny-promotes', [1,1,0,0,1,1]),
        ('negative-tiny-no-promotion', [1,1,0,0,-1,-1]),
        ('cancel-positive-ratio-promotes', [10000,10000,-1,-1,1,1]),
        ('negative-total-not-clamped', [10000,10000,-2,-2,1,1]),
        ('hp-threshold-low', [200000,200000,0,0,12345,12345]),
        ('hp-threshold-high', [200001,200001,0,0,12345,12345]),
        ('hp-high-loses-remainder', [209999,209999,0,0,123,123]),
        ('product-wrap', [200000,200000,0,0,2147483647,2147483647]),
        ('addition-wrap', [10000,10000,2147483647,2147483647,1,1]),
        ('negative-overflow-wrap', [10000,10000,-2147483648,-2147483648,-1,-1]),
        ('signed-min', [-2147483648,-2147483648,0,0,1,1]),
        ('high-multiply-wrap', [2147483647,2147483647,0,0,2147483647,2147483647]),
    ]
    edge = [-2147483648,-2147483647,-200001,-10001,-10000,-9999,-1,0,1,9999,10000,10001,199999,200000,200001,2147483646,2147483647]
    for i, maximum in enumerate(edge):
        for j, ratio in enumerate(edge):
            named.append((f'edge-{i}-{j}', [maximum,maximum,0,0,ratio,ratio]))
    return named

def payload():
    vectors=[]
    for name,a in cases():
        result=instruction(a)
        assert result==expression(a), name
        vectors.append({'name':name,'attributes':a,'rawDeltas':result})
    return {'schema':'source-recovery-raw-delta-v1','generator':'offline x86 integer instruction model; NOT native execution','vectors':vectors}

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--write-new',type=Path)
    args=parser.parse_args()
    data=(json.dumps(payload(),ensure_ascii=False,indent=2)+'\n').encode()
    if args.write_new:
        with args.write_new.open('xb') as stream: stream.write(data)
    else:
        assert Path(__file__).with_name('vectors.json').read_bytes()==data, 'vector_bytes'
    rng=random.Random(20261023)
    for _ in range(100000):
        a=[rng.randrange(-(1<<31),1<<31) for _ in range(6)]
        assert instruction(a)==expression(a)
    print(f'PASS {len(cases())} fixed vectors and 100000 seeded model comparisons; not exhaustive proof or C#/native execution')

if __name__=='__main__': main()
