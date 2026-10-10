"""Only synthetic minimal JSON tests. Never accesses a real private save or client log."""
import contextlib
import copy
import hashlib
import io
import json
import os
from pathlib import Path
import tempfile
import unittest
from unittest import mock
import validate_potion_save as audit
from synthetic_fixture import make_fixture, make_client_result


def check_synthetic(world, fences):
    return audit.audit(world, fences, make_client_result(fences))


def player(world):
    return world['AdventurePlayers']['101']


def testrow(world):
    return world['CombatTestWorld']['Players']['101']


def item_ledger(world):
    return testrow(world)['Items']


def use(world):
    return item_ledger(world)['Uses'][0]


def receipts(world):
    return testrow(world)['Receipts']


class SyntheticAuditTests(unittest.TestCase):
    def test_positive_minimal_synthetic(self):
        report = check_synthetic(*make_fixture())
        self.assertEqual(report['status'], 'PASS')
        self.assertEqual(report['potion_totals_by_public_particular'], {'42':990,'45':989,'48':990})
        self.assertFalse(report['intent_digest_recomputed'])
        self.assertEqual(report['stamina_unchanged_save_evidence'], 'not_available_in_use_ledger')

    def test_negative_mutations_fail_closed(self):
        cases = {
            'lowercase_fence_schema': lambda w,f: f[12].update(action=f[12].pop('Action')),
            'wrong_action_label': lambda w,f: f[5].update(Action='equip-item'),
            'action_order': lambda w,f: f.reverse(),
            'missing_action': lambda w,f: f.pop(),
            'extra_action': lambda w,f: f.append(copy.deepcopy(f[-1])),
            'duplicate_operation': lambda w,f: f[12].update(OperationId=f[11]['OperationId']),
            'unbound_private_operation': lambda w,f: f[12].update(OperationId='c'*32),
            'wrong_receipt_action': lambda w,f: receipts(w)[12].update(Action='travel-return'),
            'wrong_actor_fence': lambda w,f: receipts(w)[12].update(ActorRevision=99),
            'wrong_player_fence': lambda w,f: receipts(w)[12].update(PlayerRevision=99),
            'wrong_test_fence': lambda w,f: receipts(w)[12].update(TestRevision=99),
            'reversed_receipt_time': lambda w,f: receipts(w)[12].update(AcceptedUnixMs=1),
            'receipt_digest_bad_shape': lambda w,f: receipts(w)[12].update(IntentSha256='not-a-hash'),
            'bool_is_not_integer': lambda w,f: f[12].update(ItemGeneration=True),
            'float_is_not_integer': lambda w,f: f[12].update(ItemInstanceId=30.0),
            'wrong_item_target': lambda w,f: f[12].update(ItemInstanceId=31),
            'wrong_item_generation': lambda w,f: f[12].update(ItemGeneration=2),
            'wrong_item_slot': lambda w,f: f[12].update(EquipmentSlot=2),
            'wrong_cast': lambda w,f: f[11].update(SkillId=79),
            'wrong_return': lambda w,f: f[13].update(TargetMap=105),
            'extra_unavailable_generation': lambda w,f: f[12].update(Generation=1),
            'duplicate_use': lambda w,f: item_ledger(w)['Uses'].append(copy.deepcopy(use(w))),
            'missing_use': lambda w,f: item_ledger(w).update(Uses=[]),
            'unbound_ledger_operation': lambda w,f: use(w).update(OperationId='e'*32),
            'unbound_ledger_timestamp': lambda w,f: use(w).update(AcceptedUnixMs=use(w)['AcceptedUnixMs']+1),
            'unbound_ledger_item': lambda w,f: use(w).update(InstanceId=31),
            'wrong_before_quantity': lambda w,f: use(w).update(QuantityBefore=98),
            'mana_full_before': lambda w,f: use(w).update(ManaBefore=70),
            'mana_not_restored': lambda w,f: use(w).update(ManaAfter=69),
            'wrong_max_mana': lambda w,f: use(w).update(MaxMana=71),
            'hp_changed': lambda w,f: use(w).update(HpAfter=2801),
            'fabricated_stamina_field': lambda w,f: use(w).update(StaminaBefore=99),
            'final_full_cannot_replace_use': lambda w,f: item_ledger(w).update(Uses=[]),
            'wrong_potion_total': lambda w,f: player(w)['Inventory']['Items']['20'].update(Quantity=98),
            'wrong_consumed': lambda w,f: item_ledger(w)['Issued']['30'].update(TotalConsumed=0),
            'unearned_grant': lambda w,f: item_ledger(w)['Issued']['30'].update(TotalGranted=100),
            'wrong_grant_time': lambda w,f: item_ledger(w)['Grants'][0].update(AcceptedUnixMs=1),
            'wrong_grant_quantity': lambda w,f: item_ledger(w)['Grants'][1]['Deltas'][0].update(Quantity=98),
            'wrong_grant_key': lambda w,f: item_ledger(w)['Grants'][1]['Deltas'][0].update(ItemKey='1/0/45'),
            'wrong_grant_order': lambda w,f: item_ledger(w)['Grants'][0]['Deltas'].reverse(),
            'bad_cooldown': lambda w,f: item_ledger(w).update(CooldownUntilUnixMs={}),
            'bad_policy_pin': lambda w,f: item_ledger(w).update(CatalogSha256='0'*64),
            'bad_source_pin': lambda w,f: player(w)['Inventory']['Items']['30'].update(SourceCatalogSha256='0'*64),
            'bad_item_generation': lambda w,f: player(w)['Inventory']['Items']['30'].update(Generation=2),
            'bad_item_name': lambda w,f: player(w)['Inventory']['Items']['30'].update(Name='wrong'),
            'bag_duplicate': lambda w,f: player(w)['Inventory']['BagSlots'].__setitem__(0,2),
            'missing_stock': lambda w,f: player(w)['Inventory']['Items'].pop('49'),
            'wrong_equipped_sword': lambda w,f: player(w)['Inventory']['Equipment'].update({'2':1}),
            'wrong_glove_fence': lambda w,f: f[5].update(ItemInstanceId=2),
            'wrong_owner': lambda w,f: testrow(w).update(CharacterId=102),
            'multiple_owners': lambda w,f: w['Characters'].update({'102':copy.deepcopy(w['Characters']['101'])}),
            'multiple_accounts': lambda w,f: w['Accounts'].update({'extra':{}}),
            'old_provenance': lambda w,f: w['Characters']['101'].update(ProvenanceKind='trusted-existing-state'),
            'bad_owner_generation': lambda w,f: testrow(w).update(Generation=2),
            'wrong_final_map': lambda w,f: player(w)['Position'].update(Map=105),
            'wrong_final_revision': lambda w,f: player(w).update(Revision=1),
            'wrong_final_resource': lambda w,f: testrow(w)['Resources'].update(Mana=69),
            'wrong_creation_time': lambda w,f: player(w).update(CreatedUtc='invalid'),
            'noncanonical_dictionary_id': lambda w,f: player(w)['Inventory']['Items'].update({'030':player(w)['Inventory']['Items'].pop('30')}),
        }
        for label, mutate in cases.items():
            with self.subTest(label=label):
                world, fences = make_fixture()
                mutate(world, fences)
                with self.assertRaises(audit.AuditFailure):
                    check_synthetic(world, fences)
        self.assertEqual(len(cases), 59)

    def test_private_client_result_negative_bindings(self):
        mutations = {
            'missing_status': lambda r: r.pop('status'),
            'failed_client': lambda r: r.update(status='FAIL'),
            'wrong_character': lambda r: r.update(characterId=102),
            'wrong_generation': lambda r: r.update(generation=2),
            'boolean_generation': lambda r: r.update(generation=True),
            'missing_operations': lambda r: r.pop('operations'),
            'reordered_operations': lambda r: r['operations'].reverse(),
            'missing_operation': lambda r: r['operations'].pop(),
            'changed_operation': lambda r: r['operations'][8].update(OperationId='f'*32),
            'changed_fence': lambda r: r['operations'][8].update(ExpectedActorRevision=99),
            'equal_value_wrong_type': lambda r: r['operations'][8].update(ItemGeneration=True),
            'additional_operation_field': lambda r: r['operations'][8].update(Generation=1),
        }
        for label, mutate in mutations.items():
            with self.subTest(label=label):
                world, fences = make_fixture()
                result = make_client_result(fences)
                mutate(result)
                with self.assertRaises(audit.AuditFailure):
                    audit.audit(world, fences, result)
        self.assertEqual(len(mutations), 12)

    def test_duplicate_json_keys_rejected(self):
        with self.assertRaises(audit.AuditFailure):
            audit.decode(b'{"OperationId":"a","OperationId":"b"}')

    def test_nan_infinity_rejected(self):
        for raw in (b'NaN', b'Infinity', b'-Infinity', b'1e400'):
            with self.subTest(raw=raw), self.assertRaises(audit.AuditFailure):
                audit.decode(raw)

    def test_invalid_utf8_or_json_rejected(self):
        for raw in (b'\xff', b'{', b'[] trailing'):
            with self.subTest(raw=raw), self.assertRaises(audit.AuditFailure):
                audit.decode(raw)

    def test_cli_does_not_read_without_attestation(self):
        output = io.StringIO()
        with mock.patch.object(audit, 'read_bounded') as read, contextlib.redirect_stdout(output):
            code = audit.main(['--save','PRIVATE_PATH','--fences','PRIVATE_PATH2','--client-result','PRIVATE_PATH3',
                               '--client-exit-code','0','--host-exit-code','0'])
        self.assertEqual(code, 1)
        read.assert_not_called()
        self.assertNotIn('PRIVATE', output.getvalue())

    def test_cli_arguments_error_redacted(self):
        output = io.StringIO()
        with contextlib.redirect_stdout(output):
            code = audit.main(['--unrecognized-PRIVATE_SENTINEL'])
        self.assertEqual(code, 1)
        self.assertNotIn('PRIVATE_SENTINEL', output.getvalue())

    def test_cli_synthetic_files_are_read_only_and_redacted(self):
        world, fences = make_fixture()
        with tempfile.TemporaryDirectory(prefix='synthetic-c2-audit-') as directory:
            save, operations, result = (Path(directory)/name for name in ('synthetic-world.json','synthetic-fences.json','synthetic-result.json'))
            save.write_text(json.dumps(world), encoding='utf-8')
            operations.write_text(json.dumps(fences), encoding='utf-8')
            result.write_text(json.dumps(make_client_result(fences)), encoding='utf-8')
            originals = [p.read_bytes() for p in (save, operations, result)]
            args = ['--save',str(save),'--fences',str(operations), '--client-result',str(result), '--client-exit-code','0','--host-exit-code','0',
                    '--confirm-new-isolated-save','--confirm-actual-client-fences','--confirm-normal-host-stop','--confirm-echild']
            for value in (None, 'PRIVATE_SENTINEL'):
                if value:
                    fences[12]['OperationId'] = value
                    operations.write_text(json.dumps(fences), encoding='utf-8')
                    originals[1] = operations.read_bytes()
                output = io.StringIO()
                with contextlib.redirect_stdout(output):
                    identity_args = sum((['--expected-' + name + '-sha256', hashlib.sha256(raw).hexdigest()]
                                         for name, raw in zip(('save', 'fences', 'client-result'), originals)), [])
                    code = audit.main(args + identity_args)
                self.assertEqual(code, 1 if value else 0)
                self.assertEqual(originals, [p.read_bytes() for p in (save, operations, result)])
                self.assertNotIn('PRIVATE_SENTINEL', output.getvalue())
                self.assertNotIn('synthetic_owner', output.getvalue())
                self.assertNotIn(directory, output.getvalue())
                self.assertNotIn(fences[0]['OperationId'], output.getvalue())
                self.assertEqual({p.name for p in Path(directory).iterdir()}, {'synthetic-world.json','synthetic-fences.json','synthetic-result.json'})

    def test_input_bounds_symlink_and_unreadable_redacted(self):
        with tempfile.TemporaryDirectory(prefix='synthetic-c2-audit-') as directory:
            p = Path(directory)/'small.json'
            p.write_bytes(b'{}')
            with self.assertRaises(audit.AuditFailure):
                audit.read_bounded(p, 1)
            p.write_bytes(b'')
            with self.assertRaises(audit.AuditFailure):
                audit.read_bounded(p, 10)
            link = Path(directory)/'link.json'
            link.symlink_to(p)
            with self.assertRaises(audit.AuditFailure):
                audit.read_bounded(link, 10)
            with self.assertRaises(audit.AuditFailure):
                audit.read_bounded(Path(directory)/'missing.json', 10)
            with self.assertRaises(audit.AuditFailure):
                audit.read_bounded(directory, 10)

    def test_nonzero_exit_code_blocks_reads(self):
        args = ['--save','PRIVATE_PATH','--fences','PRIVATE_PATH2','--client-result','PRIVATE_PATH3', '--client-exit-code','1','--host-exit-code','0',
                '--confirm-new-isolated-save','--confirm-actual-client-fences','--confirm-normal-host-stop','--confirm-echild']
        with mock.patch.object(audit, 'read_bounded') as read, contextlib.redirect_stdout(io.StringIO()):
            self.assertEqual(audit.main(args), 1)
        read.assert_not_called()

    def test_no_full_intent_digest_claim(self):
        world, fences = make_fixture()
        receipts(world)[12]['IntentSha256'] = 'd'*64
        self.assertFalse(check_synthetic(world, fences)['intent_digest_recomputed'])

    def test_no_fixed_actor_player_revision_assumption(self):
        world, fences = make_fixture()
        for i in range(4,len(fences)):
            for fkey, rkey in (('ExpectedActorRevision','ActorRevision'),('ExpectedPlayerRevision','PlayerRevision')):
                fences[i][fkey] += 30
                receipts(world)[i][rkey] += 30
        world['Gameplay']['Actors']['101']['Revision'] += 30
        player(world)['Revision'] += 30
        self.assertEqual(check_synthetic(world, fences)['status'], 'PASS')


if __name__ == '__main__':
    unittest.main(verbosity=2)
