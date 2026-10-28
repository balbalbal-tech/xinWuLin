import unittest,json
from pathlib import Path
import phase1_probe as probe
class Base:
 def send(self,opcode,payload):self.actual=(opcode,payload);return True
class Legacy:Client=Base
class Guards(unittest.TestCase):
 def test_no_attack(self):
  with self.assertRaises(AssertionError):probe.guarded_client(Legacy)().send(63028,{})
 def test_no_travel(self):
  with self.assertRaises(AssertionError):probe.guarded_client(Legacy)().send(63004,{})
 def test_join_wire_unchanged_trace_redacted(self):
  c=probe.guarded_client(Legacy)();payload={'accessToken':'synthetic-not-real'};self.assertTrue(c.send(63000,payload));self.assertEqual(c.actual,(63000,payload));self.assertEqual(c.send_trace[0]['payload']['accessToken'],'<redacted>')
 def test_pending_metadata_blocks_before_socket(self):
  with self.assertRaisesRegex(RuntimeError,'PENDING_no_socket'):probe.admit('nonexistent.json')
 def test_actual13_oracle_is_present(self):self.assertEqual(len(json.loads(Path(__file__).with_name('expected-checks.json').read_text())),13)
if __name__=='__main__':unittest.main()
