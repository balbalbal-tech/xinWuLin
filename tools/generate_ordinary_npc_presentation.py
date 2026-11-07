#!/usr/bin/env python3
"""NEW build-time presentation policy; does not grant packet identities or spawn permission."""
import argparse,json,pathlib,re
BEGIN='// BEGIN GENERATED ORDINARY NPC PRESENTATION V1'
END='// END GENERATED ORDINARY NPC PRESENTATION V1'
def unique(pairs):
 d={}
 for k,v in pairs:
  if k in d: raise ValueError('duplicate key '+k)
  d[k]=v
 return d
def fields(v,expected):
 if not isinstance(v,dict) or set(v)!=set(expected.split()): raise ValueError('fields')
def integer(v,lo,hi):
 if type(v)!=int or not lo<=v<=hi: raise ValueError('integer domain')
def path(v):
 if not isinstance(v,str) or not re.fullmatch(r'res://assets/characters/[A-Za-z0-9_]+\.gltf',v): raise ValueError('model path')
def generate(d):
 fields(d,'schemaVersion policy entries')
 if type(d['schemaVersion'])!=int or d['schemaVersion']!=1 or d['policy']!='new-verified-ordinary-npc-presentation-v1': raise ValueError('schema')
 es=d['entries']
 if not isinstance(es,list) or not 1<=len(es)<=4096: raise ValueError('entries')
 seen=[set() for _ in range(3)]
 for e in es:
  fields(e,'asset assetValue prototypeId modelId modelPath showCombatStats fallbackHeading rightProp')
  if not isinstance(e['asset'],str) or not re.fullmatch(r'Creature[A-Za-z0-9_]+',e['asset']):raise ValueError('asset')
  integer(e['assetValue'],2,2147483647);
  if e['assetValue'] in (0,1,8):raise ValueError('reserved asset value')
  integer(e['prototypeId'],1,4294967295);integer(e['modelId'],1,4294967295);path(e['modelPath'])
  if type(e['showCombatStats'])!=bool or type(e['fallbackHeading'])!=int or e['fallbackHeading'] not in [0,90,180,270]:raise ValueError('display')
  for bucket,key in zip(seen,[e['asset'],e['assetValue'],e['prototypeId']]):
   if key in bucket:raise ValueError('duplicate identity')
   bucket.add(key)
  p=e['rightProp']
  if p is not None:
   fields(p,'modelId resourceName modelPath');integer(p['modelId'],1,4294967295);path(p['modelPath'])
   if p['modelPath']!='res://assets/characters/'+p['resourceName']+'.gltf':raise ValueError('prop identity')
 es=sorted(es,key=lambda e:e['assetValue']);q=json.dumps
 enums=sorted([(0,'Male1011'),(1,'Female10212'),(8,'SourceNpc')]+[(e['assetValue'],e['asset']) for e in es])
 out=[BEGIN,'public enum OrdinaryAssetContract { '+', '.join(name+' = '+str(value) for value,name in enums)+' }',
 'public sealed record OrdinaryNpcProp(uint ModelId, string ResourceName, string ModelPath);',
 'public sealed record OrdinaryNpcPresentation(OrdinaryAssetContract Asset, uint PrototypeId, uint ModelId, string ModelPath, bool ShowCombatStats, int FallbackHeading, OrdinaryNpcProp? RightProp);',
 'public static class OrdinaryNpcPresentations','{','    private static readonly IReadOnlyList<OrdinaryNpcPresentation> entries = Array.AsReadOnly(new OrdinaryNpcPresentation[] {']
 for e in es:
  p=e['rightProp'];prop='null' if p is None else f'new OrdinaryNpcProp({p["modelId"]}u, {q(p["resourceName"])}, {q(p["modelPath"])})'
  out.append(f'        new(OrdinaryAssetContract.{e["asset"]}, {e["prototypeId"]}u, {e["modelId"]}u, {q(e["modelPath"])}, {str(e["showCombatStats"]).lower()}, {e["fallbackHeading"]}, {prop}),')
 out+=['    });','    public static IReadOnlyList<OrdinaryNpcPresentation> Entries => entries;',
 '    public static OrdinaryNpcPresentation? Find(uint prototypeId, uint modelId) => entries.FirstOrDefault(x => x.PrototypeId == prototypeId && x.ModelId == modelId);',
 '    public static OrdinaryNpcPresentation? Find(OrdinaryAssetContract asset) => entries.FirstOrDefault(x => x.Asset == asset);',
 '    public static OrdinaryNpcPresentation Require(OrdinaryAssetContract asset) => Find(asset) ?? throw new InvalidDataException("ordinary_npc_asset");',
 '    public static bool IsResourcePath(string? path) => !string.IsNullOrEmpty(path) && entries.Any(x => x.ModelPath == path || x.RightProp?.ModelPath == path);','}',END]
 return '\n'.join(out)
def main():
 ap=argparse.ArgumentParser();ap.add_argument('--root',type=pathlib.Path,default=pathlib.Path(__file__).resolve().parents[1]);ap.add_argument('--check',action='store_true');a=ap.parse_args()
 d=json.loads((a.root/'config/ordinary/npc-presentation.v1.json').read_text(),object_pairs_hook=unique);f=a.root/'client/Networking/OrdinaryObjects/New_OrdinaryRenderProjection.cs';old=f.read_text();s=old[:old.index(BEGIN)]+generate(d)+old[old.index(END)+len(END):]
 if a.check:
  if old!=s:raise SystemExit('stale generated catalog')
 else:f.write_text(s)
if __name__=='__main__':main()
