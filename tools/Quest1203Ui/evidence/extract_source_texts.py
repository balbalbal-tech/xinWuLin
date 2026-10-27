from pathlib import Path
import sys,json,hashlib,re
sys.dont_write_bytecode=True
root=Path(__file__).resolve().parents[1];workspace=root.parent
sys.path.insert(0,str(workspace/'population-task-acceptance-matrix-20261026'))
import acceptance_catalog as a
pins,buffers=a.checked_inputs();tables,proof,_=a.decode_sources(buffers)
strings=a.by_unique(tables['string_text_list'],'stringID')
extra=json.load(open(workspace/'population-task-acceptance-matrix-20261026/runtime-source-v1/evidence/text-stage-sources.json'))
e=next(r for r in extra if r['name']=='STRING_TEXT_TYPE.cs');assert a.blob(e['content'].encode())==e['gitBlob']
names=[x.strip() for x in re.search(r'\{([^}]+)\}',e['content']).group(1).split(',') if x.strip()]
rows=[]
for typ in ['QUEST_NAME','QUEST_DESC','QUEST_TRACE_BAR']:
 kind=names.index(typ);key=(kind<<32)+1203;value=strings.get(key);text=None if value is None else value['stringCN'];rows.append({'field':typ,'kind':kind,'stringId':str(key),'language':'stringCN','text':text,'sha256':a.sha(text.encode()) if isinstance(text,str) else None,'status':'PRESENT' if text else 'MISSING_OR_EMPTY'})
(root/'evidence/quest1203-source-texts.json').write_text(json.dumps({'worlddbSha256':a.WORLD,'sourceLogicRef':a.SCHEMA,'enumGitBlob':e['gitBlob'],'texts':rows,'sourceTableReceipt':next(r for r in proof if r['table']=='string_text_list')},ensure_ascii=False,indent=2)+'\n')
print(rows)
