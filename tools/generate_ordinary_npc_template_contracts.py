#!/usr/bin/env python3
"""Generate trusted finite template contracts from pinned reconstructed JSON projections.
The registry is NEW deployment policy; it does not grant AI, loot, or lifecycle.
"""
import argparse,hashlib,json,math,pathlib,re
BEGIN='// BEGIN GENERATED ORDINARY TEMPLATE CONTRACTS V1'
END='// END GENERATED ORDINARY TEMPLATE CONTRACTS V1'
def unique(pairs):
 d={}
 for k,v in pairs:
  if k in d:raise ValueError('duplicate JSON key')
  d[k]=v
 return d
def fields(d,keys):
 if not isinstance(d,dict) or set(d)!=set(keys.split()):raise ValueError('unknown or missing fields')
def integer(v,lo,hi):
 if type(v)!=int or not lo<=v<=hi:raise ValueError('integer domain')
def digest(v):
 if not isinstance(v,str) or not re.fullmatch('[0-9a-f]{64}',v):raise ValueError('digest')
KEYS='schema sourceSha256 displaySha256 spawnId prototypeId modelId name x y z sourceHeadingDegrees sourceSpawnLevel sourceTemplateLevel race camp element leftWeapon rightWeapon templateWalkSpeed templateRunSpeed templateWalkTurn templateRunTurn'.split()
def validate_template(t,e):
 fields(t,' '.join(KEYS))
 if t['schema']!='new-canonical-creature-template-v1':raise ValueError('template schema')
 for k in ['sourceSha256','displaySha256']:digest(t[k])
 for k in ['spawnId','prototypeId','modelId']:integer(t[k],1,4294967295)
 if t['spawnId']!=e['spawnId'] or t['prototypeId']!=e['prototypeId']:raise ValueError('route identity')
 if not isinstance(t['name'],str) or not 1<=len(t['name'])<=32 or any(ord(c)<32 or ord(c)==127 for c in t['name']):raise ValueError('name')
 for k in ['sourceSpawnLevel','sourceTemplateLevel','race','camp','element','leftWeapon','rightWeapon']:integer(t[k],0,2147483647)
 for k in ['x','y','z','sourceHeadingDegrees','templateWalkSpeed','templateRunSpeed','templateWalkTurn','templateRunTurn']:
  if type(t[k]) not in [float,int] or not math.isfinite(t[k]) or abs(t[k])>1000000:raise ValueError('finite float domain')
 if t['y']!=0 or t['sourceHeadingDegrees'] not in [0,90,180,270]:raise ValueError('horizontal heading')
 if any(t[k]<0 for k in ['templateWalkSpeed','templateRunSpeed','templateWalkTurn','templateRunTurn']):raise ValueError('negative speed')
def generate(d,resources):
 fields(d,'schemaVersion policy entries')
 if type(d['schemaVersion'])!=int or d['schemaVersion']!=1 or d['policy']!='new-finite-ordinary-template-contracts-v1':raise ValueError('schema')
 es=d['entries'];symbols={'Template','SecondTemplate','Map8Template','LearningTemplate','CombatTemplate'}
 if not isinstance(es,list) or len(es)!=5:raise ValueError('finite five template entries')
 seen=[set() for _ in range(4)];defaults=set();data=[]
 for e in es:
  fields(e,'symbol mapId spawnId prototypeId fileName sha256 mapDefault');integer(e['mapId'],1,65535);integer(e['spawnId'],1,4294967295);integer(e['prototypeId'],1,4294967295);digest(e['sha256'])
  if e['symbol'] not in symbols or e['mapId'] not in [8,25] or type(e['mapDefault'])!=bool:raise ValueError('registry domain')
  if e['fileName']!=f'canonical-creature{e["prototypeId"]}-v1.json':raise ValueError('safe resource identity')
  for bucket,key in zip(seen,[e['symbol'],(e['mapId'],e['spawnId']),e['prototypeId'],e['fileName']]):
   if key in bucket:raise ValueError('duplicate template identity')
   bucket.add(key)
  if e['mapDefault']:
   if e['mapId'] in defaults:raise ValueError('duplicate map default')
   defaults.add(e['mapId'])
  raw=(resources/e['fileName']).read_bytes()
  if len(raw)>8192:raise ValueError('template budget')
  # Exact same narrow LF portability rule as the runtime loader.
  raw=raw.replace(b'\r\n',b'\n')
  if hashlib.sha256(raw).hexdigest()!=e['sha256']:raise ValueError('template SHA')
  t=json.loads(raw.decode('utf-8'),object_pairs_hook=unique);validate_template(t,e);data.append((e,t))
 if seen[0]!=symbols or defaults!={8,25}:raise ValueError('required aliases/defaults')
 out=[BEGIN]
 for e,t in sorted(data,key=lambda p:p[0]['symbol']):
  out += [f'    internal const string {e["symbol"]}File = {json.dumps(e["fileName"])};',f'    internal const string {e["symbol"]}Sha256 = {json.dumps(e["sha256"])};']
 out+=['    internal sealed record TemplateContract(uint MapId, uint SpawnId, bool IsMapDefault, string FileName, string Sha256, Template Template);','    internal static readonly System.Collections.Generic.IReadOnlyList<TemplateContract> TemplateContracts = System.Array.AsReadOnly(new TemplateContract[] {']
 for e,t in sorted(data,key=lambda p:p[0]['prototypeId']):
  args=[]
  for k in KEYS:
   v=t[k]
   if isinstance(v,str):args.append(json.dumps(v,ensure_ascii=True))
   elif k in ['spawnId','prototypeId','modelId']:args.append(str(v)+'u')
   elif k in ['x','y','z','sourceHeadingDegrees','templateWalkSpeed','templateRunSpeed','templateWalkTurn','templateRunTurn']:args.append(repr(float(v))+'f')
   else:args.append(str(v))
  out.append(f'        new({e["mapId"]}u, {e["spawnId"]}u, {str(e["mapDefault"]).lower()}, {e["symbol"]}File, {e["symbol"]}Sha256, new Template('+', '.join(args)+')),')
 out+=['    });',END];return '\n'.join(out)
def main():
 a=argparse.ArgumentParser();a.add_argument('--root',type=pathlib.Path,default=pathlib.Path(__file__).resolve().parents[1]);a.add_argument('--resources-root',type=pathlib.Path);a.add_argument('--check',action='store_true');a=a.parse_args()
 resources=a.resources_root or a.root/'server-business/Online/Adventure/Resources'
 d=json.loads((a.root/'config/ordinary/npc-template-contracts.v1.json').read_text(),object_pairs_hook=unique);f=a.root/'server-business/Online/New_CanonicalCreatureState.cs';old=f.read_text();new=old[:old.index(BEGIN)]+generate(d,resources)+old[old.index(END)+len(END):]
 if a.check:
  if old!=new:raise SystemExit('stale template contracts')
 else:f.write_text(new)
if __name__=='__main__':main()
