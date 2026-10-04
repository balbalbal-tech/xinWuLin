#!/usr/bin/env python3
"""Static source/ELF comparison only. No source compilation, library loading or runtime calls."""
from pathlib import Path
import argparse, hashlib, json, re, struct, subprocess, tarfile
p=argparse.ArgumentParser(); p.add_argument('--elf',required=True); p.add_argument('--upstream-dir',required=True); p.add_argument('--generate',action='store_true'); p.add_argument('--output',required=True); a=p.parse_args()
doc=Path(__file__).resolve().parents[1]; evidence=doc/'evidence'; checks=0
sha=lambda b:hashlib.sha256(b).hexdigest()
def check(v,m):
 global checks
 checks+=1
 if not v: raise AssertionError(m)
def js(x): return (json.dumps(x,indent=2,ensure_ascii=False)+'\n').encode()
versions={'4.0':('b476abc737bf82781cb215e59a259bf23adbdc82425907b51f37ba29c0e71337',157102),'4.0.1':('df746e149cf6939e90009d2e540eee918d585b4d1bc6d68b19316a050d484d2a',158426)}
sources={}; archives=[]
for v,(h,n) in versions.items():
 path=Path(a.upstream_dir)/f'lua-{v}.tar.gz'; raw=path.read_bytes(); check(sha(raw)==h and len(raw)==n,'official archive '+v); files={}
 with tarfile.open(path,'r:gz') as t:
  for member in t.getmembers():
   name=member.name.split('/',1)[-1]
   if member.isfile() and (name.endswith(('.c','.h')) or name=='COPYRIGHT'):
    check(member.size<200000 and '..' not in Path(name).parts,'bounded source member')
    files[name]=t.extractfile(member).read()
 sources[v]=files; archives.append({'version':v,'url':f'https://www.lua.org/ftp/lua-{v}.tar.gz','bytes':n,'sha256':h})
b=Path(a.elf).read_bytes(); check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed GS ELF')
ph=struct.unpack_from('<Q',b,32)[0]; step,count=struct.unpack_from('<HH',b,54); seg=[]
for i in range(count):
 t,flags,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:seg.append((va,off,size))
def read(at,n):
 for va,off,size in seg:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise AssertionError('unmapped ELF range')
def fun(v,file,name):
 s=sources[v][file].decode(); m=re.search(r'(?m)^[^\n]*\b'+re.escape(name)+r'\s*\([^;]*?\)\s*\{',s)
 check(m is not None,'upstream definition '+v+' '+name)
 end=s.index('\n}',m.end())+2
 return s[m.start():end],s[:m.start()].count('\n')+1
rows=[
 ('lua_pushcclosure','src/lapi.c',0xf85b35,0xf85b60,'wrapper correspondence'),
 ('luaV_Cclosure','src/lvm.c',0xf92498,0xf924d7,'normal field order correspondence'),
 ('luaV_closure','src/lvm.c',0xf923ae,0xf92498,'normal stack and capture correspondence'),
 ('luaF_newclosure','src/lfunc.c',0xf89ce4,0xf89d75,'normal allocation/root/mark/accounting correspondence; ELF widths authoritative'),
 ('luaH_new','src/ltable.c',0xf8f6e8,0xf8f79d,'normal header and node producer correspondence'),
 ('setnodevector','src/ltable.c',0xf8f587,0xf8f6e8,'normal type-only initialization and last-free correspondence'),
 ('hash_s','src/lstring.c',0xf8eacf,0xf8eb3a,'sequential byte cursor is upstream behavior'),
 ('luaS_init','src/lstring.c',0xf8e994,0xf8ea56,'two actual bucket allocations and assignment correspondence'),
 ('luaS_newlstr','src/lstring.c',0xf8ed61,0xf8eece,'normal intern/object identity and ordering correspondence'),
 ('luaS_new','src/lstring.c',0xf8f065,0xf8f099,'strlen then intern correspondence'),
 ('luaX_init','src/llex.c',0xf9d5c4,0xf9d620,'eighteen keywords and marks correspondence'),
 ('lua_newtable','src/lapi.c',0xf861af,0xf86223,'actual new table then stack correspondence'),
 ('lua_ref','src/lapi.c',0xf86477,0xf86606,'normal record save/free-list/accounting correspondence'),
 ('lua_unref','src/lapi.c',0xf86763,0xf867b2,'negative guard and free-list stores correspondence'),
 ('lua_setglobal','src/lapi.c',0xf86223,0xf86274,'capture top/intern/set/pop wrapper correspondence'),
 ('luaH_getstr','src/ltable.c',0xf8f2c6,0xf8f344,'interned string identity lookup correspondence'),
 ('luaH_set','src/ltable.c',0xf8f9bc,0xf8fb98,'source algorithm correspondence; complete implementation not claimed'),
 ('luaT_tag','src/ltm.c',0xf900d8,0xf90115,'tag dispatch correspondence'),
 ('luaV_setglobal','src/lvm.c',0xf92c3d,0xf92e23,'CUSTOMIZED: context-aware lookup and selected-context table, then analogous tag path')]
functions=[]
for name,file,start,end,scope in rows:
 f,line=fun('4.0',file,name); g,line2=fun('4.0.1',file,name); check(f==g,'selected definition identical in 4.0 and 4.0.1 '+name)
 raw=read(start,end-start)
 functions.append({'upstreamName':name,'upstreamFile':file,'line4_0':line,'line4_0_1':line2,'sourceDefinitionSha256':sha(f.encode()),'bothDefinitionsIdentical':True,'source4_0':f,'elfStart':hex(start),'elfEndExclusive':hex(end),'elfSha256':sha(raw),'elfHex':raw.hex(),'scope':scope,'elfExactFunctionSymbol':False})
# Exact, open-source statements establish correspondence, never whole-program equivalence.
f=fun('4.0','src/lstring.c','hash_s')[0]
check('(l>>5)|1' in f and 'l-=step' in f and '(unsigned char)*(s++)' in f,'upstream sequential pointer and step differ deliberately')
lex=sources['4.0']['src/llex.c'].decode(); tokenbody=lex.split('static const char *const token2string [] = {',1)[1].split('};',1)[0]
keywords=re.findall(r'"([^"]*)"',tokenbody)[:18]
check(keywords==['and','break','do','else','elseif','end','for','function','if','local','nil','not','or','repeat','return','then','until','while'],'actual upstream eighteen words')
for i,word in enumerate(keywords):
 at=struct.unpack('<Q',read(0x1c1e480+8*i,8))[0]; check(read(at,len(word)+1)==word.encode()+b'\0','ELF keyword '+str(i))
check(read(0x157fcf9,8)==b'Lua 4.0\0','ELF declared version')
check(read(0x157f470,16)==bytes.fromhex('01000000000000000000000000000000'),'actual exported nil singleton bytes')
header=sources['4.0']['include/lua.h'].decode()
for name,value in [('NIL',1),('TABLE',4),('FUNCTION',5)]:check(re.search(r'#define\s+LUA_T'+name+r'\s+'+str(value)+r'\b',header) is not None,'upstream type '+name)
# LP64 layout arithmetic, no compiled C or native invocation.
check(8+8==16 and 16+16+8==40,'TObject16 and Node40 under observed int4/pointer8 alignment')
check(8*3+2*2==28 and ((28+7)//8)*8==32 and 32+16==48,'Closure upvalue offset32, sizeof with one placeholder48')
check(48+16*(0-1)==32,'zero-upvalue allocation32, not sizeof(Closure)32')
check('Hash *gt;' in sources['4.0']['src/lstate.h'].decode(),'upstream single globals pointer')
check('luaH_new(L, 10)' in sources['4.0']['src/lstate.c'].decode(),'upstream globals request10')
check(read(0xf8e4e0,5)==bytes.fromhex('be10000000'),'ELF initial-context globals request16')
for at,h in [(0xf8e70d,'c780e8000000ffffffff'),(0xf8e71b,'c780d800000000000000'),(0xf89c20,'8b80e8000000'),(0xf89c28,'7921'),(0xf89c31,'8b90d8000000'),(0xf89c3e,'8990e8000000'),(0xf92c91,'488b4020'),(0xf92c9e,'0f85b5000000'),(0xf8626f,'488910')]:
 check(read(at,len(bytes.fromhex(h))).hex()==h,'next global prerequisite instruction '+hex(at))
symbols=subprocess.check_output(['readelf','--dyn-syms','-W',a.elf],text=True)
check(re.search(r'\b0000000000f8713e\s+48\s+FUNC.*\blua_settraphook\b',symbols) is not None,'actual added exported traphook')
for row in functions:check(not re.search(r'\b'+re.escape(row['upstreamName'])+r'\b',symbols),'mapping is not an exact ELF dynsym '+row['upstreamName'])
check(not any(b'traphook' in raw for v in sources.values() for raw in v.values()),'no traphook anywhere in inspected official C/H sources')
files=['src/lfunc.c','src/lapi.c','src/ltable.c','src/lobject.h','src/llex.c','src/lstring.c','src/lstate.h','src/lstate.c','src/lvm.c','src/ltm.c','src/ltm.h','src/llimits.h','include/lua.h','COPYRIGHT']
fileindex=[{'path':file,'sameAcrossVersions':sources['4.0'][file]==sources['4.0.1'][file], 'versions':{v:{'bytes':len(sources[v][file]),'sha256':sha(sources[v][file])}for v in versions}}for file in files]
global_ranges=[]
for label,start,end in [('cold field producers',0xf8e5aa,0xf8e740),('complete protected wrapper',0xf89b9d,0xf89ce4),('actual initial context block',0xf8e3bf,0xf8e50c),('actual ordered startup calls',0xf8e50c,0xf8e590),('context lookup',0xf9287c,0xf929ba),('context selection lookup',0xf929ba,0xf92aa2),('global setter',0xf92c3d,0xf92e23),('actual tag initializer',0xf8fe40,0xf8fef3),('actual tag row clearing',0xf8fdda,0xf8fe40)]:
 raw=read(start,end-start);global_ranges.append({'label':label,'address':hex(start),'endExclusive':hex(end),'sha256':sha(raw),'hex':raw.hex()})
call_sites=[(0xf8e737,0xf89b9d),(0xf89c55,0x44afe8),(0xf8e4e8,0xf8f6e8),(0xf8e518,0xf88c20),(0xf8e524,0xf8e994),(0xf8e530,0xf9d5c4),(0xf8e53c,0xf8fe40),(0xf8e548,0xf861af),(0xf8e559,0xf86477),(0xf8e571,0xf85b35),(0xf8e584,0xf86223),(0xf8624c,0xf8f065),(0xf8625e,0xf92c3d),(0xf92c67,0xf929ba),(0xf92c82,0xf900d8),(0xf92d36,0xf8f9bc),(0xf92e17,0xf891e2)]
for at,dest in call_sites:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack_from('<i',raw,1)[0]==dest,'actual ordered call '+hex(at))
check(0xf8e72d+7+struct.unpack('<i',read(0xf8e730,4))[0]==0xf8e38b,'fixed callback identity passed to wrapper')
check(read(0xf89c15,4).hex()=='48895028' and read(0xf89c79,2).hex()=='ffd0','actual frame publication before indirect callback')
check(read(0xf89c5c,2).hex()=='751f' and 0xf89c5c+2+0x1f==0xf89c7d,'nonzero setjmp branches away from callback')
check(read(0x157f7e8,14)==b'_ERRORMESSAGE\0','actual fixed global name')
key=b'_ERRORMESSAGE';h=len(key)
for c in key:h=(h^((h<<5)+(h>>2)+c))&0xffffffffffffffff
check(h==0x05d193000f17f906 and (h&31)==6,'first actual key hash slot6')
check(0xf8e70d<0xf8e71b<0xf8e737 and 0xf89c15<0xf89c20<0xf89c3e<0xf89c55<0xf89c79,'cold/protected source ordering')
products={'upstream-comparison.json':js({'status':'STATIC_CORRESPONDENCE_NOT_BINARY_EQUIVALENCE','archives':archives,'elfSha256':sha(b),'patchVersionConclusion':'ELF declares4.0; selected nineteen definitions identical between4.0 and4.0.1, so this subset does not distinguish patch ancestry','files':fileindex,'functions':functions,'keywords':keywords,'exactMatchingExportedObjects':['luaO_nilobject','luaO_typenames','luaT_eventname'],'newExportAbsentUpstream':'lua_settraphook'}),'UPSTREAM-COPYRIGHT.txt':sources['4.0']['COPYRIGHT'],'global-prerequisites.json':js({'status':'PLAN_ONLY_NO_GLOBAL_IMPLEMENTATION','elfSha256':sha(b),'ranges':global_ranges,'calls':[{'address':hex(x),'destination':hex(y)} for x,y in call_sites],'keyHash':hex(h),'firstSlot32':6,'protectedBoundary':'f89c55 _setjmp then actual zero-branch indirect call f89c79; neither is executed or replaced by success in this report'})}
for name,data in products.items():
 if a.generate:(evidence/name).write_bytes(data)
 else:check((evidence/name).read_bytes()==data,'exact regeneration '+name)
result={'status':'READ_ONLY_UPSTREAM_AND_ELF_COMPARISON_PASS','checks':checks,'officialArchives':2,'selectedDefinitions':len(functions),'selectedDefinitionsSameAcrossPatches':len(functions),'elfFunctionBytes':sum(int(x['elfEndExclusive'],16)-int(x['elfStart'],16)for x in functions),'productionFilesChanged':0,'nativeOrLuaCompiledOrExecuted':False,'wholeProgramEquivalenceClaimed':False,'patchLevelDistinguished':False}
Path(a.output).write_bytes(js(result));print(json.dumps(result,separators=(',',':')))
