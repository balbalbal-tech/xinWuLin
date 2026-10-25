#!/usr/bin/env python3
"""Pure parser/path/receipt negative tests; never Unity or game tests."""
import gzip,json,os,pathlib,tempfile,unittest
from unittest import mock
import closure_audit as a
def fixture_root():
 return pathlib.Path(os.environ.get('MAP_CLOSURE_FIXTURE_ROOT',pathlib.Path(__file__).resolve().parents[2])).resolve()
class Parser(unittest.TestCase):
 def fixture_available(self,path):
  if path.is_file():return
  if os.environ.get('MAP_CLOSURE_FIXTURE_ROOT'):self.fail('explicit fixture root missing required file: '+str(path))
  self.skipTest('optional original fixture unavailable; set MAP_CLOSURE_FIXTURE_ROOT to the verified workspace')
 def test_good(self):
  self.assertEqual(a.docs(b'%YAML 1.1\n--- !u!213 &1\nSprite:\n  m_Name: test\n')[1],(213,{'m_Name':'test'}))
 def test_duplicate_document(self):
  with self.assertRaises(ValueError):a.docs(b'--- !u!213 &1\nSprite: {}\n--- !u!213 &1\nSprite: {}\n')
 def test_duplicate_key(self):
  with self.assertRaises(ValueError):a.docs(b'--- !u!213 &1\nSprite:\n  texture: 1\n  texture: 2\n')
 def test_alias(self):
  with self.assertRaises(ValueError):a.docs(b'--- !u!213 &1\nSprite:\n  x: &a 1\n  y: *a\n')
 def test_tag(self):
  with self.assertRaises(ValueError):a.docs(b'--- !u!213 &1\nSprite:\n  x: !custom value\n')
 def test_path(self):
  for x in ['/absolute','../parent','a/../parent','a\\b']:
   with self.assertRaises(ValueError):a.relative('/tmp',x)
 def test_budget(self):
  with tempfile.TemporaryDirectory() as td:
   p=pathlib.Path(td)/'data';p.write_bytes(b'12345')
   with self.assertRaises(ValueError):a.read(p,4)
 def test_receipt_body_tamper(self):
  raw=b'actual source bytes';r={'bytes':len(raw),'sha256':a.sha(raw),'gitBlob':a.blob(raw)}
  self.assertTrue(a.verify_receipt(raw,r));self.assertFalse(a.verify_receipt(raw+b' ',r))
 def test_receipt_hash_tamper(self):
  raw=b'actual source bytes';r={'bytes':len(raw),'sha256':'0'*64,'gitBlob':a.blob(raw)}
  self.assertFalse(a.verify_receipt(raw,r))
 def test_graph_clip_mismatch(self):
  with self.assertRaises(AssertionError):a.graph_equal('actual-source-clip','different-export-clip','clip edge')
 def test_graph_frame_mismatch(self):
  with self.assertRaises(AssertionError):a.graph_equal([{'time':0,'sprite':'a'}],[{'time':0,'sprite':'b'}],'frame edge')
 def test_graph_tile_array_reordering(self):
  with self.assertRaises(AssertionError):a.graph_equal(['a','b'],['b','a'],'ordered tile array')
 def test_pinned_index_tamper(self):
  with self.assertRaises(AssertionError):a.require(a.sha(b'changed source index')==a.sha(b'pinned source index'),'source index pin')
 def test_real_map_source_index_tamper(self):
  workspace=fixture_root()
  target=workspace/'map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json'
  self.fixture_available(target)
  original=a.read(target,64*1024**2);data=json.loads(original);pin=next(iter(data['sources'].values())).encode();changed=original.replace(pin,b'0'*64,1)
  self.assertNotEqual(original,changed)
  reader=a.read
  def altered(path,limit=8*1024**2):return changed if pathlib.Path(path)==target else reader(path,limit)
  with mock.patch.object(a,'receipts',return_value={}),mock.patch.object(a,'read',side_effect=altered):
   with self.assertRaisesRegex(AssertionError,'map payload SHA256'):a.audit(workspace,(25,))
 def test_conflicting_receipts(self):
  with tempfile.TemporaryDirectory() as td:
   root=pathlib.Path(td);p=root/'map-render-dependencies-20261025/inputs/witness-index.json';p.parent.mkdir(parents=True);p.write_text(json.dumps({'files':[]}));q=root/'map-full-render-closure-20261025/batches';q.mkdir(parents=True)
   for i in (1,2):(q/f'{i}.receipt.json').write_text(json.dumps([{'path':'Assets/a','verified':True,'sha256':str(i),'gitBlob':'a','bytes':1}]))
   with self.assertRaises(ValueError):a.receipts(root)
 def frozen(self,data,mutate=None,compressed=False):
  with tempfile.TemporaryDirectory() as td:
   p=pathlib.Path(td)/'index';raw=json.dumps(data).encode();raw=gzip.compress(raw) if compressed else raw;p.write_bytes(raw)
   layout={'sourceReceiptIndex':str(p),'sourceReceiptSha256':a.sha(raw)}
   if mutate:mutate(layout)
   return a.receipts(pathlib.Path(td),layout)
 def source_row(self):return {'path':'Assets/a','bytes':1,'gitBlob':'a'*40,'sha256':'b'*64,'verified':True}
 def test_frozen_plain_and_gzip(self):
  for z in [False,True]:self.assertEqual(len(self.frozen([self.source_row()],compressed=z)),1)
 def test_frozen_wrong_pin(self):
  with self.assertRaisesRegex(AssertionError,'source receipt index'):self.frozen([],lambda d:d.update(sourceReceiptSha256='0'*64))
 def test_frozen_duplicate_path(self):
  with self.assertRaisesRegex(ValueError,'duplicate'):self.frozen([self.source_row(),self.source_row()])
 def test_frozen_wrong_shape(self):
  row=self.source_row();row['bytes']=True
  with self.assertRaisesRegex(ValueError,'shape'):self.frozen([row])
 def test_frozen_gzip_budget(self):
  with self.assertRaisesRegex(ValueError,'expanded budget'):self.frozen(['x'*(8*1024**2)],compressed=True)
 def test_converted_wrong_pin(self):
  with tempfile.TemporaryDirectory() as td:
   p=pathlib.Path(td)/'index';p.write_text('[]')
   with self.assertRaisesRegex(AssertionError,'converted receipt index'):a.converted_receipt_index({'convertedReceiptIndex':str(p),'convertedReceiptSha256':'0'*64})
 def test_converted_identity_mismatch(self):
  raw=b'png';guid='c'*32;declared={'path':'res://assets/a.png','sha256':a.sha(raw)}
  row={'guid':guid,'decodedBytesVerified':True,'repository':'balbalbal-tech/xinWuLin','revision':'c68294fadf3699c5e9892bf28839a628f893071d','path':'client/assets/a.png','sourcePath':'Assets/a.png','sha256':a.sha(raw),'expectedSha256':a.sha(raw),'gitBlob':a.blob(raw),'bytes':3,'expectedBytes':3}
  a.verify_converted_receipt(row,guid,'Assets/a.png',declared,raw)
  for key,value in [('revision','0'*40),('path','client/assets/b.png'),('sourcePath','Assets/b.png'),('gitBlob','0'*40),('bytes',4),('decodedBytesVerified',False)]:
   changed=dict(row);changed[key]=value
   with self.subTest(key=key),self.assertRaises(AssertionError):a.verify_converted_receipt(changed,guid,'Assets/a.png',declared,raw)
 def test_new_map_requires_explicit_association(self):
  with self.assertRaisesRegex(AssertionError,'new map requires'):a.explicit_map_associations(None,(9,))
 def test_legacy_associations(self):
  self.assertEqual(a.explicit_map_associations(None,(25,8))[25],'Assets/AssetUse/Scene/10025_quanzhou.unity')
 def test_association_pin_and_name_and_id(self):
  workspace=fixture_root()
  path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz'
  self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'9':{'name':'10009_quanzhoufubei'}}}
  self.assertEqual(a.explicit_map_associations(layout,(9,))[9],'Assets/AssetUse/Scene/10009_quanzhoufubei.unity')
  bad=dict(layout,sceneAssociationSha256='0'*64)
  with self.assertRaisesRegex(AssertionError,'SHA256'):a.explicit_map_associations(bad,(9,))
  bad=dict(layout,maps={'9':{'name':'10025_quanzhou'}})
  with self.assertRaisesRegex(AssertionError,'differs'):a.explicit_map_associations(bad,(9,))
  with self.assertRaisesRegex(AssertionError,'absent'):a.explicit_map_associations(layout,(999999,))
 def test_original_null_pointer_requires_both_exact_zero(self):
  sprite={'m_RD':{'texture':{'fileID':0}},'m_AtlasRD':{'texture':{'fileID':0}}}
  self.assertTrue(a.exact_null_texture(sprite))
  self.assertFalse(a.exact_null_texture({'m_RD':sprite['m_RD']}))
  sprite['m_AtlasRD']['texture']['fileID']=1;self.assertFalse(a.exact_null_texture(sprite))
 def test_null_cell_reference_edges(self):
  body='  m_Tiles:\n  - first: {x: 46, y: 55, z: 0}\n    second:\n      m_TileIndex: 0\n      m_TileSpriteIndex: 0\n  m_Next: 1\n'
  tile={'spriteGuids':['sprite'],'assetGuids':['builtin']};cell={'cell':[46,55,0],'sprite':'sprite','asset':'builtin'}
  self.assertTrue(a.verify_null_cell_reference(body,tile,cell)['sceneCellReferenceVerified'])
  with self.assertRaisesRegex(AssertionError,'sprite GUID'):a.verify_null_cell_reference(body,tile,dict(cell,sprite='other'))
  with self.assertRaisesRegex(AssertionError,'unique source position'):a.verify_null_cell_reference(body,tile,dict(cell,cell=[47,55,0]))
 def test_map105_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz'
  self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'105':{'name':'10105_huashan'}}}
  self.assertEqual(a.explicit_map_associations(layout,(105,))[105],'Assets/AssetUse/Scene/10105_huashan.unity')
 def test_shared_payload_receipt_mode(self):
  self.assertFalse(a.shared_payload_receipt({}))
  proof={'gitBlob':'a'*40,'sha256':'b'*64,'bytes':123,'originalExportCommit':'c'*40,'originalExportPath':'client/a.png','independentDownloads':1,'sourceRepositoryModified':False,'transportCommit':'d'*40}
  row={'gitBlob':'a'*40,'sha256':'b'*64,'bytes':123,'revision':'c'*40,'path':'client/a.png','sharedPayloadWitness':True,'independentRetrieval':False,'payloadWitnessMode':'SharedVerifiedGitBlobTransport','transportProvenance':proof}
  self.assertTrue(a.shared_payload_receipt(row))
  for key,value in [('independentRetrieval',True),('sharedPayloadWitness',False),('payloadWitnessMode','Unproved')]:
   changed=dict(row);changed[key]=value
   with self.subTest(key=key),self.assertRaises(AssertionError):a.shared_payload_receipt(changed)
  changed=dict(row,transportProvenance=dict(proof,gitBlob='e'*40))
  with self.assertRaisesRegex(AssertionError,'identity'):a.shared_payload_receipt(changed)
 def test_map67_explicit_association(self):
  workspace=pathlib.Path(os.environ.get('MAP_CLOSURE_FIXTURE_ROOT',pathlib.Path(__file__).resolve().parents[2]));path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz'
  if not path.is_file():
   if os.environ.get('MAP_CLOSURE_FIXTURE_ROOT'):self.fail('explicit association fixture missing')
   self.skipTest('optional exact association fixture not materialized')
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'67':{'name':'10067_yurongfeng'}}}
  self.assertEqual(a.explicit_map_associations(layout,(67,))[67],'Assets/AssetUse/Scene/10067_yurongfeng.unity')
 def test_map38_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'38':{'name':'10038_kunlun'}}}
  self.assertEqual(a.explicit_map_associations(layout,(38,))[38],'Assets/AssetUse/Scene/10038_kunlun.unity')
 def test_map71_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'71':{'name':'10071_dalifu'}}}
  self.assertEqual(a.explicit_map_associations(layout,(71,))[71],'Assets/AssetUse/Scene/10071_dalifu.unity')
 def test_map86_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'86':{'name':'10086_yanmenguan'}}}
  self.assertEqual(a.explicit_map_associations(layout,(86,))[86],'Assets/AssetUse/Scene/10086_yanmenguan.unity')
 def test_map134_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'134':{'name':'10134_wulingmeng'}}}
  self.assertEqual(a.explicit_map_associations(layout,(134,))[134],'Assets/AssetUse/Scene/10134_wulingmeng.unity')
 def test_map93_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'93':{'name':'10093_huiningfu'}}}
  self.assertEqual(a.explicit_map_associations(layout,(93,))[93],'Assets/AssetUse/Scene/10093_huiningfu.unity')
 def test_map107_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'107':{'name':'10107_fengxiangfu'}}}
  self.assertEqual(a.explicit_map_associations(layout,(107,))[107],'Assets/AssetUse/Scene/10107_fengxiangfu.unity')
 def test_map33_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'33':{'name':'10033_mingjiao'}}}
  self.assertEqual(a.explicit_map_associations(layout,(33,))[33],'Assets/AssetUse/Scene/10033_mingjiao.unity')
 def test_map29_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'29':{'name':'10029_yangzhou'}}}
  self.assertEqual(a.explicit_map_associations(layout,(29,))[29],'Assets/AssetUse/Scene/10029_yangzhou.unity')
 def test_map3_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'3':{'name':'10003_chengdufunan'}}}
  self.assertEqual(a.explicit_map_associations(layout,(3,))[3],'Assets/AssetUse/Scene/10003_chengdufunan.unity')
 def test_map27_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'27':{'name':'10027_wudujiao'}}}
  self.assertEqual(a.explicit_map_associations(layout,(27,))[27],'Assets/AssetUse/Scene/10027_wudujiao.unity')
 def test_map1_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'1':{'name':'10001_wulingmeng'}}}
  self.assertEqual(a.explicit_map_associations(layout,(1,))[1],'Assets/AssetUse/Scene/10001_wulingmeng.unity')
 def test_map34_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'34':{'name':'10034_gaibang'}}}
  self.assertEqual(a.explicit_map_associations(layout,(34,))[34],'Assets/AssetUse/Scene/10034_gaibang.unity')
 def test_map5_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'5':{'name':'10005_tangmen'}}}
  self.assertEqual(a.explicit_map_associations(layout,(5,))[5],'Assets/AssetUse/Scene/10005_tangmen.unity')
 def test_map22_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'22':{'name':'10022_xiangyang'}}}
  self.assertEqual(a.explicit_map_associations(layout,(22,))[22],'Assets/AssetUse/Scene/10022_xiangyang.unity')
 def test_map7_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'7':{'name':'10007_shaolin'}}}
  self.assertEqual(a.explicit_map_associations(layout,(7,))[7],'Assets/AssetUse/Scene/10007_shaolin.unity')
 def test_map4_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'4':{'name':'10004_emei'}}}
  self.assertEqual(a.explicit_map_associations(layout,(4,))[4],'Assets/AssetUse/Scene/10004_emei.unity')
 def test_map36_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'36':{'name':'10036_wudang'}}}
  self.assertEqual(a.explicit_map_associations(layout,(36,))[36],'Assets/AssetUse/Scene/10036_wudang.unity')
 def test_map37_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'37':{'name':'10037_cuiyan'}}}
  self.assertEqual(a.explicit_map_associations(layout,(37,))[37],'Assets/AssetUse/Scene/10037_cuiyan.unity')
 def test_map35_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'35':{'name':'10035_tianboyangfu'}}}
  self.assertEqual(a.explicit_map_associations(layout,(35,))[35],'Assets/AssetUse/Scene/10035_tianboyangfu.unity')
 def test_map39_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'39':{'name':'10039_bianjingfunan'}}}
  self.assertEqual(a.explicit_map_associations(layout,(39,))[39],'Assets/AssetUse/Scene/10039_bianjingfunan.unity')
 def test_map41_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'41':{'name':'10041_xinghuacun'}}}
  self.assertEqual(a.explicit_map_associations(layout,(41,))[41],'Assets/AssetUse/Scene/10041_xinghuacun.unity')
 def test_map2_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'2':{'name':'10002_chengdu'}}}
  self.assertEqual(a.explicit_map_associations(layout,(2,))[2],'Assets/AssetUse/Scene/10002_chengdu.unity')
 def test_map14_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'14':{'name':'10014_bianjingfudong'}}}
  self.assertEqual(a.explicit_map_associations(layout,(14,))[14],'Assets/AssetUse/Scene/10014_bianjingfudong.unity')
 def test_map12_explicit_association(self):
  workspace=fixture_root();path=workspace/'map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz';self.fixture_available(path)
  layout={'sceneAssociationIndex':str(path),'sceneAssociationSha256':a.ASSOCIATION_PIN,'maps':{'12':{'name':'10012_bianjing'}}}
  self.assertEqual(a.explicit_map_associations(layout,(12,))[12],'Assets/AssetUse/Scene/10012_bianjing.unity')
if __name__=='__main__':unittest.main()



