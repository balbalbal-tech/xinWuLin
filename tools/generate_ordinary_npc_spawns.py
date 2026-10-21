#!/usr/bin/env python3
"""NEW deployment catalogue. Original identities/positions copied from formal256.
Existing policy collection membership remains authority; this does not enable AI or grants.
"""
import argparse,json,pathlib,math,re
from generate_ordinary_npc_presentation import unique,fields,integer
BEGIN='// BEGIN GENERATED ORDINARY SPAWNS V1';END='// END GENERATED ORDINARY SPAWNS V1'
def generate(d):
 fields(d,'schemaVersion policy entries')
 if type(d['schemaVersion'])!=int or d['schemaVersion']!=1 or d['policy']!='new-existing-ordinary-spawn-catalog-v1':raise ValueError('schema')
 if not isinstance(d['entries'],list) or not 1<=len(d['entries'])<=4096:raise ValueError('entries')
 seen=set();out=[BEGIN,'    private static MobileOrdinaryDefinition Spawn(uint id) => id switch','    {']
 for e in sorted(d['entries'],key=lambda v:v['spawnId']):
  fields(e,'mapId spawnId prototypeId modelId name x y z heading leftWeapon rightWeapon')
  for k in ['mapId','spawnId','prototypeId','modelId']:integer(e[k],1,4294967295)
  if e['mapId'] not in [8,25] or e['spawnId'] in seen:raise ValueError('map/duplicate')
  seen.add(e['spawnId'])
  if not isinstance(e['name'],str) or not 1<=len(e['name'])<=32 or any(ord(c)<32 or ord(c)==127 for c in e['name']):raise ValueError('name')
  for k in ['x','y','z','heading']:
   if type(e[k]) not in [int,float] or not math.isfinite(e[k]) or abs(e[k])>1000000:raise ValueError('coordinate')
  if e['y']!=0 or e['heading'] not in [0,90,180,270]:raise ValueError('horizontal/heading')
  integer(e['leftWeapon'],0,2147483647);integer(e['rightWeapon'],0,2147483647)
  args=[str(e[k])+'u' for k in ['mapId','spawnId','prototypeId','modelId']]+[json.dumps(e['name'],ensure_ascii=False)]+[repr(float(e[k]))+'f' for k in ['x','y','z','heading']]+[str(e[k]) for k in ['leftWeapon','rightWeapon']]
  out.append('        '+str(e['spawnId'])+'u => new('+', '.join(args)+'),')
 out+=['        _ => throw new System.IO.InvalidDataException("ordinary_spawn_not_configured")','    };',END]
 return '\n'.join(out)
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--root',type=pathlib.Path,default=pathlib.Path(__file__).resolve().parents[1]);ap.add_argument('--check',action='store_true');a=ap.parse_args();d=json.loads((a.root/'config/ordinary/npc-spawns.v1.json').read_text(),object_pairs_hook=unique);f=a.root/'shared/New_MobileOrdinaryDefinitions.cs';old=f.read_text();generated=generate(d)
 # Membership remains the pre-existing profile authority. Missing/extra IDs are not a grant.
 refs={int(x) for x in re.findall(r'Spawn\((\d+)u\)',old)}
 if refs!={e['spawnId'] for e in d['entries']}:raise ValueError('configured spawn membership differs from admitted profiles')
 s=old[:old.index(BEGIN)]+generated+old[old.index(END)+len(END):]
 if a.check:
  if old!=s:raise SystemExit('stale spawn catalog')
 else:f.write_text(s)
if __name__=='__main__':main()
