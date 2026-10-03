#!/usr/bin/env python3
"""Only original byte identities, static calls, and source excerpts; never execute Lua/GS."""
import argparse,base64,hashlib,importlib.util,json,struct,sys
from pathlib import Path
ROOT=Path(__file__).resolve().parent
PIN='5988037fa7f800370581c30c23d3b12a37655a9c'
ELF_SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PAK_READER_SHA='56ffb28fcc285402518cc9c696f62b8746bfd1085ee699efd34e21faf2c8eca3'
sha=lambda b:hashlib.sha256(b).hexdigest()
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
def elf_view(data):
    if len(data)!=26589960 or sha(data)!=ELF_SHA:raise ValueError('wrong pinned ELF')
    off=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54)
    segments=[struct.unpack_from('<II6Q',data,off+i*size) for i in range(count)]
    def read(va,n):
        if not 0<=n<=4096:raise ValueError('invalid witness size')
        for kind,flags,start,base,pa,fs,ms,align in segments:
            if kind==1 and base<=va and va+n<=base+fs:return data[start+va-base:start+va-base+n]
        raise ValueError('unmapped witness')
    return read

def main():
    p=argparse.ArgumentParser(description=__doc__)
    for option in ('elf','packages','pak-reader','authority-root','script-root'):p.add_argument('--'+option,type=Path)
    a=p.parse_args()
    if bool(a.packages)!=bool(a.pak_reader):p.error('--packages and --pak-reader must be paired')
    n=0
    def check(ok,label):
        nonlocal n
        if not ok:raise AssertionError(label)
        n+=1
    ev=ROOT/'evidence';e=json.loads((ev/'elf-witness.json').read_text());s=json.loads((ev/'source-provenance.json').read_text());ps=json.loads((ev/'script-init-profiles.json').read_text());xs=json.loads((ev/'source-excerpts.json').read_text())
    check(e['commit']==s['commit']==ps['commit']==PIN,'fixed GS pin');check(e['elfSha256']==ELF_SHA,'ELF identity')
    check(len(e['ranges'])==31 and len(e['calls'])==42 and len(e['strings'])==14,'finite witness inventory')
    read=elf_view(a.elf.read_bytes()) if a.elf else None;by_label={}
    for w in e['ranges']:
        b=bytes.fromhex(w['hex']);check(len(b)==w['length'] and sha(b)==w['sha256'],'witness integrity')
        check(w['label'] not in by_label,'unique witness');by_label[w['label']]=b
        if read:check(read(int(w['va'],16),len(b))==b,'original range '+w['label'])
    for c in e['calls']:
        b=bytes.fromhex(c['hex']);va=int(c['va'],16)
        check(len(b)==5 and b[0]==0xe8,'rel32 opcode');check(va+5+struct.unpack('<i',b[1:])[0]==int(c['target'],16),'rel32 destination')
        if read:check(read(va,5)==b,'original call '+c['label'])
    text={}
    for st in e['strings']:
        b=bytes.fromhex(st['hex']);check(b.decode('ascii')==st['ascii'],'literal encoding');text[st['label']]=b
        if read:check(read(int(st['va'],16),len(b)+1)==b+b'\0','original literal')
    for st in e['vtables']:
        b=bytes.fromhex(st['hex']);va=int(st['addressPoint'],16)+int(st['slot'],16)
        check(va==int(st['va'],16) and struct.unpack('<Q',b)[0]==int(st['target'],16),'KLua slot identity')
        if read:check(read(va,8)==b,'original KLua slot')
    api=e['LoadScriptTableEntry'];b=bytes.fromhex(api['hex'])
    check(struct.unpack('<QQ',b)==(int(api['nameVA'],16),int(api['functionVA'],16)),'LoadScript actual API name/function pair')
    if read:check(read(int(api['va'],16),16)==b,'original API table entry')
    for label,want in [('scan_script',b'\\script'),('scan_static',b'\\settings\\static_script'),('static_manifest',b'\\data\\settings_s.pak.txt'),('suffix_lua',b'.lua'),('suffix_txt',b'.txt'),('datacenter_function',b'script_data_center_init'),('server_start_event',b'event_server_start')]:check(text[label]==want,'named registration/startup source')
    check(bytes.fromhex('c745ec03000000') in by_label['manifest_loop_start'],'manifest starts row 3')
    check(bytes.fromhex('ba04000000') in by_label['manifest_column4_capacity'],'manifest reads column 4')
    check(bytes.fromhex('41b900010000') in by_label['manifest_column4_capacity'],'manifest output capacity 256')
    check(bytes.fromhex('c745ec03000000') in by_label['script_init_row3_start'],'script_init starts row 3')
    check(bytes.fromhex('85c00f84') in by_label['script_init_enable_gate'],'Enable zero skips row')
    check(bytes.fromhex('41b980000000') in by_label['script_init_path_getter'],'script path capacity 128')
    check(bytes.fromhex('41b940000000') in by_label['script_init_func_getter'],'function capacity 64')
    check(bytes.fromhex('c7801c01000000000000') in by_label['script_initial_load_flag_zero'],'KLua load flag starts zero')
    profiles={}
    for profile in ps['profiles']:
        b=base64.b64decode(profile['rawBase64'],validate=True)
        check(len(b)==profile['bytes'] and sha(b)==profile['sha256'] and blob(b)==profile['gitBlobSha1'],'script_init exact profile identity')
        lines=b.splitlines();check(lines[0]==b'Script\tFuncName\tEnable' and len(lines)==4,'script_init header and row count')
        for row in profile['rows']:
            path,func,enabled=lines[row['row']-1].split(b'\t')
            check(path.hex()==row['scriptHex'] and func.hex()==row['functionHex'] and int(enabled)==row['enable'],'script_init original row bytes')
        profiles[profile['profile']]=(profile,b)
    check([x['enable'] for x in profiles['loose'][0]['rows']]==[0,0],'loose profile has both disabled')
    check([x['enable'] for x in profiles['settings-package'][0]['rows']]==[1,1],'package profile has both enabled')
    check(profiles['loose'][0]['gitBlobSha1']=='0850b8135836d26a8ae7d8907ce295dc7d352851','loose original Git blob verified')
    if a.script_root:check((a.script_root/'settings/script_init.txt').read_bytes()==profiles['loose'][1],'raw loose input matches original blob')
    sources={f['path']:f for f in s['files']};check(len(sources)==6,'six bounded Lua source identities')
    roots={'authority-root':a.authority_root,'script-root':a.script_root}
    for f in s['files']:
        check(f['commit']==PIN,'Lua source pin')
        root=roots[f['sourceRoot']]
        if root:
            b=(root/f['path']).read_bytes();check(len(b)==f['bytes'] and sha(b)==f['sha256'] and blob(b)==f['gitBlobSha1'],'exact Lua source bytes')
    for x in xs:
        check(x['path'] in sources and sha(x['displayText'].encode())==x['displayUtf8Sha256'],'excerpt integrity')
        check(len(x['displayText'].splitlines())==x['endLine']-x['startLine']+1,'excerpt line range')
        f=sources[x['path']];root=roots[f['sourceRoot']]
        if root:
            lines=(root/x['path']).read_bytes().decode(f['displayEncoding']).splitlines()
            check('\n'.join(lines[x['startLine']-1:x['endLine']])+'\n'==x['displayText'],'excerpt against original bytes')
    excerpt=lambda suffix:'\n'.join(x['displayText'] for x in xs if x['path'].endswith(suffix))
    check('IsolateCenterImpl:_init()' in excerpt('script_data_center.lua'),'datacenter source continuation')
    check('enable and enable > 0' in excerpt('isolate_center_impl.lua'),'isolate list enable differs from script_init nonzero')
    check('{1, "\\\\script\\\\isolate\\\\functions\\\\old_sys\\\\main.lua" }' in excerpt('function_list.lua'),'old_sys source list entry')
    check('elseif 3 == nStep then' in excerpt('isolate_base.lua') and 'on_add_watches()' in excerpt('isolate_base.lua'),'step 3 watch registration source')
    check('WatchEvent("event_server_start", "\\\\script\\\\global\\\\autoexec.lua", "handle_event")' in excerpt('old_sys/main.lua'),'old_sys autoexec watch source')
    check('Addsh();' in excerpt('autoexec.lua') and 'Addtj();' in excerpt('autoexec.lua'),'autoexec source call boundary only')
    if a.packages:
        check(sha(a.pak_reader.read_bytes())==PAK_READER_SHA,'approved own PAK reader identity')
        spec=importlib.util.spec_from_file_location('approved_pak_reader',a.pak_reader);m=importlib.util.module_from_spec(spec);sys.modules[spec.name]=m;spec.loader.exec_module(m)
        packs={}
        for pmeta in s['packages']:
            raw=(a.packages/pmeta['path']).read_bytes();check(len(raw)==pmeta['bytes'] and sha(raw)==pmeta['sha256'],'original package identity');packs[pmeta['path']]=m.PakArchive(raw)
        for obs in s['packagePathObservations']:
            path=bytes.fromhex(obs['pathHex']);pack=packs[obs['package']]
            check(m.filename_hash(path)==int(obs['memberId'],16),'original path byte hash')
            entry=pack.by_id.get(int(obs['memberId'],16));check((entry is not None)==obs['exists'],'bounded package path presence')
            if entry:
                b=pack.extract(entry);check(len(b)==obs['bytes'] and sha(b)==obs['sha256'] and blob(b)==obs['gitBlobSha1'],'package member bytes')
        raw=packs['settings_s.pak'].extract(packs['settings_s.pak'].lookup(b'\\settings\\script_init.txt'))
        check(raw==profiles['settings-package'][1],'package script_init original profile')
    print(f'PASS: {n} static checks; ELF={bool(read)}, packages={bool(a.packages)}, old sources={bool(a.authority_root)}, new sources={bool(a.script_root)}')
    print('Source identities and possible control flow only; no Lua/GS execution or live registry/initialization success claimed')
if __name__=='__main__':main()
