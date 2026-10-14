#!/usr/bin/env python3
"""Strict independent fixture/result verifier. Never executes or emulates the GS ELF."""
import argparse,copy,hashlib,json,pathlib,re
ROOT=pathlib.Path(__file__).parent
FIXTURE_SHA='ad767c6508320bdc583a0220993ce3bdcc4df8aa5c67bd6d67c418cf30ae5316'
PINS={
 '6da1f2':(0x2da1f2,656,'fab160c4508e01b873503cd66b24ee20004a10551451685d423a4a6fc644bf5e','622c32d5718efb9061099e72e2f757c009b63cc75d3dd33ed525f61f5df9fbd8'),
 '6cf854':(0x2cf854,339,'ebba08c1ee7ff23e31a4936af516d0dba1b65f8f60b1eb25f2e255d4b5a55520','78e3b1172dc4d90a60b6e92ab0dbd60fd75578e6bfadc46e8fa16dc934f3b3c2')}
def need(v,m):
 if not v:raise ValueError(m)
def sha(b):return hashlib.sha256(b).hexdigest()
def pairs(items):
 d={}
 for k,v in items:
  need(k not in d,'duplicate JSON field '+k);d[k]=v
 return d
def parse(b):return json.loads(b,object_pairs_hook=pairs)
def keys(o,n):need(type(o)==dict and set(o)==set(n.split()),'exact field membership: '+str(n))
def fixture(raw):
 need(sha(raw)==FIXTURE_SHA,'fixture digest differs from independently reviewed manifest')
 d=parse(raw);keys(d,'schema sourcePins cases');need(d['schema']==1,'schema')
 need(d['sourcePins']=={k:v[2] for k,v in PINS.items()},'pins');need(len(d['cases'])==97,'exact 97 cases')
 ids=[]
 for c in d['cases']:
  keys(c,'id input regionCount fields expected anchor');ids.append(c['id'])
  keys(c['expected'],'status code site target reads')
  for f in c['fields']:keys(f,'kind region index known value')
 need(len(ids)==len(set(ids)),'duplicate fixture cases');return d

def validate(actual,expected):
 keys(actual,'schema results');need(type(actual['schema'])==int and actual['schema']==1,'result schema')
 need(type(actual['results'])==list,'result list');need(len(actual['results'])==97,'exact result count')
 wanted={c['id']:c['expected'] for c in expected['cases']};seen=set()
 for r in actual['results']:
  keys(r,'id status code site target reads');id=r['id']
  need(id in wanted and id not in seen,'unexpected/duplicate result id '+str(id));seen.add(id)
  e=wanted[id]
  need(type(r['site'])==int,'site integer')
  need(r['code'] is None or type(r['code'])==int,'code integer/null')
  need(r['target'] is None or (type(r['target'])==list and len(r['target'])==5 and all(type(x)==int for x in r['target'])),'target shape')
  for k in e:need(r[k]==e[k],f'{id}: {k}: actual {r[k]!r} != source {e[k]!r}')
 need(seen==set(wanted),'exact case membership')

def source(evidence,elf=None):
 # Packaged raw/ASM is sufficient for checkout reproduction; full ELF is optional.
 for name,(offset,length,pin,asmPin) in PINS.items():
  b=(evidence/(name+'.bin')).read_bytes()
  need(len(b)==length and sha(b)==pin,name+' packaged raw pin')
  asm=(evidence/(name+'.asm')).read_bytes();need(sha(asm)==asmPin,name+' ASM pin')
  recovered=bytearray();nextva=int(name,16)
  for line in asm.decode().splitlines():
   m=re.match(r'^\s*([0-9a-f]+):\s*((?:[0-9a-f]{2} )*[0-9a-f]{2})\s+\S',line)
   if m:
    need(int(m[1],16)==nextva,name+' contiguous ASM');bb=bytes.fromhex(m[2]);recovered+=bb;nextva+=len(bb)
  need(bytes(recovered)==b,name+' ASM bytes match packaged raw')
 if elf is not None:
  need(elf.stat().st_size==26589960,'ELF size')
  data=elf.read_bytes()
  need(sha(data)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','ELF hash')
  # ELF64 little-endian PT_LOAD mapping, independently checked against pinned offsets.
  import struct
  need(data[:6]==b'\x7fELF\x02\x01','ELF64 little-endian')
  phoff=struct.unpack_from('<Q',data,32)[0];entsize,count=struct.unpack_from('<HH',data,54)
  for name,(offset,length,pin,_) in PINS.items():
   va=int(name,16);matches=[]
   for i in range(count):
    kind,flags,fo,sv,_,fs,_,_=struct.unpack_from('<IIQQQQQQ',data,phoff+i*entsize)
    if kind==1 and sv<=va and va+length<=sv+fs:matches.append(fo+va-sv)
   need(matches==[offset],name+' ELF virtual-to-file mapping')
   need(data[offset:offset+length]==(evidence/(name+'.bin')).read_bytes(),name+' packaged bytes match original ELF')
 return 'packaged raw+ASM and full ELF verified' if elf is not None else 'packaged raw+ASM verified; full ELF not requested'

def negatives(d):
 actual={'schema':1,'results':[{'id':c['id'],**copy.deepcopy(c['expected'])} for c in d['cases']]}
 validate(actual,d)
 tests=[]
 def mutation(label,fn):
  a=copy.deepcopy(actual);fn(a)
  try:validate(a,d)
  except (ValueError,KeyError,TypeError):tests.append(label);return
  raise ValueError('tamper accepted: '+label)
 def edit(a,id,key,v):next(r for r in a['results'] if r['id']==id)[key]=v
 mutation('missing-case',lambda a:a['results'].pop())
 mutation('duplicate-case',lambda a:a['results'].__setitem__(-1,a['results'][0]))
 mutation('unknown-case',lambda a:a['results'][0].__setitem__('id','invented'))
 mutation('extra-field',lambda a:a['results'][0].__setitem__('pass',True))
 mutation('missing-field',lambda a:a['results'][0].pop('site'))
 mutation('extra-root-field',lambda a:a.__setitem__('allPassed',True))
 mutation('wrong-source-code',lambda a:edit(a,'samecell-five-retained','code',0))
 mutation('samecell-four-retained',lambda a:edit(a,'samecell-four-cleared','code',4))
 mutation('commit-normalizer-boundary',lambda a:edit(a,'fixed32768-x','target',[0,2,3,32768,0]))
 mutation('unknown-is-source255',lambda a:edit(a,'unknown-NegativeX','code',255))
 mutation('wrong-shape-equality',lambda a:edit(a,'shape2-16-16','code',0))
 mutation('eager-second-overlay',lambda a:edit(a,'samecell-five-retained','reads',['static:0:67','1570:0:50','1170:0:50']))
 mutation('reversed-overlay-order',lambda a:edit(a,'both-clear','reads',['static:0:67','1170:0:50','1570:0:50']))
 mutation('wrong-diagonal-region',lambda a:edit(a,'diagonal-pp','reads',['neighbor:0:PositiveX','neighbor:0:PositiveY','static:2:0']))
 mutation('wrong-layout-index',lambda a:edit(a,'asymmetric-layout-indices','reads',['static:0:50','1570:0:67']))
 mutation('source-site-forgery',lambda a:edit(a,'missing-PositiveY','site',0))
 mutation('bool-is-int',lambda a:edit(a,'both-clear','code',False))
 raw=(ROOT/'source-fixtures.json').read_bytes()
 for label,bad in [('fixture-byte-change',raw.replace(b'"schema":1',b'"schema":2',1)),('fixture-appended-field',raw[:-2]+b',"extra":1}\n')]:
  try:fixture(bad)
  except ValueError:tests.append(label)
  else:raise ValueError('fixture tamper accepted')
 try:parse('{"schema":1,"schema":1}')
 except ValueError:tests.append('duplicate-json-key')
 else:raise ValueError('duplicate key accepted')
 return tests

if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--results',type=pathlib.Path);p.add_argument('--evidence',type=pathlib.Path,default=ROOT.parents[1]/'docs'/'gs-movement-probe'/'evidence');p.add_argument('--elf',type=pathlib.Path,help='optional matching full ELF for stronger identity/mapping verification');p.add_argument('--self-test',action='store_true');a=p.parse_args()
 d=fixture((ROOT/'source-fixtures.json').read_bytes());verified=source(a.evidence,a.elf)
 report={'sourcePins':verified,'exactCases':97,'fixtureSha256':FIXTURE_SHA,'candidateResults':'not supplied'}
 if a.self_test:report['tamperNegativesRejected']=negatives(d)
 if a.results:validate(parse(a.results.read_bytes()),d);report['candidateResults']='PASS'
 print(json.dumps(report,indent=2))
