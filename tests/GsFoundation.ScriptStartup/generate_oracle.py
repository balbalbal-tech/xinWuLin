#!/usr/bin/env python3
"""Own pinned Python plaintext reference + bounded startup consumers; never run GS/Lua."""
import argparse,base64,hashlib,importlib.util,json,struct,sys
from pathlib import Path
p=argparse.ArgumentParser(description=__doc__)
p.add_argument('--authority-root',type=Path,required=True);p.add_argument('--output',type=Path,required=True)
p.add_argument('--elf',type=Path);a=p.parse_args()
sha=lambda b:hashlib.sha256(b).hexdigest()
blob=lambda b:hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
ref=a.authority_root/'config-loading/config_reference.py'
assert sha(ref.read_bytes())=='b07c8b768615f6d22ed45d273975fd0d91ab8e716cf0472998f13a5d1909a9c1'
spec=importlib.util.spec_from_file_location('own_config_reference',ref);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
profile_path=a.authority_root/'script-registry/evidence/script-init-profiles.json'
assert sha(profile_path.read_bytes())=='5a4b05bf03cb3b980ed1edccb043433f5bfdf89c791f2199af686625525c8cca', 'frozen profile evidence changed'
profiles=json.loads(profile_path.read_bytes())
assert profiles['commit']=='5988037fa7f800370581c30c23d3b12a37655a9c'
PREFIX=b'\\settings\\static_script'
HEADER=b'Script\tFuncName\tEnable\nignored descriptive header\n'
cases=[]
def add(name,raw,kind='script',profile='synthetic',original=None):
    c=dict(id=name,kind=kind,profile=profile,rawHex=raw.hex(),sha256=sha(raw),gitBlobSha1=blob(raw))
    if original:c['originalEvidence']=original
    try:
        table=m.KTabFile(raw);out=[]
        if table.row_count>10002:raise ValueError('NEW row budget')
        if kind=='script':
            en,sc,fn=[table.find_column(n) for n in (b'Enable',b'Script',b'FuncName')]
            for i in range(3,table.row_count+1):
                es,e=table.get_string(i,en,capacity=32);enabled=m.atoi_defined(e) if es==1 else 0
                ss,s=table.get_string(i,sc,capacity=128);fs,f=table.get_string(i,fn,capacity=64)
                out.append(dict(row=i,enableStatus=es,enable=enabled,scriptStatus=ss,scriptHex=s.hex(),functionStatus=fs,functionHex=f.hex(),candidate=enabled!=0))
        else:
            for i in range(3,table.row_count+1):
                status,value=table.get_string(i,4,capacity=256)
                out.append(dict(row=i,cellStatus=status,nameHex=value.hex(),candidate=value.startswith(PREFIX)))
        c['expected']=dict(status='EmptyTable' if not raw else 'ParsedPlain',sourceRows=table.row_count,sourceColumns=table.column_count,rows=out,candidates=sum(x['candidate'] for x in out))
    except ValueError:c['expected']=dict(error='ArgumentException')
    cases.append(c)
for profile in profiles['profiles']:
    raw=base64.b64decode(profile['rawBase64'],validate=True)
    assert len(raw)==profile['bytes'] and sha(raw)==profile['sha256'] and blob(raw)==profile['gitBlobSha1']
    add('original-'+profile['profile'],raw,profile=profile['profile'],original=dict(commit=profiles['commit'],blobMeaning=profile['blobMeaning'],path=profile['path']))
add('empty',b'');add('only-header',b'Script\tFuncName\tEnable');add('second-row-never-consumed',b'Script\tFuncName\tEnable\ns\tf\t1')
for label,raw in [('missing-enable',b'Script\tFuncName\ncomment\ns\tf'),('missing-script',b'FuncName\tEnable\ncomment\nf\t1'),('missing-function',b'Script\tEnable\ncomment\ns\t1'),('wrong-case',b'script\tfuncname\tenable\ncomment\ns\tf\t1'),('first-duplicate-column',b'Script\tEnable\tEnable\tFuncName\ncomment\ns\t0\t1\tf'),('reordered',b'Enable\tFuncName\tScript\ncomment\n-1\tf\ts')]:add(label,raw)
for label,value in [('negative',b'-1'),('positive-tail',b'  +2suffix'),('int-min',b'-2147483648'),('int-max',b'2147483647'),('no-digits',b'foo'),('sign-only',b'-'),('zero-tail',b'0x1'),('blank',b''),('spaces',b'   '),('vertical-space',b'\v\f -3'),('positive-overflow',b'2147483648'),('negative-overflow',b'-2147483649'),('atoi-truncated-zero',b'0'*31+b'1'),('atoi-truncated-one',b'0'*30+b'1'+b'9'*100)]:add('enable-'+label,HEADER+b's\tf\t'+value)
add('empty-path-function',HEADER+b'\t\t1')
add('ragged-enabled',b'Script\tFuncName\tEnable\ncomment\ns\nother\tf\t1')
add('blank-lines-count-as-rows',HEADER+b'\ns\tf\t1\n\n')
add('eof-tab',HEADER+b's\tf\t')
add('crlf-and-lone-cr',HEADER.replace(b'\n',b'\r\n')+b'a\tb\t1\rc\td\t-1\r\n')
add('truncation-raw-high-bytes',HEADER+(b'\xff'*126+b'\x81\x40long')+b'\t'+b'\xfe'*70+b'\t1')
add('duplicate-rows-preserved',HEADER+b's\tf\t1\ns\tf\t1')
add('no-unicode-path-rewrite',HEADER+b'/SCRIPT/\xff.LUA\tFn\x80\t-2')
add('embedded-NUL-unsupported',HEADER+b'a\0b\tf\t1')
add('header-truncation-no-match',b'Script'+b'x'*130+b'\tFuncName\tEnable\ncomment\ns\tf\t1')
MAN=b'a\tb\tc\td\nignored\n'
for label,name in [('exact-prefix',PREFIX),('no-extension',PREFIX+b'\\file'),('txt',PREFIX+b'\\f.txt'),('lua',PREFIX+b'\\f.lua'),('segment-boundary-not-required',PREFIX+b'_extra\\f.bin'),('upper-case-reject',PREFIX.upper()+b'\\f.lua'),('slash-reject',PREFIX.replace(b'\\',b'/')+b'/f.lua'),('leading-space-reject',b' '+PREFIX),('empty',b''),('high-bytes',PREFIX+b'\\\x81\x40\xff.lua'),('truncate',PREFIX+b'\\'+b'z'*300)]:add('manifest-'+label,MAN+b'1\t2\t3\t'+name,'manifest')
add('manifest-missing-fourth-column',b'a\tb\tc\ncomment\n1\t2\t3','manifest')
add('manifest-ragged-empty-cell',MAN+b'1\t2\t3\n1\t2\t3\t'+PREFIX,'manifest')
add('manifest-duplicates-and-order',MAN+b'1\t2\t3\t'+PREFIX+b'\\b\n1\t2\t3\t'+PREFIX+b'\\a\n1\t2\t3\t'+PREFIX+b'\\b','manifest')
# Optional original-byte verification for the previously unported named integer getter.
elf_sha='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
witness={'va':'0xf5ae5c','length':190,'sha256':'8324c5ffc67678fd92642752f3f5c354de9697118063cc6cb4162a7f9acc46d0'}
if a.elf:
    data=a.elf.read_bytes();assert sha(data)==elf_sha and len(data)==26589960
    off=struct.unpack_from('<Q',data,32)[0];sz,count=struct.unpack_from('<HH',data,54);va=int(witness['va'],16)
    raw=None
    for i in range(count):
        kind,flags,start,base,pa,fs,ms,align=struct.unpack_from('<II6Q',data,off+i*sz)
        if kind==1 and base<=va and va+190<=base+fs:raw=data[start+va-base:start+va-base+190]
    assert raw is not None
    assert b'\x41\xb8\x20\0\0\0' in raw and b'\x83\x7d\xec\x01' in raw
    assert sha(raw)==witness['sha256'], 'named integer getter original bytes mismatch'
doc=dict(schema=1,meaning='NEW own Python oracle and synthetic boundaries, not original GS execution',
    gsCommit=profiles['commit'],scriptContractCommit='dca9231faf44f0b65d9763a42108ca30b4b10d34',
    referenceSha256=sha(ref.read_bytes()),profileEvidenceSha256=sha(profile_path.read_bytes()),
    namedIntegerWitness=witness,elfSha256=elf_sha,cases=cases)
a.output.write_text(json.dumps(doc,indent=2)+'\n');print(len(cases),'cases;',sum(len(c.get('expected',{}).get('rows',[])) for c in cases),'rows;',sha(a.output.read_bytes()))
