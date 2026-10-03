import importlib.util,json,os,tempfile,unittest,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
s=importlib.util.spec_from_file_location('actor_initialization_verifier',ROOT/'tools/gs_actor_initialization/verify_elf.py')
v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to approved static input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))
RUNTIME=ROOT/'runtime/gs-foundation/actor-initialization/static-tests';RUNTIME.mkdir(parents=True,exist_ok=True)
class Tests(unittest.TestCase):
    def test_determinism(self):
        a=v.build(ELF,READER);self.assertEqual(a,v.build(ELF,READER))
        self.assertEqual(a,(ROOT/'docs/gs-foundation/actor-initialization/evidence/actor-initialization-contract.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=RUNTIME) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not approved ELF')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def corrupt(self,a):
        old=v.CHECKS[a];v.CHECKS[a]=('90',old[1])
        try:
            with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,READER)
        finally:v.CHECKS[a]=old
    def test_reset_scalar_widths(self):self.corrupt(0x5ffae6)
    def test_memset_extent(self):self.corrupt(0x5ffb25)
    def test_byte94_overwrite_after_zero(self):self.corrupt(0x5ffb3f)
    def test_npc_first_opaque_boundary(self):self.corrupt(0x5a998c)
    def test_kind_and_queue_sequence(self):self.corrupt(0x5a99b7)
    def test_heartbeat_zero_program_point(self):self.corrupt(0x5a9dd1)
    def test_template_frame_is_different_field(self):self.corrupt(0x5a989c)
    def test_template_kind_unsigned_byte(self):self.corrupt(0x5ad56b)
    def test_original_table_column2_default0(self):self.corrupt(0x5f70f0)
    def test_outer_world_arguments(self):self.corrupt(0x4cac05)
    def test_index_before_opaque_call(self):self.corrupt(0x5ae3fd)
    def test_player_latch(self):self.corrupt(0x4db0fe)
    def test_player_association_clear(self):self.corrupt(0x4db90a)
    def test_player_link_minus_one(self):self.corrupt(0x4dbd14)
    def test_direct_call_changed(self):
        old=v.CALLS[0x5a99a6];v.CALLS[0x5a99a6]=0
        try:
            with self.assertRaisesRegex(ValueError,'call mismatch'):v.build(ELF,READER)
        finally:v.CALLS[0x5a99a6]=old
    def test_whole_pure_function_hash(self):
        old=v.FUNCTIONS[0x5ffada];v.FUNCTIONS[0x5ffada]=(old[0],'0'*64)
        try:
            with self.assertRaisesRegex(ValueError,'function hash mismatch'):v.build(ELF,READER)
        finally:v.FUNCTIONS[0x5ffada]=old
    def test_inventory_fingerprint(self):
        old=v.INVENTORY_SHA256;v.INVENTORY_SHA256='0'*64
        try:
            with self.assertRaisesRegex(ValueError,'inventory artifact fingerprint'):v.build(ELF,READER)
        finally:v.INVENTORY_SHA256=old
    def test_explicit_boundaries(self):
        r=json.loads(v.build(ELF,READER));c=r['characterReset'];self.assertEqual(c['locationLastByteInclusive'],0xab)
        self.assertEqual(c['orderedWrites'][5],{'offset':0x70,'width':60,'value':'zero-fill'})
        self.assertEqual(c['orderedWrites'][6],{'offset':0x94,'width':1,'value':32})
        self.assertEqual(len(c['doesNotWrite']),4);self.assertFalse(c['finalWorldStateEstablished'])
        self.assertFalse(r['npcReset']['implemented']);self.assertFalse(r['templateInit']['implemented']);self.assertFalse(r['player']['implemented'])
        self.assertFalse(r['boundaries']['npcConstructorComplete']);self.assertFalse(r['boundaries']['heartbeatOrNetworkBinding'])
if __name__=='__main__':unittest.main(verbosity=2)
