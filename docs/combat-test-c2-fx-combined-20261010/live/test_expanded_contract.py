"""Synthetic-only NEW14-action audit regressions. No Host, network or child process."""
import contextlib,copy,hashlib,io,json,tempfile,unittest
from pathlib import Path
from unittest.mock import patch
import validate_potion_save as a
from synthetic_fixture import make_fixture,make_client_result

def audit(w,f):return a.audit(w,f,make_client_result(f))
def testrow(w):return w['CombatTestWorld']['Players']['101']

class ExpandedContractTests(unittest.TestCase):
    def test_fixed_sequence_and_counts(self):
        w,f=make_fixture();r=audit(w,f)
        self.assertEqual(len(f),14);self.assertEqual([f[i]['SkillId'] for i in (6,9,11)],[35,36,78]);self.assertEqual(r['private_fence_actions'],14)
        self.assertEqual(r['same_owner_receipts'],14);self.assertEqual(r['use_mana_before'],68)
        self.assertEqual(r['complete_combat_ledger_validation'],'not_run')
        self.assertFalse(r['cold_reconnect']);self.assertFalse(r['intent_digest_recomputed'])
    def test_cast_contract_mutations_fail_closed(self):
        mutations=[]
        for index in (6,9,11):
            for field,value in [('SkillId',77),('SkillLevel',2),('TargetId',105006),('TargetGeneration',True),('ExpectedTargetRevision',0)]:
                mutations.append((f'{index}_{field}',lambda w,f,i=index,k=field,v=value:f[i].update({k:v})))
        mutations += [
            ('first_old_generation',lambda w,f:f[6].update(TargetGeneration=2)),
            ('second_stale_generation',lambda w,f:f[9].update(TargetGeneration=1)),
            ('third_stale_generation',lambda w,f:f[11].update(TargetGeneration=1)),
            ('first_wrong_model',lambda w,f:f[6].update(TargetId=105002)),
            ('second_wrong_model',lambda w,f:f[9].update(TargetId=105002)),
            ('first_not_fresh',lambda w,f:f[6].update(ExpectedTargetRevision=2)),
            ('second_not_fresh',lambda w,f:f[9].update(ExpectedTargetRevision=2)),
            ('proxy_unhit_other_revision',lambda w,f:f[11].update(ExpectedTargetRevision=2)),
            ('proxy_rabbit_old_revision',lambda w,f:f[11].update(TargetId=105001)),
            ('swap_original_skills',lambda w,f:(f[6].update(SkillId=36),f[9].update(SkillId=35))),
            ('duplicate_cast_operation',lambda w,f:f[9].update(OperationId=f[6]['OperationId'])),
            ('missing_original_cast',lambda w,f:f.pop(6)),
            ('unexpected_extra_cast',lambda w,f:f.append(copy.deepcopy(f[9]))),
            ('direct_reset',lambda w,f:f[8].update(Action='reset-monsters')),
            ('old_ten_count',lambda w,f:f.__delitem__(slice(10,None))),
            ('old_test_revision',lambda w,f:testrow(w).update(Revision=10)),
        ]
        for name,mutate in mutations:
            with self.subTest(name=name):
                w,f=make_fixture();mutate(w,f)
                with self.assertRaises(a.AuditFailure):audit(w,f)
    def test_proxy_target_after_miss_is_allowed_without_claiming_hit(self):
        w,f=make_fixture();f[11].update(TargetId=105001,ExpectedTargetRevision=2)
        r=audit(w,f);self.assertEqual(r['status'],'PASS');self.assertEqual(r['complete_combat_ledger_validation'],'not_run')
    def test_exact_new_item_indices_and_resources(self):
        for value in (69,70,67,True):
            w,f=make_fixture();testrow(w)['Items']['Uses'][0]['ManaBefore']=value
            with self.subTest(value=value),self.assertRaises(a.AuditFailure):audit(w,f)
        for index in (6,7,8,9,11,13):
            w,f=make_fixture();f[index]['ItemInstanceId']=1
            with self.subTest(index=index),self.assertRaises(a.AuditFailure):audit(w,f)
    def test_old_use_index_or_sword_index_rejected(self):
        for change in ('use','sword'):
            w,f=make_fixture()
            if change=='use':testrow(w)['Items']['Uses'][0]['OperationId']=f[8]['OperationId']
            else:f[10]['ItemInstanceId']=f[5]['ItemInstanceId']
            with self.subTest(change=change),self.assertRaises(a.AuditFailure):audit(w,f)
    def test_three_actual_read_buffer_hashes_are_required_and_exact(self):
        w,f=make_fixture();objects=(w,f,make_client_result(f))
        with tempfile.TemporaryDirectory(prefix='synthetic-fx-buffer-') as d:
            paths=[Path(d)/n for n in ('world.json','fences.json','result.json')]
            for p,obj in zip(paths,objects):p.write_text(json.dumps(obj))
            before=[p.read_bytes() for p in paths];names=('save','fences','client-result')
            args=sum(([f'--{n}',str(p)] for n,p in zip(names,paths)),[])+['--client-exit-code','0','--host-exit-code','0','--confirm-new-isolated-save','--confirm-actual-client-fences','--confirm-normal-host-stop','--confirm-echild']
            hashes=sum(([f'--expected-{n}-sha256',hashlib.sha256(raw).hexdigest()] for n,raw in zip(names,before)),[])
            stdout=io.StringIO()
            with contextlib.redirect_stdout(stdout):self.assertEqual(a.main(args+hashes),0)
            report=json.loads(stdout.getvalue());self.assertEqual(report['actual_read_bytes_sha256'],{n.replace('-','_'):hashlib.sha256(raw).hexdigest() for n,raw in zip(names,before)})
            for i in range(3):
                wrong=hashes.copy();wrong[i*2+1]='0'*64;stdout=io.StringIO()
                with self.subTest(index=i),contextlib.redirect_stdout(stdout):self.assertEqual(a.main(args+wrong),1)
                self.assertEqual(json.loads(stdout.getvalue())['code'],'actual_read_bytes_sha256_mismatch')
                self.assertNotIn(d,stdout.getvalue());self.assertNotIn(f[12]['OperationId'],stdout.getvalue())
            self.assertEqual(before,[p.read_bytes() for p in paths])
    def test_missing_hashes_do_not_read_private_inputs(self):
        args=['--save','private','--fences','private','--client-result','private','--client-exit-code','0','--host-exit-code','0','--confirm-new-isolated-save','--confirm-actual-client-fences','--confirm-normal-host-stop','--confirm-echild']
        stdout=io.StringIO()
        with patch.object(a,'read_bounded') as reads,contextlib.redirect_stdout(stdout):self.assertEqual(a.main(args),1)
        reads.assert_not_called();self.assertEqual(json.loads(stdout.getvalue())['code'],'expected_input_sha256_required')
    def test_report_contains_no_private_identity(self):
        w,f=make_fixture();result=json.dumps(audit(w,f));self.assertNotIn('synthetic_owner',result)
        for q in f:self.assertNotIn(q['OperationId'],result)
        for forbidden in ('account','characterId','OperationId','ItemInstanceId','TargetId'):
            self.assertNotIn(forbidden,result)

if __name__=='__main__':unittest.main(verbosity=2)
