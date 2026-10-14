from pathlib import Path
import hashlib,json,struct,re
R=Path(__file__).resolve().parent;E=Path('/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf');b=E.read_bytes();sha=lambda x:hashlib.sha256(x).hexdigest();assert sha(b)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf'
p=struct.unpack_from('<Q',b,32)[0];sz,n=struct.unpack_from('<HH',b,54);loads=[]
for i in range(n):
 k,f,o,v,pa,fs,ms,al=struct.unpack_from('<IIQQQQQQ',b,p+i*sz)
 if k==1:loads.append((o,v,fs))
def raw(a,z):
 o,v,n=next(x for x in loads if x[1]<=a and z<=x[1]+x[2]);return b[o+a-v:o+z-v]
entries=json.loads((R/'GS_FUNCTIONS.json').read_text());calls={}
for x in entries:
 a,z=int(x['start'],16),int(x['endExclusive'],16);d=raw(a,z);assert sha(d)==x['sha256']
 asm=(R/'gs'/f'{a:x}.asm').read_text();rows=[m for l in asm.splitlines() if (m:=re.match(r'\s*([0-9a-f]+):\s*((?:[0-9a-f]{2}\s+)+)\s*(.*)',l))];assert len(rows)==x['instructions'];cur=a;out=b'';calls[a]={}
 for m in rows:
  addr=int(m[1],16);v=bytes.fromhex(m[2]);assert addr==cur;cur+=len(v);out+=v
  if v[:1]==b'\xe8':calls[a][addr]=addr+5+int.from_bytes(v[1:5],'little',signed=True)
 assert cur==z and out==d
assert calls[0x6ce6a4][0x6ce986]==0x64a1ae
assert calls[0x64844a][0x64857e]==calls[0x64844a][0x64860c]==0x6d1478
assert calls[0x6648f8][0x664bbc]==0x6495a0 and calls[0x6648f8][0x664bdc]==0x60ce14 and calls[0x6648f8][0x664c20]==0x52f964
assert calls[0x5ffd94][0x600457]==0x6dd0de and calls[0x5ffd94][0x600537]==0x6dd502
for a in [0x5ffd94,0x6dd0de,0x6dd502,0x6d0e58,0x6dd9c4]:assert 0x6495a0 not in calls[a].values()
for x in json.loads((R/'MOBILE_IDENTITIES.json').read_text())['files']:
 d=(R/'mobile'/x['path']).read_bytes();assert sha(d)==x['sha256'];assert hashlib.sha1(b'blob '+str(len(d)).encode()+b'\0'+d).hexdigest()==x['blob']
for p in (R/'receipts').glob('*.json'):
 x=json.loads(p.read_text())['structuredContent'];d=x['content'].encode();assert hashlib.sha1(b'blob '+str(len(d)).encode()+b'\0'+d).hexdigest()==x['sha'];folder='mobile' if '/jian2Code/' in x['display_url'] else 'host';assert d==(R/folder/x['display_title']).read_bytes()
app=(R/'mobile/AppGame.cs').read_text();handler=(R/'mobile/GameSessionHandler.cs').read_text()
assert 'locatableController.m_locatable.ReadFromCreatePacket(recvPacket);' in app
assert 'handlers_[82] = HandleCreateObject;' in handler and 'handlers_[83] = HandleRemoveObject;' in handler
assert 'public void CheckPlayerVisiable()\n\t{\n\t}' in app
host=(R/'host/BusinessServer.MobileBootstrap.cs').read_text();client=(R/'host/MobileBootstrapClient.cs').read_text()
for s in ['sample.SourceNpcId!=_mobileOptions!.Projection.CreatureSpawnId','scope.CreatureKnown','RetireMobileBootstrapObject']:assert s in host
for s in ['mobile_dynamic_player_membership_unsupported','mobile_duplicate_create','_objects.Count >= 2']:assert s in client
print('PASS_STATIC',len(entries),'complete FDEs',sum(x['bytes'] for x in entries),'bytes; mobile and official main identities; targeted call/consumer/profile assertions')
