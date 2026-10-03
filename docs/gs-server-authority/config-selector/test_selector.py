"""Self-written control-flow tests; never execute original GS or cryptography."""
import json
from pathlib import Path
import unittest
from selector_reference import KAesSelector, RecoveredConfig

P = b'\\settings\\npcs.txt'
ON = RecoveredConfig(1, 1, 1, {1:(1,P)})
OFF = RecoveredConfig(1, 0, 1, {1:(1,P)})


class SelectorTests(unittest.TestCase):
    def test_01_cold_defaults(self):
        s=KAesSelector(); self.assertFalse(s.inited);self.assertFalse(s.decode_mode);self.assertEqual(s.paths,[])
    def test_02_fixed_source_is_disabled(self):
        j=json.loads((Path(__file__).parent/'evidence/selector-source.json').read_text())
        fields={p['key']:bytes.fromhex(p['valueHex']) for p in j['projection']}
        config=RecoveredConfig(1,int(fields['Switch']),int(fields['Count']),{i:(1,fields[f'X_{i}']) for i in range(1,39)})
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[config])['route'],'plain-parser')
        self.assertTrue(s.inited);self.assertFalse(s.decode_mode);self.assertEqual(len(s.paths),38)
        self.assertEqual(s.init_attempts,1)
    def test_03_enabled_exact_match_unsupported(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[ON]),dict(selected_transform=True,route='unsupported-transform'))
        self.assertEqual(s.init_attempts,1)
    def test_04_no_extension_guess(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(b'\\settings\\another.txt',[ON])['route'],'plain-parser')
        binary=RecoveredConfig(1,1,1,{1:(1,b'\\settings\\listed.bin')})
        self.assertEqual(KAesSelector().recovered_load_decision(b'\\settings\\listed.bin',[binary])['route'],'unsupported-transform')
    def test_05_case_slash_prefix_whitespace_are_exact(self):
        for p in [P.upper(),P.replace(b'\\',b'/'),P[1:],b' '+P,P+b' ',P+b'.extra']:
            self.assertEqual(KAesSelector().recovered_load_decision(p,[ON])['route'],'plain-parser')
    def test_06_missing_config_retries_twice_nonempty(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[None,None])['route'],'plain-parser')
        self.assertEqual(s.init_attempts,2);self.assertFalse(s.inited)
        s.recovered_load_decision(P,[None,None]);self.assertEqual(s.init_attempts,4)
    def test_07_missing_switch_cold_false(self):
        s=KAesSelector();c=RecoveredConfig(0,999,1,{1:(1,P)})
        self.assertEqual(s.recovered_load_decision(P,[c])['route'],'plain-parser');self.assertTrue(s.inited)
    def test_08_only_one_enables(self):
        for value in [0,-1,2,2147483647]:
            self.assertEqual(KAesSelector().recovered_load_decision(P,[RecoveredConfig(1,value,1,{1:(1,P)})])['route'],'plain-parser')
    def test_09_missing_zero_negative_count(self):
        for count in [0,-1,-2147483648]:
            s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[RecoveredConfig(1,1,count,{1:(1,P)})])['route'],'plain-parser')
            self.assertTrue(s.inited);self.assertTrue(s.decode_mode);self.assertEqual(s.paths,[])
    def test_10_missing_and_empty_paths_skip_not_break(self):
        c=RecoveredConfig(1,1,3,{2:(1,b''),3:(1,P)})
        self.assertEqual(KAesSelector().recovered_load_decision(P,[c])['route'],'unsupported-transform')
    def test_11_bytes_255_boundary(self):
        p=b'\\'+b'x'*255;c=RecoveredConfig(1,1,1,{1:(1,p)})
        self.assertEqual(KAesSelector().recovered_load_decision(p,[c])['route'],'plain-parser')
        self.assertEqual(KAesSelector().recovered_load_decision(p[:255],[c])['route'],'unsupported-transform')
    def test_12_cached_success_does_not_refresh_switch(self):
        s=KAesSelector();s.recovered_load_decision(P,[OFF])
        self.assertEqual(s.recovered_load_decision(P,[ON])['route'],'plain-parser');self.assertEqual(s.init_attempts,1)
    def test_13_config_appears_between_calls_current_flag_stays_plain(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[None,ON])['route'],'plain-parser')
        self.assertTrue(s.inited);self.assertTrue(s.decode_mode)
        self.assertEqual(s.recovered_load_decision(P,[])['route'],'unsupported-transform')
    def test_14_requested_table_missing_does_not_initialize(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[ON],table_open=False)['route'],'table-open-failed')
        self.assertEqual(s.init_attempts,0)
    def test_15_empty_table_returns_before_second_init(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[None,ON],byte_count=0)['route'],'empty-table-success')
        self.assertEqual(s.init_attempts,1);self.assertFalse(s.inited)
        self.assertEqual(KAesSelector().recovered_load_decision(P,[ON],byte_count=0),dict(selected_transform=True,route='empty-table-success'))
    def test_16_short_read_does_not_second_init(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[None,ON],read_success=False)['route'],'stream-read-failed')
        self.assertEqual(s.init_attempts,1)
    def test_17_writable_separate(self):
        s=KAesSelector();self.assertEqual(s.recovered_load_decision(P,[ON],writable=True)['route'],'writable-outside-scope')
        self.assertEqual(s.init_attempts,0)
    def test_18_direct_null_selector_no_init(self):
        s=KAesSelector();self.assertFalse(s.recovered_select(None,lambda:ON));self.assertEqual(s.init_attempts,0)
    def test_19_existing_state_missing_switch_preserves_mode_and_appends(self):
        s=KAesSelector();s.recovered_initialize(ON);s.recovered_initialize(RecoveredConfig(0,0,1,{1:(1,P)}))
        self.assertTrue(s.decode_mode);self.assertEqual(s.paths,[P,P])
    def test_20_new_safety_guards(self):
        with self.assertRaises(ValueError):KAesSelector().recovered_initialize(RecoveredConfig(count=10001))
        with self.assertRaises(ValueError):KAesSelector().recovered_initialize(RecoveredConfig(2))
        with self.assertRaises(TypeError):KAesSelector().recovered_initialize('unknown')
        with self.assertRaises(ValueError):KAesSelector().recovered_select(b'x\0y',lambda:ON)


if __name__=='__main__':unittest.main(verbosity=2)
