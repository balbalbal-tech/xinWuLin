#!/usr/bin/env python3
"""Pinned GS task authoring import/export; does not grant runtime task admission."""
import argparse, collections, gzip, hashlib, json, pathlib, re
TABLES={'main':('gtask_main.txt',1),'condition':('gtask_condition.txt',0),'prize':('gtask_prize.txt',0),'dialog':('gtask_dialog.txt',0)}
def digest(b): return hashlib.sha256(b).hexdigest()
def generate(root,pins):
    tables={}; provenance=[]
    for name,(file,key) in TABLES.items():
        virtual='settings/gtask/'+file
        pin=next(p for p in pins['taskFiles'] if p['path']==virtual)
        path=root/'original'/virtual
        if any(p.is_symlink() for p in [path,*path.parents]): raise ValueError('source_symlink')
        if path.stat().st_size>8*1024*1024: raise ValueError('source_budget')
        data=path.read_bytes()
        if len(data)!=pin['bytes'] or digest(data)!=pin['sha256']: raise ValueError('source_pin:'+virtual)
        if hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()!=pin['gitBlob']: raise ValueError('source_blob')
        rows=[]
        for line,text in enumerate(data.decode('cp936').replace('\r\n','\n').split('\n'),1):
            cells=text.split('\t')
            if len(cells)>key and re.fullmatch('[0-9]+',cells[key]) and int(cells[key])<=2147483647:
                rows.append({'line':line,'id':int(cells[key]),'cells':cells})
        tables[name]=rows; provenance.append(pin)
    config={'schemaVersion':1,'classification':'pinned-GS-task-source-configuration','sourceRevisionSha1':pins['sourceRevision'],'tables':tables}
    indexes={n:collections.defaultdict(list) for n in tables}
    for n,rows in tables.items():
        for r in rows:indexes[n][r['id']].append(r['line'])
    tasks=[]
    for r in tables['main']:
        c=r['cells']; blocked=['runtime_admission_separate','npc_name_not_source_contact_identity']; refs={}
        if len(indexes['main'][r['id']])!=1:blocked.append('duplicate_task_id')
        for phase,ix,table in [('acceptConditions',5,'condition'),('finishConditions',6,'condition'),('acceptActions',7,'prize'),('finishRewards',8,'prize')]:
            expr=c[ix] if len(c)>ix else None; entries=[]
            if expr is None:blocked.append(phase+':missing_cell')
            elif expr and not re.fullmatch(r'[0-9]+(?:&[0-9]+)*',expr):blocked.append(phase+':unsupported_expression')
            elif expr:
                seen=set()
                for token in expr.split('&'):
                    rid=int(token); lines=indexes[table].get(rid,[]); reasons=[]
                    if rid<1:reasons.append('reference_domain')
                    if rid in seen:reasons.append('duplicate_reference')
                    if not lines:reasons.append('missing_reference')
                    elif len(lines)>1:reasons.append('ambiguous_reference')
                    entries.append({'id':rid,'sourceLines':lines,'blockedReasons':reasons});seen.add(rid)
                    blocked.extend(phase+':'+x+':'+str(rid) for x in reasons)
            refs[phase]={'rawExpression':expr,'table':table,'references':entries}
        tasks.append({'taskId':r['id'],'sourceLine':r['line'],'rawCells':c,'references':refs,'dialogSourceLines':indexes['dialog'].get(r['id'],[]),'contacts':{'accept':{'rawNpcName':c[3] if len(c)>3 else None,'sourceContact':None},'finish':{'rawNpcName':c[4] if len(c)>4 else None,'sourceContact':None}},'status':'blocked-for-automatic-admission','blockedReasons':blocked})
    graph={'schemaVersion':1,'classification':'GS-task-reference-provenance-not-runtime-admission','sourceRevisionSha1':pins['sourceRevision'],'sourceFiles':provenance,'contactIdentityContract':'sourceGsMapId + source virtual path + sourceFileSha256 + record fileOffset + record index; names are not keys','tasks':tasks}
    return config,graph
if __name__=='__main__':
    p=argparse.ArgumentParser();p.add_argument('--resource-root',type=pathlib.Path,required=True);p.add_argument('--pins',type=pathlib.Path,required=True);p.add_argument('--output',type=pathlib.Path,required=True);a=p.parse_args()
    config,graph=generate(a.resource_root,json.loads(a.pins.read_text()));a.output.mkdir(parents=True,exist_ok=True)
    for name,obj in [('source-task-configuration.v1.json',config),('source-task-provenance.v1.json',graph)]:
        (a.output/(name+'.gz')).write_bytes(gzip.compress((json.dumps(obj,ensure_ascii=False,separators=(',',':'))+'\n').encode('utf-8'),mtime=0))
    print(json.dumps({'tables':{k:len(v) for k,v in config['tables'].items()},'tasks':len(graph['tasks']),'runtimeAdmissionChanged':False}))
