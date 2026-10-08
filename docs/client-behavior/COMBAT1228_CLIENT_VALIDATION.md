# Skill 1228 client integration

Status: bounded client integration, independently reviewed backend corrections, and final-binary actual-host visual verification passed. Complete source-faithful skill count remains 0 because original teacher/world and native-source completeness gates remain open.

## Source-unit correction

The source `teacher/skill_tree.lua` GB18030 lines96/98 labels floor(needExp/2) as `个铜钱`. Both raw balance and learning-cost labels now say 铜钱. The previous 银两 wording was incorrect; no monetary amount, conversion, teacher condition or server rule changed. The prior video and manifest are retained as historical evidence; the corrected real-rendered video replaces the same Library item, preserving its history. Five targeted assertions inspect the actual visible Godot label after a real server login and rendered frame.

## What is connected

The new, visibly labelled isolated QA entry sends actual 2080/2082/2083/2084/2085 requests and consumes actual 2081/2086/2087 packets. Learning/upgrade, ownership, costs, HP, source quote, shared frame and persistence status are server authority. The client neither heals on a timer nor invents replies, animations, effects or teacher placement.

Source passive1228 has no cast VFX. No active-skill cast presentation is added. The surrounding existing source character/map rendering remains unchanged. The original teacher's world binding remains unclosed. Suspend, resume and removal are NEW QA lifecycle controls, not original teacher menu options. Removal is not downgrade; no downgrade network command exists in the frozen host.

## Client boundaries

- Exact JSON object shapes reject missing, duplicate and unknown fields
- Responses correlate request ID, opcode, connection/authentication generation, selected actor generation and view epoch
- Closed/replaced views cannot be reopened by stale replies or unsolicited pushes
- Equal combat revisions protect learned/passive ownership; independent monotonic player revisions permit movement/rewards/equipment changes
- The legitimate max-level quote uses NextLevel0, disabled learning and zero costs
- Generic ActionResult packets use the strict existing boundary while combat requests are pending
- Escape closes the skill panel without leaving the character
- Entering the existing starter-story inventory/NPC UI retires the skill view

## Verification

`verification/client-units-r2/wire-report.json`: 86 pure production-envelope assertions.

`verification/client-units-r2/controller-report.json`: 25 production-controller assertions using explicitly synthetic boundary fixtures. These are not presented as real-host or visual evidence.

`verification/client-units-r2/build.log`: Debug build succeeds, zero compiler errors. Two NU1900 warnings reflect unavailable/read-only NuGet advisory cache; package vulnerability scanning is not claimed.

The pre-final hash check is retained in `verification/client-r1/frozen-backend-check.json`. Final recording verifies all214 backend/shared source entries and124 binaries against `verification/final-manifest.json` (SHA256 c4b322b69f2d5604cc05d99fe332bfc698533c36c725352929cb32929ebbcc80). The actual host DLL is3e42acab1d765f769eb4d782b7bb281108c50fb8ca34abc34016cc23a4a97d3f. All497 tracked source/DLL/manifest identities remain equal before and after the final recording.

Final backend evidence:191 real host assertions,46 creation regressions and1686 movement regressions pass. Its independent reviewer found no remaining P1/P2 within the reviewed scope; this does not claim original-world completeness. Client independent review confirms the four client fixes and no further bounded-scope blocker.

## Rendered evidence

The CUA-controlled cloud desktop runs the actual production BusinessHost with private throwaway fixture credentials. A separate QA scene performs only ordinary authentication/character selection and provides labelled lifecycle test buttons. Learning/suspend/resume/removal are actual visible production-client buttons operated with CUA. The recorder samples the engine viewport and preserves measured wall-time timestamps in an MP4; one black padding row permits even H264 dimensions. It never generates game states.

The first recording is retained as diagnostic evidence. It found a QA harness race: reauthentication was attempted before logout acknowledgement. The corrected harness waits for both authentication and logout-pending to clear. No gameplay/server logic was changed to fix the recorder. The first MP4 encoder failed on an odd737-pixel render height; a single padded black row resolved encoding.

A fresh private server-only profile was generated for the corrected recording. No existing saved character was edited back to a desired outcome. Private credentials, profiles and stores stay under restricted runtime paths and are excluded from publication.

## Final video

Deliver `verification/visual-client-copper-r1/skill1228-real-host.mp4`, not the pre-final recordings. SHA256 3999cf1f24400f8483913f0755213d45e86c88c14271ff0bc7b0ffff8dc48876;3,893,780bytes;H2641180×738;227.76seconds container duration. It contains623 actual sampled engine frames (624 encoded frames including the final held sample). The software renderer limits sampling to about2.7frames/second; no interpolation or invented cast animation is used.

Seventeen actual evidence checks pass (twelve lifecycle/real-host checks plus five actual rendered copper-unit assertions) in `verification/visual-client-copper-r1/evidence-checks.json`: unlearnedHP10,90,000XP/45,000铜钱 debit, shared-frameHP10→36, initial10→36→62, suspended ownership at62 through logout/relogin and cold restart, resume62→88, removal below maximum followed by no healing across later shared frames, no refund, and ordinary click-to-move followed by a valid skill-state reopen at combatRevision9/playerRevision14. Client and both host instances exit0. Fresh CUA inventory confirms no game window remains.

Decoded video pixels were reviewed at learning, cold-restored suspension and post-movement removal. The new isolated QA label and missing original teacher binding remain plainly visible. Original source passive1228 has no cast VFX; no replacement skill effect is added. The recorded ground movement uses the existing ordinary click-to-move path.

This video is a partial verification demonstration, not completed world deployment. It does not demonstrate a downgrade because no downgrade wire operation exists. Max-level and upgrade logic have automated host/client boundary evidence; the final video demonstrates level1 lifecycle.

## Open gates
- Original teacher/NPC world placement, full original source reachability and remaining native evidence gaps
- No direct-wire downgrade path; do not count removal as downgrade
