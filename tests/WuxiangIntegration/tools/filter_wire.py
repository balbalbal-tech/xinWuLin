from pathlib import Path
import argparse,json,hashlib,collections
p=argparse.ArgumentParser();p.add_argument('--input-dir',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args()
src=Path(a.input_dir);out=Path(a.output_dir);out.mkdir(parents=True,exist_ok=False)
allowed={47,49,82,83,85,98,99,171,176,187,188,193,194,195,197,417,2961,2964,2965,2966}
files=[]
for f in sorted(src.glob('*wire.jsonl')):
 rows=[json.loads(x) for x in f.read_text().splitlines() if x.strip()]
 selected=[x for x in rows if x['Opcode'] in allowed]
 target=out/f.name;target.write_text(''.join(json.dumps(x,separators=(',',':'))+'\n' for x in selected))
 b=target.read_bytes();files.append({'file':f.name,'packets':len(selected),'opcodes':dict(collections.Counter(x['Opcode'] for x in selected)),'sha256':hashlib.sha256(b).hexdigest()})
shape=src/'auth-shapes.json'
if shape.is_file():
 rows=json.loads(shape.read_text());assert all(set(x)<= {'opcode','version','sha'} for x in rows)
 (out/'auth-capability-shapes.json').write_text(json.dumps(rows,indent=2)+'\n')
(out/'FILTER.json').write_text(json.dumps({'allowlist':sorted(allowed),'rawAuthOrSaveCopied':False,'files':files},indent=2)+'\n')
print('FILTERED_GAMEPLAY_WIRES',len(files),'files',sum(x['packets'] for x in files),'packets; no raw auth opcodes or saves')
