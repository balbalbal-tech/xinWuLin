import copy
import json
import tempfile
import unittest
from pathlib import Path
import zhanmo_wire_contract as c

# These tiny Python-only vectors test rejection logic. They are never exported as
# actual gameplay receipts or used by the C# normal-wire scene.
def prepared():
    with tempfile.TemporaryDirectory() as d:
        root=Path(d)
        for p in c.SOURCES:
            (root/p).parent.mkdir(parents=True,exist_ok=True);(root/p).write_bytes(b"unit-test-source")
        (root/"unit-test.dll").write_bytes(b"unit-test-not-a-runtime-producer")
        return c.prepare(root,root/"unit-test.dll")

def frame(n,age,pending,dead=False,finished=False):
    poses=[dict(sourcePath="test/bone"+str(i),position=[0,0,0],rotation=[0,age,0,1],scale=[1,1,1],positionError=0,rotationError=0,scaleError=0) for i in range(41)]
    return dict(moment="frame",frame=n,ticks=n,canonical=dict(saved=True,targetHp=0 if dead else 100,targetRevision=2),
        target=dict(Dead=dead and not pending),module=dict(Age=age,CastDue=not pending),adapter=dict(pending=pending,chant=1,impact=0,hurt=0 if pending or dead else 1,death=0 if pending else int(dead),damageText=0 if pending else 1,missText=0,sounds=1),
        lastResult=dict(operationId="unit-operation",sourceClientSkillId=11036,FeedbackDeferred=pending,TargetReactionPlayed=not pending and not dead,TargetDeathPlayed=not pending and dead),
        animation=None if finished else dict(Finished=False,Age=age,BoundTrackCount=123,trackPoses=poses),
        geometry=dict(meshMatchesObservedGeometry=True,realVertices=90,realIndices=348,vertices=[[0,0,0]]*90,indices=[0]*348))

def witness(dead=False):
    rows=[frame(1,.1,True,dead),frame(2,.5,True,dead),frame(3,.7,False,dead),frame(4,1.1,False,dead,True)]
    return dict(schema="gs24-native-wire-witness-v1",status="PASS",error=None,complete=True,preCastPendingObserved=True,preCastNoFeedback=True,feedbackDueObserved=True,poseMatchesSource=True,sourceGeometryObserved=True,soundNodeObserved=True,animationNatural=True,animationInvalid=True,trailNatural=True,soundFinished=True,soundExited=True,frames=rows,frameCount=len(rows),events=[dict(kind=k) for k in ("sampler_added","trail_added","sound_added","sound_finished")]+[dict(kind="sampler_exiting",details=dict(natural=True,Age=1)),dict(kind="sound_exiting",details=dict(finished=True))])

def point(x, z, y=0):
    return dict(X=x, Y=y, Z=z)

def mock_movement():
    # Pure mock geometry: two orthogonal segments, not a real-map topology claim.
    destination = point(3, 4)
    return [dict(moment="original_navigation_plan", navigationSha=c.NAVIGATION_SHA,
                 origin=point(0, 0), destination=destination,
                 path=[point(3, 0), destination], pathLength=7,
                 maximumWaypoints=256, maximumPathLength=256),
            dict(moment="after_ground_release", chosen=copy.deepcopy(destination)),
            dict(moment="saved_stop", Saved=True, Moving=False, distance=1.2,
                 position=copy.deepcopy(destination))]

def full_result(miss=False):
    p=prepared();target_before=dict(EntityId=105004,Generation=1,Revision=1,Hp=100)
    target_after=dict(EntityId=105004,Generation=1,Revision=2,Hp=100 if miss else 0)
    before=dict(ActorRevision=1,PlayerRevision=1,Revision=1,Hp=3000,Mana=70,Stamina=100,target=target_before)
    after=dict(ActorRevision=2,PlayerRevision=2,Revision=2,Hp=2999 if miss else 3000,Mana=69,Stamina=99,target=target_after)
    kinds=["Cast","Miss","Retaliation","Completed"] if miss else ["Cast","Damage","Hurt","Death","Completed"]
    events=[dict(EventId=i+1,Kind=k,OperationId="unit-operation",SkillId=24,SkillLevel=1,TargetId=105004,TargetGeneration=1,Damage=0 if miss else 100,HpBefore=100,HpAfter=target_after["Hp"]) for i,k in enumerate(kinds)]
    saved=dict(operationId="unit-operation",LastCombatVisualCaptureReason="context_captured",LastCombatVisualCaptureSkillId=24,before=before,after=after,events=events)
    w=witness(not miss)
    if miss:
        for row in w["frames"]:
            if not row["adapter"]["pending"]:
                row["adapter"].update(hurt=0,death=0,damageText=0,missText=1)
                row["lastResult"].update(TargetReactionPlayed=False,TargetDeathPlayed=False)
    ops=[dict(Action=a,OperationId="unit-operation" if a=="cast-skill" else str(i),SkillId=24 if a=="cast-skill" else 0,SkillLevel=1,TargetId=105004,TargetGeneration=1) for i,a in enumerate(c.ACTIONS)]
    r=dict(schema="gs24-wire-live-result-v1",status="PASS",error=None,inputsVerifiedAtEnd=True,nativeTown=True,nativeField=True,returned=True,loggedOut=True,savedObserved=True,pollObserved=True,cleanupComplete=True,
        cleanupEvidence=dict(Passed=True,Error=None,Retired=True,LoadsQuiescent=True,ConnectionClosed=True,MainFreed=True,AdventureFreed=True,StationFreed=True,UiFreed=True,AdventureLoads=0,StationLoads=0),
        observerFailure=None,inputDiagnosticFailure=None,prepared=dict(ManifestSha256="0"*64,TargetEntityId=105004),producer=dict(Sha256=p["producerSha256"],Mvid="test",DiskMvid="test"),
        scope=dict(actualHostTcp=True,normalMain=True,oneContinuousClient=True,syntheticSaved=False,directAdapterPlay=False,manualSourceClock=False,pixelsReviewed=False,audibilityTested=False,originalFormulaClaimed=False,wireTraceClaimed=False),
        stages=[dict(name=name,ordinal=i) for i,name in enumerate(c.STAGES)],operations=ops,businessMutations=8,
        inputGestures=[dict(label=label,physicalDownCount=1,downStarted=True,returned=True) for label in ("ground_move","target_selection","gs24_original_hud")],
        movementRows=mock_movement(),selectionRows=[dict(downs=1,commandsBefore=5,commandsAfter=5,movesBefore=1,movesAfter=1,pendingAttack=False)],
        savedRows=[saved],witness=w,missed=miss,damage=0 if miss else 100)
    return p,r

class ContractTests(unittest.TestCase):
    def test_lethal_hit_must_not_report_hurt(self):
        p,r=full_result();r["witness"]["frames"][2]["adapter"]["hurt"]=1
        with self.assertRaisesRegex(c.Rejected,"hit_miss_feedback"):c.validate_result(r,p,"0"*64)
    def test_lethal_hit_must_not_report_hurt_reaction(self):
        p,r=full_result();r["witness"]["frames"][2]["lastResult"]["TargetReactionPlayed"]=True
        with self.assertRaisesRegex(c.Rejected,"reaction_death_priority"):c.validate_result(r,p,"0"*64)
    def test_nonlethal_hit_keeps_original_hurt(self):
        w=witness(False)
        result=c.validate_witness(w,dict(after=dict(target=dict(Hp=100,Revision=2)),events=[dict(Kind="Damage")]),"unit-operation")
        self.assertTrue(result["hitObserved"]);self.assertFalse(result["canonicalDeathBeforeVisual"])
    def test_full_result_hit_accepted(self):
        p,r=full_result();self.assertTrue(c.validate_result(r,p,"0"*64)["hitObserved"])
    def test_full_result_miss_accepted_without_retry(self):
        p,r=full_result(True);self.assertFalse(c.validate_result(r,p,"0"*64)["hitObserved"])
    def test_full_miss_faked_hit_feedback_rejected(self):
        p,r=full_result(True);r["witness"]["frames"][2]["adapter"]["hurt"]=1
        with self.assertRaisesRegex(c.Rejected,"hit_miss_feedback"):c.validate_result(r,p,"0"*64)
    def test_unknown_outcome_retry_rejected(self):
        p,r=full_result();r["inputGestures"][-1]["physicalDownCount"]=2
        with self.assertRaisesRegex(c.Rejected,"one_down"):c.validate_result(r,p,"0"*64)
    def test_reordered_stage_rejected(self):
        p,r=full_result();r["stages"][5],r["stages"][6]=r["stages"][6],r["stages"][5]
        with self.assertRaisesRegex(c.Rejected,"stage_order"):c.validate_result(r,p,"0"*64)
    def test_unfreed_owned_controller_rejected(self):
        p,r=full_result();r["cleanupEvidence"]["MainFreed"]=False
        with self.assertRaisesRegex(c.Rejected,"actual_owned_cleanup"):c.validate_result(r,p,"0"*64)
    def test_prepare_has_no_live_claim(self):
        p=prepared();c.check_prepared(p);self.assertEqual(p["orderedActions"],c.ACTIONS);self.assertTrue(all(v is False for v in p["claims"].values()))
    def test_exact_prepared_shape(self):
        p=prepared();p["retryUntilHit"]=True
        with self.assertRaisesRegex(c.Rejected,"exact_keys"):c.check_prepared(p)
    def test_action_reorder_rejected(self):
        p=prepared();p["orderedActions"]=list(reversed(c.ACTIONS))
        with self.assertRaisesRegex(c.Rejected,"prepared_order"):c.check_prepared(p)
    def test_missing_skill_mapping_rejected(self):
        p=prepared();p["sourceClientSkillId"]=0
        with self.assertRaisesRegex(c.Rejected,"sourceClientSkillId"):c.check_prepared(p)
    def test_bool_not_integer(self):
        p=prepared();p["level"]=True
        with self.assertRaisesRegex(c.Rejected,"prepared_level"):c.check_prepared(p)
    def test_duplicate_keys_rejected(self):
        with self.assertRaisesRegex(c.Rejected,"duplicate"):c.strict_load('{"status":"FAIL","status":"PASS"}')
    def test_nonfinite_rejected(self):
        with self.assertRaisesRegex(c.Rejected,"nonfinite"):c.strict_load('{"time":NaN}')
    def test_credentials_rejected_recursively(self):
        with self.assertRaisesRegex(c.Rejected,"sensitive"):c.clean({"data":[{"password":"never"}]})
    def test_witness_death_hold_accepted(self):
        r=c.validate_witness(witness(True),dict(after=dict(target=dict(Hp=0,Revision=2)),events=[]),"unit-operation")
        self.assertTrue(r["canonicalDeathBeforeVisual"])
    def test_witness_early_death_rejected(self):
        w=witness(True);w["frames"][0]["target"]["Dead"]=True
        with self.assertRaisesRegex(c.Rejected,"early_native"):c.validate_witness(w,dict(after=dict(target=dict(Hp=0,Revision=2)),events=[]),"unit-operation")
    def test_delayed_canonical_hp_rejected(self):
        w=witness(True);w["frames"][0]["canonical"]["targetHp"]=100
        with self.assertRaisesRegex(c.Rejected,"canonical_hp_updated"):c.validate_witness(w,dict(after=dict(target=dict(Hp=0,Revision=2)),events=[]),"unit-operation")
    def test_missing_frame_rejected(self):
        w=witness();w["frames"][2]["frame"]=5
        with self.assertRaisesRegex(c.Rejected,"every_process"):c.validate_witness(w,dict(after=dict(target=dict(Hp=100,Revision=2)),events=[]),"unit-operation")
    def test_constant_pose_rejected(self):
        w=witness()
        for r in w["frames"]:
            if r["animation"]:
                for p in r["animation"]["trackPoses"]:p["rotation"]=[0,0,0,1]
        with self.assertRaisesRegex(c.Rejected,"pose_progressed"):c.validate_witness(w,dict(after=dict(target=dict(Hp=100,Revision=2)),events=[]),"unit-operation")
    def test_fake_impact_rejected(self):
        w=witness();w["frames"][2]["adapter"]["impact"]=1
        with self.assertRaisesRegex(c.Rejected,"fabricated_impact"):c.validate_witness(w,dict(after=dict(target=dict(Hp=100,Revision=2)),events=[]),"unit-operation")
    def test_missing_natural_sound_rejected(self):
        w=witness();w["events"]=[e for e in w["events"] if e["kind"]!="sound_finished"]
        with self.assertRaisesRegex(c.Rejected,"sound_natural"):c.validate_witness(w,dict(after=dict(target=dict(Hp=100,Revision=2)),events=[]),"unit-operation")
    def test_admission_or_fail_never_live_pass(self):
        p=prepared()
        for status in ("PREPARED_NOT_RUN","ADMITTED","FAIL","ADMISSION_ONLY_PASS"):
            with self.assertRaisesRegex(c.Rejected,"live_result_not_pass"):
                c.validate_result(dict(schema="gs24-wire-live-result-v1",status=status),p,"0"*64)
    def test_no_mutating_fixture_shortcuts(self):
        root=Path(__file__).resolve().parents[1]/"client/QA"
        # Independent node/scheduling mock fixtures intentionally use fake inputs.
        # The real-wire fixtures alone must satisfy these unchanged prohibitions.
        files=[root/name for name in ("BusinessMain.ZhanmoWireLiveProbe.cs", "ZhanmoWireContract.cs", "ZhanmoWireLiveProbe.cs", "ZhanmoWireWitness.cs")]
        for path in files:self.assertTrue(path.is_file(),str(path))
        text="\n".join(path.read_text() for path in files)
        for banned in ("QaBeginCombatVisual(","QaCombatVisualReply(","new CombatTestReply", "new CombatTestState", ".Play(batch", "Authenticate(", "SetBonePose", ".Advance(delta)"):
            self.assertNotIn(banned,text)
        self.assertIn('GetViewport().PushInput(down,true)',text)
        self.assertIn('Named<LineEdit>("RegistrationUsername")',text)
        self.assertIn('ReadBoundPose(group.Key)',text)
        self.assertIn('physicalDowns==0)continue',text)
    def test_scene_uses_normal_main(self):
        root=Path(__file__).resolve().parents[1]/"client/QA"
        text=(root/"ZhanmoWireLiveProbe.cs").read_text()
        self.assertLess(text.index('ZhanmoWireContract.Load('),text.index('_main=new BusinessMain()'))
        self.assertNotIn('WantedEnvelopeProbeOnly = true',text)

class NavigationContractTests(unittest.TestCase):
    """Synthetic reader vectors only; these never establish live gameplay."""
    def test_mock_bent_path_accepted_without_direct_segment_requirement(self):
        c.validate_navigation(mock_movement())

    def test_missing_or_duplicate_plan_rejected(self):
        for rows in (mock_movement()[1:], mock_movement()+[mock_movement()[0]]):
            with self.subTest(rows=len(rows)), self.assertRaisesRegex(c.Rejected, "one_original_navigation_plan"):
                c.validate_navigation(rows)

    def test_wrong_navigation_sha_rejected(self):
        rows=mock_movement();rows[0]["navigationSha"]="0"*64
        with self.assertRaisesRegex(c.Rejected,"original_navigation_sha"):c.validate_navigation(rows)

    def test_plan_exact_shape_required(self):
        for key in ("path", "inventedTopologyPass"):
            rows=mock_movement()
            if key=="path":del rows[0][key]
            else:rows[0][key]=True
            with self.subTest(key=key), self.assertRaisesRegex(c.Rejected,"plan_exact_keys"):c.validate_navigation(rows)

    def test_original_limits_required(self):
        for key in ("maximumWaypoints", "maximumPathLength"):
            for value in (255, 257, 256.0, True):
                rows=mock_movement();rows[0][key]=value
                with self.subTest(key=key,value=value), self.assertRaisesRegex(c.Rejected,"original_limits"):c.validate_navigation(rows)

    def test_path_count_bounded(self):
        for path in ([], [point(3,4)]*257, {"0":point(3,4)}):
            rows=mock_movement();rows[0]["path"]=path
            with self.subTest(path_type=type(path).__name__,count=len(path)), self.assertRaisesRegex(c.Rejected,"waypoint_bound"):c.validate_navigation(rows)

    def test_vector_shapes_and_finite_numbers_required(self):
        for value in ([3,0,4], {"X":3,"Z":4}, point(True,4), point("3",4), point(float("inf"),4), point(float("nan"),4), point(10**1000,4)):
            rows=mock_movement();rows[0]["path"][0]=value
            with self.subTest(value=value), self.assertRaisesRegex(c.Rejected,"vector_shape|finite_coordinates"):c.validate_navigation(rows)

    def test_all_ground_vectors_have_zero_y(self):
        for location in ("origin", "destination", "path", "chosen", "position"):
            rows=mock_movement()
            vector=rows[0]["path"][0] if location=="path" else rows[1][location] if location=="chosen" else rows[2][location] if location=="position" else rows[0][location]
            vector["Y"]=.01
            with self.subTest(location=location), self.assertRaisesRegex(c.Rejected,"ground_y_zero"):c.validate_navigation(rows)

    def test_path_end_matches_recorded_destination(self):
        rows=mock_movement();rows[0]["path"][-1]=point(3,4.01)
        with self.assertRaisesRegex(c.Rejected,"last_waypoint_destination"):c.validate_navigation(rows)

    def test_length_recomputed_including_origin_and_every_segment(self):
        for length in (4, 5, 7.01):
            rows=mock_movement();rows[0]["pathLength"]=length
            with self.subTest(length=length), self.assertRaisesRegex(c.Rejected,"recomputed_path_length"):c.validate_navigation(rows)

    def test_length_value_bounded_and_finite(self):
        for length in (0,-1,257,True,float("inf"),float("nan"),"7"):
            rows=mock_movement();rows[0]["pathLength"]=length
            with self.subTest(length=length), self.assertRaisesRegex(c.Rejected,"path_length_bound"):c.validate_navigation(rows)

    def test_recomputed_distance_cannot_exceed_limit(self):
        rows=mock_movement();rows[0]["origin"]=point(-260,0);rows[0]["pathLength"]=256
        with self.assertRaisesRegex(c.Rejected,"recomputed_path_length"):c.validate_navigation(rows)

    def test_destination_matches_real_click_and_stop(self):
        for index,key,reason in ((1,"chosen","real_click"),(2,"position","saved_stop")):
            rows=mock_movement();rows[index][key]=point(3,4.03)
            with self.subTest(key=key), self.assertRaisesRegex(c.Rejected,reason):c.validate_navigation(rows)

    def test_exactly_one_release_and_stop(self):
        for index in (1,2):
            for duplicate in (False,True):
                rows=mock_movement()
                if duplicate:rows.append(copy.deepcopy(rows[index]))
                else:del rows[index]
                with self.subTest(index=index,duplicate=duplicate), self.assertRaisesRegex(c.Rejected,"one_release_and_stop"):c.validate_navigation(rows)

    def test_valid_single_and_maximum_waypoint_count(self):
        for count in (1,256):
            rows=mock_movement();rows[0]["path"]=[point(3,4)]*count;rows[0]["pathLength"]=5
            with self.subTest(count=count):c.validate_navigation(rows)

    def test_recorded_tolerances_accept_small_roundoff(self):
        rows=mock_movement();rows[0]["path"][-1]=point(3,4.00001);rows[0]["pathLength"]=7.00002
        rows[1]["chosen"]=point(3,4.001);rows[2]["position"]=point(3,3.999)
        c.validate_navigation(rows)

    def test_v1_single_move_and_cast_unchanged(self):
        p=prepared();self.assertEqual(p["schema"],"gs24-wire-prepared-v1")
        self.assertEqual(p["limits"],dict(casts=1,groundMoves=1,frames=2048,secondsAfterDown=8))
        self.assertNotIn("approachWaypoints",p)

    def test_raw_result_join_for_navigation_gestures_and_selection(self):
        for changed in (None,"movementRows","inputGestures","selectionRows"):
            with self.subTest(changed=changed), tempfile.TemporaryDirectory() as directory:
                root=Path(directory);p,r=full_result();blob=json.dumps(p).encode();sha=c.digest(blob)
                r["prepared"]["ManifestSha256"]=sha
                observed={key:copy.deepcopy(r[key]) for key in ("operations","savedRows","stages","witness","movementRows","inputGestures","selectionRows")}
                observed["schema"]="gs24-wire-raw-v1"
                if changed:observed[changed][0]["rawOnlyAlteration"]=True
                admission=dict(status="ADMITTED",validatedBeforeControllerCreated=True,businessControllerCreated=False,businessMutations=0,prepared=dict(ManifestSha256=sha))
                (root/"prepared.json").write_bytes(blob)
                for filename,value in (("admission.json",admission),("raw-observations.json",observed),("RESULT.json",r)):
                    (root/filename).write_text(json.dumps(value))
                if changed:
                    with self.assertRaisesRegex(c.Rejected,"raw_preassert_result_consistency"):c.read_directory(root,root/"prepared.json")
                else:self.assertEqual(c.read_directory(root,root/"prepared.json")["status"],"PASS")

if __name__ == '__main__':unittest.main()
