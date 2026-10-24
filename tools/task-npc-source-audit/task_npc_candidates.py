"""Offline GS source candidate audit. Never emits runtime grants or unique bindings."""
import argparse
import hashlib
import json
import re
import struct
from collections import Counter
from pathlib import Path

REVISION = '5988037fa7f800370581c30c23d3b12a37655a9c'

def sha(data):
    return hashlib.sha256(data).hexdigest()

def require(ok, reason):
    if not ok:
        raise ValueError(reason)

def read_pinned(root, relative, pin):
    parts = relative.replace('\\', '/').lstrip('/').split('/')
    require(all(p and p not in ('.', '..') and ':' not in p for p in parts), 'path')
    path = root
    for part in parts:
        path /= part
        require(not path.is_symlink(), 'symlink')
    require(path.is_file() and path.stat().st_size <= 8 * 1024 * 1024, 'file_budget')
    data = path.read_bytes()
    require(len(data) == pin['bytes'] and sha(data) == pin['sha256'], 'source_pin')
    blob = hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()
    require(blob == pin['gitBlob'], 'source_blob')
    return data

def lua_code_without_comments_or_strings(text):
    """Lex only comments/strings; never evaluate Lua or interpret expressions."""
    out = []
    i = 0
    def masked(chunk, token=False):
        return ('__LUA_STRING__' if token else '') + ''.join('\n' if c == '\n' else ' ' for c in chunk)
    while i < len(text):
        comment = text.startswith('--', i)
        start = i + 2 if comment else i
        long_open = re.compile(r'\[(=*)\[').match(text, start) if text[start:start+1] == '[' else None
        if long_open:
            close = ']' + long_open[1] + ']'
            end = text.find(close, start + len(long_open[0]))
            require(end >= 0, 'lua_unterminated_long_token')
            end += len(close)
            out.append(masked(text[i:end], token=not comment))
            i = end
        elif comment:
            end = text.find('\n', i)
            if end < 0:
                end = len(text)
            out.append(masked(text[i:end]))
            i = end
        elif text[i] in ('"', "'"):
            quote, start = text[i], i
            i += 1
            while i < len(text) and text[i] != quote:
                require(text[i] not in '\r\n', 'lua_unterminated_string')
                i += 2 if text[i] == '\\' else 1
            require(i < len(text), 'lua_unterminated_string')
            i += 1
            out.append(masked(text[start:i], token=True))
        else:
            out.append(text[i])
            i += 1
    return ''.join(out)

def source_maps(script):
    # Support the pinned literal grammar only, not Lua execution.
    require(len(script) <= 8 * 1024 * 1024, 'map_script_budget')
    text = lua_code_without_comments_or_strings(script.decode('gb18030'))
    matches = list(re.finditer(r'^Map_Information\s*=\s*\{(.*?)^\};', text, re.M | re.S))
    require(len(matches) == 1, 'map_literal_missing_or_ambiguous')
    body = matches[0][1]
    entry = r'\[[0-9]+\]\s*=\s*1'
    require(re.fullmatch(r'\s*' + entry + r'(?:\s*,\s*' + entry + r')*\s*,?\s*', body) is not None,
            'map_literal_unsupported')
    maps = [int(x) for x in re.findall(r'\[([0-9]+)\]', body)]
    require(len(set(maps)) == len(maps), 'map_duplicate')
    return maps

def task_rows(data):
    require(len(data) <= 8 * 1024 * 1024, 'task_table_budget')
    lines = data.decode('gb18030').splitlines()
    # These are the two actual pinned header rows, not arbitrary skipped lines.
    headers = [('Task_Name', 'Task_ID', 'Task_Flag', 'From_NPC', 'To_NPC'),
               ('任务名字', '任务ID', '重复、记录标记', '接任务npc名字', '完成任务npc名字')]
    require(len(lines) >= 2, 'task_header')
    for text, expected in zip(lines[:2], headers):
        require(tuple(text.split('\t')[:5]) == expected, 'task_header')
    rows = []
    for line, text in enumerate(lines[2:], 3):
        # The original table has one empty line; no comment-row dialect is assumed.
        if text == '':
            continue
        cells = text.split('\t')
        require(len(cells) >= 5 and re.fullmatch('[0-9]+', cells[1]) is not None,
                'task_row_invalid_at_' + str(line))
        rows.append(dict(taskId=int(cells[1]), line=line, name=cells[0], giver=cells[3], recipient=cells[4], rawCells=cells))
    return rows

def cstring(data):
    require(b'\0' in data, 'cstring_termination')
    return data.split(b'\0', 1)[0].decode('gb18030')

def region_records(data, path, map_id):
    require(52 <= len(data) <= 8 * 1024 * 1024, 'region_size')
    count = struct.unpack_from('<I', data)[0]
    require(6 <= count <= 64 and 4 + count * 8 <= len(data), 'region_directory')
    header = 4 + count * 8
    directory = struct.unpack_from('<' + 'I' * count * 2, data, 4)
    ranges = []
    for i in range(count):
        begin, size = header + directory[2*i], directory[2*i+1]
        require(begin + size <= len(data), 'region_bounds')
        if size:
            ranges.append((begin, begin + size))
    ranges.sort()
    require(all(a[1] <= b[0] for a, b in zip(ranges, ranges[1:])), 'region_overlap')
    offset, size = header + directory[4], directory[5]
    if not size:
        return []
    require(size >= 12, 'region_npc_header')
    end = offset + size
    n = struct.unpack_from('<I', data, offset)[0]
    require(n <= 10000, 'region_count')
    offset += 12
    records = []
    for index in range(n):
        require(offset + 80 <= end, 'region_record_truncated')
        start = offset
        template = cstring(data[offset:offset+32])
        name = cstring(data[offset+32:offset+64])
        x, y = struct.unpack_from('<ii', data, offset+64)
        script_len = struct.unpack_from('<H', data, offset+78)[0]
        offset += 80
        require(offset + script_len <= end, 'region_script_truncated')
        raw_script = data[offset:offset+script_len]
        script = cstring(raw_script) if raw_script else ''
        offset += script_len
        records.append(dict(mapId=map_id, regionPath=path, recordIndex=index, recordOffset=start,
                            regionSha256=sha(data), recordSha256=sha(data[start:offset]), templateKey=template,
                            targetName=name, scriptPath=script, nativeX=x, nativeY=y))
    require(offset == end, 'region_trailing_bytes')
    return records

def associate(rows, records, allowed_maps, template_names):
    """Exact names create candidates, never a one-name-to-one-runtime binding."""
    duplicates = Counter(r['taskId'] for r in rows)
    results = []
    for row in rows:
        endpoints = {}
        for phase, key in [('accept', 'giver'), ('finish', 'recipient')]:
            name = row[key]
            candidates = [dict(r) for r in records if name and r['targetName'] == name]
            reasons = []
            if not name:
                reasons.append('empty_task_contact')
            if not candidates:
                reasons.append('no_candidate_in_audited_map_scope')
            if len(candidates) > 1:
                reasons.append('same_name_multiple_source_instances')
            if len({r['mapId'] for r in candidates}) > 1:
                reasons.append('same_name_cross_map')
            if duplicates[row['taskId']] != 1:
                reasons.append('duplicate_task_id')
            for candidate in candidates:
                issues = []
                if candidate['mapId'] not in allowed_maps:
                    issues.append('map_not_in_source_task_gate')
                if not candidate['scriptPath']:
                    issues.append('source_script_missing')
                if not candidate['templateKey'] or template_names[candidate['templateKey']] != 1:
                    issues.append('source_template_missing_or_ambiguous')
                issues.append('script_execution_and_global_task_dispatch_not_proved')
                candidate['scriptSourceVerified'] = False
                candidate['diagnostics'] = issues
            # Even one complete source record is not authority to accept a task.
            reasons += ['name_association_only', 'runtime_contact_and_task_admission_not_proved']
            endpoints[phase] = dict(name=name, candidates=candidates, diagnostics=reasons,
                                    automaticBindingAllowed=False, taskAcceptanceEnabled=False)
        results.append(dict(taskId=row['taskId'], sourceLine=row['line'], name=row['name'], endpoints=endpoints))
    return results

def audit(task_root, npc_root, pins):
    require(pins['sourceRevision'] == REVISION, 'revision')
    task_data = {p['path']: read_pinned(task_root / 'original', p['path'], p) for p in pins['taskFiles']}
    maps = source_maps(task_data['script/task/global_task/npc_talk.lua'])
    rows = task_rows(task_data['settings/gtask/gtask_main.txt'])
    map_pin = next(p for p in pins['npcFiles'] if p['virtualPath'].replace('\\', '/').endswith('/maps/map_list.ini'))
    map_bytes = read_pinned(npc_root, map_pin['virtualPath'], map_pin)
    map_rows = [line.split('=', 1) for line in map_bytes.decode('gb18030').splitlines() if '=' in line]
    require([v for k, v in map_rows if k == str(pins['mapId'])] == [pins['stem']], 'map_stem_binding')
    prefix = '\\maps\\' + pins['stem'] + '\\'
    records = []
    template_names = Counter()
    verified = []
    for pin in pins['npcFiles']:
        path = pin['virtualPath']
        if not (path.endswith('_Region_S.dat') or path.replace('\\', '/').endswith('/settings/npcs.txt')):
            continue
        data = read_pinned(npc_root, path, pin)
        verified.append(dict(path=path, sha256=sha(data)))
        if path.endswith('_Region_S.dat'):
            require(path.startswith(prefix), 'region_map_scope')
            records += region_records(data, path, pins['mapId'])
        else:
            template_names.update(line.split('\t')[0] for line in data.decode('gb18030').splitlines()[1:])
    result = associate(rows, records, set(maps), template_names)
    contacts = sum(bool(ep['candidates']) for row in result for ep in row['endpoints'].values())
    return dict(kind='NEW-offline-task-npc-candidate-audit-v1', sourceRevision=REVISION,
                auditedGsMaps=[pins['mapId']], sourceAllowedTaskMaps=maps,
                sourceTaskCount=len(rows), sourceFixedRecordCount=len(records),
                matchedTaskEndpointCount=contacts, tasksWithCandidates=sum(any(ep['candidates'] for ep in r['endpoints'].values()) for r in result),
                verifiedNpcFiles=verified, tasks=result,
                automaticBindings=[], capabilityReady=False, runtimeModified=False,
                originalGsExecuted=False, listenerOpened=False, clientVerified=False)

if __name__ == '__main__':
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--task-root', type=Path, required=True)
    p.add_argument('--npc-root', type=Path, required=True)
    p.add_argument('--pins', type=Path, required=True)
    p.add_argument('--output', type=Path, required=True)
    a = p.parse_args()
    result = audit(a.task_root, a.npc_root, json.loads(a.pins.read_text()))
    with a.output.open('x') as f:
        json.dump(result, f, ensure_ascii=False, indent=2)
        f.write('\n')
    print(json.dumps({k:v for k,v in result.items() if k not in ('tasks', 'verifiedNpcFiles', 'sourceAllowedTaskMaps')}, ensure_ascii=False))
