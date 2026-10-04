from pathlib import Path
import argparse,json,struct
from compatibility import contract,validate_payload,validate_foundation,baseline_bytes,sha
p=argparse.ArgumentParser();p.add_argument('--elf',required=True);p.add_argument('--foundation-repo',required=True);p.add_argument('--vectors',required=True);p.add_argument('--output',required=True);a=p.parse_args();repo=Path(__file__).resolve().parents[2];e=repo/'docs/gs-foundation/lua-cold-startup/evidence';checks=0
def check(v,m):
 global checks
 checks+=1
 if not v:raise AssertionError(m)
b=Path(a.elf).read_bytes();check(sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','fixed original ELF');ph=struct.unpack_from('<Q',b,32)[0];step,count=struct.unpack_from('<HH',b,54);segments=[]
for i in range(count):
 t,fl,off,va,pa,size,mem,align=struct.unpack_from('<IIQQQQQQ',b,ph+i*step)
 if t==1:segments.append((va,off,size))
def read(at,n):
 for va,off,size in segments:
  if va<=at and at-va+n<=size:return b[off+at-va:off+at-va+n]
 raise ValueError('unmapped original address')
w=json.loads((e/'elf-witness.json').read_text())
for row in w['ranges']:
 raw=bytes.fromhex(row['hex']);check(read(int(row['address'],16),len(raw))==raw and sha(raw)==row['sha256'],'whole original range '+row['label']);check(int(row['address'],16)+len(raw)==int(row['endExclusive'],16),'exact original bounds')
for row in w['data']:check(read(int(row['address'],16),len(bytes.fromhex(row['hex']))).hex()==row['hex'],'original static data '+row['label'])
ins=[(0xf8e70d,'c780e8000000ffffffff'),(0xf8e71b,'c780d800000000000000'),(0xf8e6f3,'c780d000000001000000'),(0xf8e701,'48c7402800000000'),
 (0xf89bc4,'488b4020'),(0xf89bd3,'488b00'),(0xf89bf1,'c745e000000000'),(0xf89c15,'48895028'),(0xf89c28,'7921'),(0xf89c31,'8b90d8000000'),(0xf89c3e,'8990e8000000'),(0xf89c79,'ffd0'),
 (0xf89c87,'8990d0000000'),(0xf89c98,'48895020'),(0xf89ca7,'488910'),(0xf89cc4,'48895028'),(0xf89cd5,'c780e8000000ffffffff'),
 (0xf8e75e,'488d1400'),(0xf8e766,'488990a8000000'),(0xf86237,'488b00'),(0xf86267,'488d50f0'),(0xf8626f,'488910'),
 (0xf929fd,'0f8e89000000'),(0xf9293e,'488b4008'),(0xf92945,'7465'),(0xf92c91,'488b4020'),(0xf92c9e,'0f85b5000000'),(0xf88d9b,'48c1f804'),(0xf88da9,'83e801'),(0xf88db1,'7d24'),(0xf88dd3,'48895010')]
for at,h in ins:check(read(at,len(bytes.fromhex(h))).hex()==h,'exact instruction '+hex(at))
calls=[(0xf8e737,0xf89b9d),(0xf89c55,0x44afe8),(0xf89cb4,0xf88d78),(0xf8e4e8,0xf8f6e8),(0xf8e518,0xf88c20),(0xf8e524,0xf8e994),(0xf8e530,0xf9d5c4),(0xf8e53c,0xf8fe40),(0xf8e548,0xf861af),(0xf8e559,0xf86477),(0xf8e571,0xf85b35),(0xf8e584,0xf86223),(0xf8624c,0xf8f065),(0xf8625e,0xf92c3d),(0xf92c67,0xf929ba),(0xf928ce,0xf8f2c6),(0xf92c82,0xf900d8),(0xf92d36,0xf8f9bc)]
for at,dest in calls:
 raw=read(at,5);check(raw[0]==0xe8 and at+5+struct.unpack('<i',raw[1:])[0]==dest,'actual source call '+hex(at))
check(0xf8e72d+7+struct.unpack('<i',read(0xf8e730,4))[0]==0xf8e38b,'fixed original initialization callback argument')
check(read(0x157f470,4)==b'\1\0\0\0' and read(0x157f7e8,14)==b'_ERRORMESSAGE\0','actual nil1 and fixed global string')
c=contract(repo);validate_payload(repo,c);check(validate_foundation(a.foundation_repo,c),'reviewed current variant');rows=json.loads((e/'dependency-baseline.json').read_text())['files']
for row in rows:check(sha(baseline_bytes(a.foundation_repo,row['path'],c,True))==row['sha256'],'exact previous full file '+row['path'])
check(len(c['changes'])==4 and sum(len(r['delta'])for r in c['changes'])==5,'only reviewed3 production/1 test changes, five exact increments')
keywords='and break do else elseif end for function if local nil not or repeat return then until while'.split()
def model(label):
 d={'counter':240,'threshold':0x7ffffffd,'aux':0,'frameActive':True,'frameStatus':0,'d4':None,'d8':0,'strings':0,'stringSize':0,'pop':False,'top':None}
 if label=='cold':d.update(aux=-1,frameActive=False,frameStatus=None);return d
 if label in ['context-capacity','context-bytes','initial-table-nodes']:return d
 if label=='initial-table-header-retained':d['counter']+=40;return d
 d['counter']+=40+40*32;d['d4']=1
 if label in ['stack-capacity','stack-bytes']:return d
 raw=int(label.split('-')[-1])if label.startswith('normal-')else 10000
 logical=1024 if raw==0 else raw+20
 d['counter']+=16*logical;d['top']=0
 if label in ['bucket-first','bucket-second']:return d
 d['counter']+=16;d['stringSize']=1
 if label in ['string-metadata','string-node-budget']:return d
 maximum=int(label.split('-')[-1])if label.startswith('string-count-')else 19
 for word in keywords:
  if d['strings']==maximum:return d
  d['strings']+=1;d['counter']+=len(word)+37
  if d['strings']>d['stringSize']:
   if label in ['string-resize-capacity','string-resize-peak']:return d
   d['counter']+=8*d['stringSize'];d['stringSize']*=2
 if label=='tag-bytes':return d
 d['counter']+=6*128
 if label in ['ref-table-metadata','ref-table-count']:return d
 if label=='ref-table-nodes-retained':d['counter']+=40;return d
 d['counter']+=40+40*4;d['top']=1
 if label in ['ref-record-capacity','ref-record-bytes']:return d
 d['counter']+=24;d['top']=0
 if label in ['closure-body','closure-stack-reference']:return d
 d['counter']+=32;d['top']=1
 if maximum==18:return d
 d['counter']+=len('_ERRORMESSAGE')+37;d['strings']+=1
 if label=='global-node-metadata':return d
 if not label.startswith('normal-'):raise AssertionError('unmodelled vector '+label)
 d.update(threshold=d['counter']*2,aux=-1,frameActive=False,pop=True,top=0);return d
vectors=json.loads(Path(a.vectors).read_text());check(len(vectors)==44,'cold/three normal/forty partial budget vectors')
for vector in vectors:
 expected=model(vector['label'])
 for field,value in expected.items():check(vector[field]==value,'independent source accounting/phase model '+vector['label']+'/'+field)
 check(vector['d8']==0,'same actual d8 maintained')
 if vector['label'].startswith('normal-'):
  order=[0xf89c15,0xf89c3e,0xf89c55,0xf89c79,0xf8e502,0xf8e518,0xf8e524,0xf8e530,0xf8e53c,0xf8e548,0xf8e559,0xf8e571,0xf8e584,0xf86237,0xf8624c,0xf92c67,0xf92c91,0xf92d50,0xf8626f,0xf89cc4,0xf89cd5,0xf8e766]
  check([vector['trace'].index(x)for x in order]==sorted(vector['trace'].index(x)for x in order),'actual full source-temporal composition')
 else:check(0xf8e766 not in vector['trace'],'no normal tail on partial/cold state')
source=(repo/'server/GS/LuaFreshTable/Recovered_ColdStorage.cs').read_text();startup=(repo/'server/GS/LuaContextArrayOwned/Recovered_ColdStartup.cs').read_text()
for forbidden in ['NewFromObservedNullStorage(','NewFromObservedNullBuckets(','NewFromObservedNullTable(','Recovered_CreateInitialFieldsAtF8e654(','DllImport','Marshal.GetDelegate','luaL_newstate']:
 check(forbidden not in source+startup,'no fake cold producer/native shortcut '+forbidden)
check('OriginalProtectedReturn => null' in startup and 'FixedInitializerAtF8e38b()' in startup,'separate managed control contract')
check('Storage.Dispose(); InitialContext?.NewArrayOwnerForAggregate?.NewReleaseAfterOwnedTableCleanup(); InitialContext?.Dispose();' in startup,'real ownership cleanup avoids partial-operation counter rollback')
result={'status':'COLD_STARTUP_ORIGINAL_AND_MODEL_PASS','checks':checks,'ranges':len(w['ranges']),'originalBytes':sum(len(bytes.fromhex(r['hex']))for r in w['ranges']),'instructions':len(ins),'sourceCalls':len(calls),'historicalFullFiles':len(rows),'vectors':len(vectors),'originalGsLuaOrSetjmpExecution':False};Path(a.output).write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result,separators=(',',':')))
