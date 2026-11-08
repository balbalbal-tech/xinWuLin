#!/usr/bin/env python3
"""Read-only cross-reference audit. No game execution or admission changes."""
import argparse
import collections
import gzip
import hashlib
import json
import pathlib
import re
import subprocess

NPC = 'server-business/Online/CombatTestMap/Resources/npcs.original.txt'
MASTER = 'config/skill-configuration/all-source-skills.v1.json.gz'
PREVIOUS = 'docs/source-monster-skill-references/configuration-check-result.json'
INSPECTION = 'docs/source-monster-skill-references/source-inspection.json'

def actor_tuple(sid, level, weight):
    """Conditional original initial assignment, not an observed live actor."""
    sid, level, weight = sid & 65535, level & 65535, weight & 255
    if sid == 0 or level == 0:
        return (0, 0, 0)
    return (sid if sid < 32768 else sid-65536,
            level if level < 32768 else level-65536,
            weight if weight < 128 else weight-256)

def integer(raw):
    """Documented bounded native atoi projection, before WORD/BYTE narrowing."""
    if len(raw) > 4096 or b'\0' in raw or any(b > 127 for b in raw):
        return None
    copied = raw[:31]
    match = re.match(rb'[ \t\r\n\v\f]*([+-]?[0-9]+)', copied)
    value = int(match.group(1)) if match else 0
    return value if -(2**31) <= value < 2**31 else None

def inspect(root):
    raw = {name: (root / name).read_bytes() for name in (NPC, MASTER, PREVIOUS, INSPECTION)}
    master = json.loads(gzip.decompress(raw[MASTER]))
    old = json.loads(raw[PREVIOUS])
    inspection = json.loads(raw[INSPECTION])
    skills = {row['sourceSkillId']: row for row in master['skills']}
    assert len(skills) == len(master['skills']), 'duplicate master IDs'
    lines = raw[NPC].splitlines()
    assert lines[0].decode('gb18030').split('\t') == inspection['headers'], 'header drift'
    assert hashlib.sha256(raw[NPC]).hexdigest() == inspection['npcSourceSha256'], 'NPC source drift'
    counts = collections.Counter()
    missing, above_max, zero_levels, nonpositive_weights = [], [], [], []
    narrowing, unsupported, repeated = [], [], []
    projection_lines = []
    actor_counts = collections.Counter()
    rows = 0
    for line, raw_line in enumerate(lines[1:], 2):
        fields = raw_line.split(b'\t')
        if len(fields) != 54:
            continue
        rows += 1
        name = fields[0].decode('gb18030')
        seen = {}
        signed_total = 0
        for slot in range(1, 5):
            cells = fields[25 + (slot-1)*3:28 + (slot-1)*3]
            sid, level, weight = map(integer, cells)
            item = {'line': line, 'name': name, 'slot': slot,
                    'raw': [v.decode('gb18030') for v in cells],
                    'declaredId': sid, 'declaredLevel': level, 'rawWeight': weight,
                    'storedIdWord': None if sid is None else sid & 65535,
                    'storedLevelWord': None if level is None else level & 65535,
                    'storedWeightByte': None if weight is None else weight & 255}
            if None in (sid, level, weight):
                unsupported.append(item)
            else:
                ai, al, aw = actor_tuple(sid, level, weight)
                item['conditionalInitialActor'] = {'id':ai, 'level':al, 'weight':aw}
                actor_counts['cleared' if (sid & 65535)==0 or (level & 65535)==0 else 'copied'] += 1
                actor_counts['negativeWeights'] += int(aw < 0)
                signed_total += aw
                projection_lines.append(f'{line}:{slot-1}:{sid & 65535}:{level & 65535}:{weight & 255}:{ai}:{al}:{aw}\n')
            if sid is None:
                counts['UnsupportedId'] += 1
                continue
            if any(v is not None and v != (v & mask) for v, mask in ((sid,65535),(level,65535),(weight,255))):
                narrowing.append(item)
            if sid <= 0:
                counts['NoPositiveMasterKey'] += 1
                continue
            if sid in seen:
                repeated.append(dict(item, previousSlot=seen[sid]))
            seen[sid] = slot
            if sid not in skills:
                counts['MissingMasterId'] += 1
                missing.append({'line':line,'name':name,'slot':slot,'raw':cells[0].decode('gb18030'),'id':sid})
                continue
            counts['UniqueMasterId'] += 1
            row = skills[sid]
            item.update(masterName=row['name'], masterMaxLevel=row['maxLevel'])
            if level is not None and level > row['maxLevel']:
                above_max.append(item)
            if level is not None and level <= 0:
                zero_levels.append(item)
            if weight is not None and weight <= 0:
                nonpositive_weights.append(item)
        actor_counts['positiveTotals' if signed_total > 0 else 'nonPositiveTotals'] += 1
    digest = hashlib.sha256(''.join(projection_lines).encode()).hexdigest()
    checks = {
        'npc_source_sha_matches_prior_inspection': True,
        'npc_header_matches_prior_inspection': True,
        'unique_master_ids': True,
        'row_count_matches_prior': rows == old['checkedRows'],
        'slot_count_matches_prior': sum(counts.values()) == old['slots'],
        'classification_counts_match_prior': dict(counts) == old['counts'],
        'missing_reference_records_match_prior': missing == old['missing'],
        'conditional_actor_projection_matches_published_digest': digest == '7aa8b19882aa98046214e6112b16f18a77144e98573505fcba20c33c4080bcb3',
    }
    return {
        'status': 'PASS' if all(checks.values()) else 'FAIL',
        'scope': 'Offline source cross-reference only; not production C#, AI eligibility, probability semantics, learning, casting or gameplay validation.',
        'commit': subprocess.check_output(['git','-C',str(root),'rev-parse','HEAD'], text=True).strip(),
        'inputs': [{'path':p,'sha256':hashlib.sha256(b).hexdigest(),'bytes':len(b)} for p,b in raw.items()],
        'checks': checks, 'rows':rows,'slots':sum(counts.values()), 'masterRows':len(skills),
        'classifications':dict(counts), 'missingReferences':missing,
        'conditionalActorCounts':dict(actor_counts), 'conditionalActorProjectionSha256':digest,
        'maxExpandLevelColumnPresent': 'MaxExpandLevel' in master['columns'],
        'declaredLevelAboveMasterMaximum':above_max, 'matchedNonpositiveLevel':zero_levels,
        'matchedNonpositiveRawWeight':nonpositive_weights, 'nativeWidthChanges':narrowing,
        'unsupportedProjection':unsupported, 'repeatedPositiveSlots':repeated,
        'interpretation': 'Anomalies remain source facts, not defects to repair. MaxLevel does not prove execution support; raw weight is not assigned a denominator. Repeated slots remain ordered and separate.',
    }

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('repository',type=pathlib.Path)
    parser.add_argument('output',type=pathlib.Path)
    args=parser.parse_args()
    root=args.repository.resolve()
    output=args.output.resolve()
    if output.is_relative_to(root):
        raise SystemExit('Audit output must remain outside the repository')
    report=inspect(root)
    output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
    print(json.dumps({k:(len(v) if isinstance(v,list) else v) for k,v in report.items() if k not in ('inputs','interpretation','scope')},ensure_ascii=False))
    raise SystemExit(0 if report['status']=='PASS' else 1)

if __name__=='__main__':
    main()
