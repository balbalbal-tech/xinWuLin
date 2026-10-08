#!/usr/bin/env python3
"""Deterministic original-byte/binding checks. Never runs original code or a build."""
import hashlib
import json
import re
from pathlib import Path

HERE = Path(__file__).resolve().parents[2]
PROJECT = HERE.parent
BASE = PROJECT / 'candidate-second-gameplay-integration-20261008'
SOURCE = PROJECT / 'analysis-inputs/ordinary-shop-source-20261008'
checks = 0

def check(condition, label):
    global checks
    assert condition, label
    checks += 1

def sha(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

pins = json.loads((SOURCE / 'pinned-source-index.json').read_text())
for path, evidence in pins.items():
    data = (SOURCE / path).read_bytes()
    check(hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest() == evidence['blob'], path)

forms = {}
dependencies = {}
for name, count in [('NpcStoreForm', 133), ('BuyCostForm', 28), ('NpcBackBuyForm', 25)]:
    rel = Path('client/assets/ui/source') / ('Legacy' + name + '.json')
    check((HERE / rel).read_bytes() == (SOURCE / 'retained' / rel).read_bytes(), name + ':exact_retained_bytes')
    form = json.loads((HERE / rel).read_text())
    check(len(form['nodes']) == count, name + ':all_source_nodes')
    check(len({n['id'] for n in form['nodes']}) == count, name + ':unique_source_ids')
    forms[name] = form
    for node in form['nodes']:
        for component in node['components']:
            resources = [component.get('font'), component.get('texture'), (component.get('sprite') or {}).get('texture')]
            for resource in resources:
                if not resource:
                    continue
                check(resource.startswith('res://assets/'), 'source_resource_path')
                path = Path('client') / resource.removeprefix('res://')
                check((BASE / path).read_bytes() == (SOURCE / 'retained' / path).read_bytes(), str(path))
                dependencies[str(path)] = sha(BASE / path)

def scope(form, root):
    transforms = {str(n['transform']['_fileId']): n for n in form['nodes']}
    members = {}
    def collect(node):
        for ref in node['transform']['m_Children']:
            child = transforms[str(ref['fileID'])]
            name = child['name']
            if name.startswith('$'):
                member = 'm_' + (name[1:name.index('@')] if '@' in name else name[1:-1] if name.endswith('?') else name[1:])
                check(member not in members, 'scoped_member_unique:' + member)
                members[member] = child
            if not name.endswith('?'):
                collect(child)
    collect(root)
    return members

bindings = json.loads((SOURCE / 'bindings.json').read_text())
store = forms['NpcStoreForm']
root = next(n for n in store['nodes'] if n['name'] == 'NpcStoreForm')
root_members = scope(store, root)
check(set(root_members) == set(bindings['rootMembers']), 'root_scopes_exact')
for member, expected in bindings['rootMembers'].items():
    check(root_members[member]['id'] == expected['fileID'], member)
for name, subform in bindings['subforms'].items():
    root = next(n for n in store['nodes'] if n['id'] == subform['root']['fileID'])
    members = scope(store, root)
    check(set(members) == set(subform['members']), name + ':scope_set')
    for member, expected in subform['members'].items():
        check(members[member]['id'] == expected['fileID'], name + ':' + member)

grid_shapes = {}
for form_name, form in forms.items():
    for node in form['nodes']:
        for component in node['components']:
            s = component['serialized']
            if 'm_template' in s:
                grid_shapes[node['id']] = [s['arrangement'], s['maxPerLine'], s['maxOppositeLine'], s['cellWidth'], s['cellHeight']]
check(grid_shapes == {
    '1532750532815360': [0, 5, 6, 92, 92], '1636628029570223': [0, 5, 6, 92, 92],
    '1533662763483070': [1, 7, 5, 92, 92], '1354183890319567': [0, 5, 4, 92, 92]}, 'exact_source_grid_geometry')
cost = forms['BuyCostForm']
cost_members = scope(cost, next(n for n in cost['nodes'] if n['name'] == 'BuyCostForm'))
check(cost_members['m_countInputObj']['id'] == '1884222269845236', 'cost_quantity_subscope')
check('m_addBtn' not in cost_members and 'm_countLbl' not in cost_members, 'cost_scope_no_cross_subform_binding')
check(set(scope(cost, cost_members['m_countInputObj'])) == {'m_addBtn', 'm_subBtn', 'm_countLbl'}, 'quantity_scope_exact')
join = PROJECT / 'analysis-inputs/shop-client-join-20261008/joined-shop-items.json'
check(sha(join) == 'fa60d3a52b14739b1e3bcdb0b5155fe87c86802379e7629c09680e74a3bc8624', 'pinned_client_join')
check(len(json.loads(join.read_text())['records']) == 1520, '1520_client_rows_only')
icons_path = BASE / 'client/assets/ui/source/runtime-item-icons.json'
icons = json.loads(icons_path.read_text())['icons']
atlas = (SOURCE / 'source/Assets/Resources/UI_Item.prefab').read_text()
for key in ['UI_Item:food_001a0', 'UI_Item:wea_bla_003a0']:
    icon = icons[key]
    chunk = re.search(r'  - name: ' + re.escape(key.split(':')[1]) + r'\n(?P<fields>(?:    [^\n]+\n)+)', atlas)['fields']
    fields = {k: int(v) for k, v in re.findall(r'    (\w+): (\d+)', chunk)}
    check(icon['rect'] == [fields[k] for k in ['x', 'y', 'width', 'height']], 'fixture_exact_source_icon_rect:' + key)
    texture = Path('client') / icon['texture'].removeprefix('res://')
    check(sha(BASE / texture) == icon['sourceTextureSha256'], 'fixture_exact_source_icon_bytes:' + key)
dependencies['client/assets/ui/source/runtime-item-icons.json'] = sha(icons_path)
fallback = Path('client/assets/ui/source/simhei_aa4560dd8f.ttf')
check(sha(BASE / fallback) == 'aa4560dd8fe5645745fed3ffa301c3ca4d6c03cbd738145b613303961ba733b8', 'existing_original_cjk_fallback')
dependencies[str(fallback)] = sha(BASE / fallback)

# Reuse the existing rendering implementation without editing or forking it.
for name in ['SourcePrefabView.cs', 'SourcePrefabView.Layout.cs', 'SourceFonts.cs', 'SourceIcons.cs', 'Ui.cs']:
    path = Path('client/UI') / name
    dependencies[str(path)] = sha(BASE / path)
    check(not (HERE / path).exists(), 'existing_renderer_not_duplicated:' + name)
for path in (HERE / 'client').rglob('*.cs'):
    if 'QA' in path.parts:
        continue
    content = path.read_text()
    for forbidden in ['NpcShopBuyItem(', 'NpcShopBuyBack(', 'TcpClient', 'BusinessOp.', 'File.Write', 'SaveAsync(', 'HttpClient']:
        check(forbidden not in content, 'no_mutation_capability:' + str(path.relative_to(HERE)) + ':' + forbidden)
model = (HERE / 'client/Business/OriginalShopPresentation.cs').read_text()
check('public bool CanTransact => false;' in model, 'zero_transaction_capability')
check('ClientJoinSha256 = "' + sha(join) + '"' in model, 'runtime_hash_matches_audited_join')
check(not (HERE / 'server').exists() and not (HERE / 'server-business').exists(), 'no_parallel_server_state')
check(not any('OriginalShopPresentation' in p.read_text(errors='strict') for p in (BASE / 'client/Business').glob('*.cs')), 'no_production_npc_wiring')

report = {'passed': True, 'checks': checks, 'scope': 'original source bytes, scoped bindings and additive component boundary only',
          'originalSourceFiles': len(pins), 'sourceGraphs': {k: len(v['nodes']) for k, v in forms.items()},
          'gridShapes': grid_shapes, 'reusedBaselineDependencies': dependencies,
          'admittedOriginalMerchants': 0, 'admittedOriginalOffers': 0, 'runtimeCompiled': False, 'rendered': False}
(HERE / 'verification/source-check.json').write_text(json.dumps(report, ensure_ascii=False, indent=2) + '\n')
print(json.dumps({'passed': True, 'checks': checks, 'originalSourceFiles': len(pins), 'sourceGraphs': report['sourceGraphs']}))
