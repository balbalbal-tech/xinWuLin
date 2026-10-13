#!/usr/bin/env python3
"""Read-only original ELF/static data-reset witness check. Never executes GS.
Without --elf, checks the archived range bytes and semantic witness consistency.
With --elf, also checks ELF identity/PT_LOAD mapping and fresh GNU objdump output.
"""
import argparse, hashlib, json, pathlib, re, struct, subprocess
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--elf',type=pathlib.Path)
a=parser.parse_args(); root=pathlib.Path(__file__).resolve().parent
m=json.loads((root/'SOURCE_MAP.json').read_text())
def need(ok,why):
    if not ok: raise ValueError(why)
def sha(raw):return hashlib.sha256(raw).hexdigest()
def norm(s):return ' '.join(s.split(' <')[0].split())
f=None
if a.elf:
    with a.elf.open('rb') as stream: digest=hashlib.file_digest(stream,'sha256').hexdigest()
    need(digest==m['original_elf_sha256'],'ELF identity')
    f=a.elf.open('rb'); head=f.read(64);need(head[:6]==b'\x7fELF\x02\x01','LE64 ELF')
    phoff=struct.unpack_from('<Q',head,32)[0]; phsize,phcount=struct.unpack_from('<HH',head,54)
    f.seek(phoff); ph=f.read(phsize*phcount)
    segments=[struct.unpack_from('<IIQQQQQQ',ph,i*phsize) for i in range(phcount)]
def read(va,n):
    for typ,flags,offset,base,physical,filesz,memsz,align in segments:
        if typ==1 and base<=va and va+n<=base+filesz:
            f.seek(offset+va-base);return f.read(n)
    raise ValueError('VA not file backed')
all_rows={}; sourcebytes=0
for r in m['source_ranges']:
    raw=bytes.fromhex(r['source_hex']);start=int(r['start'],16);end=int(r['end_exclusive'],16)
    need(len(raw)==r['size']==end-start and sha(raw)==r['source_sha256'],'range digest/size')
    cursor=start; chunks=[]
    for row in r['instructions']:
        va=int(row['va'],16);chunk=bytes.fromhex(row['bytes']);need(va==cursor,'instruction coverage')
        all_rows[va]=row['instruction'];cursor+=len(chunk);chunks.append(chunk)
    need(cursor==end and b''.join(chunks)==raw,'full source instruction byte coverage')
    if f:
        need(read(start,len(raw))==raw,'original ELF bytes')
        fresh=subprocess.check_output(['objdump','-d','-Mintel','--insn-width=16',f'--start-address={start}',f'--stop-address={end}',str(a.elf)],text=True)
        parsed=[]
        for line in fresh.splitlines():
            x=re.match(r'\s*([0-9a-f]+):\s*\t([0-9a-f ]+)\t(.*)',line)
            if x:parsed.append({'va':'0x'+x[1],'bytes':bytes.fromhex(x[2]).hex(),'instruction':norm(x[3])})
        need(parsed==r['instructions'],'fresh disassembly differs')
    sourcebytes+=len(raw)
width={'BYTE':1,'WORD':2,'DWORD':4,'QWORD':8}
for function,expected in m['immediate_stores'].items():
    fn=next(r for r in m['source_ranges'] if r['start']==function)
    actual=[]
    for row in fn['instructions']:
        x=re.fullmatch(r'mov (BYTE|WORD|DWORD|QWORD) PTR \[rax\+(0x[0-9a-f]+)\],(0x[0-9a-f]+)',row['instruction'])
        if x:actual.append({'site':row['va'],'offset':x[2],'width':width[x[1]],'value':int(x[3],16)})
    need(actual==expected,'complete ordered immediate-store list')
    need(len(actual)==(63 if function=='0x52f3a2' else 32),'store count')
    need(len({(x['offset'],x['width']) for x in actual})==len(actual)-1,'one duplicate store')
# Fixed witnesses independently capture the non-immediate state transitions and
# constructor exclusion. These checks do not read the candidate C# implementation.
witness={
0x52f200:'call 53920a',0x52f209:'mov esi,0x0',0x52f211:'call 52f3a2',
0x52f227:'call 44b268',
0x52f3ba:'mov QWORD PTR [rax+0x1a0],rdx',
0x52f683:'add rax,0x150',0x52f68c:'call 539292',
0x52f695:'add rax,0x17c',0x52f69b:'mov edx,0x24',0x52f6a0:'mov esi,0x0',0x52f6a8:'call 44b268',
0x52f734:'add rax,0x168',0x52f73a:'mov edx,0x14',0x52f73f:'mov esi,0x0',0x52f747:'call 44b268',
0x53921d:'call 53942e',0x539441:'call 539a78',0x539a8b:'call 539d2e',0x539d41:'call 539eca',
0x5392a2:'mov rdx,QWORD PTR [rax]',0x5392a9:'mov rsi,rdx',0x5392af:'call 53950e',
0x53953f:'call 5394e4',0x539548:'mov rdx,QWORD PTR [rbp-0x10]',
0x539506:'call 539b04',0x539b22:'call 539d74',
0x53954c:'mov QWORD PTR [rax+0x8],rdx',
0x539a94:'mov QWORD PTR [rax],0x0',0x539a9f:'mov QWORD PTR [rax+0x8],0x0',
0x539aab:'mov QWORD PTR [rax+0x10],0x0',
0x664f6e:'add rax,0x5cf0',0x664f77:'call 52fab2'}
for va,expected in witness.items():need(all_rows[va]==expected,f'non-immediate witness {va:x}')
# The terminal allocator/destroy bodies have only stack/frame stores, no heap
# mutation or calls. Compare exact instruction lists to avoid assuming no-op names.
for address,expected in {
'0x539eca':['push rbp','mov rbp,rsp','mov QWORD PTR [rbp-0x8],rdi','leave','ret'],
'0x539d74':['push rbp','mov rbp,rsp','mov QWORD PTR [rbp-0x8],rdi','mov QWORD PTR [rbp-0x10],rsi','leave','ret']}.items():
    need([x['instruction'] for r in m['source_ranges'] if r['start']==address for x in r['instructions']]==expected,'terminal no-op body')
entry=m['notify_entry'];raw=bytes.fromhex(entry['source_hex']);need(sha(raw)==entry['source_sha256'],'Notify source digest')
need(int(entry['table_base'],16)+struct.unpack('<i',raw)[0]==int(entry['target'],16),'Notify0e relative target')
need(int(entry['va'],16)==int(entry['table_base'],16)+4*entry['selector'],'Notify index')
if f:need(read(int(entry['va'],16),4)==raw,'original Notify table entry');f.close()
full=m['immediate_stores']['0x52f3a2'];partial=m['immediate_stores']['0x52fab2']
def union(rows):return {i for row in rows for i in range(int(row['offset'],16),int(row['offset'],16)+row['width'])}
fu=union(full)|set(range(0x1a0,0x1a8))|set(range(0x158,0x160))|set(range(0x168,0x1a0))
pu=union(partial);iu=fu|set(range(0x150,0x168))
need((len(fu),len(iu),len(pu))==(233,249,84),'exact byte-write unions')
need(pu==set(range(0xb0,0xbc))|set(range(0xbe,0xc0))|set(range(0xc4,0x104))|set(range(0x17e,0x182))|set(range(0x18c,0x18e)),'independent partial range union')
print(json.dumps({'result':'PASS','mode':'original ELF + fresh disassembly' if a.elf else 'archive consistency only','source_ranges':len(m['source_ranges']),'source_bytes':sourcebytes,'full_immediate_stores':len(full),'partial_immediate_stores':len(partial),'byte_write_unions':{'full':len(fu),'initializer':len(iu),'partial':len(pu)},'GS_executed':False},indent=2))
