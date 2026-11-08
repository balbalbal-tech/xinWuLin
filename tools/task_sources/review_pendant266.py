#!/usr/bin/env python3
"""Authenticate original GS266/267 sources; emit review evidence, never grant authority."""
import argparse, gzip, hashlib, json
from pathlib import Path

def require(value, reason):
    if not value:
        raise ValueError(reason)

def build(raw, pins):
    for key, pin in pins.items():
        require(len(raw[key]) == pin['bytes'] and hashlib.sha256(raw[key]).hexdigest() == pin['sha256'], 'source_identity:' + key)
    tables = {key: value.decode('gb18030').splitlines() for key, value in raw.items() if key not in ('contacts', 'provenance')}
    def row(table, identifier):
        matches = [(n, line.split('\t')) for n, line in enumerate(tables[table], 1)
                   if len(line.split('\t')) > (1 if table == 'main' else 0) and line.split('\t')[1 if table == 'main' else 0] == str(identifier)]
        require(len(matches) == 1, 'unique_source_row')
        return matches[0]
    def cells(table, identifier):
        return row(table, identifier)[1]
    require(cells('condition', 298)[1:4] == ['TaskID', '264', '1'], 'male_prerequisite')
    require(cells('condition', 299)[1:4] == ['TaskID', '265', '1'], 'female_prerequisite')
    require(cells('prize', 241)[1:5] == ['Tv', '3359', '1', ''], 'increment_not_assignment')
    require(cells('prize', 246)[1:3] == ['Exp', '20'], 'complete_exp_reward')
    item = cells('prize', 254)
    require(item[1:4] == ['Item', '0,102,45,1,1,-1,-1,-1,-1,-1,-1', '新手玉佩'], 'exact_item_reward')
    ring = tables['ring'][60].split('\t')
    require(ring[:4] == ['新手玉佩', '0', '102', '45'] and ring[14] == '1', 'ring61_exact_source')
    require(all(ring[x] == '' for x in (15, 16, 17, 27)), 'no_invented_item_qualification')
    require(ring[22] == '任务物品' and ring[25:27] == ['0', '0'], 'ring_column_semantics')
    lua = '\n'.join(tables['lua'])
    require('gf_GetTaskBit(tGtTask.tGtTaskID[nTabIdx],nBit)' in lua and 'if nValue == 1 and nResult == nValue then' in lua, 'original_completion_bit')
    require('SetTask(nValue1, nValue2 + GetTask(nValue1));' in lua and 'if nValue3 then' in lua, 'original_increment')
    contacts = json.loads(gzip.decompress(raw['contacts']))
    provenance = json.loads(gzip.decompress(raw['provenance']))
    tasks = []
    for task, prerequisite, condition, publisher in [(266, 264, 298, '男装店老板'), (267, 265, 299, '女装店老板')]:
        line, main = row('main', task)
        require(main[:9] == ['拜见饰品店老板', str(task), '0', publisher, '饰品店老板', str(condition), '', '241', '254&246'], 'exact_main_chain')
        require(main[9:14] == ['3;50', '3;50', '-1', '-1', ''], 'room_cancel_skip_fields')
        proof = next(t for t in provenance['tasks'] if t['taskId'] == task)
        require(proof['sourceLine'] == line and proof['rawCells'] == main, 'provenance_exact')
        association = next(t for t in contacts['tasks'] if t['taskId'] == task)
        endpoints = {}
        for phase in ('accept', 'finish'):
            contact = association['contacts'][phase]
            require(contact['sourceContact'] is None and not contact['automaticBindingAllowed'], 'no_automatic_contact')
            require(contact['rawNpcName'] == main[3 if phase == 'accept' else 4], 'contact_name')
            endpoints[phase] = {'rawNpcName': contact['rawNpcName'], 'candidateCount': len(contact['candidates']),
                'sourceMapIds': sorted({c['sourceGsMapId'] for c in contact['candidates']}),
                'gs100CandidatesNotSelected': [c for c in contact['candidates'] if c['sourceGsMapId'] == 100],
                'selectedOrigin': None, 'blockedReasons': contact['blockedReasons']}
        dialogs = [{'line': n, 'cells': text.split('\t')} for n, text in enumerate(tables['dialog'], 1) if text.split('\t')[0] == str(task)]
        require([d['cells'][1] for d in dialogs] == ['get_talk', 'finish_talk'], 'original_dialog_pair')
        zero = prerequisite - 1
        tasks.append({'taskId': task, 'sourceLine': line, 'rawCells': main,
            'requiredCompletedTask': prerequisite, 'completionVariable': 3008 + zero // 31, 'completionBitOrdinal': zero % 31 + 1,
            'acceptAction': {'prizeRowId': 241, 'variable': 3359, 'operation': 'Add', 'amount': 1},
            'finishRewards': [{'prizeRowId': 254, 'sourceArguments': item[2], 'quantity': 1, 'nativeTailNotExecuted': [1, -1, -1, -1, -1, -1, -1]}, {'prizeRowId': 246, 'experience': 20}],
            'contacts': endpoints, 'dialogs': dialogs})
    return {'classification': 'review-only-original-gs-pendant-task-chain', 'sourceCommit': '5988037fa7f800370581c30c23d3b12a37655a9c',
        'executionEnabled': False, 'sourcePins': pins, 'tasks': tasks,
        'item': {'table': 'ring.txt', 'physicalLine': 61, 'rawCells': ring, 'sourceTuple': [0, 102, 45], 'minimumLevel': 1,
                 'groundDisplayResourceLiteral': ring[22], 'tradeFlag': 0, 'dropFlag': 0, 'zeroMeansAllowedPerOriginalHeader': True},
        'blockers': ['GS tasks are not Unity1267-1269 or its rewards', '264/265 prerequisite completion must be proved from authoritative GS bitmap',
                     '15 name-associated NPC candidates per endpoint do not select an exact live origin', 'original NPC script dispatch and selected-contact binding not proved',
                     'accept Tv3359 increment, item plus20XP, completion bit and room rules need one real transaction',
                     'item native argument tail and multi-slot ownership require explicit supported policies',
                     'existing explicit fixed-contact runtime is restricted to261-263; no admission changed']}

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('repo', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--self-test', action='store_true')
    args = parser.parse_args()
    pins = json.loads((Path(__file__).with_name('pendant266-source-pins.json')).read_text())
    raw = {key: (args.repo / pin['path']).read_bytes() for key, pin in pins.items()}
    result = build(raw, pins)
    checks = 1
    if args.self_test:
        for key in pins:
            changed = dict(raw)
            changed[key] += b'changed'
            try:
                build(changed, pins)
            except ValueError:
                checks += 1
            else:
                raise AssertionError('accepted modified ' + key)
        require(result['tasks'][0]['completionVariable'] == 3016 and result['tasks'][0]['completionBitOrdinal'] == 16, 'bitmap264')
        require(result['tasks'][1]['completionVariable'] == 3016 and result['tasks'][1]['completionBitOrdinal'] == 17, 'bitmap265')
        require(all(t['finishRewards'][1]['experience'] == 20 for t in result['tasks']), 'not650')
        require(result['item']['sourceTuple'] != [0, 102, 101] and not result['executionEnabled'], 'no_wrong_item_or_authority')
        checks += 4
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n')
    print(f'PASS {checks} source-contract checks; GS266/267 -> original0/102/45 +20XP; execution disabled')

if __name__ == '__main__':
    main()
