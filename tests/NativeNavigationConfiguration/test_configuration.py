"""Bounded synthetic Unity-v22 fixture: executes real native decoder and CLI."""
import copy, hashlib, importlib.util, json, pathlib, struct, subprocess, sys, tempfile, unittest, gzip
TOOL=pathlib.Path(__file__).resolve().parents[2]/'tools/convert_native_navigation.py'
spec=importlib.util.spec_from_file_location('nav',TOOL);nav=importlib.util.module_from_spec(spec);spec.loader.exec_module(nav)
def digest(b):return hashlib.sha256(b).hexdigest()
def asset():
    tile=struct.pack('<11i7f',0x444e4156,16,0,0,0,1,3,1,0,0,2,*([0.]*7))
    tile+=struct.pack('<9f',0,0,0,10,0,0,0,0,10)
    tile+=struct.pack('<12HIBBH',0,1,2,0,0,0,*([0]*6),1,3,0,0)+bytes(12+32)
    obj=bytes(40)+struct.pack('<i',4)+b'Test'+struct.pack('<i',1)+struct.pack('<i',len(tile))+tile+bytes(16)
    footer=bytearray(132);struct.pack_into('<i4f',footer,0,0,.5,2,45,.4);struct.pack_into('<7fi',footer,100,0,0,0,1,0,0,0,0);obj+=footer
    strings=b'm_NavMeshTiles\0m_MeshData\0'
    meta=b'2021.3.45f2c1\0'+struct.pack('<iBi',0,1,1)+struct.pack('<iBh',238,0,-1)+bytes(16)+struct.pack('<ii',1,len(strings))+bytes(32)+strings+struct.pack('<ii',0,1)
    meta+=bytes((-(48+len(meta)))%4);meta+=struct.pack('<qQIi',23800000,0,len(obj),0)
    offset=(48+len(meta)+15)&~15
    header=bytearray(48);struct.pack_into('>I',header,8,22);struct.pack_into('>Iqqq',header,20,len(meta),offset+len(obj),offset,0)
    return bytes(header)+meta+bytes(offset-48-len(meta))+obj
class ConfigTests(unittest.TestCase):
    def setUp(self):
        self.temp=tempfile.TemporaryDirectory();self.addCleanup(self.temp.cleanup);self.root=pathlib.Path(self.temp.name);self.source=self.root/'source';self.out=self.root/'out'
        self.name='10009_fixture_only';self.guid='a'*32
        scene=('m_NavMeshData: {fileID: 23800000, guid: '+self.guid+', type: 2}\n').encode();meta=('guid: '+self.guid+'\n').encode();binary=asset()
        for path,data in [('Assets/AssetUse/Scene/'+self.name+'.unity',scene),('Assets/NavMeshData/Test.asset',binary),('Assets/NavMeshData/Test.asset.meta',meta)]:
            p=self.source/path;p.parent.mkdir(parents=True,exist_ok=True);p.write_bytes(data)
        self.request=dict(schemaVersion=1,sourceCommit=nav.PIN,map=self.name,sceneSha256=digest(scene),navAsset='Test.asset',navAssetSha256=digest(binary),navMetaSha256=digest(meta),spawn=[1.,1.],spawnPolicy='NEW-synthetic-test-only')
    def run_request(self, request=None, cli=False):
        raw=json.dumps(request or self.request).encode();path=self.root/'request.json';path.write_bytes(raw)
        if cli:return subprocess.run([sys.executable,str(TOOL),'--source',str(self.source),'--request',str(path),'--request-sha256',digest(raw),'--output',str(self.out)],capture_output=True,text=True)
        return nav.configured_navigation(self.source,path,digest(raw),self.out)
    def test_real_decoder_cli_and_determinism(self):
        result=self.run_request(cli=True);self.assertEqual(result.returncode,0,result.stderr)
        data=gzip.decompress((self.out/self.name/'navigation.json.gz').read_bytes());n=json.loads(data)['navigation']
        self.assertEqual(n['spawn'],[1.,1.]);self.assertEqual(n['statistics']['polygons'],1);self.assertEqual(n['source']['sha256'],self.request['navAssetSha256'])
        self.assertFalse((self.source/self.name/'map.json').exists())
        previous=(self.out/self.name/'navigation.json.gz').read_bytes();self.out=self.root/'out2';self.run_request();self.assertEqual(previous,(self.out/self.name/'navigation.json.gz').read_bytes())
    def test_reject_bad_config_before_output(self):
        edits=[{'spawn':[float('nan'),1]},{'spawn':[True,1]},{'spawn':[-.1,1]},{'spawn':[100,100]},{'spawnPolicy':'original'}, {'navAsset':'../Test.asset'},{'map':'../escape'},{'sourceCommit':'0'*40},{'navAssetSha256':'0'*64},{'sceneSha256':'0'*64},{'navMetaSha256':'0'*64},{'schemaVersion':True},{'unknown':1}]
        for edit in edits:
            with self.subTest(edit=edit):
                with self.assertRaises((nav.DecodeError,ValueError)):self.run_request(self.request|edit)
                self.assertFalse(self.out.exists())
    def test_guid_mismatch(self):
        p=self.source/('Assets/AssetUse/Scene/'+self.name+'.unity');p.write_bytes(p.read_bytes().replace(b'a'*32,b'b'*32));self.request['sceneSha256']=digest(p.read_bytes())
        with self.assertRaisesRegex(nav.DecodeError,'GUID'):self.run_request()
        self.assertFalse(self.out.exists())
    def test_bad_request_pin(self):
        p=self.root/'r.json';p.write_text('{}')
        with self.assertRaisesRegex(nav.DecodeError,'SHA256 mismatch'):nav.configured_navigation(self.source,p,'0'*64,self.out)
    def test_duplicate_request_keys(self):
        p=self.root/'r.json';p.write_text('{"schemaVersion":1,"schemaVersion":1}')
        with self.assertRaisesRegex(nav.DecodeError,'duplicate'):nav.configured_navigation(self.source,p,digest(p.read_bytes()),self.out)
    def test_existing_output_unchanged(self):
        self.out.mkdir();(self.out/'sentinel').write_text('keep')
        with self.assertRaisesRegex(nav.DecodeError,'new output'):self.run_request()
        self.assertEqual((self.out/'sentinel').read_text(),'keep')
    def test_legacy_reader_equivalence(self):
        path=self.source/'Assets/NavMeshData/Test.asset';self.assertEqual(nav.read_asset(path),nav.read_asset_bytes(path.read_bytes()))
    def test_corrupt_native_rejected_before_output(self):
        p=self.source/'Assets/NavMeshData/Test.asset';p.write_bytes(b'broken');self.request['navAssetSha256']=digest(p.read_bytes())
        with self.assertRaises(nav.DecodeError):self.run_request()
        self.assertFalse(self.out.exists())
    def test_missing_and_null_fields(self):
        for key in self.request:
            for missing in (True,False):
                with self.subTest(key=key,missing=missing):
                    r=copy.deepcopy(self.request)
                    if missing:del r[key]
                    else:r[key]=None
                    with self.assertRaises(nav.DecodeError):self.run_request(r)
                    self.assertFalse(self.out.exists())
    def test_boundary_and_tolerance(self):
        for i,point in enumerate(([0.,0.],[5.,5.],[-.00005,1.])):
            self.out=self.root/('boundary'+str(i));self.run_request(self.request|{'spawn':point})
        self.out=self.root/'outside'
        with self.assertRaisesRegex(nav.DecodeError,'outside native mesh'):self.run_request(self.request|{'spawn':[-.0002,1.]})
        self.assertFalse(self.out.exists())
    def test_failure_partial_output_has_no_ready_and_cannot_overwrite(self):
        from unittest.mock import patch
        original=nav.write_json
        def fail_manifest(path,data):
            if path.name=='native-navigation-manifest.json':raise OSError('synthetic disk failure')
            original(path,data)
        with patch.object(nav,'write_json',side_effect=fail_manifest):
            with self.assertRaises(OSError):self.run_request()
        self.assertTrue((self.out/self.name/'navigation.json.gz').exists())
        self.assertFalse((self.out/'native-navigation-manifest.json').exists());self.assertFalse((self.out/'READY.json').exists())
        with self.assertRaisesRegex(nav.DecodeError,'new output'):self.run_request()
    def test_source_escape(self):
        p=self.source/'Assets/NavMeshData/Test.asset';outside=self.root/'outside.asset';outside.write_bytes(p.read_bytes());p.unlink();p.symlink_to(outside)
        with self.assertRaisesRegex(nav.DecodeError,'source path escape'):self.run_request()
    def test_asset_snapshot_not_reread(self):
        from unittest.mock import patch
        original=nav.read_asset_bytes
        def decode_then_mutate(data):
            (self.source/'Assets/NavMeshData/Test.asset').write_bytes(b'replaced after pinned read')
            return original(data)
        with patch.object(nav,'read_asset_bytes',side_effect=decode_then_mutate),patch.object(nav,'read_asset',side_effect=AssertionError('path reread forbidden')):self.run_request()
        n=json.loads(gzip.decompress((self.out/self.name/'navigation.json.gz').read_bytes()))['navigation']
        self.assertEqual(n['source']['sha256'],self.request['navAssetSha256'])
    def test_legacy_cli_golden_bytes(self):
        maps=self.root/'maps';(maps/self.name).mkdir(parents=True);(maps/self.name/'map.json').write_text(json.dumps({'navigation':{'spawn':[1.,1.]}}))
        r=subprocess.run([sys.executable,str(TOOL),'--source',str(self.source),'--maps-root',str(maps),'--output',str(self.out)],capture_output=True,text=True)
        self.assertEqual(r.returncode,0,r.stderr)
        # Frozen from unmodified pinned-main converter, using this exact synthetic fixture.
        self.assertEqual(digest((self.out/self.name/'navigation.json.gz').read_bytes()),'06e18aac13542288e0fbeb5acf39175f181c17078cc553f3f9490be3baf6efbb')
        self.assertEqual(digest((self.out/'native-navigation-manifest.json').read_bytes()),'409c29369f9397d0b9a8b0694a685a443e2b7e4441dfa4da7eed43ea86e82722')
    def test_bounded_read_growth_and_overlimit(self):
        from unittest.mock import patch
        p=self.root/'growth';p.write_bytes(b'ok');original=pathlib.Path.open;reads=[]
        class Recording:
            def __init__(self,stream):self.stream=stream
            def __enter__(self):return self
            def __exit__(self,*args):self.stream.close()
            def read(self,count):reads.append(count);return self.stream.read(count)
        def grow(path,*args,**kwargs):
            if path==p:
                with original(path,'ab') as stream:stream.write(b'123456789')
                return Recording(original(path,*args,**kwargs))
            return original(path,*args,**kwargs)
        with patch.object(pathlib.Path,'open',grow):
            with self.assertRaisesRegex(nav.DecodeError,'bounded input'):nav.bounded_read(p,8,'test')
        self.assertEqual(reads,[9])
        with patch.object(pathlib.Path,'open',side_effect=AssertionError('oversize stat must reject early')):
            with self.assertRaisesRegex(nav.DecodeError,'bounded input'):nav.bounded_read(p,8,'test')
    def test_request_growth_even_with_matching_final_hash(self):
        from unittest.mock import patch
        p=self.root/'request.json';before=json.dumps(self.request).encode();after=before+b' '*17000;p.write_bytes(before);original=pathlib.Path.open
        def grow(path,*args,**kwargs):
            if path==p:
                with original(path,'wb') as stream:stream.write(after)
            return original(path,*args,**kwargs)
        with patch.object(pathlib.Path,'open',grow):
            with self.assertRaisesRegex(nav.DecodeError,'request exceeds bounded'):nav.configured_navigation(self.source,p,digest(after),self.out)
        self.assertFalse(self.out.exists())
        with self.assertRaisesRegex(nav.DecodeError,'request exceeds bounded'):nav.configured_navigation(self.source,p,digest(after),self.out)
    def test_source_growth_and_ordinary_overlimit(self):
        from unittest.mock import patch
        original=pathlib.Path.open
        cases=[('Assets/AssetUse/Scene/'+self.name+'.unity',64*1024*1024,'sceneSha256'),('Assets/NavMeshData/Test.asset',nav.MAX_BYTES,'navAssetSha256'),('Assets/NavMeshData/Test.asset.meta',65536,'navMetaSha256')]
        for relative,limit,key in cases:
            path=self.source/relative;before=path.read_bytes()
            for growth in (False,True):
                with self.subTest(key=key,growth=growth):
                    path.write_bytes(before)
                    def grow(target,*args,**kwargs):
                        if target==path:
                            with original(target,'r+b') as stream:stream.truncate(limit+1)
                        return original(target,*args,**kwargs)
                    if not growth:
                        with original(path,'r+b') as stream:stream.truncate(limit+1)
                    with patch.object(pathlib.Path,'open',grow if growth else original):
                        with self.assertRaisesRegex(nav.DecodeError,key+' exceeds bounded'):self.run_request()
                    self.assertFalse(self.out.exists())
            path.write_bytes(before)
    def test_mode_conflict(self):
        r=subprocess.run([sys.executable,str(TOOL),'--source',str(self.source),'--request','unused','--maps-root','unused','--output',str(self.out)],capture_output=True,text=True)
        self.assertNotEqual(r.returncode,0);self.assertIn('excludes maps-root/maps',r.stderr)
if __name__=='__main__':unittest.main()
