import importlib.util,json,os,tempfile,unittest
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
spec=importlib.util.spec_from_file_location('session_verifier',ROOT/'tools/gs_session_routing/verify_elf.py')
v=importlib.util.module_from_spec(spec);spec.loader.exec_module(v)
if not os.environ.get('GS_ELF'):raise RuntimeError('Set GS_ELF to the approved ELF input')
ELF=Path(os.environ['GS_ELF']);READER=Path(os.environ.get('GS_NETWORK_VERIFIER',ROOT/'tools/gs_network/verify_elf.py'))

class SessionEvidenceTests(unittest.TestCase):
    def test_deterministic_evidence(self):
        actual=v.build(ELF,READER)
        self.assertEqual(actual,v.build(ELF,READER))
        self.assertEqual(actual,(ROOT/'docs/gs-foundation/session-routing/evidence/session-routing.json').read_text())
    def test_wrong_elf(self):
        with tempfile.TemporaryDirectory(dir=ROOT) as d:
            p=Path(d)/'inert.bytes';p.write_bytes(b'not the approved input')
            with self.assertRaisesRegex(ValueError,'unrecognized ELF SHA'):v.build(p,READER)
    def corrupt(self,address):
        old=v.CHECKS[address];v.CHECKS[address]=('90',old[1])
        try:
            with self.assertRaisesRegex(ValueError,'instruction mismatch'):v.build(ELF,READER)
        finally:v.CHECKS[address]=old
    def test_length_narrowing(self):self.corrupt(0x486933)
    def test_nonzero_reference_is_not_player_existence(self):self.corrupt(0x486a9a)
    def test_skips_return_one(self):self.corrupt(0x4874c4)
    def test_ordinary_raw_marker(self):self.corrupt(0x4b9ed6)
    def test_ordinary_raw_flags(self):self.corrupt(0x4d49c7)
    def test_entity_link_only_nonnegative(self):self.corrupt(0x648694)
    def test_registry_signed_bounds(self):self.corrupt(0x4d4f47)
    def test_alternate_opcode_gate(self):self.corrupt(0x64875b)
    def test_cached_frame_writer(self):self.corrupt(0x4538cd)
    def test_core_frame_return(self):self.corrupt(0x67b81f)
    def test_frame_deadline_add(self):self.corrupt(0x49c3eb)
    def test_signed_deadline_expiration(self):self.corrupt(0x453afa)
    def test_ownership_query_default_zero(self):self.corrupt(0x67557d)
    def test_state_table(self):
        old=v.STATE_TARGETS;v.STATE_TARGETS=list(reversed(old))
        try:
            with self.assertRaisesRegex(ValueError,'router branch table mismatch'):v.build(ELF,READER)
        finally:v.STATE_TARGETS=old
    def test_type_predicate_slot(self):
        old=v.VTABLES['_ZTV7KPlayer'];v.VTABLES['_ZTV7KPlayer']=(old[0],old[1],{8:0,24:old[2][24]})
        try:
            with self.assertRaisesRegex(ValueError,'type predicate vtable slot mismatch'):v.build(ELF,READER)
        finally:v.VTABLES['_ZTV7KPlayer']=old
    def test_time_import_call(self):
        old=v.CALLS[0x49bdad];v.CALLS[0x49bdad]=0
        try:
            with self.assertRaisesRegex(ValueError,'call mismatch'):v.build(ELF,READER)
        finally:v.CALLS[0x49bdad]=old
    def test_contract_separates_return_dispatch_and_authentication(self):
        p=json.loads(v.build(ELF,READER))
        self.assertTrue(all(x['authenticationVerdict']=='NOT_ESTABLISHED' for x in p['routingOutcomes']))
        silent=[x for x in p['routingOutcomes'] if x['dispatchDisposition']=='not attempted']
        self.assertTrue(len(silent)>=3 and all(x['functionReturn']==1 for x in silent))
        self.assertFalse(p['entityPredicates']['ordinary']['comparesAssociationWithCurrentLinkId'])
        self.assertFalse(p['maintenanceOwnershipBoundary']['samePacketAdmissionCheck'])
        self.assertEqual(p['maintenanceOwnershipBoundary']['existingPlayerField'],0x2fc)
        self.assertEqual(p['maintenanceOwnershipBoundary']['reference0OrMissingPlayerResult'],0)
        self.assertEqual(p['timeEvidenceUpgrade']['initialDeadlineAdd'],90)
        self.assertEqual(p['timeEvidenceUpgrade']['activityFrameRecordOffset'],0x38)
        self.assertEqual(p['timeEvidenceUpgrade']['wallClockRecordOffset'],0x40)
        self.assertFalse(p['candidatePureSubset']['implemented'])
        self.assertFalse(p['inputContract']['rawEnvelopeInputAllowed'])
        self.assertTrue(p['boundaries']['allPayloadsRemainUnverifiedAndUndispatchable'])

if __name__=='__main__':unittest.main(verbosity=2)
