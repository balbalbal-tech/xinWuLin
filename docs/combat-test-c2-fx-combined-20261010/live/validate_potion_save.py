#!/usr/bin/env python3
"""Read-only narrow C2+FX fourteen-action JSON audit. No Host, network, writes, nonce replay or raw output."""
import argparse
import datetime
import hashlib
import json
import math
import os
from pathlib import Path
import re
import stat
import sys

CONTRACT_SHA256 = 'db50b71df1d13e50463a5042b4ef299f9441b49581930189d17d81ec9b24514a'
ACTIONS = ('level-60', 'learn-all-skills', 'grant-equipment', 'grant-potions',
           'travel-out', 'equip', 'cast-skill', 'travel-return', 'travel-out',
           'cast-skill', 'equip', 'cast-skill', 'use-potion', 'travel-return')
CAST_SKILLS = {6: 35, 9: 36, 11: 78}
FENCE_FIELDS = set(('Action OperationId ExpectedActorRevision ExpectedPlayerRevision '
                    'ExpectedTestRevision TargetMap SkillId SkillLevel TargetId TargetGeneration '
                    'ExpectedTargetRevision ItemInstanceId ItemGeneration EquipmentSlot').split())
RECEIPT_FIELDS = set(('OperationId IntentSha256 Action AcceptedUnixMs ActorRevision '
                      'PlayerRevision TestRevision').split())
ITEM_FIELDS = set(('InstanceId Generation Genre Detail Particular Name Quantity Weight '
                   'RequiredLevel EquipmentSlot SourceCatalogSha256').split())
USE_FIELDS = set(('OperationId AcceptedUnixMs InstanceId QuantityBefore HpBefore HpAfter '
                  'MaxHp ManaBefore ManaAfter MaxMana').split())
MAX_I64 = (1 << 63) - 1
MAX_UNIX_MS = 253402300799999


class AuditFailure(Exception):
    """Only internal constant error codes are ever emitted."""


def need(condition, code):
    if not condition:
        raise AuditFailure(code)


def obj(value, code):
    need(type(value) is dict, code)
    return value


def arr(value, code):
    need(type(value) is list, code)
    return value


def number(value, code, minimum=0, maximum=MAX_I64):
    need(type(value) is int and minimum <= value <= maximum, code)
    return value


def integer_field(row, field, code, minimum=0, maximum=MAX_I64):
    return number(row.get(field), code, minimum, maximum)


def exact(row, fields, code):
    obj(row, code)
    need(set(row) == set(fields), code)
    return row


def identifier(value, code):
    need(type(value) is str and re.fullmatch(r'[0-9a-f]{32}', value) is not None, code)
    return value


def id_map(value, code):
    data = obj(value, code)
    for key in data:
        need(type(key) is str and re.fullmatch(r'[1-9][0-9]{0,18}', key) is not None, code)
        number(int(key), code, 1)
    return data


def strict_pairs(pairs):
    result = {}
    for key, value in pairs:
        need(key not in result, 'duplicate_json_key')
        result[key] = value
    return result


def finite_float(value):
    result = float(value)
    need(math.isfinite(result), 'nonfinite_json_number')
    return result


def invalid_constant(_):
    raise AuditFailure('nonfinite_json_number')


def decode(raw):
    try:
        return json.loads(raw.decode('utf-8'), object_pairs_hook=strict_pairs,
                          parse_constant=invalid_constant, parse_float=finite_float)
    except AuditFailure:
        raise
    except (ValueError, UnicodeError, RecursionError):
        raise AuditFailure('invalid_json') from None


def read_bounded(path, limit):
    # O_NONBLOCK makes FIFOs fail promptly; O_NOFOLLOW rejects a final-component symlink.
    flags = os.O_RDONLY | os.O_NONBLOCK | getattr(os, 'O_NOFOLLOW', 0)
    try:
        fd = os.open(path, flags)
        with os.fdopen(fd, 'rb') as stream:
            before = os.fstat(stream.fileno())
            need(stat.S_ISREG(before.st_mode) and 0 < before.st_size <= limit, 'input_file_type_or_size')
            raw = stream.read(limit + 1)
            after = os.fstat(stream.fileno())
        signature = lambda s: (s.st_dev, s.st_ino, s.st_size, s.st_mtime_ns, s.st_ctime_ns)
        need(signature(before) == signature(after) and len(raw) == before.st_size,
             'input_changed_during_read')
        return raw
    except AuditFailure:
        raise
    except (OSError, ValueError):
        raise AuditFailure('input_unreadable') from None


def load_contract():
    raw = read_bounded(Path(__file__).with_name('item_contract.json'), 128 * 1024)
    need(hashlib.sha256(raw).hexdigest() == CONTRACT_SHA256, 'public_contract_hash_mismatch')
    return decode(raw)


def created_ms(value):
    try:
        need(type(value) is str, 'creation_time_schema')
        dt = datetime.datetime.fromisoformat(value.replace('Z', '+00:00'))
        need(dt.tzinfo is not None, 'creation_time_schema')
        epoch = datetime.datetime(1970, 1, 1, tzinfo=datetime.timezone.utc)
        return int((dt - epoch).total_seconds() * 1000)
    except AuditFailure:
        raise
    except (ValueError, TypeError, OverflowError):
        raise AuditFailure('creation_time_schema') from None


def audit(world, fences, client_result, contract=None):
    """Validate only the documented C2+FX item/receipt slice; inputs remain private and unmodified."""
    contract = load_contract() if contract is None else contract
    definitions = {d['Key']: d for d in contract['items']}
    need(len(definitions) == 22, 'public_contract_shape')
    obj(world, 'world_schema')
    need(world.get('Mode') == 'gs-business-lua55-online-v1' and
         type(world.get('Version')) is int and world['Version'] == 1, 'world_schema')
    chars = id_map(world.get('Characters'), 'single_owner_shape')
    players = id_map(world.get('AdventurePlayers'), 'single_owner_shape')
    actors = id_map(obj(world.get('Gameplay'), 'gameplay_shape').get('Actors'), 'single_owner_shape')
    test_world = obj(world.get('CombatTestWorld'), 'combat_world_shape')
    tests = id_map(test_world.get('Players'), 'single_owner_shape')
    need(len(chars) == 1 and set(chars) == set(players) == set(actors) == set(tests), 'single_owner_shape')
    key = next(iter(chars))
    cid = int(key)
    character, player, actor, test = (obj(rows[key], 'owner_row_schema') for rows in (chars, players, actors, tests))
    need(integer_field(character, 'Id', 'owner_binding', 1) == cid and
         integer_field(player, 'CharacterId', 'owner_binding', 1) == cid and
         integer_field(actor, 'Id', 'owner_binding', 1) == cid and
         integer_field(test, 'CharacterId', 'owner_binding', 1) == cid, 'owner_binding')
    need(character.get('ProvenanceKind') == 'new-player-onboarding', 'fresh_character_provenance')
    accounts = obj(world.get('Accounts'), 'single_account_shape')
    need(len(accounts) == 1 and type(character.get('Account')) is str and character['Account'] in accounts,
         'single_account_shape')
    need(integer_field(player, 'CharacterGeneration', 'owner_generation') ==
         integer_field(actor, 'Generation', 'owner_generation') ==
         integer_field(test, 'Generation', 'owner_generation') == 1, 'owner_generation')
    result = obj(client_result, 'client_result_schema')
    need(result.get('status') == 'PASS', 'client_result_pass_required')
    need(integer_field(result, 'characterId', 'client_result_owner_binding', 1) == cid and
         integer_field(result, 'generation', 'client_result_generation_binding', 1) == test['Generation'],
         'client_result_owner_generation_binding')
    result_operations = arr(result.get('operations'), 'client_result_operations_array')
    arr(fences, 'private_fences_array_required')
    need(len(result_operations) == len(fences), 'client_result_operations_binding')
    for reported, fence in zip(result_operations, fences):
        exact(reported, FENCE_FIELDS, 'client_result_operation_schema')
        exact(fence, FENCE_FIELDS, 'private_fence_schema')
        need(all(type(reported[field]) is type(fence[field]) and reported[field] == fence[field]
                 for field in FENCE_FIELDS), 'client_result_operations_binding')
    need(test_world.get('PolicyId') == 'new-isolated-combat-test-v1', 'combat_policy')
    identifier(test_world.get('WorldId'), 'world_token_schema')
    born = integer_field(test_world, 'CreatedUnixMs', 'world_time', maximum=MAX_UNIX_MS)
    born_player = created_ms(player.get('CreatedUtc'))
    need(born <= born_player <= MAX_UNIX_MS, 'creation_time_order')
    need(test.get('CatalogSha256') == '866cfb0c38432639aad28a1ed7afb10a82754fa82be2fba8e49312af5bb14f3e',
         'skill_catalog_binding')

    arr(fences, 'private_fences_array_required')
    receipts = arr(test.get('Receipts'), 'receipts_array_required')
    need(len(fences) == len(receipts) == 14, 'exactly_fourteen_actions_required')
    need(integer_field(test, 'Revision', 'test_revision') == 14, 'test_revision')
    seen = set()
    last_actor = last_player = 0
    stamp = born_player
    for index, (fence, receipt, action) in enumerate(zip(fences, receipts, ACTIONS)):
        exact(fence, FENCE_FIELDS, 'private_fence_schema')
        exact(receipt, RECEIPT_FIELDS, 'receipt_schema')
        op = identifier(fence['OperationId'], 'private_operation_schema')
        need(op not in seen, 'duplicate_private_operation')
        seen.add(op)
        need(fence['Action'] == receipt['Action'] == action and receipt['OperationId'] == op,
             'ordered_action_receipt_binding')
        need(type(receipt['IntentSha256']) is str and
             re.fullmatch(r'[0-9a-f]{64}', receipt['IntentSha256']) is not None, 'intent_digest_schema')
        for name in FENCE_FIELDS - {'Action', 'OperationId'}:
            number(fence[name], 'private_fence_integer_schema')
        for target, expected in (('ActorRevision', 'ExpectedActorRevision'),
                                 ('PlayerRevision', 'ExpectedPlayerRevision'),
                                 ('TestRevision', 'ExpectedTestRevision')):
            value = integer_field(receipt, target, 'receipt_revision', 1)
            need(value == fence[expected] + 1, 'receipt_expected_plus_one')
        need(fence['ExpectedActorRevision'] >= 1 and fence['ExpectedPlayerRevision'] >= 1 and
             fence['ExpectedTestRevision'] == index, 'private_revision_fences')
        need(receipt['ActorRevision'] > last_actor and receipt['PlayerRevision'] > last_player,
             'receipt_revision_order')
        accepted = integer_field(receipt, 'AcceptedUnixMs', 'receipt_time', maximum=MAX_UNIX_MS - 1000)
        need(accepted >= stamp, 'receipt_time_order')
        stamp, last_actor, last_player = accepted, receipt['ActorRevision'], receipt['PlayerRevision']
        if action in ('equip', 'use-potion'):
            need(fence['ItemInstanceId'] > 0 and fence['ItemGeneration'] == 1 and
                 fence['EquipmentSlot'] == (2 if action == 'equip' else 0), 'private_item_target')
        else:
            need(all(fence[n] == 0 for n in ('ItemInstanceId', 'ItemGeneration', 'EquipmentSlot')),
                 'private_extraneous_item_fields')
        need(fence['TargetMap'] == (105 if action == 'travel-out' else 100 if action == 'travel-return' else 0),
             'private_target_map')
        if action == 'cast-skill':
            need(fence['SkillId'] == CAST_SKILLS.get(index) and fence['SkillLevel'] == 1 and
                 105001 <= fence['TargetId'] <= 105005 and
                 fence['TargetGeneration'] == (1 if index == 6 else 2) and
                 fence['ExpectedTargetRevision'] >= 1, 'private_cast_target')
            if index in (6, 9):
                need(fence['TargetId'] == 105001 and fence['ExpectedTargetRevision'] == 1,
                     'fresh_white_rabbit_cast_target')
            else:
                # On this fixed route only GS36 has touched a second-visit monster.
                # The actual result/hit/miss and FX binding are separately checked
                # by the parent against the real Saved events; this helper does not
                # claim to re-run the complete combat-ledger validator.
                need(fence['ExpectedTargetRevision'] == (2 if fence['TargetId'] == 105001 else 1),
                     'second_visit_proxy_target_revision')
        else:
            need(all(fence[n] == 0 for n in ('SkillId', 'SkillLevel', 'TargetId', 'TargetGeneration', 'ExpectedTargetRevision')),
                 'private_extraneous_skill_fields')
    need(integer_field(actor, 'Revision', 'final_revision', 1) >= last_actor and
         integer_field(player, 'Revision', 'final_revision', 1) >= last_player, 'final_revision')
    need(integer_field(actor, 'Level', 'final_level') == 60 and
         integer_field(actor, 'Map', 'returned_town') == 100 and
         integer_field(obj(player.get('Position'), 'returned_town'), 'Map', 'returned_town') == 100,
         'returned_town')

    inv = obj(player.get('Inventory'), 'inventory_schema')
    required_inv = set('Version Width Height MaximumWeight NextInstanceId BagSlots Equipment Items'.split())
    need(required_inv <= set(inv) <= required_inv | {'StorageSlots'} and inv.get('StorageSlots') is None,
         'inventory_schema')
    for field, value in (('Version', 2), ('Width', 8), ('Height', 8), ('MaximumWeight', 100000), ('NextInstanceId', 50)):
        need(integer_field(inv, field, 'inventory_shape') == value, 'inventory_shape')
    stock = id_map(inv.get('Items'), 'inventory_item_map')
    bag = arr(inv.get('BagSlots'), 'bag_shape')
    equipment = id_map(inv.get('Equipment'), 'equipment_shape')
    need(len(stock) == 49 and len(bag) == 64 and set(equipment) == {'1','2','3','4','5'}, 'inventory_shape')
    for value in bag + list(equipment.values()):
        number(value, 'inventory_location_schema')
    bag_ids = [value for value in bag if value]
    located = bag_ids + list(equipment.values())
    need(len(bag_ids) == 44 and bag.count(0) == 20 and len(located) == len(set(located)) == 49 and
         set(map(str, located)) == set(stock), 'inventory_unique_location')
    item_keys = {}
    weight = 0
    totals = {}
    for sid, item in stock.items():
        exact(item, ITEM_FIELDS, 'item_schema')
        for field in ITEM_FIELDS - {'Name', 'SourceCatalogSha256'}:
            number(item[field], 'item_integer_schema')
        need(item['InstanceId'] == int(sid) and item['Generation'] == 1, 'item_identity_generation')
        item_key = f"{item['Genre']}/{item['Detail']}/{item['Particular']}"
        need(item_key in definitions, 'item_definition_missing')
        definition = definitions[item_key]
        for field in ('Genre', 'Detail', 'Particular', 'Name', 'Weight', 'RequiredLevel', 'EquipmentSlot'):
            need(item[field] == definition[field], 'item_source_binding')
        need(item['SourceCatalogSha256'] == definition['SourceSha256'] and
             1 <= item['Quantity'] <= definition['MaximumStack'], 'item_source_binding')
        if sid in set(map(str, equipment.values())):
            slot = next(int(s) for s, value in equipment.items() if value == int(sid))
            need(item['EquipmentSlot'] == slot and item['Genre'] == 0 and item['Quantity'] == 1 and
                 item['RequiredLevel'] <= actor['Level'], 'equipment_source_binding')
        item_keys[int(sid)] = item_key
        totals[item_key] = totals.get(item_key, 0) + item['Quantity']
        weight += item['Weight'] * item['Quantity']
    need(weight <= 100000, 'inventory_weight')
    need(set(totals) == set(definitions), 'inventory_definition_closure')
    for item_key, definition in definitions.items():
        expected = 989 if item_key == '1/0/45' else 990 if definition['Genre'] == 1 else 1
        need(totals[item_key] == expected, 'inventory_exact_totals')
    glove, sword = fences[5], fences[10]
    need(item_keys.get(glove['ItemInstanceId']) == '0/0/4219' and
         item_keys.get(sword['ItemInstanceId']) == '0/2/14219' and
         glove['ItemInstanceId'] in bag_ids and equipment['2'] == sword['ItemInstanceId'],
         'glove_sword_final_binding')

    ledger = exact(test.get('Items'), set(('PolicyId CatalogSha256 MaximumWeight DefaultLoadoutApplied '
                                          'Issued Grants Uses CooldownUntilUnixMs').split()), 'items_ledger_schema')
    need(ledger['PolicyId'] == 'new-source-items-isolated-combat-test-v1' and
         ledger['CatalogSha256'] == contract['catalog_sha256'] and
         integer_field(ledger, 'MaximumWeight', 'items_ledger_policy') == 100000 and
         ledger['DefaultLoadoutApplied'] is True, 'items_ledger_policy')
    issued = id_map(ledger['Issued'], 'issued_map')
    grants = arr(ledger['Grants'], 'grants_array')
    uses = arr(ledger['Uses'], 'uses_array')
    need(set(issued) == set(stock) == set(map(str, range(1, 50))) and len(grants) == 2 and len(uses) == 1,
         'exact_issuance_and_use_count')
    quantities, granted, consumed = {}, {}, {}
    next_id = 1
    for grant, fence, receipt in zip(grants, fences[2:4], receipts[2:4]):
        exact(grant, {'OperationId','Action','AcceptedUnixMs','Deltas'}, 'grant_schema')
        need(grant['OperationId'] == fence['OperationId'] and grant['Action'] == fence['Action'] and
             integer_field(grant, 'AcceptedUnixMs', 'grant_time') == receipt['AcceptedUnixMs'], 'grant_receipt_binding')
        deltas = arr(grant['Deltas'], 'grant_deltas_array')
        is_equipment = grant['Action'] == 'grant-equipment'
        need(len(deltas) == (19 if is_equipment else 30), 'grant_delta_count')
        for delta in deltas:
            exact(delta, {'InstanceId','ItemKey','Quantity'}, 'delta_schema')
            instance = integer_field(delta, 'InstanceId', 'delta_instance', 1)
            quantity = integer_field(delta, 'Quantity', 'delta_quantity', 1)
            need(instance == next_id and delta['ItemKey'] == item_keys.get(instance), 'delta_order_source_binding')
            definition = definitions[item_keys[instance]]
            need((definition['Genre'] == 0) == is_equipment and quantity == (1 if is_equipment else 99),
                 'delta_quantity_kind')
            quantities[instance] = granted[instance] = quantity
            consumed[instance] = 0
            next_id += 1
    need(next_id == 50, 'grant_issuance_closure')

    use = exact(uses[0], USE_FIELDS, 'use_schema')
    fence, receipt = fences[12], receipts[12]
    for field in USE_FIELDS - {'OperationId'}:
        number(use[field], 'use_integer_schema')
    used_id = use['InstanceId']
    need(use['OperationId'] == fence['OperationId'] == receipt['OperationId'] and
         use['AcceptedUnixMs'] == receipt['AcceptedUnixMs'] and used_id == fence['ItemInstanceId'],
         'use_private_receipt_ledger_binding')
    need(item_keys.get(used_id) == '1/0/45' and used_id in bag_ids and
         stock[str(used_id)]['Generation'] == fence['ItemGeneration'] == 1 and
         stock[str(used_id)]['EquipmentSlot'] == fence['EquipmentSlot'] == 0,
         'use_item_generation_slot_binding')
    need(used_id == min(instance for instance, key_value in item_keys.items() if key_value == '1/0/45'),
         'first_mana_stack_selection')
    need(use['QuantityBefore'] == quantities[used_id] == 99 and stock[str(used_id)]['Quantity'] == 98,
         'used_stack_99_to_98')
    need(use['ManaBefore'] == 68 and use['ManaAfter'] == use['MaxMana'] == 70 and
         use['HpBefore'] == use['HpAfter'] and 0 < use['HpBefore'] <= use['MaxHp'] == 3000,
         'use_resource_ledger')
    mana_definition = definitions['1/0/45']
    need(use['ManaAfter'] == min(use['MaxMana'], use['ManaBefore'] + use['MaxMana'] * mana_definition['ManaPercent'] // 100) and
         use['HpAfter'] == min(use['MaxHp'], use['HpBefore'] + use['MaxHp'] * mana_definition['HpPercent'] // 100),
         'source_recovery_arithmetic')
    quantities[used_id] -= 1
    consumed[used_id] += 1
    cooldowns = obj(ledger['CooldownUntilUnixMs'], 'cooldown_schema')
    expected_cooldown = str(mana_definition['SourceEffectId'])
    need(set(cooldowns) == {expected_cooldown} and
         number(cooldowns[expected_cooldown], 'cooldown_value') == use['AcceptedUnixMs'] + 1000,
         'cooldown_ledger_closure')
    for sid, issue in issued.items():
        instance = int(sid)
        exact(issue, {'InstanceId','ItemKey','TotalGranted','TotalConsumed'}, 'issue_schema')
        for field in ('InstanceId','TotalGranted','TotalConsumed'):
            number(issue[field], 'issue_integer_schema')
        need(issue['InstanceId'] == instance and issue['ItemKey'] == item_keys[instance] and
             issue['TotalGranted'] == granted[instance] and issue['TotalConsumed'] == consumed[instance] and
             issue['TotalGranted'] - issue['TotalConsumed'] == quantities[instance] == stock[sid]['Quantity'],
             'grant_issue_inventory_conservation')
    need(sum(row['TotalConsumed'] for row in issued.values()) == 1, 'exact_total_consumed')

    # Returned resources are checked only as end-state, never as potion evidence.
    resources = exact(test.get('Resources'), {'Mana','MaxMana','Stamina','MaxStamina'}, 'final_resource_schema')
    for field in resources:
        number(resources[field], 'final_resource_integer_schema')
    need(integer_field(player, 'Hp', 'final_hp') == integer_field(player, 'MaxHp', 'final_hp') == 3000 and
         resources['Mana'] == resources['MaxMana'] == 70 and
         resources['Stamina'] == resources['MaxStamina'] == 100, 'returned_resource_end_state')
    return {
        'status': 'PASS', 'scope': 'narrow_c2_fx_fourteen_action_read_only_durable_save_audit',
        'private_fence_actions': 14, 'same_owner_receipts': 14,
        'ordered_cast_skills': [35, 36, 78], 'white_rabbit_generations': [1, 2],
        'complete_combat_ledger_validation': 'not_run',
        'client_result_pass_operations_and_owner_bound': True,
        'unique_use_potion_bound': True, 'receipt_revisions_equal_expected_plus_one': True,
        'item_generation': 1, 'used_stack_before': 99, 'used_stack_after': 98,
        'potion_totals_by_public_particular': {'42': 990, '45': 989, '48': 990},
        'item_instances': 49, 'bag_instances': 44, 'equipped_instances': 5, 'free_bag_cells': 20,
        'use_mana_before': 68, 'use_mana_after': 70, 'use_max_mana': 70,
        'use_hp_unchanged': True, 'total_consumed': 1, 'grants_issues_inventory_conserved': True,
        'returned_town': True, 'stamina_unchanged_save_evidence': 'not_available_in_use_ledger',
        'intent_digest_recomputed': False, 'host_business_store_validation': 'not_run',
        'cold_reconnect': False, 'lifecycle_provenance': 'caller_attestation_only',
    }


class SafeParser(argparse.ArgumentParser):
    def error(self, _):
        raise AuditFailure('cli_arguments_invalid')


def main(argv=None):
    try:
        parser = SafeParser(description=__doc__)
        parser.add_argument('--save', required=True, help='New isolated business-world JSON input; never printed.')
        parser.add_argument('--fences', required=True, help='Actual same-run private operation-fences JSON array; never printed.')
        parser.add_argument('--client-result', required=True, help='Actual same-run private client RESULT JSON; identity is never printed.')
        for name in ('save', 'fences', 'client-result'):
            parser.add_argument('--expected-' + name + '-sha256')
        for name in ('new-isolated-save', 'actual-client-fences', 'normal-host-stop', 'echild'):
            parser.add_argument('--confirm-' + name, action='store_true')
        parser.add_argument('--client-exit-code', type=int, required=True)
        parser.add_argument('--host-exit-code', type=int, required=True)
        args = parser.parse_args(argv)
        need(args.confirm_new_isolated_save and args.confirm_actual_client_fences and
             args.confirm_normal_host_stop and args.confirm_echild and
             args.client_exit_code == args.host_exit_code == 0, 'lifecycle_attestation_required')
        expected = {name: getattr(args, 'expected_' + name + '_sha256') for name in ('save', 'fences', 'client_result')}
        need(all(type(value) is str and re.fullmatch('[0-9a-f]{64}', value) for value in expected.values()),
             'expected_input_sha256_required')
        contract = load_contract()
        save_raw = read_bounded(args.save, 8 * 1024 * 1024)
        fences_raw = read_bounded(args.fences, 256 * 1024)
        result_raw = read_bounded(args.client_result, 1024 * 1024)
        actual = {name: hashlib.sha256(raw).hexdigest() for name, raw in
                  [('save', save_raw), ('fences', fences_raw), ('client_result', result_raw)]}
        need(actual == expected, 'actual_read_bytes_sha256_mismatch')
        report = audit(decode(save_raw), decode(fences_raw), decode(result_raw), contract)
        report['actual_read_bytes_sha256'] = actual
        print(json.dumps(report, ensure_ascii=True, sort_keys=True, separators=(',', ':')))
        return 0
    except AuditFailure as exc:
        # exc carries only locally authored constant codes; never includes a value/path/key.
        print(json.dumps({'status':'FAIL', 'scope':'narrow_c2_fx_fourteen_action_read_only_durable_save_audit', 'code':str(exc)}, sort_keys=True))
        return 1
    except Exception:
        # Do not emit tracebacks, imported data, paths or raw parser errors.
        print(json.dumps({'status':'FAIL', 'scope':'narrow_c2_fx_fourteen_action_read_only_durable_save_audit', 'code':'unexpected_internal_error'}, sort_keys=True))
        return 2


if __name__ == '__main__':
    sys.exit(main())
