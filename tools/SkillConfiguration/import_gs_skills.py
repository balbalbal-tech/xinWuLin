"""Import every GS skill master-table row without inventing executable behavior."""
import argparse
import hashlib
import json
from pathlib import Path

DEFAULT_MANIFEST = Path(__file__).with_name('source-manifest.json')

def source_manifest(path=DEFAULT_MANIFEST):
    source = json.loads(Path(path).read_bytes())
    for key, length in [('commit', 40), ('gitBlob', 40), ('sha256', 64)]:
        if len(source[key]) != length or any(c not in '0123456789abcdef' for c in source[key]):
            raise ValueError('invalid source manifest identity')
    if source['encoding'] != 'gb18030' or not source['repository'] or not source['path']:
        raise ValueError('invalid source manifest')
    return source

def generate(raw, source=None):
    source = source_manifest() if source is None else source
    digest = hashlib.sha256(raw).hexdigest()
    blob = hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()
    if digest != source['sha256'] or blob != source['gitBlob']:
        raise ValueError('source skill table identity mismatch')
    lines = raw.split(b'\r\n')
    if lines[-1] == b'':
        lines.pop()
    columns = lines[0].decode('gb18030').split('\t')
    if len(columns) != 61 or columns[:3] != ['ID', 'Name', 'MaxLevel']:
        raise ValueError('source skill header mismatch')
    skills = parse_rows(lines[1:], columns)
    return dict(schemaVersion=1, authority='gs-master-table-configuration-not-execution-admission',
                source=source, columns=columns, skills=skills)

def parse_rows(lines, columns):
    skills, ids = [], set()
    for number, raw_row in enumerate(lines, 2):
        cells = raw_row.decode('gb18030').split('\t')
        if len(cells) != len(columns):
            raise ValueError(f'column count at line {number}')
        skill_id = int(cells[0])
        if skill_id <= 0 or skill_id in ids:
            raise ValueError(f'ambiguous skill ID at line {number}')
        ids.add(skill_id)
        max_level = int(cells[2]) if cells[2] else None
        if max_level is not None and max_level <= 0:
            raise ValueError(f'invalid maximum level at line {number}')
        skills.append(dict(sourceSkillId=skill_id, name=cells[1], maxLevel=max_level,
                           sourceLine=number, rawRowSha256=hashlib.sha256(raw_row).hexdigest(), cells=cells))
    return skills

def capabilities(catalog, cost_bytes):
    costs = json.loads(cost_bytes)
    if costs['originalGsCommit'] != catalog['source']['commit'] or costs['table']['sha256'] != catalog['source']['sha256']:
        raise ValueError('cost catalogue source mismatch')
    indexed = {row['sourceSkillId']: row for row in costs['rows']}
    if len(indexed) != len(costs['rows']):
        raise ValueError('duplicate cost row')
    ids = {row['sourceSkillId'] for row in catalog['skills']}
    if set(indexed) - ids:
        raise ValueError('unknown cost skill')
    entries = []
    for row in catalog['skills']:
        cells, sid = row['cells'], row['sourceSkillId']
        cost = indexed.get(sid)
        if cost and (cost['tableLine'] != row['sourceLine'] or cost['tableLineSha256'] != row['rawRowSha256']):
            raise ValueError('cost source-row mismatch')
        unresolved = []
        for column in [19, 20, 23, 27, 28]:
            value = cells[column]
            if value not in ['', '0'] and int(value) not in ids:
                unresolved.append(dict(field=catalog['columns'][column], value=value,
                                       reason='source-value-not-a-catalog-id-semantics-unresolved'))
        entries.append(dict(sourceSkillId=sid, costConfiguredLevels=[] if cost is None else [cost['level']],
            existingCostMechanism=None if cost is None else cost['mechanism'],
            levelExpansion='not-expanded' if cells[46] else 'no-level-script-in-master-row',
            unresolvedReferences=unresolved))
    return dict(schemaVersion=1, scope='coverage-not-execution-allowlist',
        common=dict(catalogueImported=True, executionAdmission='unchanged-existing-owners-no-new-cast-permission',
            mechanismStatus='existing-handlers-not-generically-expanded',
            presentationStatus='join-client-presentation-by-gs-id-unmapped-remains-unknown'),
        costConfigurationSha256=hashlib.sha256(cost_bytes).hexdigest(), skills=entries)

def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('source', type=Path)
    parser.add_argument('output', type=Path)
    parser.add_argument('--source-manifest', type=Path, default=DEFAULT_MANIFEST)
    parser.add_argument('--cost-configuration', type=Path)
    parser.add_argument('--capability-report', type=Path)
    args = parser.parse_args()
    result = generate(args.source.read_bytes(), source_manifest(args.source_manifest))
    args.output.parent.mkdir(parents=True, exist_ok=True)
    # Compact data keeps the whole catalogue deployable without copying raw assets.
    args.output.write_text(json.dumps(result, ensure_ascii=False, separators=(',', ':')) + '\n', encoding='utf8')
    if bool(args.cost_configuration) != bool(args.capability_report):
        raise ValueError('cost configuration and capability report must be supplied together')
    if args.cost_configuration:
        report = capabilities(result, args.cost_configuration.read_bytes())
        args.capability_report.parent.mkdir(parents=True, exist_ok=True)
        args.capability_report.write_text(json.dumps(report, ensure_ascii=False, separators=(',', ':')) + '\n', encoding='utf8')
    print(f"Imported {len(result['skills'])} unique skills; execution capabilities unchanged.")

if __name__ == '__main__':
    main()
