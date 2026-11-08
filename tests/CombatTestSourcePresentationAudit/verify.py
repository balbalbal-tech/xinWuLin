#!/usr/bin/env python3
"""Offline byte/row audit, not execution of C# or original gameplay."""
import argparse,hashlib,json,re
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('root',type=Path);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
root=a.root;resources=root/'server-business/Online/CombatTestItems/Resources'
report={'scope':'offline source rows only; no C#/Godot/Host/original execution','files':[],'stats':[],'descriptions':[],'failures':[]}
def check(ok,label):
    if not ok:report['failures'].append(label)
def digest(b):return hashlib.sha256(b).hexdigest()
catalog=json.loads((resources/'catalog.json').read_bytes());pins={Path(x['path']).name:x for x in catalog['files']};tables={}
for name in ['weapon.txt','cloth.txt','shoe.txt','cap.txt','ring.txt']:
    b=(resources/'original/settings/item'/name).read_bytes();pin=pins[name]
    check(digest(b)==pin['sha256'] and len(b)==pin['bytes'],name+' byte identity')
    check(hashlib.sha1(f'blob {len(b)}\0'.encode()+b).hexdigest()==pin['gitBlob'],name+' blob identity')
    tables[name]=b.decode('gbk').splitlines();report['files'].append({'file':name,'sha256':digest(b),'bytes':len(b),'sourceUrl':pin['sourceUrl']})
stats=(root/'client/Business/CombatTestSourceEquipmentStats.cs').read_text()
pattern=r'\((\d+), (\d+)\) => \("([^"]+)", (\d+), "([0-9a-f]{64})", "([^"]+)"\), // (\w+\.txt):(\d+)'
rows=re.findall(pattern,stats);check(len(rows)==24,'exactly 24 source stats rows parsed')
check(len({(d,p) for d,p,*_ in rows})==len(rows),'unique stats tuples')
for d,p,name,slot,sha,text,file,line in rows:
    cells=tables[file][int(line)-1].split('\t');key=f'{d}/{p}'
    check(cells[:4]==[name,'0',d,p],key+' exact source name/tuple/line')
    check(sha==pins[file]['sha256'],key+' source SHA')
    check(int(slot)=={'weapon.txt':2,'cloth.txt':1,'shoe.txt':3,'cap.txt':4,'ring.txt':5}[file],key+' slot mapping')
    if file=='weapon.txt':
        expected='；'.join(label+' '+cells[col].replace(';','～') for label,col in [('外功',9),('内功',10)] if cells[col])
    elif cells[8]:
        defense=cells[8].split(';');expected=f'外防 {defense[0]}；内防 {defense[1]}'
    else:expected='原表未列基础攻防'
    check(text==expected,key+' exact original base attributes')
    report['stats'].append({'key':key,'name':name,'file':file,'line':int(line),'text':text,'expected':expected})
desc=(root/'client/Business/CombatTestSourceItemDescription.cs').read_text()
pattern=r'\((\d+), (\d+)\) => \("([^"]+)", "((?:[^"\\]|\\.)*)"\), // source line (\d+)'
rows=re.findall(pattern,desc);check(len(rows)==20,'exactly 20 weapon descriptions parsed')
check(len({(d,p) for d,p,*_ in rows})==len(rows),'unique description tuples')
check(pins['weapon.txt']['sha256'] in desc,'description source SHA')
for d,p,name,text,line in rows:
    cells=tables['weapon.txt'][int(line)-1].split('\t');key=f'{d}/{p}'
    # All admitted strings currently contain no C# escape sequences.
    check('\\' not in text,key+' description escape format unchanged')
    check(cells[:4]==[name,'0',d,p],key+' exact description tuple/line')
    check(text==cells[20],key+' exact column20 description')
    report['descriptions'].append({'key':key,'name':name,'line':int(line),'matches':text==cells[20]})
report['status']='PASS' if not report['failures'] else 'FAIL'
a.output.write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n')
print(json.dumps({'status':report['status'],'files':len(report['files']),'stats':len(report['stats']),'descriptions':len(report['descriptions']),'failures':report['failures']},ensure_ascii=False))
raise SystemExit(bool(report['failures']))
