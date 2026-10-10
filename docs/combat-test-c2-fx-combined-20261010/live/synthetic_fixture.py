"""Build a minimal SYNTHETIC audit slice. This is deliberately not a full Host save."""
from copy import deepcopy
from validate_potion_save import ACTIONS, CAST_SKILLS, FENCE_FIELDS, load_contract


def make_fixture():
    contract = load_contract()
    items, issues, deltas = {}, {}, [[], []]
    next_instance = 1
    equipment = {}
    for definition in contract['items']:
        for _ in range(10 if definition['Genre'] == 1 else 1):
            instance = next_instance
            next_instance += 1
            quantity = 99 if definition['Genre'] == 1 else 1
            row = {field: definition[field] for field in ('Genre','Detail','Particular','Name','Weight','RequiredLevel','EquipmentSlot')}
            row.update(InstanceId=instance, Generation=1, Quantity=quantity, SourceCatalogSha256=definition['SourceSha256'])
            items[str(instance)] = row
            issues[str(instance)] = dict(InstanceId=instance, ItemKey=definition['Key'], TotalGranted=quantity, TotalConsumed=0)
            deltas[definition['Genre']].append(dict(InstanceId=instance, ItemKey=definition['Key'], Quantity=quantity))
            if definition['Genre'] == 0 and (definition['Detail'] == 2 or definition['EquipmentSlot'] != 2):
                equipment[str(definition['EquipmentSlot'])] = instance
    mana = min(int(k) for k, item in items.items() if item['Genre'] == 1 and item['Particular'] == 45)
    glove = next(int(k) for k, item in items.items() if item['Genre'] == 0 and item['Detail'] == 0)
    sword = equipment['2']
    items[str(mana)]['Quantity'] -= 1
    issues[str(mana)]['TotalConsumed'] += 1
    bag = [int(k) for k in items if int(k) not in equipment.values()] + [0] * 20
    fences, receipts = [], []
    for i, action in enumerate(ACTIONS):
        f = {name: 0 for name in FENCE_FIELDS}
        f.update(Action=action, OperationId=f'{i + 1:032x}', ExpectedActorRevision=i+1,
                 ExpectedPlayerRevision=i+1, ExpectedTestRevision=i)
        if action in ('equip','use-potion'):
            f.update(ItemInstanceId=glove if i == 5 else sword if i == 10 else mana,
                     ItemGeneration=1, EquipmentSlot=2 if action == 'equip' else 0)
        if action in ('travel-out','travel-return'):
            f['TargetMap'] = 105 if action == 'travel-out' else 100
        if action == 'cast-skill':
            f.update(SkillId=CAST_SKILLS[i], SkillLevel=1, TargetId=105005 if i == 11 else 105001,
                     TargetGeneration=1 if i == 6 else 2, ExpectedTargetRevision=1)
        fences.append(f)
        receipts.append(dict(OperationId=f['OperationId'], IntentSha256='a'*64, Action=action,
                             AcceptedUnixMs=1700000001000+i*1000, ActorRevision=i+2,
                             PlayerRevision=i+2, TestRevision=i+1))
    grants = [dict(OperationId=fences[i]['OperationId'], Action=fences[i]['Action'],
                   AcceptedUnixMs=receipts[i]['AcceptedUnixMs'], Deltas=deepcopy(deltas[i-2])) for i in (2,3)]
    use = dict(OperationId=fences[12]['OperationId'], AcceptedUnixMs=receipts[12]['AcceptedUnixMs'],
               InstanceId=mana, QuantityBefore=99, HpBefore=2800, HpAfter=2800, MaxHp=3000,
               ManaBefore=68, ManaAfter=70, MaxMana=70)
    inv = dict(Version=2, Width=8, Height=8, MaximumWeight=100000, NextInstanceId=50,
               BagSlots=bag, Equipment=equipment, Items=items)
    ledger = dict(PolicyId='new-source-items-isolated-combat-test-v1', CatalogSha256=contract['catalog_sha256'],
                  MaximumWeight=100000, DefaultLoadoutApplied=True, Issued=issues, Grants=grants,
                  Uses=[use], CooldownUntilUnixMs={'198':use['AcceptedUnixMs']+1000})
    player = dict(CharacterId=101, CharacterGeneration=1, Revision=15, CreatedUtc='2023-11-14T22:13:20Z',
                  Position={'Map':100}, Hp=3000, MaxHp=3000, Inventory=inv)
    test = dict(CharacterId=101, Generation=1, Revision=14,
                CatalogSha256='866cfb0c38432639aad28a1ed7afb10a82754fa82be2fba8e49312af5bb14f3e',
                Resources=dict(Mana=70, MaxMana=70, Stamina=100, MaxStamina=100), Receipts=receipts, Items=ledger)
    world = dict(Mode='gs-business-lua55-online-v1', Version=1, Accounts={'synthetic_owner':{}},
                 Characters={'101':dict(Id=101, Account='synthetic_owner', ProvenanceKind='new-player-onboarding')},
                 Gameplay={'Actors':{'101':dict(Id=101, Generation=1, Level=60, Revision=15, Map=100)}},
                 AdventurePlayers={'101':player}, CombatTestWorld=dict(PolicyId='new-isolated-combat-test-v1',
                 WorldId='b'*32, CreatedUnixMs=1700000000000, Players={'101':test}))
    return world, fences


def make_client_result(fences):
    return dict(status='PASS', characterId=101, generation=1, operations=deepcopy(fences))
