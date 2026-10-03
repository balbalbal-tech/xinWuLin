import hashlib,json,sys,unittest
from pathlib import Path
sys.path.insert(0,str(Path(__file__).resolve().parents[1]))
from export_source_spell_effects import curve,evaluate

ROOT=Path(__file__).resolve().parents[2]
class SourceSpellEffectsTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.root=ROOT/'client/assets/source-spell-effects';cls.data=json.loads((cls.root/'manifest.json').read_text())
        cls.bindings={x['skillId']:x for x in cls.data['bindingMatrix']};cls.impact=cls.data['impact']
    def test_exact_hurt_binding(self):self.assertEqual(self.bindings[11017]['cast']['spellHurtSfx'],'sfx_d_hit|1')
    def test_empty_skills(self):
        for sid in (1001,1038):
            for k in ('sfxReady','sfxGo','spellHurtSfx','sfxMissile'):self.assertIsNone(self.bindings[sid]['cast'][k])
            self.assertEqual(self.bindings[sid]['missiles'],[])
    def test_no_melee_missiles(self):
        for sid in (11017,11027,11033,11036):self.assertEqual(self.bindings[sid]['missiles'],[])
    def test_root_preserved(self):
        self.assertEqual(self.impact['rootOffsetUnity'],[.945,.298,.507]);self.assertEqual(self.impact['rootOffsetGodot'],[.945,.298,-.507]);self.assertEqual(self.impact['socket'],'$hit/1')
    def test_five_emitters(self):self.assertEqual(len(self.impact['emitters']),5);self.assertEqual(len(self.impact['ignored']),1)
    def test_times(self):
        layers=self.impact['emitters'];self.assertEqual([x['lifetime'] for x in layers],[.4,.25,.25,.25,.25]);self.assertEqual([x['birth'] for x in layers],[0,0,0,.04,.04]);self.assertTrue(all(x['simulationSpeed']==1.39 for x in layers));self.assertEqual(self.impact['duration'],1.5)
    def test_sheets(self):
        uvs=[x['uv'] for x in self.impact['emitters'] if x['uv']];self.assertEqual(len(uvs),2)
        for uv in uvs:self.assertEqual((uv['columns'],uv['rows']),(5,4));self.assertAlmostEqual(evaluate(uv['frameCurve'],.5),.49995)
    def test_curve_endpoints(self):
        c=self.impact['emitters'][0]['sizeCurve'];self.assertAlmostEqual(evaluate(c,0),1.2*.1784049);self.assertAlmostEqual(evaluate(c,1),1.2);self.assertGreater(evaluate(c,.5),evaluate(c,0))
    def test_hermite_linear(self):
        c={'mode':1,'scalar':2,'keys':[{'time':0,'value':0,'inSlope':1,'outSlope':1},{'time':1,'value':1,'inSlope':1,'outSlope':1}]};self.assertAlmostEqual(evaluate(c,.4),.8)
    def test_random_curve_refused(self):
        with self.assertRaises(ValueError):curve({'minMaxState':3})
    def test_shader_mapping(self):
        for layer in self.impact['emitters']:
            m=layer['material'];self.assertFalse(m['particleVertexColor']);self.assertFalse(m['zwrite']);self.assertEqual(m['cull'],'Off');self.assertEqual(m['sourceQueue'],3000);self.assertEqual(m['sampler'],{'filterMode':1,'wrapU':0,'wrapV':0,'enableMipMap':1})
    def test_texture_hashes(self):
        for layer in self.impact['emitters']:
            m=layer['material'];self.assertEqual(hashlib.sha256((self.root/m['texture']).read_bytes()).hexdigest(),m['textureSource']['sha256'])
    def test_null_sprite_gap(self):
        gap=next(x for x in self.data['gapEvidence'] if x['name']=='sfx_ks_hit');self.assertEqual(len(gap['spriteShapeMissingIds']),3);self.assertTrue(self.bindings[11027]['status'].startswith('blocked'))
    def test_missing_exact_resource_and_script(self):
        self.assertFalse(next(x for x in self.data['gapEvidence'] if x['name']=='sfx_sl_skr1011')['exists'])
        self.assertIn('5c38a4059c4167cc6a66f1c72a8c47eb',next(x for x in self.data['gapEvidence'] if x['name']=='sfx_sl_ty_dg')['unresolvedScriptGuids'])
    def test_buff_is_not_enabled(self):self.assertIn('not-enabled',self.bindings[11033]['status'])
    def test_true_npc_arrow_evidence(self):
        b=self.bindings[11254];self.assertIn('npc-only',b['status']);m=b['missiles'][0]['spellMissiles'][2]['instMissiles'][0];self.assertEqual(m['instSfx'],'sfx_ym_ty_dd');self.assertEqual(m['instArgs'],'600,12,0.3,2,0,0,0,0,0,0')
    def test_exact_table_framing(self):
        for report in self.data['tableValidation']:self.assertEqual(report['declaredRows'],report['decodedRows']);self.assertEqual(report['unreadBytes'],0);self.assertEqual(report['duplicateKeys'],0)
if __name__=='__main__':unittest.main()
