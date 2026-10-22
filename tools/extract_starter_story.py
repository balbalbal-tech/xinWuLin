#!/usr/bin/env python3
"""Reproduce the bounded original-GS starter contract, never execute original GS.
The generated contract is not a registration or permission API. Original source
pins and 258 runtime admission remain unchanged. No existing contract is an input.
"""
import argparse
import hashlib
import json
import os
import re
import tempfile
from pathlib import Path

SOURCE_COMMIT = '5988037fa7f800370581c30c23d3b12a37655a9c'
MANIFEST_SHA256 = 'bfb37d6cad40025f5217d1a05db81146a331ce5117211d34ed3cf51ebab7deaf'
CONTRACT_SHA256 = 'a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec'
TASK_SCOPE = (261, 262, 263)
RESOURCE = Path('server-business/Online/StarterStory/Resources')


def require(value, code):
    if not value:
        raise ValueError(code)


def verified_sources(resource):
    raw = (resource / 'manifest.json').read_bytes()
    require(hashlib.sha256(raw).hexdigest() == MANIFEST_SHA256, 'starter_manifest_hash')
    manifest = json.loads(raw)
    require(manifest['sourceCommit'] == SOURCE_COMMIT and manifest['originalExecuted'] is False
            and manifest['sourceContractSha256'] == CONTRACT_SHA256, 'starter_manifest_identity')
    sources = {}
    entries = {}
    for entry in manifest['files']:
        path = entry['path']
        require(not Path(path).is_absolute() and '..' not in Path(path).parts and path not in sources, 'starter_source_path')
        value = (resource / 'original' / path).read_bytes()
        require(len(value) == entry['bytes'] and hashlib.sha256(value).hexdigest() == entry['sha256'], 'starter_source_hash:' + path)
        blob = hashlib.sha1(b'blob ' + str(len(value)).encode() + b'\0' + value).hexdigest()
        require(blob == entry['gitBlob'], 'starter_source_blob:' + path)
        require(entry['sourceUrl'] == 'https://github.com/balbalbal-tech/gs/blob/' + SOURCE_COMMIT + '/' + path, 'starter_source_url')
        sources[path] = value
        entries[path] = entry
    require(len(sources) == 10, 'starter_source_closure')
    return sources, entries


def table(raw):
    # Match the production reader: strict GBK, exact tabs/trailing empty cells.
    lines = raw.decode('gbk', errors='strict').replace('\r\n', '\n').split('\n')
    return lines[0].split('\t'), [{'line': i + 1, 'cells': line.split('\t')} for i, line in enumerate(lines)]


def unique_rows(rows, key_index, keys, width):
    result = []
    for key in keys:
        matches = [r for r in rows[1:] if len(r['cells']) > key_index and r['cells'][key_index] == str(key)]
        require(len(matches) == 1, 'starter_source_row_identity:' + str(key))
        require(len(matches[0]['cells']) == width, 'starter_source_row_width')
        result.append(matches[0])
    return sorted(result, key=lambda r: r['line'])


def references(tasks, indices):
    result = set()
    for task in tasks:
        for index in indices:
            text = task['cells'][index]
            if not text:
                continue
            tokens = text.split('&')
            require(all(re.fullmatch('[1-9][0-9]*', s) for s in tokens) and len(tokens) == len(set(tokens)), 'starter_reference_syntax')
            result.update(tokens)
    return sorted(result, key=int)


def storage(lua, task_ids):
    def number(name):
        values = re.findall(r'\b' + name + r'\s*=\s*(\d+)\s*,', lua)
        require(len(values) == 1, 'starter_lua_constant:' + name)
        return int(values[0])
    start, count = number('GT_TASK_ID_START'), number('GLV_GT_TASK_NUM') + 1
    require(number('GLV_GT_TASK_ADD') == 4, 'starter_lua_storage_segments')
    arrays = re.findall(r'\btGtTaskID\s*=\s*\{([\d\s,]+)\}', lua)
    require(len(arrays) == 1, 'starter_lua_completion_array')
    variables = [int(x) for x in arrays[0].split(',') if x.strip()]
    # Explicit bounded recognizer, not a Lua interpreter. Pins cover the complete
    # script; fail on a new layout instead of guessing how arbitrary Lua behaves.
    divisors = set(re.findall(r'nTabIdx\s*=\s*ceil\(nTaskI[dD]/(\d+)\)', lua))
    moduli = set(re.findall(r'nBit\s*=\s*mod\(nTaskI[dD],(\d+)\)', lua))
    require(len(divisors) == 1 and divisors == moduli, 'starter_lua_completion_formula')
    zero_bits = set(re.findall(r'if nBit == 0 then\s+nBit = (\d+);\s+end', lua))
    require(zero_bits == divisors, 'starter_lua_completion_zero_bit')
    bits = int(next(iter(divisors)))
    require(bits > 0 and count > 0, 'starter_lua_storage_domain')
    completion = []
    for task_id in task_ids:
        index = (task_id - 1) // bits
        require(index < len(variables), 'starter_lua_completion_bounds')
        completion.append({'task': task_id, 'variable': variables[index], 'bit': (task_id - 1) % bits + 1})
    return {'activeSlots': list(range(start, start + count)), 'triggerCountOffset': count,
            'triggerStateOffset': count * 2, 'extraOffset': count * 3, 'completion': completion}


def extract(sources, entries):
    """Pure extraction, separately testable. Production callers verify bytes first."""
    main_header, main = table(sources['settings/gtask/gtask_main.txt'])
    tasks = unique_rows(main, 1, TASK_SCOPE, len(main_header))
    condition_header, conditions = table(sources['settings/gtask/gtask_condition.txt'])
    conditions = unique_rows(conditions, 0, references(tasks, (5, 6)), len(condition_header))
    prize_header, prizes = table(sources['settings/gtask/gtask_prize.txt'])
    prizes = unique_rows(prizes, 0, references(tasks, (7, 8)), len(prize_header))
    dialog_header, dialogs = table(sources['settings/gtask/gtask_dialog.txt'])
    selected_dialogs = []
    for task_id in TASK_SCOPE:
        for phase in ('get_talk', 'finish_talk'):
            found = [r for r in dialogs[1:] if len(r['cells']) >= 2 and r['cells'][:2] == [str(task_id), phase]]
            require(len(found) == 1 and len(found[0]['cells']) == len(dialog_header), 'starter_dialog_identity')
            selected_dialogs.append(found[0])
    weapon_path = 'settings/item/weapon.txt'
    weapon_header, weapons = table(sources[weapon_path])
    item_actions = [r for r in prizes if r['cells'][1] == 'Item']
    require(len(item_actions) == 1, 'starter_item_scope')
    descriptor = item_actions[0]['cells'][2].split(',')
    require(len(descriptor) == 11, 'starter_item_descriptor')
    selected = [r for r in weapons[1:] if len(r['cells']) >= 4 and r['cells'][1:4] == descriptor[:3]]
    require(len(selected) == 1 and len(selected[0]['cells']) == len(weapon_header), 'starter_weapon_identity')
    selected = [dict(selected[0])]
    selected[0]['fields'] = [{'column': i + 1, 'header': header.strip('"'), 'value': value}
                             for i, (header, value) in enumerate(zip(weapon_header, selected[0]['cells']))]
    lookalikes = [r for r in weapons[1:] if len(r['cells']) >= 4 and r['cells'][0] == selected[0]['cells'][0]
                 and r['cells'][1:4] != descriptor[:3]]
    require(len(lookalikes) == 1, 'starter_weapon_lookalike_scope')
    warning = f"Same name at line{lookalikes[0]['line']} has particular{lookalikes[0]['cells'][3]}; tutorial requires{descriptor[2]}."
    return {
        'sourceCommit': SOURCE_COMMIT,
        'scope': 'Original source rules only; not executed or original birth proven',
        'tasks': tasks, 'mainHeader': main_header, 'conditions': conditions, 'conditionHeader': condition_header,
        'actionsAndRewards': prizes, 'prizeHeader': prize_header,
        'dialogs': sorted(selected_dialogs, key=lambda r: r['line']), 'dialogHeader': dialog_header,
        'weapon': {'path': weapon_path, 'gitBlob': entries[weapon_path]['gitBlob'], 'rows': selected,
                   'stackLimit': 'Not explicitly present in source table; no inferred cap', 'lookalikeWarning': warning},
        'storage': storage(sources['script/task/global_task/gtask_head.lua'].decode('gb18030', errors='strict'), TASK_SCOPE),
        'creationBoundary': 'NEW initial level1/EXP0/route0/cash0 is project design, not source-proven original birth; task261 can be offered at source NPC if eligibility holds.'
    }


def generate(resource):
    sources, entries = verified_sources(Path(resource))
    raw = (json.dumps(extract(sources, entries), ensure_ascii=False, indent=2) + '\n').encode('utf-8')
    require(hashlib.sha256(raw).hexdigest() == CONTRACT_SHA256, 'starter_generated_identity_drift')
    return raw


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--root', type=Path, default=Path(__file__).resolve().parents[1])
    parser.add_argument('--output', type=Path)
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    resource = args.root / RESOURCE
    raw = generate(resource)
    output = args.output or resource / 'first-slice-source-contract.json'
    if args.check:
        require(output.read_bytes() == raw, 'starter_contract_stale')
    else:
        output.parent.mkdir(parents=True, exist_ok=True)
        with tempfile.NamedTemporaryFile(dir=output.parent, delete=False) as stream:
            temporary = Path(stream.name)
            try:
                stream.write(raw)
                stream.flush()
                os.fsync(stream.fileno())
            except BaseException:
                temporary.unlink(missing_ok=True)
                raise
        try:
            os.replace(temporary, output)
        finally:
            temporary.unlink(missing_ok=True)
    print('PASS exact original-source starter contract: 3 tasks; no runtime admission changed')


if __name__ == '__main__':
    main()
