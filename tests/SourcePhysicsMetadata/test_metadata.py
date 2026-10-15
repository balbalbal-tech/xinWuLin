"""Isolated metadata checks, including original pinned prefab bytes; no engine run."""
import importlib.util
import json
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('metadata', ROOT / 'tools/export_source_physics_metadata.py')
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)
PIN = '10997606fbcb870f23762487239e6a5fa9f7db72'

class MetadataTests(unittest.TestCase):
    def test_original_prefab(self):
        path = ROOT / 'client/assets/source-physics/characterController.prefab'
        result = m.export(path.read_bytes(), 'Assets/Resources/builtin/player/characterController.prefab', PIN)
        self.assertEqual(result['sourceGitBlob'], 'ebc8c30fb054c2b69455684456725acc34a62a35')
        self.assertEqual(result['sourceSha256'], '14508cdef9296b861858402d2ffbf7af44ae11f81bb9b6ae193a02b49bc7ce30')
        self.assertEqual(result, json.loads((path.parent / 'characterController.metadata.json').read_text()))
        controller, trigger = sorted(result['colliders'], key=lambda x: x['classID'], reverse=True)
        self.assertEqual((controller['classID'], controller['serializedFields']['m_Height'], controller['serializedFields']['m_Radius']), (143, .1, .2))
        self.assertEqual((trigger['classID'], trigger['serializedIsTrigger'], trigger['serializedFields']['m_Height']), (136, 1, 1))
        self.assertEqual([x['serializedLayer'] for x in result['colliders']], [14, 14])
        self.assertEqual([x['serializedTag'] for x in result['colliders']], ['Player', 'Player'])
        self.assertFalse(result['runtimeActivation'])
        self.assertFalse(result['completeCollisionWorld'])
        self.assertEqual(len(result['documents']), 5)

    def test_all_layers_disabled_scripts_and_body(self):
        # Synthetic parser-only fixture, never supplied to runtime or map assets.
        raw = b'''%YAML 1.1
--- !u!1 &1
GameObject:
  m_Layer: 27
  m_TagString: Untagged
  m_IsActive: 0
  m_StaticEditorFlags: 7
--- !u!4 &2
Transform:
  m_GameObject: {fileID: 1}
  m_Father: {fileID: 0}
--- !u!54 &3
Rigidbody:
  m_GameObject: {fileID: 1}
  m_IsKinematic: 1
--- !u!114 &4
MonoBehaviour:
  m_GameObject: {fileID: 1}
  m_Script: {fileID: 11500000, guid: abcdefabcdefabcdefabcdefabcdefab, type: 3}
--- !u!135 &5
SphereCollider:
  m_GameObject: {fileID: 1}
  m_IsTrigger: 1
  m_Enabled: 0
  m_Radius: 2
--- !u!9999 &6
FutureCollider:
  m_GameObject: {fileID: 1}
  extra: 42
'''
        result = m.export(raw, 'synthetic', PIN)
        a, b = result['colliders']
        self.assertEqual(len(result['colliders']), 2)
        self.assertEqual((a['serializedLayer'], a['serializedActiveSelf'], a['serializedEnabled'], a['serializedIsTrigger']), (27, 0, 0, 1))
        self.assertEqual(a['serializedStaticEditorFlags'], 7)
        self.assertEqual(a['serializedRigidbodyCandidates'], [3])
        self.assertEqual(a['sameObjectScripts'], [4])
        self.assertEqual(b['serializedFields']['extra'], 42)
        self.assertIsNone(b['serializedIsTrigger'])
        self.assertIn('runtime water height', a['unknown'])
        self.assertIn('guid', result['documents']['4']['fields']['m_Script'])
        # Unexported ground layers are all retained by this inventory.
        for layer in range(32):
            d = m.export(raw.replace(b'm_Layer: 27', ('m_Layer: '+str(layer)).encode()), 'synthetic', PIN)
            self.assertEqual(d['colliders'][0]['serializedLayer'], layer)

    def test_unknown_refs_and_stripped(self):
        raw = b'''--- !u!136 &7 stripped
CapsuleCollider:
  m_GameObject: {fileID: 1, guid: abcdefabcdefabcdefabcdefabcdefab}
'''
        a = m.export(raw, 'synthetic', PIN)['colliders'][0]
        self.assertIsNone(a['gameObject'])
        self.assertIn('unresolved game object', a['unknown'])
        self.assertIsNone(a['serializedLayer'])

    def test_empty_and_duplicate_rejected(self):
        for raw in (b'', b'not yaml', b'--- !u!1 &1\nGameObject: {}\n--- !u!1 &1\nGameObject: {}\n'):
            with self.assertRaises(ValueError):
                m.export(raw, 'synthetic', PIN)

if __name__ == '__main__':
    unittest.main()
