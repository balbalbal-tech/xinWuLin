#!/usr/bin/env python3
"""Own pure mathematical models and synthetic bytes only; no native execution/clock/network."""
import json,random
from pathlib import Path
MASK=(1<<32)-1
A=0x343fd
C=0x269ec3
ADD=0x2e6d2399
XOR=0x2e6d23cf
checks=0
def check(ok,why):
    global checks
    checks+=1
    if not ok:raise AssertionError(why)
def step(state):return (state*A+C)&MASK
def reference_step(state):
    total=C
    for bit in range(32):
        if state&(1<<bit):total+=214013<<bit
    return total%(1<<32)
def outer_swap(state):return ((state>>24)|(state<<24)|(state&0x00ffff00))&MASK
def reference_outer_swap(state):
    b=state.to_bytes(4,'little')
    return int.from_bytes(bytes([b[3],b[1],b[2],b[0]]),'little')
def encode(state):return (((~outer_swap(state)&MASK)+ADD)&MASK)^XOR
def decode(wire):return outer_swap(~((wire^XOR)-ADD)&MASK)
def synthetic_payload(mode,outgoing,incoming,fill=0xa5):
    # Filler is deliberately synthetic, never native heap data or a recovered value.
    p=bytearray([fill]*(32 if mode==1 else 42));p[0]=0x20;p[1]=0
    if mode==1:
        p[8:12]=(~outgoing&MASK).to_bytes(4,'little');p[12:16]=(~incoming&MASK).to_bytes(4,'little')
    else:
        p[17:21]=encode(outgoing).to_bytes(4,'little');p[8:12]=encode(incoming).to_bytes(4,'little')
    return p
def project_receiver_fields(mode,p):
    # Projection of the bounded receiver's field checks only. Not recv, wrapper
    # construction, setup completion, payload decoding or authentication.
    required=32 if mode==1 else 42
    if len(p)!=required or p[0]!=0x20 or p[1]!=0:return None
    if mode==1:
        return (~int.from_bytes(p[12:16],'little')&MASK,~int.from_bytes(p[8:12],'little')&MASK)
    return (decode(int.from_bytes(p[8:12],'little')),decode(int.from_bytes(p[17:21],'little')))
def main():
    rng=random.Random(0x4a75cb)
    vectors=[0,1,0xffffffff,0x80000000,0x7fffffff,0x01020304,0xdeadbeef]+[1<<i for i in range(32)]+[rng.getrandbits(32) for _ in range(4096)]
    for state in list(range(65536))+vectors:
        check(step(state)==reference_step(state),'full32-bit recurrence')
    for state in vectors:
        check(outer_swap(state)==reference_outer_swap(state),'only first/last bytes exchange')
        check(decode(encode(state))==state,'mode0 arithmetic inverse')
        check(encode(decode(state))==state,'inverse is full32-bit bijection')
    clock_inputs=[-(1<<63),-1,0,1,(1<<31)-1,1<<31,(1<<32)-1,1<<32,(1<<32)+1,(1<<63)-1]
    for supplied_seconds in clock_inputs:
        seed=supplied_seconds&MASK
        first=step(seed);second=step(first)
        check(first==reference_step(seed) and second==reference_step(reference_step(seed)),'first time low32 then two successive advances')
    check(step(0)>0x7fff,'source result is not a truncated conventional rand output')
    pair=(0x01234567,0x89abcdef)
    invariance={}
    for mode in [0,1]:
        p=synthetic_payload(mode,*pair);expected=(pair[1],pair[0]);check(project_receiver_fields(mode,p)==expected,'peer direction reverses scalar states')
        unknown=list(range(2,8))+list(range(16,32)) if mode==1 else list(range(2,8))+list(range(12,17))+list(range(21,42))
        changed=0
        for index in unknown:
            original=p[index]
            for value in range(256):
                p[index]=value;check(project_receiver_fields(mode,p)==expected,'unread byte has no effect on bounded receiver projection');changed+=1
            p[index]=original
        for index in [0,1]:
            for value in range(256):
                q=p.copy();q[index]=value
                valid=value==(0x20 if index==0 else 0)
                check((project_receiver_fields(mode,q) is not None)==valid,'exact marker requirements')
        for length in range(70):
            q=(p+bytearray(70))[:length]
            check((project_receiver_fields(mode,q) is not None)==(length==len(p)),'exact payload size')
        for _ in range(256):
            q=p.copy()
            for i in unknown:q[i]=rng.randrange(256)
            check(project_receiver_fields(mode,q)==expected,'combined synthetic unread-byte changes are irrelevant')
        zeros=synthetic_payload(mode,*pair,fill=0)
        check(project_receiver_fields(mode,zeros)==expected,'NEW zero policy compatible with this field consumer')
        invariance[str(mode)]={'unwrittenBytes':len(unknown),'exhaustiveSingleBytePerturbations':changed,'combinedSyntheticFills':256}
    for state_offset in [8,17]:
        for bit in range(32):
            p=synthetic_payload(0,*pair);p[state_offset+bit//8]^=1<<(bit%8)
            check(project_receiver_fields(0,p)!=(pair[1],pair[0]),'every encoded state bit affects recovered states; no validation beyond these fields claimed')
    for a,b in zip(vectors,vectors[1:]):
        p=synthetic_payload(0,a,b)
        check(project_receiver_fields(0,p)==(b,a),'independent synthetic state pairs')
    p=synthetic_payload(0,*pair,fill=0);projection=(len(p)+2).to_bytes(2,'little')+p
    check(len(projection)==44 and projection[:2]==b'\x2c\x00','42 payload plus2 total-length header')
    check(project_receiver_fields(0,projection[2:])==(pair[1],pair[0]),'wire layout projection excludes header from payload')
    result={'assertions':checks,'recurrenceInputCount':65536+len(vectors),'stateVectorCount':len(vectors),'syntheticClockInputCount':len(clock_inputs),'receiverInvariance':invariance,'scope':'pure source-field arithmetic and consumption projection, not full native receiver execution','nativeExecuted':False,'actualClockSampled':False,'globalStateRead':False,'networkingPerformed':False,'externalClientCompatibilityProved':False}
    Path(__file__).with_name('pure-math-results.json').write_text(json.dumps(result,indent=2)+'\n')
    print(json.dumps(result,sort_keys=True))
if __name__=='__main__':main()
