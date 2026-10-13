#!/usr/bin/env python3
"""Synthetic comparator negatives, not implementation test output or an actual PASS."""
import copy,json,pathlib,tempfile
from verify_oracle import compare,rows,invariants
H=pathlib.Path(__file__).resolve().parent

def main():
    samples=[]
    for c,e in zip(rows(H/'source.inputs.jsonl.gz'),rows(H/'source.expected.jsonl.gz'),strict=True):
        invariants(c,e)
        if c['id'] in ['outer_negative_link_no_aoi','outer_missing_npc_no_aoi']:samples.append(e)
    assert len(samples)==2
    result={}
    with tempfile.TemporaryDirectory(prefix='oracle-comparator-',dir='/tmp') as td:
        td=pathlib.Path(td);ex=td/'expected.jsonl';act=td/'actual.jsonl'
        def write(p,x):p.write_text(''.join(json.dumps(v,separators=(',',':'))+'\n' for v in x))
        write(ex,samples);write(act,samples);assert compare(ex,act)==2;result['healthy_synthetic_control']='PASS'
        tests={'empty':[], 'truncated_rows':samples[:1],'extra':samples+[samples[0]],'duplicate':[samples[0],samples[0]],'reordered':list(reversed(samples))}
        changed=copy.deepcopy(samples);changed[0]['steps'][0]['after']['checkers']['A']='00'+changed[0]['steps'][0]['after']['checkers']['A'][2:];tests['changed_full_state']=changed
        typed=copy.deepcopy(samples);typed[0]['steps'][0]['index']=False;tests['boolean_not_integer']=typed
        for k,v in tests.items():
            write(act,v)
            try:compare(ex,act)
            except (AssertionError,ValueError):result[k]='REJECTED'
            else:raise AssertionError('bad actual accepted: '+k)
        for k,content in [('truncated_json','{"id":'),('empty_row','\n')]:
            act.write_text(content)
            try:compare(ex,act)
            except (AssertionError,ValueError):result[k]='REJECTED'
            else:raise AssertionError(k)
        try:compare(ex,td/'missing.jsonl')
        except FileNotFoundError:result['missing']='REJECTED'
        else:raise AssertionError('missing')
    out={'status':'PASS_SYNTHETIC_CONTROLS_ONLY','controls':result,'production_actual_tested':False}
    (H/'COMPARATOR_SELFTEST.json').write_text(json.dumps(out,indent=2)+'\n');print(json.dumps(out,indent=2))
if __name__=='__main__':main()
