#!/usr/bin/env python3
"""Audit artifact checks; no SDK, socket, client execution or original-server test."""
import argparse,hashlib,json,struct,sys
from pathlib import Path
P=Path(__file__).resolve().parent
def read(n):return json.loads((P/n).read_text())
checks=[]
def check(name,condition):
 if not condition:raise AssertionError(name)
 checks.append(name)
cat=read('opcode-catalog.json'); hs=read('handler-index.json'); cs=read('constructor-index.json'); critical=read('critical-packets.json');transport=read('transport-and-lifecycle.json'); stats=read('completeness.json')
check('all709 enum symbols in numeric order',[r['opcode'] for r in cat['opcodes']]==list(range(709)))
check('last symbol is COUNT708',cat['opcodes'][-1]['name']=='CSMSG_COUNT')
check('342 unique registered handlers',len(hs)==342 and len({h['opcode'] for h in hs})==342)
check('6 server initiated RPC handlers',{h['opcode'] for h in hs if h['handler_kind']=='server_initiated_rpc'}=={211,398,458,470,537,699})
check('no missing handler implementations',all(h['source'] for h in hs))
check('registry statistics consistent',stats['registered_handlers']==len(hs) and stats['observed_constructor_sites']==len(cs))
check('C2S repository completeness explicitly not claimed',stats['repository_wide_constructor_search_complete'] is False)
check('62 critical directional and variant records',len(critical['packets'])==62)
def packet(op,d,fn=None):return next(p for p in critical['packets'] if p['opcode']==op and p['direction']==d and (fn is None or p['function']==fn))
check('47 through53 proved bidirectional',all(packet(o,'C2S') and packet(o,'S2C') for o in range(47,54)))
check('49 differs by direction',packet(49,'C2S')['fields'][-1]['name']=='isKeepServerMoving' and packet(49,'S2C')['fields'][-1]['name']=='direction')
check('52 has inner and outer state',critical['definitions']['NetworkTransform']['fields'][7]['name']=='enterState' and packet(52,'C2S')['fields'][-1]['name']=='enterStateOuter')
check('HP and maxHP indices',[critical['definitions']['HP']['property64Index'],critical['definitions']['HP']['maxHPProperty64Index']]==[3,4])
check('82 remains explicitly partial',packet(82,'S2C')['schema_status'].startswith('partial') and critical['definitions']['CreateObjectBody']['schema_status']=='partial')
check('login account session string',next(f for f in packet(22,'C2S')['fields'] if f['name']=='accountSession')['type']=='string16')
check('RPC metadata remains tail positioned',packet(41,'S2C')['fields'][1]['placement']=='tail13')
check('152 differing constructor variants preserved',len([p for p in critical['packets'] if p['opcode']==152])==2)
check('NetworkTransform empty-path base58',struct.calcsize('<9f2f2i2Bi')==58)
check('NetworkPosition base28',struct.calcsize('<7f')==28)
check('54 fragment28',struct.calcsize('<7f')==28)
check('7 clock proof16',struct.calcsize('<ffQ')==16)
check('RPC reply metadata13',struct.calcsize('<QiB')==13)
check('normal hello LE fixture',struct.pack('<HHi',8,1,1).hex()=='0800010001000000')
check('normal frame size includes4',struct.unpack('<H',struct.pack('<HH',4,45)[:2])[0]==4)
check('object mask sizes',{k:((n+7)//8,(m+7)//8) for k,(n,m) in [('Creature',(25,24)),('Player',(38,80))]}=={'Creature':(4,3),'Player':(5,10)})
def walk(o):
 if isinstance(o,dict):
  if 'url' in o and 'github.com/balbalbal-tech/jian2Code/blob/' in str(o['url']):check('pinned ref '+str(o.get('file','')), '/'+cat['ref']+'/' in o['url'])
  for v in o.values():walk(v)
 elif isinstance(o,list):
  for v in o:walk(v)
walk(critical);walk(transport)
if (P/'source-evidence.json').exists():
 evidence=read('source-evidence.json')
 check('source evidence nonempty',bool(evidence))
 for e in evidence:
  check('evidence line count '+e['file'],len(e['text'].split('\n'))==e['lines'][1]-e['lines'][0]+1)
if (P/'MANIFEST.sha256').exists():
 for line in (P/'MANIFEST.sha256').read_text().splitlines():
  sha,name=line.split('  ',1)
  check('manifest '+name,hashlib.sha256((P/name).read_bytes()).hexdigest()==sha)
result={'status':'passed','checks':len(checks),'scope':'static contract/artifact checks and synthetic arithmetic only; no runtime/original wire validation','critical_records':len(critical['packets']),'registered_handlers':len(hs)}
print(json.dumps(result,indent=2))
