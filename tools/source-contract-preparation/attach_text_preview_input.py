#!/usr/bin/env python3
"""Attach explicit source-pinned NEW literal text configuration. Never executes Lua."""
import argparse, hashlib, json, pathlib, re
PROFILE = 'NEW-fixed-literal-text-preview-v1'
REVISION = '5988037fa7f800370581c30c23d3b12a37655a9c'
def strict_object(pairs):
    result={}
    for key,value in pairs:
        if key in result:raise ValueError('duplicate JSON key')
        result[key]=value
    return result
def read_json(path,limit):
    raw=pathlib.Path(path).read_bytes()
    if not 1<=len(raw)<=limit:raise ValueError('JSON byte budget')
    return json.loads(raw.decode('utf-8'),object_pairs_hook=strict_object,parse_constant=lambda value:(_ for _ in ()).throw(ValueError('non-finite JSON')))
def main():
    p=argparse.ArgumentParser();p.add_argument('--envelope',required=True);p.add_argument('--spec',required=True);p.add_argument('--source-root',required=True);p.add_argument('--output-dir',required=True);a=p.parse_args()
    envelope=read_json(a.envelope,8*1024*1024);spec=read_json(a.spec,1024*1024)
    root=pathlib.Path(a.source_root).resolve();output=pathlib.Path(a.output_dir).resolve()
    if envelope.get('version')!=1 or envelope.get('kind')!='NEW-source-world-contract-preparation-v1' or not envelope.get('inputs',{}).get('fixedPopulation'):raise ValueError('fixed preparation envelope required')
    if set(spec)!={'version','sourceRevisionSha1','profile','bindings'} or type(spec['version']) is not int or spec['version']!=1 or spec['profile']!=PROFILE or spec['sourceRevisionSha1']!=REVISION:raise ValueError('explicit profile required')
    if not isinstance(spec['bindings'],list) or not 1<=len(spec['bindings'])<=64:raise ValueError('binding budget')
    origins=set()
    for b in spec['bindings']:
        if set(b)!={'originIdentitySha256','scriptVirtualPath','script','bodySha256'} or set(b['script'])!={'path','sha256'}:raise ValueError('binding shape')
        for h in [b['originIdentitySha256'],b['bodySha256'],b['script']['sha256']]:
            if not isinstance(h,str) or not re.fullmatch('[0-9a-f]{64}',h):raise ValueError('hash')
        if b['originIdentitySha256'] in origins:raise ValueError('duplicate origin')
        origins.add(b['originIdentitySha256']);rel=pathlib.PurePosixPath(b['script']['path'])
        if rel.is_absolute() or '..' in rel.parts or str(rel)!=b['script']['path'] or '\\'+str(rel).replace('/','\\')!=b['scriptVirtualPath']:raise ValueError('canonical source path required')
        path=(root/str(rel)).resolve()
        if not path.is_relative_to(root) or not path.is_file() or not 1<=path.stat().st_size<=65536:raise ValueError('bounded source file required')
        if hashlib.sha256(path.read_bytes()).hexdigest()!=b['script']['sha256']:raise ValueError('script hash')
        b['script']['path']=str(path)
    if envelope['inputs'].get('textPreview') is not None:raise ValueError('text preview already attached')
    envelope['inputs']['textPreview']=spec
    output.mkdir(parents=False,exist_ok=False)
    (output/'prepare-envelope.json').write_text(json.dumps(envelope,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
if __name__=='__main__':main()
