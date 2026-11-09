import unittest
from audit import graph, closure, FIELDS

def doc(entries):
    return {'columns': list(FIELDS), 'skills': [dict(sourceSkillId=sid, sourceLine=i+2, name=str(sid),
        fields=[dict(columnIndex=j, raw=values.get(k,'')) for j,k in enumerate(FIELDS)])
        for i,(sid,values) in enumerate(entries)]}

class Tests(unittest.TestCase):
    def test_missing_path_and_cycle(self):
        rows=graph(doc([(1,{'NextSkillID':'2'}),(2,{'SubSkill1ID':'3','SubSkill2ID':'9'}),(3,{'NextSkillID':'1'})]))
        r=closure(rows,1)
        self.assertEqual(r['present'],[1,2,3]); self.assertEqual(r['missing'][0]['id'],9)
        self.assertEqual([e['from'] for e in r['missing'][0]['path']],[1,2])
        self.assertEqual(r['cycleWitnesses'][0]['nodes'],[1,2,3,1])
    def test_former_opt_in(self):
        rows=graph(doc([(1,{'FormerSkillID':'2'}),(2,{'NextSkillID':'1'})]))
        self.assertEqual(closure(rows,1)['present'],[1])
        self.assertEqual(closure(rows,1,True)['cycleWitnesses'][0]['nodes'],[1,2,1])
    def test_unknown_and_no_native_coercion(self):
        for raw in ['-1','1x',' 2','２','2147483648']:
            r=closure(graph(doc([(1,{'NextSkillID':raw})])),1)
            self.assertEqual(len(r['uninterpreted']),1); self.assertEqual(r['missing'],[])
    def test_duplicate_rejected(self):
        with self.assertRaises(ValueError): graph(doc([(1,{}),(1,{})]))
    def test_absent_root(self):
        self.assertEqual(closure({},9)['missing'],[{'id':9,'path':[]}])
    def test_empty_zero(self):
        self.assertEqual(graph(doc([(1,{'NextSkillID':'0'})]))[1]['edges'],[])
    def test_long_chain_iterative(self):
        rows=graph(doc([(i,{'NextSkillID':str(i+1)}) for i in range(1,1600)]))
        r=closure(rows,1); self.assertEqual(len(r['present']),1599); self.assertEqual(r['missing'][0]['id'],1600)
    def test_diamond_not_cycle(self):
        rows=graph(doc([(1,{'SubSkill1ID':'2','SubSkill2ID':'3'}),(2,{'NextSkillID':'4'}),(3,{'NextSkillID':'4'}),(4,{})]))
        self.assertEqual(closure(rows,1)['cycleWitnesses'],[])
    def test_self_loop(self):
        self.assertEqual(closure(graph(doc([(1,{'NextSkillID':'1'})])),1)['cycleWitnesses'][0]['nodes'],[1,1])

if __name__=='__main__': unittest.main()
