import copy
import hashlib
import importlib.util
import json
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location('relations', ROOT / 'tools/analyze_source_physics_relations.py')
m = importlib.util.module_from_spec(spec)
spec.loader.exec_module(m)

def fixture():
    def doc(cid, **fields):
        return dict(classID=cid, fields=fields, stripped=False)
    return dict(schemaVersion=1, purpose='serialized metadata only', sourceSha256='fixture',
                sourceGitBlob='fixture', sourcePath='synthetic parser fixture', sourceCommit='fixture',
                colliders=[dict(id=9, gameObject=1)], documents={
        '1': doc(1, m_IsActive=1),
        '2': doc(4, m_GameObject={'fileID': 1}, m_Father={'fileID': 4}, m_LocalPosition={'x': 0, 'y': .5, 'z': 0}),
        '3': doc(1, m_IsActive=0),
        '4': doc(4, m_GameObject={'fileID': 3}, m_Father={'fileID': 0}),
        '5': doc(54, m_GameObject={'fileID': 3}, m_IsKinematic=1),
        '6': doc(114, m_GameObject={'fileID': 1}, m_Script={'fileID': 11500000, 'guid': 'a'*32}),
        '9': doc(136, m_GameObject={'fileID': 1})})

class RelationsTests(unittest.TestCase):
    def row(self, data):
        return m.analyze(data)['colliders'][0]

    def test_real_prefab_output(self):
        folder = ROOT / 'client/assets/source-physics'
        raw = (folder / 'characterController.metadata.json').read_bytes()
        self.assertEqual(hashlib.sha256(raw).hexdigest(), '9073b7ba99d5cada38e41f9983e13bac05107bf8608e9f560a46bbcc9d06f9f3')
        actual = m.analyze(json.loads(raw))
        actual['inputMetadataSha256'] = hashlib.sha256(raw).hexdigest()
        self.assertEqual(actual, json.loads((folder / 'characterController.relations.json').read_text()))
        for row in actual['colliders']:
            self.assertTrue(row['serializedHierarchyActive'])
            self.assertEqual(len(row['serializedAncestorChain']), 1)
            self.assertEqual(row['serializedRigidbodyCandidates'], [])
            self.assertEqual(row['sameObjectScriptReferences'], [])
            self.assertIsNone(row['runtimeRigidbodyOwner'])
            self.assertIsNone(row['runtimeWaterHeight'])

    def test_ancestor_inactive_body_and_guid(self):
        row = self.row(fixture())
        self.assertFalse(row['serializedHierarchyActive'])
        self.assertEqual([e['gameObject'] for e in row['serializedAncestorChain']], [1, 3])
        body = row['serializedRigidbodyCandidates'][0]
        self.assertEqual((body['id'], body['depth'], body['fields']['m_IsKinematic']), (5, 1, 1))
        script = row['sameObjectScriptReferences'][0]
        self.assertEqual(script['guid'], 'a'*32)
        self.assertIsNone(script['resolvedType'])
        self.assertEqual(script['waterTriggerAssociation'], 'unknown')

    def test_cycle_and_missing_parent(self):
        for parent in (2, 12345, 5):
            data = fixture()
            data['documents']['4']['fields']['m_Father'] = {'fileID': parent}
            row = self.row(data)
            self.assertIsNone(row['serializedHierarchyActive'])
            self.assertIn('serialized root not established', row['unknown'])

    def test_prefab_and_stripped_unknown(self):
        for modifier in ('stripped', 'prefab'):
            data = fixture()
            if modifier == 'stripped':
                data['documents']['2']['stripped'] = True
            else:
                data['documents']['1']['fields']['m_PrefabInstance'] = {'fileID': 42}
            self.assertIsNone(self.row(data)['serializedHierarchyActive'])

    def test_external_parent_and_missing_activity(self):
        data = fixture()
        data['documents']['2']['fields']['m_Father']['guid'] = 'b'*32
        self.assertIsNone(self.row(data)['serializedHierarchyActive'])
        data = fixture()
        del data['documents']['3']['fields']['m_IsActive']
        self.assertIsNone(self.row(data)['serializedHierarchyActive'])

    def test_ambiguous_transform(self):
        data = fixture()
        data['documents']['10'] = copy.deepcopy(data['documents']['2'])
        row = self.row(data)
        self.assertIsNone(row['serializedHierarchyActive'])
        self.assertIn('missing or ambiguous ancestor Transform', row['unknown'])

    def test_wrong_schema_rejected(self):
        data = fixture()
        data['purpose'] = 'runtime world'
        with self.assertRaises(ValueError):
            m.analyze(data)

if __name__ == '__main__':
    unittest.main()
