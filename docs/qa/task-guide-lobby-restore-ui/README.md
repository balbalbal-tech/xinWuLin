# Production lobby + original saved task + explicit recovery UI

Fixed parent:c77170c3d7f434b502a56171d00a2f15f61c9114. This slice changes only
integration fixture/evidence, not production behavior. It closes a previously
untested boundary: real wire authentication and existing-character selection through
the production optional TLS lobby, actual same-stream MapJoin and task-channel
handoff, actual mouse-operated recovery UI and post-recovery TaskState inspection.
It does not install the independent movement reader beside this task reader.

The preparation remains the original actual Store/Core/Directory task fixture.
After closing its old owner, production TLS login must list/select the exact same
character. Ready must not restore automatically. Lobby disposal after one-way
handoff must leave the selected client alive. Recovery only appends the existing
owner binding; Active state,70XP, equipment, saved pose and all business records
remain exact. Inspection is readonly. Closing the server owner then cold-opening
must yield the exact bytes and a valid complete history.

The default entry, full Client/Host build, fresh-character wire leveling and full
moving-task playability are not claimed. In particular, the production stored-pose
Join cannot silently use the fixture's preparation movement callback.

## Verified result

Actual source build:0 warnings/errors. Full native integration run:exit0 in39.87
seconds, peak group RSS721076KiB/process719160KiB, bounded_failure=null. The original
120-second/1024MiB aggregate/768MiB process guard and shared lock were unchanged;
more than21GiB disk remained.86 formal dependency DLLs were rehashed unchanged
before execution. This is not a full Client or Host build. No failed/protected
attempt occurred in this slice. The generated probe/source manifest and complete
log are included; no private TLS key, binary or fixture save root is committed.
57 checks passed, including the exact production credential/list/select handoff,
no automatic restoration, idle cancellation without a frame, obsolete intent
rejection, mouse confirmation, single binding, unchanged70XP/pose/business state,
and exact cold-open history after actual server ownership teardown.
