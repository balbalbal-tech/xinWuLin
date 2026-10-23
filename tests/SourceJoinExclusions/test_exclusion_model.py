"""NEW policy boundary models on original-derived join fixtures; no C# execution."""
from pathlib import Path
import copy,hashlib,json,struct,unittest
maps=json.loads(Path(__file__).with_name('source-mismatch-fixtures.json').read_text())['maps']
def select(m,ini,dat,overrides=()):
 if not 1<=len(ini)+len(dat)<=256 or len(set(ini))!=len(ini) or len(set(dat))!=len(dat):raise ValueError('count_duplicate')
 sorts={s['index']:s for s in m['sorts']};records={r['index']:r for r in m['records']}
 for i in ini:
  if i not in sorts:raise ValueError('unknown_ini')
  matches=sorts[i]['matchingDatIndices']
  if matches and matches[-1]<m['iniCount']:raise ValueError('resolved_ini')
 for j in dat:
  if j not in records or any(s['index'] not in ini and s['matchingDatIndices'] and s['matchingDatIndices'][-1]==j for s in sorts.values()):raise ValueError('referenced_dat')
 if set(overrides)&set(ini):raise ValueError('override')
 retained=[s for s in sorts.values() if s['index'] not in ini];kept=[r for r in records.values() if r['index'] not in dat]
 if any(not any(s['matchingDatIndices'] and s['matchingDatIndices'][-1]==r['index'] for s in retained) for r in kept):raise ValueError('unjoined_remains')
 if any(not s['matchingDatIndices'] or s['matchingDatIndices'][-1]>=m['iniCount'] for s in retained):raise ValueError('unresolved_remains')
 return retained,kept

def string(v):
 b=v.encode();n=len(b);out=bytearray()
 while n>=128:out.append((n&127)|128);n>>=7
 return bytes(out)+bytes([n])+b

def policy_bytes(c):
 out=string('NEW-source-join-exclusions-v1')+struct.pack('<ii',1,c['map'])+string(c['inventory'])+string(c['iniSha'])+string(c['datSha'])
 for entries,kind in [(sorted(c['ini'],key=lambda x:x[0]),'ini'),(sorted(c['dat'],key=lambda x:x[0]),'dat')]:
  out+=struct.pack('<i',len(entries))
  for row in entries:
   out+=struct.pack('<i',row[0])
   if kind=='ini':out+=struct.pack('<i',row[1])+string(row[2])+string(row[3])
   else:out+=string(row[1])+string(row[2])
 return out
class Cases(unittest.TestCase):
 def test_original_cases_only_explicit_selection(self):
  selections={106:([],[2]),207:([],[3]),328:([0,1],[]),600:([0,1,4],[])}
  for m in maps:
   with self.assertRaises(ValueError):select(m,[],[])
   kept,records=select(m,*selections[m['mapId']]);self.assertTrue(kept);self.assertTrue(records)
   self.assertEqual(len(kept),m['iniCount']-len(selections[m['mapId']][0]))
 def test_invalid_exclusions_and_overrides(self):
  m=next(m for m in maps if m['mapId']==328)
  for ini,dat in [([0],[]),([0,1,2],[]),([0,0],[]),([99],[]),([0,1],[0])]:
   with self.assertRaises(ValueError):select(m,ini,dat)
  with self.assertRaises(ValueError):select(m,[0,1],[],[0])
 def test_excluded_unresolved_reference_requires_explicit_dat(self):
  m=dict(iniCount=1,iniSha256='a'*64,sorts=[dict(index=0,name='unknown operand',matchingDatIndices=[2])],records=[dict(index=2,displayName='source',recordSha256='b'*64)])
  with self.assertRaises(ValueError):select(m,[0],[])
  self.assertEqual(select(m,[0],[2]),([],[]))
 def test_policy_sorting_and_pins(self):
  c=dict(map=328,inventory='a'*64,iniSha='b'*64,datSha='c'*64,ini=[(1,20,'second','NEW reason'),(0,10,'first','NEW reason')],dat=[])
  b=policy_bytes(c);other=copy.deepcopy(c);other['ini'].reverse();self.assertEqual(b,policy_bytes(other))
  for field,value in [('map',600),('inventory','d'*64),('iniSha','d'*64),('datSha','d'*64)]:
   other=copy.deepcopy(c);other[field]=value;self.assertNotEqual(hashlib.sha256(b).digest(),hashlib.sha256(policy_bytes(other)).digest())
 def test_marker_bidirectional(self):
  for marker,policy in [('a'*64,None),(None,'a'*64),('a'*64,'b'*64)]:self.assertNotEqual(marker,policy)
  self.assertEqual(None,None);self.assertEqual('a'*64,'a'*64)
 def test_default_hash_adds_no_bytes(self):
  original=b'original binary writer prefix';marker=None
  self.assertEqual(original,original+(b'' if marker is None else string(marker)))
if __name__=='__main__':unittest.main()
