"""Self-contained synthetic rejection tests; not game-execution evidence."""
import copy,unittest
from verify_skill_ui_sequence import validate,validate_stage,validate_producer,COMPACT,SINGLE_LABELS,VIEWPORTS

def fixture():
    result=['synthetic_fixture','nine_slots_reuse_one_loaded_legacy_main_view']
    for ordinal,viewport in enumerate(VIEWPORTS):
        for i in range(1,10):
            result.extend([f'original_slot_in_safe_viewport_{i}',f'unbound_slot_disabled_{i}',f'original_slot_minimum_hit_area_{i}'])
            if i>1:result.append(f'compact_single_row_order_{i}')
        result.append(COMPACT)
        if ordinal:result.append(f'resize_preserves_original_slot_identities_({viewport[0]}, {viewport[1]})')
    result.extend(SINGLE_LABELS)
    return result

def stage():
    return dict(status='PASS',launched=True,exitCode=0,naturalReleaseBeforeCleanup=True,
                reason=None,firstError=None,firstHardLogDiagnostic=None,checks=1)

class SequenceTests(unittest.TestCase):
    def rejected(self, action):
        with self.assertRaises(AssertionError):action()
    def test_six_complete_groups(self):self.assertEqual(len(validate(fixture())),6)
    def test_missing_one(self):
        a=fixture();a.remove(COMPACT);self.rejected(lambda:validate(a))
    def test_extra_one(self):self.rejected(lambda:validate(fixture()+[COMPACT]))
    def test_wrong_label(self):
        a=fixture();a[a.index(COMPACT)]='other_layout';self.rejected(lambda:validate(a))
    def test_missing_slot(self):
        a=fixture();a.remove('original_slot_minimum_hit_area_9');self.rejected(lambda:validate(a))
    def test_wrong_resize(self):
        a=fixture();i=a.index('resize_preserves_original_slot_identities_(1280, 800)');a[i]='resize_preserves_original_slot_identities_(800, 1280)';self.rejected(lambda:validate(a))
    def test_repeated_single_label(self):self.rejected(lambda:validate(fixture()+[SINGLE_LABELS[0]]))
    def test_changed_producer(self):self.rejected(lambda:validate_producer(dict(Sha256='changed',Mvid='m',DiskMvid='m'),'expected','m'))
    def test_changed_mvid(self):self.rejected(lambda:validate_producer(dict(Sha256='s',Mvid='m',DiskMvid='changed'),'s','m'))
    def test_failed_stage_rejected(self):
        for ordinal in range(22):
            d=stage();d.update(step=ordinal,status='FAIL');self.rejected(lambda:validate_stage(d,'CHECK synthetic',lambda _:[]))
    def test_nonzero_stage(self):
        d=stage();d['exitCode']=1;self.rejected(lambda:validate_stage(d,'CHECK synthetic',lambda _:[]))
    def test_forced_cleanup_stage(self):
        d=stage();d['forcedCleanupRequested']=True;self.rejected(lambda:validate_stage(d,'CHECK synthetic',lambda _:[]))
    def test_hard_error_rejected(self):self.rejected(lambda:validate_stage(stage(),'ERROR: failure',lambda _:[1]))
    def test_valid_stage(self):validate_stage(stage(),'CHECK synthetic',lambda _:[])

if __name__=='__main__':unittest.main()
