"""Synthetic x86 ADD32, CMP32/SETB, SUB32 vectors; never loads or executes original GS."""
import json
from pathlib import Path
MASK = (1 << 32) - 1

def model(start, duration, now):
    # ADD's low word; CMP's unsigned borrow; SUB low word, signed presentation.
    deadline = (start + duration) & MASK
    low = (deadline - now) & MASK
    return dict(Start=start, Duration=duration, Now=now, Deadline=deadline,
                Expired=deadline < now, Remaining=low if low < 1 << 31 else low - (1 << 32))

def vectors():
    result = []
    for start in [0, 1, 180, 0x7ffffffe, 0x7fffffff, 0x80000000, 0xfffffffe, 0xffffffff]:
        for duration in [1, 2, 180, 0x7fffffff]:
            deadline = (start + duration) & MASK
            for now in sorted({start, deadline, (deadline - 1) & MASK, (deadline + 1) & MASK, 0, MASK}):
                result.append(model(start, duration, now))
    return result

if __name__ == '__main__':
    expected = vectors()
    actual = json.loads(Path(__file__).with_name('vectors.json').read_text())
    assert actual == expected
    assert model(100, 180, 280)['Expired'] is False
    assert model(100, 180, 281)['Expired'] is True
    assert model(MASK, 1, MASK)['Expired'] is True  # Original wrap discontinuity, not corrected.
    print(f'PASS {len(actual)} synthetic instruction vectors')
