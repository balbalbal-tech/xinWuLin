# Original NPC interaction sound i022 candidate

This independent candidate extends the reviewed NPC-facing v3 source only. It never edits that frozen package and is not published by this worker. Runtime verification results are recorded separately; preparing a test is not a test pass.

## Source recovery and proven scope

`jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8/CreatureController.cs:226–249` calls OnClickFunction, then base.OnClick. OnClickFunction performs the optional CanInteractive/function dispatch and separately plays `sound_i022` when IsNPC. Thus the source order is dispatch, sound, then facing. The source audio condition is broader than successful function dispatch, not a menu-reply sound and not a sound conditioned on a nonzero facing vector.

`jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72/Assets/Resources/MuAudioController.prefab:2080–2111` contains one sound_i022 clip item with no serialized Clip or ClipAudioName, no loop, gain1, no delay or random pitch/volume. Original AudioController.cs:1365–1367 fills the empty clip name with the catalog name; 1587–1618 loads that exact key as AudioClip. The Play(audioID) overload uses default gain1 and a listener-local point. MinTimeBetweenPlayCalls=0.1 is present in data, but the pinned AudioController playback path does not read it; this candidate adds no audio-name cooldown.

The exact original `Assets/OtherAssets/Audio/sound_i022.ogg` is 4664 bytes, Git blob c9f5def75d8550d2ce82af3010ffb5d0c832f74d, SHA256 853f3bfae84d75547fb45b00b33bda9649a69a59d69ea8f5304679b255170bc2. The complete 1092-entry original audio Git tree (not the 1000-entry truncated directory API listing) proves its path, unique exact basename and mode100644. Its meta GUID is ebd4e17ea2c316e43a27ee2a632da213 and records bundle21d393e51184e0201c112779dbf16bb7.bundle. All three Ogg pages have valid CRCs; the Vorbis stream is mono22050Hz, final granule768, duration approximately0.03482993s. Static identities are in evidence/SOURCE_VERIFIED.json.

The original packed Addressables catalog is not available in the inspected sources. The recovered jianxia2 Addressables implementation is a Resources.Load stub, and its complete Resources tree has no i022 resource. This stub is retained only as evidence of a recovery limitation. It is not evidence that original packed playback worked. The exact source key and exact named original asset support a clearly NEW Godot direct-path adapter, not a claim of original runtime catalog execution or native Unity acoustic parity.

## NEW admission and playback boundaries

The new sound shares the already-reviewed fresh valid NPC Open dispatch context and is invoked once synchronously before the existing facing call. State prefetch, invalid/stale/cancelled State, Open replies, same-ID travel retry and menu mutations do not trigger it. The reconstructed async State/preflight boundary and implemented/currently contactable NPC gate remain narrower than original IsNPC; unimplemented NPC clicks are still silent and gain no network capability.

BusinessMain's existing known-death fence is used at admission. No new death watermark is created. AdventureView's real identity/map/current-target/fatal/recovery barriers and the ActorView direction-owner barrier also apply. Audio is independent of the success of applying a heading: a zero planar direction can still sound, while missing audio cannot prevent a valid Open or turn. Sound is never attempted by a frame timer or retained-heading predicate.

One lazily-created effects-only GameAudio instance belongs to each AdventureView, and one reusable SourceNpcClick AudioStreamPlayer belongs to it. A later distinct click restarts this one short voice; overlapping native AudioToolkit polyphony is not reproduced. The channel uses the existing GameAudio effect gain−13dB, pitch1 and Master bus. No legacy music or ambient loop is started in the Business scene. The current Business HUD has no functioning volume/mute control; Master bus settings apply, and programmatic GameAudio Muted/ToggleMute behavior is retained. This candidate does not claim to add a usable HUD mute button or alter the separately-owned skill sounds.

Map clear and actor tree exit stop sound immediately. A current-context predicate also retires any sound after identity, movement or target invalidation. Tree exit subscriptions are removed idempotently, including same-frame removal/reentry. Map replacement reuses the same audio owner and preserves its Muted state. GameAudio.StopAudio and exit detach the stream and dispose its cached resource. No player, sound, subscription or historical request is reactivated on reentry.

The resource path is fixed to res://assets/audio/sound_i022.ogg. Reads are bounded at1MiB, validate a basic Ogg header, then use the actual Godot decoder. Missing/invalid resources fail only presentation. There is no generated fallback, borrowed combat audio, new gameplay authority or runtime content-hash lock.

## Integration and ownership

Production files:
- client/World/GameAudio.cs: effects-only initialization; null-safe mute; new sound cleanup
- client/World/GameAudio.NpcInteraction.cs: one-shot source loader/player and owner retirement
- client/Business/AdventureView.NpcInteractionAudio.cs: one persistent owner per view
- client/Business/AdventureView.NpcFacing.cs: same-context sound before facing
- client/Business/AdventureView.cs: DropHeld stops the owned voice
- client/World/ActorView.NpcFacing.cs: expose the existing direction-lock eligibility without changing it

The fresh dispatch signature FaceDispatchedNpc(key) is unchanged. The separately-owned Quest283OpenDispatched partial hook can continue calling it once after a genuinely fresh Open send. No Quest283 hook, server protocol, old skill lhq/jyt mapping, GS35/36 stage logic, input routing, camera or movement code is changed.

The historical main asset tree already lists the identical sound_i022 blob. Publication must check the newest remote tree and use it as an exact existing dependency if unchanged; do not upload or overwrite a duplicate asset. The local independent runtime restored the missing bytes to test the sparse recovered checkout.

## Validation

Requires the existing .NET8/Godot4.6.3 Mono toolchain. `run-checks.sh` creates fresh output, pins final source identities, builds normally, and runs component and native suites plus existing relevant regressions. It rejects Godot ERROR/SCRIPT ERROR/FAILED output and ObjectDB leak warnings. Resources altered for unavailable-source tests are isolated runtime copies; the shipped asset is never mutated.

For an ordinary checkout, build client/Jianxia2.Client.csproj, then invoke Godot --headless --audio-driver Dummy --path client with res://QA/NpcInteractionAudioComponentProbe.tscn and res://QA/NpcInteractionAudioProbe.tscn, each with NPC_AUDIO_OUTPUT set to a fresh writable report directory. The candidate runner additionally provides the recorded managed cloud toolchain, measured RSS limits and isolated fault-fixture copies.

The component suite exercises the real decoder/player, mute, same-frame owner exit/reentry, natural completion, cleanup, one-player reuse and legacy default GameAudio channels/combat behavior. The legacy BGM default startup call is source-checked; sparse local inputs lack the default music file, so audible BGM playback is not established by that fixture. Native tests use source models/map, controlled valid authority fixtures and actual loopback TCP, including real Ordinary/Active/World death ingress. Their nearby NPC positions intentionally isolate the interaction; these are not live Host transaction acceptance. Dummy audio proves decoding and playback lifecycle, not what a user hears. Original Unity/GS binaries are not executed.

The final component lifecycle contract separates application ownership from deferred resource collection. Synchronous non-inlined QA observers retain only weak wrappers and value IDs. Stop, mute and Finished must clear playback, stream, callback and actor/target ownership. StopAudio and tree exit must additionally clear the cached source and dispose its held wrapper; tree exit alone need not free a Node because reentry is supported. Final QueueFree must invalidate every observed owner/player/actor/target Node. Natural source-ID states are recorded without assuming destruction within two seconds. One explicitly counted QA-only GC/finalizer phase then verifies no remaining native IDs in this three-source batch. This is not a production cleanup strategy, natural immediate-destruction guarantee or global leak proof. No GC or Unreference was added to production.

Unavailable-source component fixtures allocate zero NPC sources and zero players, and therefore make no vacuous source-retirement claim. Missing-source native tests separately prove valid Open/facing remains possible. Malformed and oversize fixtures test early format/size rejection; they do not claim deep corrupted-Ogg decoder failure coverage.

Early final-r1/r2 functional passes had ObjectDB warnings and are not final acceptance. Final-r3/r4 failed overstrict retirement assertions; their logs are retained. R5 diagnostic source binding explicitly corrects an outdated proposal hash using the actual compiler Portable PDB document hashes and executed source snapshots. No failed or diagnostic run is relabeled as final acceptance.

No implementation claim is complete until recorded final build/runtime results and independent review are attached. No GitHub push has been made by this worker.
