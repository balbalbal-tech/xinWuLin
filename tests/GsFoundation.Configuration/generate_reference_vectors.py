#!/usr/bin/env python3
"""Offline golden generation from the SHA-pinned Python transcription, never GS."""
import argparse, base64, hashlib, importlib.util, json, random
from pathlib import Path
REF_SHA = 'b07c8b768615f6d22ed45d273975fd0d91ab8e716cf0472998f13a5d1909a9c1'
FIXTURE_SHA = 'd8744a9b3443bb4a73aec2f50323d56ee51021fb4ea5e6f45ce60577f5b9089b'
sha = lambda b: hashlib.sha256(b).hexdigest()
p = argparse.ArgumentParser(description=__doc__)
p.add_argument('--reference-dir', required=True, type=Path)
p.add_argument('--output', required=True, type=Path)
a = p.parse_args()
ref = a.reference_dir / 'config_reference.py'
fixture_path = a.reference_dir / 'evidence/source-fixtures.json'
assert sha(ref.read_bytes()) == REF_SHA, 'unexpected reference'
assert sha(fixture_path.read_bytes()) == FIXTURE_SHA, 'unexpected source fixtures'
spec = importlib.util.spec_from_file_location('frozen_reference', ref)
r = importlib.util.module_from_spec(spec); spec.loader.exec_module(r)
fixtures = json.loads(fixture_path.read_text())['files']
cases = []

def ini_case(name, data, queries):
    case = dict(id=name, kind='ini', rawHex=data.hex(), operations=[])
    try:
        reader = r.KIniFile(data)
    except ValueError:
        case['constructorError'] = True; cases.append(case); return
    for op, section, key, default, capacity in queries:
        item = dict(op=op, sectionHex=section.hex(), keyHex=key.hex(), capacity=capacity)
        item['default'] = default if op == 'integer' else None if default is None else default.hex()
        try:
            result = reader.get_integer(section, key, default) if op == 'integer' else reader.get_string(section,key,default,capacity)
            item['status'] = result[0]
            item['value'] = result[1] if op == 'integer' else result[1].hex()
        except ValueError:
            item['error'] = True
        case['operations'].append(item)
    cases.append(case)

def tab_case(name, data, names=()):
    case = dict(id=name,kind='tab',rawHex=data.hex(),operations=[])
    try: reader = r.KTabFile(data)
    except ValueError:
        case['constructorError'] = True; cases.append(case); return
    case['rowCount'], case['columnCount'] = reader.row_count, reader.column_count
    lines=[]
    for row in range(0,reader.row_count+2):
        for col in range(0,reader.column_count+2):
            for capacity in (1,4,128):
                status, value = reader.get_string(row,col,b'DEF',capacity)
                lines.append(f'{row},{col},{capacity}:{status}:{value.hex()}\n')
    case['matrixDigest'] = sha(''.join(lines).encode('ascii')); case['matrixCells'] = len(lines)
    for name in names:
        case['operations'].append(dict(op='row',nameHex=name.hex(),value=reader.find_row(name)))
        case['operations'].append(dict(op='column',nameHex=name.hex(),value=reader.find_column(name)))
    cases.append(case)

synthetic = (b'Key=7\r\nBlank=\nBad=hello\nNum= -12tail\nHex=0x10\nLimit=2147483647\nMin=-2147483648\n'
 b'Overflow=2147483648\nTruncate='+b' '*31+b'9\nAA=1\nCR=2\nKey = value = tail ;comment\nQuote="text"\n'
 b'Name=\xc9\xbd\xd0\xdc\n space=ignored\n\tTab=ignored\n#comment=1\n\x81key=1\n$=2\n.=3\n_=4\n-=5\n'
 b'[A]\nx=1\nx=2\n[A]\nx=4\n[B]\nx=3\n[A];tail\nx=9\n')
queries=[]
for section, keys in [(b'MAIN',[b'Key',b'key',b'Blank',b'Bad',b'Num',b'Hex',b'Limit',b'Min',b'Overflow',b'Truncate',b'AA',b'CR',b'Absent',b'Name',b'Key ',b'Quote',b' space',b'\x81key',b'$']), (b'Main',[b'Key']), (b'A',[b'x']), (b'B',[b'x']), (b'[A];tail',[b'x'])]:
 for key in keys:
  queries.append(('integer',section,key,42,32))
  for cap in (1,4,4096,4097): queries.append(('string',section,key,b'DEFAULT',cap))
queries += [('string',b'MAIN',b'Absent',None,32),('string',b'MAIN',b'Key',None,0),('string',b'x'*64,b'Key',None,32)]
ini_case('synthetic_ini_contract',synthetic,queries)
for data in (b'',b'Key=7',b'BadWithoutEquals',b'k=x\0y',b'[X]\nk=1\rkey=2\nlast=3'):
 ini_case('ini_edge_'+data.hex(),data,[('integer',b'MAIN',b'Key',99,32)])
section=b'['+b'x'*70+b']'
ini_case('ini_section_clip',section+b'\nk=9',[('integer',section[:63],b'k',0,32)])
for path, qs in [('server_package.ini',[('string',b'Package',str(i).encode(),None,128) for i in range(6)] + [('string',b'Package',b'Path',None,128)]), ('maps/江南区/罗浮山.ini',[('integer',b'Main',b'NpcSorts',99,32),('integer',b'MAIN',b'NpcSorts',99,32),('integer',b'NpcSort0',b'Number',0,32),('string',b'NpcSort0',b'Name',None,32)])]:
 row=next(x for x in fixtures if x['path']==path); ini_case(path,base64.b64decode(row['raw_base64']),qs)
for data in (b'',b'a',b'a\t',b'a\t\n',b'\n',b'\r\n',b'a\n\rb',b'A\tB\r\n\r\nx\ty\r\n',b'A\nx\ty\tz\n',b'ID\tValue\nname\t1\nname\t2',b' x \t"a\tb"\n;comment',b'x'*128+b'\n',b'A\n\xc9\xbd\xff',b'x\0y'):
 tab_case('tab_edge_'+data[:8].hex()+'_'+str(len(cases)),data,(b'ID',b'name',b'NAME',b'Value',b'value',b'',b'x'*127,b'x'*128))
for row in fixtures:
 if row['path'].endswith('.txt'):
  tab_case(row['path'],base64.b64decode(row['raw_base64']),(b'NpcID',b'1002',b'MapID',b'Level',b'KillerID',b'70'))
rand = random.Random(0x5988037)
for i in range(40):
 data = bytes(rand.choice(b'abAB \t\r\n\x81\xff') for _ in range(rand.randrange(0,65)))
 tab_case(f'deterministic_byte_table_{i}',data,(b'a',b'A',b'ab'))
hashes=[]
for value in [b'',b'AA',b'CR',b'Key',b'key',b'\xff',b'a/b',b'a\\b']+[bytes(rand.randrange(1,256) for _ in range(rand.randrange(1,65))) for i in range(64)]:
 hashes.append(dict(rawHex=value.hex(),value=r.ini_hash(value)))
source_metadata=[{k:v for k,v in row.items() if k!='raw_base64'} for row in fixtures]
doc=dict(schema=1,oracle='NEW Python static transcription, not original GS execution',referenceCommit='bf6cf753d59ce984304571603775bbe483988991',referenceSha256=REF_SHA,sourceFixtureSha256=FIXTURE_SHA,sources=source_metadata,cases=cases,hashes=hashes)
a.output.write_text(json.dumps(doc,ensure_ascii=False,indent=2)+'\n')
print(f'{len(cases)} cases; {sum(len(c["operations"]) for c in cases)} operations; {sum(c.get("matrixCells",0) for c in cases)} matrix cells; {len(hashes)} hashes; SHA256 {sha(a.output.read_bytes())}')
