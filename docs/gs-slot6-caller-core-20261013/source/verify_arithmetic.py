#!/usr/bin/env python3
"""Test hand-transcribed integer formulas; never execute/emulate the original ELF."""
import argparse,hashlib,json,random
from pathlib import Path
ROOT=Path(__file__).resolve().parent

def i32(v):
    v &= 0xffffffff
    return v if v < 0x80000000 else v - 0x100000000

def s16(v):
    v &= 0xffff
    return v if v < 0x8000 else v - 0x10000

def source_formula(raw):
    n=i32(raw)
    signed_product=n*i32(0x88888889)
    high=i32((signed_product >> 32) & 0xffffffff)
    high_plus_n=i32(high+n)
    quotient=(high_plus_n >> 5) - (n >> 31)
    capped=32000 if quotient > 32000 else quotient
    return quotient,capped

def independent_divide(raw):
    n=i32(raw)
    quotient=abs(n)//60
    if n<0:quotient=-quotient
    return quotient,min(quotient,32000)

def main():
    p=argparse.ArgumentParser();p.add_argument('--capture',action='store_true');args=p.parse_args()
    golden_inputs=[-2147483648,-2147483647,-1966200,-1966140,-1966139,-1966081,-1966080,-1966079,-1920060,-1920000,-65536,-32769,-32768,-121,-120,-119,-61,-60,-59,-1,0,1,59,60,61,119,120,121,32767,32768,65535,65536,1919939,1919940,1919999,1920000,1920059,1920060,1920061,2147483646,2147483647]
    goldens=[]
    for n in golden_inputs:
        q,v=source_formula(n);assert (q,v)==independent_divide(n)
        goldens.append(dict(input_i32=n,input_raw32=f'{n&0xffffffff:08x}',quotient_i32=q,capped_i32=v,
            helper_raw32=f'{v&0xffffffff:08x}',cache_raw16=f'{v&0xffff:04x}',wire_value16=f'{v&0xffff:04x}',
            cache_next_compare_i32=s16(v),stable_repeats_after_success=(s16(v)!=v)))
    # Every remainder around selected quotient boundaries, plus deterministic
    # raw32 samples. The mathematical full-domain argument is in REPORT.md.
    selected_q=[-35791394,-35791393,-65537,-65536,-32770,-32769,-32768,-32767,-32001,-32000,-1,0,1,31999,32000,32001,32767,32768,65535,65536,35791392,35791393,35791394]
    count=0
    for q in selected_q:
        for remainder in range(-61,62):
            n=q*60+remainder
            if -2147483648<=n<=2147483647:
                assert source_formula(n)==independent_divide(n),(n,source_formula(n),independent_divide(n));count+=1
    rng=random.Random(0x530fb6)
    for _ in range(300000):
        n=rng.randrange(0x100000000)
        assert source_formula(n)==independent_divide(n);count+=1
    for n in range(-65536,65537):
        assert source_formula(n)==independent_divide(n);count+=1
    path=ROOT/'ARITHMETIC_GOLDENS.json'
    data=dict(scope='Source-formula goldens, not captured GS trace or production test',goldens=goldens)
    if args.capture:path.write_text(json.dumps(data,indent=2)+'\n')
    else:assert data==json.loads(path.read_text())
    print(json.dumps(dict(result='PASS',scope='Hand-transcribed integer formula against independent truncation division; no GS execution/emulation or production coverage',deterministic_compared_inputs=count,golden_inputs=len(goldens),golden_sha256=hashlib.sha256(path.read_bytes()).hexdigest(),proof='REPORT.md signed /60 algebra'),indent=2))
if __name__=='__main__':main()
