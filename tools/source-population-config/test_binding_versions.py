"""Synthetic format checks only; no C# planner or geometry admission execution."""
import copy, importlib.util, json, pathlib, unittest
p=pathlib.Path(__file__).with_name('compile.py'); spec=importlib.util.spec_from_file_location('compiler',p); c=importlib.util.module_from_spec(spec);spec.loader.exec_module(c)
class BindingVersions(unittest.TestCase):
    def setUp(self):
        row=dict(key='source',sourceGsMapId=100,mobileMapId=25,resourceMapId=10025,sourceDefinitionIdentitySha256='a'*64,admission='IdentityOnly',projectionState='Unknown',projectionPolicyId=None,projectionIdentitySha256=None)
        self.v1=dict(version=1,policyId='NEW-explicit-source-runtime-map-binding-v1',definitionPlanIdentitySha256='b'*64,sourceDisplayBindingKey='source',bindings=[row,dict(row,key='other',sourceGsMapId=105)])
    def read(self,v):return c.read_binding_configuration(json.dumps(v).encode())
    def test_v1_unchanged(self):self.assertEqual(self.read(self.v1),self.v1)
    def test_v2_preserved(self):
        v=copy.deepcopy(self.v1);v.update(version=2,policyId='NEW-explicit-source-runtime-affine-binding-v2');v['bindings'][0]['affine']=dict(nativeAnchorX=1,nativeAnchorY=2,metricAnchorX=3,metricAnchorZ=4,metricUnitsPerScriptX=.32,metricUnitsPerScriptY=-.16)
        self.assertEqual(self.read(v),v)
    def test_wrong_version_policy(self):
        for version in [True,0,3,2]:
            with self.assertRaises(ValueError):self.read(dict(self.v1,version=version))
    def test_unknown_fields(self):
        with self.assertRaises(ValueError):self.read(dict(self.v1,skip=True))
        self.v1['bindings'][0]['skip']=True
        with self.assertRaises(ValueError):self.read(self.v1)
    def test_v1_affine_rejected(self):
        self.v1['bindings'][0]['affine']={}
        with self.assertRaises(ValueError):self.read(self.v1)
    def test_duplicate_nonfinite_and_budget(self):
        for raw in [b'{"version":1,"version":1}',b'{"value":NaN}',b' '*32769]:
            with self.assertRaises(ValueError):c.read_binding_configuration(raw)
if __name__=='__main__':unittest.main()
