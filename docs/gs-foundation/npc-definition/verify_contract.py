#!/usr/bin/env python3
"""Static source-byte contract. Never execute GS or Lua; only fixed-path local inputs."""
import argparse, hashlib, importlib.util, json, re, struct, sys
from collections import Counter
from pathlib import Path

PAK_READER_SHA = '56ffb28fcc285402518cc9c696f62b8746bfd1085ee699efd34e21faf2c8eca3'
SETTINGS_SHA = '3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0'
MAPS_SHA = '97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585'
ELF_SHA = 'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
TABLE_PATHS = [r'\settings\npcs.txt', r'\settings\npcres\普通npc资源.txt',
               r'\settings\npc\npc_replace_name_old.txt', r'\settings\npc\npc_replace_name_new.txt']

def sha(b): return hashlib.sha256(b).hexdigest()
def load_reader(path):
    assert sha(path.read_bytes()) == PAK_READER_SHA
    spec=importlib.util.spec_from_file_location('verified_pak_reader',path)
    mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod);return mod

def rows(raw):
    assert b'\0' not in raw
    lines=re.split(b'\r\n|\r|\n',raw)
    if lines and lines[-1]==b'':lines.pop()
    return [line.split(b'\t') for line in lines]

def cell(table,r,c,capacity=8*1024*1024):
    return (table[r-1][c-1] if 1<=r<=len(table) and 1<=c<=len(table[r-1]) else b'')[:capacity-1]

def name_hash(b,slash=False,empty_zero=True):
    if not b and empty_zero:return 0
    h=0
    for i,c in enumerate(b,1):
        if 65<=c<=90:c+=32
        elif slash and c==47:c=92
        if c>=128:c-=256
        h=(h+i*c)&0xffffffff
        if h>=0x8000000b:h-=0x8000000b
        h=(-17*h)&0xffffffff
    return h^0x12345678

def derive(args):
    mod=load_reader(args.pak_reader)
    settings=mod.PakArchive.open(args.settings);maps=mod.PakArchive.open(args.maps)
    assert sha(settings.data)==SETTINGS_SHA and sha(maps.data)==MAPS_SHA
    inputs=[];tables=[]
    for p in TABLE_PATHS:
        path=p.encode('gbk');ident=mod.filename_hash(path);raw=settings.extract(settings.by_id[ident]);tables.append(rows(raw))
        inputs.append(dict(path=p,pathHex=path.hex(),memberId=f'{ident:08x}',bytes=len(raw),sha256=sha(raw),source='settings_s.pak',sourceSha256=SETTINGS_SHA,rowCount=len(tables[-1])))
    selector=settings.extract(settings.by_id[mod.filename_hash(br'\settings\xx_config.ini')])
    assert sha(selector)=='56c8078171fb3578f5d9aeae90b8382eaf51428d16a9a6414fa007ee27a495e5'
    # Fixed original bytes already proved by config-selector. Never emit its whole body or other fields.
    assert b'Switch=0' in selector
    records=json.loads(args.fixed_report.read_text());assert len(records)==38
    profiles={}
    expected=[('settings/npcs.txt','914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47'),
        ('settings/npcres/普通npc资源.txt','79d0c7dd395821abbc19ff4cc85f947ef3c82cefcf3736d779171fc0e9ea3955'),
        ('settings/npc/npc_replace_name_old.txt','d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7'),
        ('settings/npc/npc_replace_name_new.txt','d4d5cb7fdbcda7288b5fe3a5c1933d9b5207bbd66ac052f16f377f0f002febd7')]
    loose=[]
    for p,h in expected:
        raw=(args.loose_root/p).read_bytes();assert sha(raw)==h;loose.append(rows(raw))
        blob=hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()
        inputs.append(dict(gitBlobSha1=blob,path=p,pathHex=('\\'+p.replace('/','\\')).encode('gbk').hex(),bytes=len(raw),sha256=h,source='explicit-pinned-loose',rowCount=len(loose[-1])))
    for label,t in [('PackOnly',tables),('ExplicitPinnedLoose',loose)]:
        profiles[label]=derive_profile(t,records,maps,settings,mod)
    summary={}
    for label,output in profiles.items():
        assert all(x['replacementSourceRow'] is not None and len(x['templateCandidates'])==1 and x['templateCandidates'][0]['resourceRow'] for x in output)
        tt=tables[0] if label=='PackOnly' else loose[0]
        counts=Counter(name_hash(cell(tt,r,1,128)) for r in range(2,len(tt)+1) if 0<len(cell(tt,r,1,128))<=63)
        summary[label]=dict(records=len(output),matchedNamePairs=sum(x['replacementSourceRow'] is not None for x in output),
            changedNamePairs=sum(x['rawDisplayHex']!=x['effectiveDisplayHex'] or x['rawTemplateHex']!=x['effectiveTemplateHex'] for x in output),
            uniqueEffectiveTemplateHashes=len(set(x['templateNameHash'] for x in output)),
            uniqueResourceKeys=len(set(x['templateCandidates'][0]['npcResTypeHex'] for x in output)),
            resolvedTemplateRecords=38,resolvedResourceRecords=38,templateHashCollisions=sum(n>1 for n in counts.values()),
            scriptMembersInTwoKapk=sum(x['scriptInSettingsPak'] or x['scriptInMapsPak'] for x in output))
    summary['selector']=dict(pathHex=br'\settings\xx_config.ini'.hex(),sha256=sha(selector),state='original cold',switch=0,classification='plain-parser-selected')
    summary['scope']='Explicit source profiles only; no full runtime/filesystem assertion. Models and script registry not observed.'
    return {'source-inputs.json':inputs,'quanzhou-definition-chain.json':profiles,'summary.json':summary}

def derive_profile(tables,records,maps,settings,mod):
    npcs,res,old,new=tables
    output=[];cache={}
    for rec in records:
        fid=int(rec['sourceFileId'],16)
        if fid not in cache:cache[fid]=maps.extract(maps.by_id[fid])
        raw=cache[fid];off=rec['FileOffset'];record=bytes.fromhex(rec['raw80Hex']);script=bytes.fromhex(rec['scriptPayloadHex'])
        assert raw[off:off+80+len(script)]==record+script and sha(raw)==rec['sourceSha256']
        template=record[:32].split(b'\0')[0];display=record[32:64].split(b'\0')[0]
        transformed=(display,template);matched=None
        for row in range(2,min(len(old),len(new))+1):
            od,ot=cell(old,row,1,32),cell(old,row,2,32)
            if (name_hash(od,False,False)==name_hash(display,True,False) and name_hash(ot,False,False)==name_hash(template,True,False)
                and od==display and ot==template):
                transformed=(cell(new,row,1,32),cell(new,row,2,32));matched=row;break
        candidates=[r for r in range(2,len(npcs)+1) if 0<len(cell(npcs,r,1,128))<=63 and name_hash(cell(npcs,r,1,128))==name_hash(transformed[1])]
        refs=[]
        for row in candidates:
            key=cell(npcs,row,11);rr=next((r for r in range(2,len(res)+1) if cell(res,r,1,128)==key),None)
            refs.append(dict(templateRow=row,templateNameHex=cell(npcs,row,1).hex(),npcResTypeHex=key.hex(),resourceRow=rr,
                             resourceCellsHex=[cell(res,rr,c).hex() for c in range(1,11)] if rr else [],
                             column48ScriptHex=cell(npcs,row,48).hex(),initScriptHex=cell(npcs,row,53).hex()))
        scriptpath=script.split(b'\0')[0];scriptid=mod.filename_hash(scriptpath) if scriptpath else None
        output.append(dict(sourceFileId=rec['sourceFileId'],fileOffset=off,rawDisplayHex=display.hex(),rawTemplateHex=template.hex(),
                           replacementSourceRow=matched,effectiveDisplayHex=transformed[0].hex(),effectiveTemplateHex=transformed[1].hex(),
                           templateNameHash=f'{name_hash(transformed[1]):08x}',raw72_74_76=list(struct.unpack_from('<HHH',record,72)),
                           templateCandidates=refs,scriptPayloadHex=script.hex(),scriptPathHash=f'{scriptid:08x}' if scriptid is not None else None,
                           scriptInSettingsPak=scriptid in settings.by_id,scriptInMapsPak=scriptid in maps.by_id,
                           scriptRegistryStatus='NotObserved',modelFileExistence='NotObserved'))
    return output

def main():
    p=argparse.ArgumentParser(description=__doc__)
    for arg in ['settings','maps','pak-reader','fixed-report','elf','loose-root']:p.add_argument('--'+arg,type=Path,required=True)
    p.add_argument('--repo-root',type=Path,default=Path(__file__).resolve().parents[3]);p.add_argument('--write',action='store_true');args=p.parse_args();out=Path(__file__).parent/'evidence'
    result=derive(args)
    for name,obj in result.items():
        if args.write:(out/name).write_text(json.dumps(obj,ensure_ascii=False,indent=2)+'\n')
        else:assert json.loads((out/name).read_text())==obj,name+' differs'
    for dependency in json.loads((out/'dependencies.json').read_text()):
        assert sha((args.repo_root/dependency['path']).read_bytes())==dependency['sha256'],dependency['path']
    for observation in json.loads((out/'script-positive-observations.json').read_text()):
        raw=(args.loose_root/observation['path']).read_bytes()
        assert sha(raw)==observation['sha256'] and len(raw)==observation['bytes']
        assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==observation['gitBlobSha1']
    elf=args.elf.read_bytes();assert sha(elf)==ELF_SHA
    witness=json.loads((out/'elf-witness.json').read_text())
    for w in witness['ranges']+witness['strings']:
        raw=bytes.fromhex(w['hex']);off=w['fileOffset'];assert elf[off:off+len(raw)]==raw,w['address']
    print(f"38 original raw records; two profiles x 38 name pairs/templates/resource references; {len(witness['ranges'])} ELF ranges and {len(witness['strings'])} strings verified")
    print(json.dumps(result['summary.json'],ensure_ascii=False))
if __name__=='__main__':main()
