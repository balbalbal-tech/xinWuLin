import ast, importlib.util, json, tempfile, unittest
from pathlib import Path
from inspect_scene_missing import inspect, gitblob

HERE=Path(__file__).resolve().parent
G='c3911e179bbfb6c439c9a1eb8e53590b'
def scene(typ=212,field='m_Sprite',ref=21300000,newline='\n'):
    return ('%YAML 1.1\n--- !u!1 &1\nGameObject:\n  m_Name: Test source object\n  m_IsActive: 0\n--- !u!'+str(typ)+' &2\nComponent:\n  m_GameObject: {fileID: 1}\n  '+field+': {fileID: '+str(ref)+', guid: '+G+', type: 2}\n').replace('\n',newline).encode()
class Tests(unittest.TestCase):
    def test_sprite_attribution(self):
        b=scene();r=inspect(b,gitblob(b),{G});row=r['missingGuidOccurrences'][0]
        self.assertEqual((row['objectClass'],row['field']),('SpriteRenderer','m_Sprite'));self.assertFalse(row['gameObjectLocalActive']);self.assertFalse(r['mapAdmitted'])
    def test_nav_binding_is_separate_evidence(self):
        b=scene(196,'m_NavMeshData',23800000);r=inspect(b,gitblob(b),{G});self.assertEqual(r['navigationReferences'][0]['guid'],G)
    def test_monobehaviour_not_silently_suppressed(self):
        b=scene(114,'m_Script',11500000);r=inspect(b,gitblob(b),{G});self.assertEqual(r['missingGuidOccurrences'][0]['objectClass'],'MonoBehaviour');self.assertFalse(r['missingGuidOccurrences'][0]['suppressed'])
    def test_zero_file_id_not_silently_suppressed(self):
        b=scene(ref=0);r=inspect(b,gitblob(b),{G});self.assertEqual(r['missingGuidOccurrences'][0]['referenceFileId'],0);self.assertFalse(r['missingGuidOccurrences'][0]['suppressed'])
    def test_crlf(self):
        b=scene(newline='\r\n');self.assertEqual(inspect(b,gitblob(b),{G})['documentCount'],2)
    def test_wrong_blob(self):
        with self.assertRaises(ValueError):inspect(scene(),'0'*40,{G})
    def test_duplicate_object_rejected(self):
        b=scene()+b'--- !u!1 &1\nGameObject:\n  m_Name: duplicate\n'
        with self.assertRaises(ValueError):inspect(b,gitblob(b),{G})
    def test_actual_converter_global_preflight(self):
        # Execute only this extracted original pure method; no converter imports,
        # __init__, texture writes, engine, or original binaries are executed.
        src=(HERE/'source/convert_maps.py').read_text();tree=ast.parse(src)
        cls=next(x for x in tree.body if isinstance(x,ast.ClassDef) and x.name=='Converter')
        method=next(x for x in cls.body if isinstance(x,ast.FunctionDef) and x.name=='direct_missing')
        import re,types
        ns={'GUID':re.compile(r'guid: ([0-9a-f]{32})'),'BUILTINS':set()}
        exec(compile(ast.Module(body=[method],type_ignores=[]),str(HERE/'source/convert_maps.py'),'exec'),ns)
        with tempfile.TemporaryDirectory(dir=HERE) as d:
            p=Path(d)/'synthetic.unity';p.write_bytes(scene(114,'m_Script',11500000))
            self.assertEqual(ns['direct_missing'](types.SimpleNamespace(index={}),p),[G])
if __name__=='__main__':unittest.main(verbosity=2)
