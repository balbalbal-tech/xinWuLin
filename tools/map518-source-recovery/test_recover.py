import hashlib,json,pathlib,shutil,tempfile,unittest
import recover
class SourceRecoveryTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.folder=pathlib.Path(__file__).parent/'input';cls.data=recover.recover(cls.folder)
    def test_pinned_original_bundles(self):
        for name,(size,sha) in recover.PINS.items():
            self.assertEqual(hashlib.sha256(recover.verify(self.folder/name,size,sha)).hexdigest(),sha)
    def test_actual_source_identity_not_standalone_v22(self):
        s=self.data['source'];self.assertEqual(s['repository'],'balbalbal-tech/jx2Res');self.assertEqual(s['commit'],recover.REVISION)
        self.assertEqual(s['serializedVersion'],21);self.assertEqual(s['unity'],'2019.4.40f1');self.assertEqual(s['pathId'],161);self.assertEqual(s['ownerPathId'],3569)
        self.assertEqual(s['sha256'],'6387e13f67887ca515f8aaf0242ae15cc1caa2599fc5bda0d8c4cd4da16fde7f')
    def test_native_geometry_counts(self):
        self.assertEqual(self.data['statistics'],dict(tiles=50,polygons=301,triangles=508,portals=332,unmatchedExternalEdges=0))
        self.assertAlmostEqual(self.data['agent']['radius'],0.05,places=7)
    def test_valid_mesh_and_links(self):
        d=self.data;n=len(d['vertices'])//2
        self.assertTrue(all(0<=i<n for i in d['indices']))
        for a,b,*edge in d['portals']:
            self.assertTrue(0<=a<b<len(d['polygons']));self.assertEqual(len(edge),4)
        self.assertEqual(len({(p[0],p[1]) for p in d['portals']}),332)
    def test_no_opening_or_invented_spawn(self):
        self.assertEqual(self.data['recovery']['status'],'SOURCE_ONLY_NOT_INSTALLED_NOT_OPEN');self.assertNotIn('spawn',self.data)
        for p in (recover.ROOT/'config/configured-world').glob('maps*.json'):
            row=next(x for x in json.loads(p.read_text())['maps'] if x['clientMapId']==518)
            self.assertNotEqual(row['availability'],'NativeNavigationAvailable');self.assertIsNone(row['navigationSha256']);self.assertIsNone(row['entryX']);self.assertIsNone(row['entryZ'])
    def test_determinism_and_committed_output(self):
        self.assertEqual(self.data,recover.recover(self.folder))
        committed=json.loads((recover.ROOT/'docs/map518-native-source-recovery-20261108/navigation.source.json').read_text())
        self.assertEqual(self.data,committed)
    def test_same_size_mutation_rejected(self):
        with tempfile.TemporaryDirectory() as tmp:
            p=pathlib.Path(tmp)/recover.SCENE;b=bytearray((self.folder/recover.SCENE).read_bytes());b[-1]^=1;p.write_bytes(b)
            with self.assertRaisesRegex(ValueError,'source_sha256'):recover.verify(p,*recover.PINS[recover.SCENE])
    def test_pointer_and_truncation_rejected(self):
        with tempfile.TemporaryDirectory() as tmp:
            p=pathlib.Path(tmp)/recover.SCENE
            for b in [b'version https://git-lfs.github.com/spec/v1\n',b'UnityFS\0']:
                p.write_bytes(b)
                with self.assertRaisesRegex(ValueError,'source_size'):recover.verify(p,*recover.PINS[recover.SCENE])
    def test_scene_counts_are_source_not_render_acceptance(self):
        c=self.data['recovery']['sceneObjectCounts'];self.assertEqual(c['SpriteRenderer'],1731);self.assertEqual(c['NavMeshData'],1);self.assertEqual(c['NavMeshSettings'],1)
if __name__=='__main__':unittest.main(verbosity=2)
