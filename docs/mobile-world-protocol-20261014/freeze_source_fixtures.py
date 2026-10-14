"""Independent fixture writer, hand-transcribed from pinned C# source reads.
Does not import C# codecs, generated schemas, or codec output. Run before codec tests.
Pinned jian2Code 28a9d045635b830e32b03ef55364de13c1c4f6d8.
"""
from pathlib import Path
import struct,json,hashlib
P=Path(__file__).parent/'fixtures';P.mkdir(exist_ok=True)
def p(fmt,*v):return struct.pack('<'+fmt,*v)
def s(v):b=v.encode();return p('H',len(b))+b
def v3(x=1):return p('fff',x,x+1,x+2)
def varu(v):
 b=bytearray()
 while v>=128:b.append((v&127)|128);v>>=7
 b.append(v);return bytes(b)
def s7(v):b=v.encode();return varu(len(b))+b
HERO=(0xffff<<48)|(11<<32)|0xfedcba98
PLAYER=(0xfedc<<48)|(11<<32)|0x12345678
CREATURE=(0xabcd<<48)|(10<<32)|0x87654321
INSTANCE=(0xcdef<<48)|(321<<32)|0xabcdef01
BITS=[0,1,2,3,4,8,10,11,13,14,15,17,16,20,21,18,19,22,23]
ALL=sum(1<<i for i in BITS)
# inst_item_prop.cs177..471. Branch order is literal source order.
def item(status=0):
 b=p('IIIIIII',1,2,3,4,5,6,status)
 if status&1:b+=p('q',-100)
 if status&2:b+=p('I',101)
 if status&4:b+=p('I',102)
 if status&8:b+=p('B',1)+s('键')+s('值')
 if status&(1<<4):b+=p('IIIIBH',104,105,106,107,1,108)+p('BId',1,109,110.5)+p('BId',1,111,-112.5)+p('BBBI',1,1,2,113)
 if status&(1<<8):b+=p('IQBII BII BI',114,115,1,116,117,1,118,119,1,120)
 if status&(1<<10):b+=p('BIBBBI',1,121,1,122,1,123)
 if status&(1<<11):b+=p('II',124,125)
 if status&(1<<13):b+=p('IIIBIBI',126,127,128,1,129,1,130)
 if status&(1<<14):b+=p('IIBHB',131,132,1,133,134)
 if status&(1<<15):b+=p('I',135)
 if status&(1<<17):b+=p('IIIIIIII',136,137,138,139,140,141,142,143)
 if status&(1<<16):b+=p('IIBI',144,145,1,146)
 if status&(1<<20):b+=p('BIIB',1,147,148,149)
 if status&(1<<21):b+=p('I',150)
 if status&(1<<18):b+=p('BII',1,151,152)+s('灵石')+p('IBd',153,1,154.5)
 if status&(1<<19):b+=p('IIIBd',155,156,157,1,158.5)
 if status&(1<<22):b+=p('IIIBIBII',159,160,161,1,162,1,163,164)
 if status&(1<<23):b+=p('IBIBII',165,1,166,1,167,168)
 return b
# Unit.cs216..241, BuffDataInfo.cs61..71, SpellCooldownInfo.cs22..31.
def buff():return p('IQQIIIBQQ',501,PLAYER,0xfedcba9876543210,502,503,504,1,505,506)+s('buff参数')
def cooldown(k):return p('IQIqfiiff',k,701,702,-703,704.5,-705,-706,707.5,708.5)
def groups(rich):return b''.join(p('H',1 if rich else 0)+(cooldown(600+i) if rich else b'') for i in range(3))
def common(rich):
 b=p('Q',INSTANCE)+v3(10)+v3(20)+p('IIi',31,32,-1)+p('Q',PLAYER if rich else 0)
 if rich:b+=s('master')
 b+=p('Q',CREATURE if rich else 0)
 if rich:b+=s('attach')
 return b
# Unit movement has facePosition; later Player path does not.
def unit(rich):
 b=p('IBBB',101,0,1 if rich else 0,1 if rich else 0)
 if rich:b+=v3(30)+v3(40)+p('fII',1.5,1,2)+v3(50)+v3(60)
 b+=p('B',1 if rich else 0)
 if rich:b+=v3(70)
 b+=p('H',1 if rich else 0)+(buff() if rich else b'')+groups(rich)
 return b
def equipment(status=None,slot=2):return p('H',0) if status is None else p('HI',1,slot)+item(status)
def player_tail(rich,status=None):
 b=s('口号' if rich else '')+s('角色' if rich else '')+p('II',201,202)+s('guild' if rich else '')+p('b',-3)+s('昵称' if rich else '')+p('B',int(rich))
 if rich:b+=v3(80)+p('fII',2.5,2,2)+v3(90)+v3(100)
 b+=equipment(status)
 b+=p('BQ',int(rich),0xfedcba9876543210)
 if rich:b+=p('IBQ',203,1,CREATURE)+s('appearance opaque')
 b+=p('IB',204,int(rich))
 if rich:b+=s('称号')
 return b
# inst_quest_prop.cs39..80 and QuestStorage.cs114..185.
def quest(status):
 b=p('IIIqq',901,902,status,-903,904)+p('Bqq',1,905,-906)+p('BBq',1,7,-907)+p('B',1)+s('qk')+s('qv')
 if status&0x10000:
  if status&0x20000:b+=p('BI',1,1001)+varu(1)+p('I',1002)+p('Q',1003)+varu(1)+p('I',1004)+varu(1)+p('BII',1,1005,1006)
  if status&0x40000:b+=p('HBQBf',1,2,1007,1,0.5)+p('HIIIIBBf',1,1008,1009,1010,1011,1,1,0.25)
  if status&0x80000:b+=p('10I',*range(1012,1022))
  if status&0x100000:b+=p('I',1022)
  if status&0x200000:b+=p('II',1023,1024)
 return b
def hero_tail(rich,quest_status=None):
 b=p('5I',12,13,14,15,16)
 for i in range(7):b+=equipment((ALL if i==1 else 0) if rich else None,i)
 b+=p('H',0 if quest_status is None else 1)+(quest(quest_status) if quest_status is not None else b'')
 b+=p('H',int(rich))+(p('Ib',999,-1) if rich else b'')
 b+=p('H',int(rich))+(p('I',1101) if rich else b'')
 b+=p('H',int(rich))+(buff() if rich else b'')+groups(rich)
 b+=p('H',int(rich))
 if rich:b+=p('Iqfq7fi',1201,-1202,1.5,-1203,2.5,3.5,4.5,5.5,6.5,7.5,8.5,-1204)
 b+=p('H',int(rich))+(p('III',1301,1302,1303) if rich else b'')+p('B',int(rich))
 return b
def create(kind,rich=False,status=None,quest_status=None):
 guid={'Creature':CREATURE,'Player':PLAYER,'Hero':HERO}[kind];n32,n64=(25,24) if kind=='Creature' else (38,80)
 a=[0]*n32;a[0]=-1;a[4]=17;a[9]=0x3fc00000
 d=[0]*n64;d[0]=-(1<<63);d[3]=1234567890123;d[4]=2345678901234
 b=p('Q',guid)+p(str(n32)+'i',*a)+p(str(n64)+'q',*d)+common(rich)+unit(rich)
 if kind=='Creature':b+=p('I',301)+s('怪物' if rich else '')
 else:b+=player_tail(rich,status)
 if kind=='Hero':b+=hero_tail(rich,quest_status)
 return b
fixtures=[]
def save(name,opcode,payload,kind=None,**extra):
 (P/(name+'.bin')).write_bytes(payload)
 fixtures.append(dict(name=name,file=name+'.bin',opcode=opcode,bytes=len(payload),sha256=hashlib.sha256(payload).hexdigest(),kind=kind,session_hero_guid=f'{HERO:016x}',**extra))
for kind in ['Creature','Player','Hero']:
 save(kind.lower()+'_minimal',82,create(kind),kind)
 save(kind.lower()+'_rich',82,create(kind,True,ALL if kind!='Creature' else None,0x3f0000 if kind=='Hero' else None),kind)
for bit in BITS:save(f'item_bit_{bit}',82,create('Player',status=1<<bit),'Player',item_bit=bit)
for bit in [17,18,19,20,21]:
 save(f'quest_bit_{bit}_parent',82,create('Hero',quest_status=(1<<16)|(1<<bit)),'Hero',quest_bit=bit,parent=True)
 save(f'quest_bit_{bit}_no_parent',82,create('Hero',quest_status=1<<bit),'Hero',quest_bit=bit,parent=False)
save('enter_map',42,p('QQ',HERO,INSTANCE)+v3(1)+v3(4))
save('leave_map',43,p('QQ',HERO,INSTANCE))
save('load_map',44,p('QQffff',HERO,INSTANCE,1,2,3,4))
save('load_map_finish',45,b'')
save('remove_object',83,p('Q',CREATURE))
save('character_login',33,p('I',0xfedcba98))
save('character_login_success',34,p('i',0))
# BinaryHelper strings cross 127-byte length; outer previews have no count.
preview=p('I',0xfedcba98)+s7('n'*130)+p('IIBBqIIqq',501,502,3,4,-505,506,507,-508,509)+s7('外观')+p('I',510)
save('character_list',32,preview+preview)
save('hello',1,p('i',1));save('hello_response',2,p('i',0))
save('mmorpg_login',22,s('device')+s('os')+s('gpu')+s('ver')+s('platform')+p('IiII',1,-2,3,4)+p('H',3)+b'\x00\xff\x80'+s('synthetic-session')+p('B',1))
save('mmorpg_login_response',23,p('Ii',123,0)+s('')+p('H',3)+b'\x00\xff\x80')
save('character_create',27,s('synthetic-role')+p('I',502))
save('character_create_success',28,p('iII',0,123,456))
save('character_create_success_no_area',28,p('iI',0,123))
save('character_list_request',31,b'');save('character_logout',35,b'');save('character_queue',37,p('I',31))
manifest={'origin':'hand-transcribed pinned source reads, independent of C# codec/generated contract','ref':'28a9d045635b830e32b03ef55364de13c1c4f6d8','ids':{'hero':f'{HERO:016x}','player':f'{PLAYER:016x}','creature':f'{CREATURE:016x}','instance':f'{INSTANCE:016x}'},'fixtures':fixtures}
(P/'manifest.json').write_text(json.dumps(manifest,indent=2)+'\n')
print('Frozen',len(fixtures),'independent source fixtures.')
print([(x['name'],x['bytes']) for x in fixtures[:6]])
