"""Original-source join failure models; does not execute the C# compiler."""
from pathlib import Path
import json,unittest
fixtures=json.loads(Path(__file__).with_name('source-mismatch-fixtures.json').read_text())['maps']
def fail(m):
 joined={s['matchingDatIndices'][-1] for s in m['sorts'] if s['matchingDatIndices']}
 dat=[r for r in m['records'] if r['index'] not in joined]
 ini=[s for s in m['sorts'] if not s['matchingDatIndices'] or s['matchingDatIndices'][-1]>=m['iniCount']]
 if not dat and not ini:return None
 code='source_world_'+('unjoined_dat_record_unsupported' if dat else 'unresolved_sort_join')
 rows=[dict(kind='unjoined_dat',datRecordIndex=r['index'],sourceName=r['displayName'][:64],recordSha256=r['recordSha256']) for r in sorted(dat,key=lambda x:x['index'])]
 rows += [dict(kind='unresolved_ini',iniSortIndex=s['index'],sourceName=s['name'][:64],sourceFileSha256=m['iniSha256']) for s in sorted(ini,key=lambda x:x['index'])]
 raise ValueError(code+':'+json.dumps(dict(mapId=m['mapId'],iniCount=m['iniCount'],datCount=len(m['records']),rows=rows[:32],omittedRows=max(0,len(rows)-32)),ensure_ascii=True))
class Cases(unittest.TestCase):
 def test_original_four_maps_still_fail(self):
  expected={106:('unjoined_dat_record_unsupported',['白雕']),207:('unjoined_dat_record_unsupported',['鲁智深']),328:('unresolved_sort_join',['小红刀鬼','小红叉鬼']),600:('unresolved_sort_join',['异族武士','异族箭手','外族术士'])}
  for m in fixtures:
   code,names=expected[m['mapId']]
   with self.assertRaises(ValueError) as caught:fail(m)
   prefix,body=str(caught.exception).split(':',1);self.assertEqual(prefix,'source_world_'+code)
   d=json.loads(body);self.assertEqual(d['mapId'],m['mapId']);self.assertEqual([r['sourceName'] for r in d['rows']],names)
   self.assertTrue(all(len(r.get('recordSha256',r.get('sourceFileSha256')))==64 for r in d['rows']))
 def test_stable_and_bounded(self):
  m=dict(mapId=999,iniSha256='a'*64,iniCount=0,sorts=[],records=[dict(index=i,displayName='x'*100,recordSha256='b'*64) for i in reversed(range(50))])
  with self.assertRaises(ValueError) as caught:fail(m)
  body=json.loads(str(caught.exception).split(':',1)[1]);self.assertEqual(body['omittedRows'],18);self.assertEqual(body['rows'][0]['datRecordIndex'],0)
  self.assertTrue(all(len(r['sourceName'])==64 for r in body['rows']))
if __name__=='__main__':unittest.main()
