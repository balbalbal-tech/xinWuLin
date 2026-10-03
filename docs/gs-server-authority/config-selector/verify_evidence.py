#!/usr/bin/env python3
"""Read-only verification of approved selector bytes/fields; no keys or transformation code."""
import argparse, hashlib, importlib.util, json, re, struct, sys
from pathlib import Path
ROOT=Path(__file__).resolve().parent
PIN='5988037fa7f800370581c30c23d3b12a37655a9c'
ELF_SHA='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
PAK_READER_SHA='56ffb28fcc285402518cc9c696f62b8746bfd1085ee699efd34e21faf2c8eca3'
sha=lambda b:hashlib.sha256(b).hexdigest()

def elf_view(data):
    if len(data)!=26589960 or sha(data)!=ELF_SHA:raise ValueError('wrong pinned ELF')
    off=struct.unpack_from('<Q',data,32)[0];size,count=struct.unpack_from('<HH',data,54)
    segments=[struct.unpack_from('<II6Q',data,off+i*size) for i in range(count)]
    def read(va,n):
        if n<0 or n>4096:raise ValueError('invalid witness size')
        for kind,flags,fstart,vstart,pa,fs,ms,align in segments:
            if kind==1 and vstart<=va and va+n<=vstart+fs:return data[fstart+va-vstart:fstart+va-vstart+n]
        raise ValueError('unmapped witness')
    return read,segments

def main():
    p=argparse.ArgumentParser(description=__doc__);p.add_argument('--elf',type=Path);p.add_argument('--settings-pak',type=Path);p.add_argument('--pak-reader',type=Path);a=p.parse_args()
    if bool(a.settings_pak)!=bool(a.pak_reader):p.error('--settings-pak and --pak-reader are paired')
    n=0
    def check(ok,label):
        nonlocal n
        if not ok:raise AssertionError(label)
        n+=1
    e=json.loads((ROOT/'evidence/elf-witness.json').read_text());s=json.loads((ROOT/'evidence/selector-source.json').read_text())
    check(e['sourceCommit']==s['commit']==PIN,'source pin');check(e['elfSha256']==ELF_SHA,'ELF pin')
    elf=a.elf.read_bytes() if a.elf else None;read,segments=elf_view(elf) if elf else (None,None)
    check(len(e['witnesses'])==25 and len(e['calls'])==15 and len(e['fieldNames'])==6,'witness inventory')
    witnessed={}
    for w in e['witnesses']:
        b=bytes.fromhex(w['hex']);va=int(w['va'],16)
        check(w['label'] not in witnessed,'unique range');witnessed[w['label']]=b
        check(len(b)==w['length'] and sha(b)==w['sha256'],'range checksum')
        check(not(va<0xf5a604 and va+len(b)>0xf5a497),'no transform parameter bytes')
        check(not(0xf73000<=va<0xf75e4a),'no transform implementation bytes')
        if read:check(read(va,len(b))==b,'original range '+w['label'])
    for c in e['calls']:
        b=bytes.fromhex(c['hex']);va=int(c['va'],16)
        check(len(b)==5 and b[0]==0xe8,'rel32 opcode');check(va+5+struct.unpack('<i',b[1:])[0]==int(c['target'],16),'rel32 target')
        if read:check(read(va,5)==b,'original call '+c['label'])
    expected={'switch_key':b'Switch\0','main_section':b'Main\0','count_key':b'Count\0','paths_section':b'FilePath_X\0','path_key_prefix':b'X_\0','path_key_format':b'%s%d\0'}
    for f in e['fieldNames']:
        b=bytes.fromhex(f['hex']);check(b==expected[f['label']],'allowlisted non-secret field name')
        if read:check(read(int(f['va'],16),len(b))==b,'original field name')
    path=b''.join(witnessed['config_path_only'][i*7+3:i*7+7] for i in range(6)).split(b'\0')[0]
    check(path==b'\\settings\\xx_config.ini','initializer config path only')
    check(bytes.fromhex('41b900010000') in witnessed['path_string_vtable'],'256-byte path getter capacity')
    check(bytes.fromhex('c60001') in witnessed['count_loop_and_initialized'],'initialized set true after path loop')
    check(bytes.fromhex('83f801') in witnessed['switch_assign'],'only Switch 1 enables')
    check(struct.unpack('<Q',witnessed['ctor_table_slot'])[0]==0xf762dc,'global constructor table entry')
    for symbol in e['symbols']:
        rel=bytes.fromhex(symbol['relocation_hex']);off,info,addend=struct.unpack('<QQq',rel)
        name,st_info,other,index,va,size=struct.unpack('<IBBHQQ',bytes.fromhex(symbol['symbol_hex']))
        check(off==int(symbol['got'],16) and info&0xffffffff==6 and addend==0,'exact global data relocation')
        check(va==int(symbol['va'],16),'exact dynamic symbol address')
        check(symbol['file_got_hex']=='0000000000000000','unrelocated file GOT slot is zero')
        check(int(e['bss']['zero_fill_start'],16)<=va<int(e['bss']['zero_fill_end'],16),'zero-fill BSS default')
        if read:
            f=symbol['relocation_file_offset'];check(elf[f:f+24]==rel,'original relocation entry')
            f=symbol['symbol_file_offset'];check(elf[f:f+24].hex()==symbol['symbol_hex'],'original dynsym entry')
    if elf:
        kind,flags,off,va,pa,fs,ms,align=segments[e['bss']['program_header_index']]
        check(kind==1 and va+fs==int(e['bss']['zero_fill_start'],16) and va+ms==int(e['bss']['zero_fill_end'],16),'original ELF zero-fill range')
    check(len(s['projection'])==40,'approved source field count')
    fields={}
    for row in s['projection']:
        key=row['key'];v=bytes.fromhex(row['valueHex']);sec=row['section']
        allowed=(sec,key) in [('[Main]','Switch'),('[FilePath_X]','Count')]
        if allowed:check(re.fullmatch(rb'[+-]?\d+',v) is not None,'only numeric control fields')
        else:check(sec=='[FilePath_X]' and re.fullmatch(r'X_\d+',key) and re.fullmatch(rb'\\settings\\[A-Za-z0-9_\\.\-]+\.(txt|ini)',v,re.I),'only settings paths')
        check(key not in fields,'unique source key');fields[key]=v
        check(sha(key.encode()+b'='+v)==row['lineSha256'],'approved source line checksum')
    check(fields['Switch']==b'0' and fields['Count']==b'38','pinned source disables transform')
    check(fields['X_1']==b'\\settings\\npcs.txt','original NPC table path')
    if a.settings_pak:
        check(sha(a.pak_reader.read_bytes())==PAK_READER_SHA,'approved static PAK reader hash')
        spec=importlib.util.spec_from_file_location('approved_pak_reader',a.pak_reader);mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
        pakbytes=a.settings_pak.read_bytes();check(sha(pakbytes)==s['package']['sha256'] and len(pakbytes)==s['package']['bytes'],'original settings package')
        pak=mod.PakArchive(pakbytes);entry=pak.lookup(b'\\settings\\xx_config.ini');raw=pak.extract(entry)
        check(entry.file_id==int(s['package']['entryId'],16) and entry.offset==s['package']['entryOffset'],'original archive entry')
        check(len(raw)==s['bytes'] and sha(raw)==s['sha256'],'decoded source identity')
        blob=hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest();check(blob==s['gitBlobSha1'],'decoded source equals pinned loose Git blob')
        lines=raw.splitlines(keepends=True)
        for row in s['projection']:
            line=lines[row['line']-1].rstrip(b'\r\n')
            check(sum(map(len,lines[:row['line']-1]))==row['byteOffset'],'original field byte offset')
            check(line==row['key'].encode()+b'='+bytes.fromhex(row['valueHex']),'original allowlisted field bytes')
    print(f'PASS: {n} static checks; ELF={bool(elf)}; pinned settings package={bool(a.settings_pak)}')
    print('Only selector booleans, settings paths and call boundaries verified; no original executable or cryptography run')
if __name__=='__main__':main()
