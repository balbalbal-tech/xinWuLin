#!/usr/bin/env python3
"""Independent, pinned-corpus-only integer audit. No game, native ELF or RNG execution."""
from pathlib import Path
import collections, hashlib, json, sys
raw=Path(sys.argv[1]).read_bytes()
sha=lambda b:hashlib.sha256(b).hexdigest()
assert sha(raw)=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47'
counts=collections.Counter();examples=[];positive_cleared=[];projection=[]
rows=raw.decode('gbk').split('\r\n')
for line,text in enumerate(rows[1:],2):
    if not text:continue
    cells=text.split('\t');assert len(cells)==54
    counts['rows']+=1;total=0
    for slot in range(4):
        values=cells[25+3*slot:28+3*slot]
        # Independently verify this corpus is only whitespace/optional-sign decimal integers.
        for value in values:
            assert all(ord(c)<128 for c in value)
            clean=value.strip(' \t\r\n\v\f')
            digits=clean[1:] if clean[:1] in ('+','-') else clean
            assert not clean or (digits and all('0'<=c<='9' for c in digits))
            assert len(value)<=31
        parsed=[int(v.strip() or '0') for v in values]
        assert all(-2147483648<=v<=2147483647 for v in parsed)
        sid,level,weight=parsed[0]&65535,parsed[1]&65535,parsed[2]&255
        assert parsed[0]==sid  # All pinned IDs survive WORD narrowing unchanged.
        clear=sid==0 or level==0
        if parsed[0]>0:counts['positiveRawIdReferences']+=1
        if clear and parsed[0]>0:
            assert sid>0 and level==0 and values[1]=='' and values[2]==''
            positive_cleared.append(dict(line=line,name=cells[0],slot=slot+1,rawId=values[0],rawLevel=values[1],rawChance=values[2],storedId=sid,storedLevel=level,storedChance=weight))
        ai=0 if clear else sid if sid<32768 else sid-65536
        al=0 if clear else level if level<32768 else level-65536
        aw=0 if clear else weight if weight<128 else weight-256
        counts['slots']+=1;counts['cleared' if clear else 'copied']+=1
        if clear and weight!=0:counts['zeroIdOrLevelWithChance']+=1
        if aw<0:
            counts['negativeCopiedWeights']+=1
            examples.append(dict(line=line,name=cells[0],slot=slot+1,rawChance=values[2],storedByte=weight,actorWeight=aw))
        total+=aw
        projection.append(f'{line}:{slot}:{sid}:{level}:{weight}:{ai}:{al}:{aw}\n')
    counts['positiveTotals' if total>0 else 'nonPositiveTotals']+=1
assert [x['line'] for x in positive_cleared]==[3603,3633,3634,3635]
assert counts['positiveRawIdReferences']==6104
projection_hash=sha(''.join(projection).encode())
assert counts['rows']==4952 and counts['slots']==19808 and counts['copied']==6100 and counts['cleared']==13708
assert counts['negativeCopiedWeights']==3 and counts['positiveTotals']==3126 and counts['nonPositiveTotals']==1826
result=dict(status='PASS',sourceSha256=sha(raw),counts=dict(counts),projectionSha256=projection_hash,negativeExamples=examples,positiveReferenceClearedExamples=positive_cleared,
 scope='independent pinned raw-row to unsigned stored tuple to signed actor assignment; not row-load eligibility or live state')
if len(sys.argv)>2:
    check=json.loads(Path(sys.argv[2]).read_text());assert check['projectionSha256']==projection_hash
    assert check['negativeExamples']==examples
    assert check['positiveReferenceClearedExamples']==positive_cleared
    assert check['zeroIdOrLevelWithChance']==counts['zeroIdOrLevelWithChance']
    result['csharpProjectionCrossCheck']='PASS'
print(json.dumps(result,ensure_ascii=False,indent=2))
