"""Synthetic gate model; not C# digest parity or native acceptance."""
import math, unittest

def check_affine(a):
    fields=('nativeAnchorX','nativeAnchorY','metricAnchorX','metricAnchorZ','metricUnitsPerScriptX','metricUnitsPerScriptY')
    if not isinstance(a,dict) or set(a)!=set(fields):raise ValueError()
    for f in fields[:2]:
        if type(a[f]) is not int or not 0<=a[f]<=2147483647:raise ValueError()
    for f in fields[2:]:
        if type(a[f]) not in (int,float) or not math.isfinite(a[f]):raise ValueError()
    if any(abs(a[f])>100000 for f in fields[2:4]):raise ValueError()
    if any(not .000001<=abs(a[f])<=100 for f in fields[4:]):raise ValueError()
    return True
class Gates(unittest.TestCase):
    def setUp(self):self.a=dict(nativeAnchorX=51424,nativeAnchorY=95040,metricAnchorX=125.55599975585938,metricAnchorZ=52.40060043334961,metricUnitsPerScriptX=.32,metricUnitsPerScriptY=-.16)
    def test_valid(self):self.assertTrue(check_affine(self.a))
    def test_missing(self):
        for k in self.a:
            a=self.a.copy();del a[k]
            with self.assertRaises(ValueError):check_affine(a)
    def test_nonfinite(self):
        for k in list(self.a)[2:]:
            for v in (float('nan'),float('inf'),float('-inf')):
                a=self.a.copy();a[k]=v
                with self.assertRaises(ValueError):check_affine(a)
    def test_singular_scale_and_domain(self):
        for k,vs in [('nativeAnchorX',[-1,2147483648,True]),('metricAnchorX',[100001]),('metricUnitsPerScriptX',[0,1e-12,101])]:
            for v in vs:
                a=self.a.copy();a[k]=v
                with self.assertRaises(ValueError):check_affine(a)
    def test_source_gates_present(self):
        from pathlib import Path
        root=Path(__file__).resolve().parents[2]
        s=(root/'server-business/Online/SourceWorldStartup.cs').read_text()
        for text in ('RequireHash(pakBytes,c.MapsPackageSha256)','RequireHash(navBytes,c.NavigationSha256)','if(map.IdentitySha256!=c.SourceInventorySha256)','binding.RequireSourceInventory(map)','MetricNavigation.LoadSnapshot(navBytes,','current.ExplicitSourcePins!=ExplicitSourcePins','source_world_explicit_projection_opt_in_required'):
            self.assertIn(text,s)
    def test_snapshot_decoder_budgets(self):
        from pathlib import Path
        root=Path(__file__).resolve().parents[2]
        s=(root/'runtime/MobileMetric/MetricNavigation.cs').read_text()
        self.assertIn('payload.Length is <1 or >64*1024*1024',s)
        self.assertIn('NavigationMesh.DecodePayload(payload.ToArray(),compressed)',s)
        body=s[s.index('public static MetricNavigation LoadSnapshot'):s.index('public bool Contains')]
        self.assertNotIn('ReadAllBytes',body)
        self.assertNotIn('ReadPayload(path)',body)
if __name__=='__main__':unittest.main()
