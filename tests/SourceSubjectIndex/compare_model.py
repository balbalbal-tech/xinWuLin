"""Pure algorithm differential model, NOT execution of C# or the game."""
from itertools import product
class Entry:
    def __init__(self, subject): self.subject=subject
class Model:
    def __init__(self, entries):
        self.entries=list(entries); self.disposed=False; self.index,self.repeated=self.build(self.entries)
    @staticmethod
    def build(entries):
        index={}; repeated=set()
        for e in entries:
            key=id(e.subject)
            if key in index: repeated.add(key)
            else: index[key]=e
        return index,repeated
    def old(self, subject):
        if self.disposed: raise RuntimeError('disposed')
        return next((e for e in self.entries if e.subject is subject),None)
    def new(self, subject):
        if self.disposed: raise RuntimeError('disposed')
        if subject is None: return None
        return self.old(subject) if id(subject) in self.repeated else self.index.get(id(subject))
    def replace(self, offset, replacement, valid=True):
        if not valid: raise ValueError('identity validation')
        next_entries=list(self.entries);next_entries[offset]=replacement
        index,repeated=self.build(next_entries)
        self.entries=next_entries;self.index=index;self.repeated=repeated
subjects=[object() for _ in range(3)]; unknown=object(); probes=subjects+[unknown,None]; checks=0
for n in range(6):
    for pattern in product(subjects,repeat=n):
        entries=[Entry(s) for s in pattern];model=Model(entries)
        for probe in probes:
            assert model.old(probe) is model.new(probe); checks+=1
        for offset in range(n):
            for subject in subjects+[unknown]:
                changed=Model(entries);changed.replace(offset,Entry(subject))
                for probe in probes:
                    assert changed.old(probe) is changed.new(probe); checks+=1
        before=(model.entries,model.index,model.repeated)
        try:model.replace(0,Entry(unknown),False)
        except ValueError:pass
        assert before==(model.entries,model.index,model.repeated);checks+=1
        model.disposed=True
        for lookup in [model.old,model.new]:
            try:lookup(unknown)
            except RuntimeError:checks+=1
            else:raise AssertionError('disposed query accepted')
print(f'PASS {checks} differential model assertions; no C# compilation/runtime/performance claim')
