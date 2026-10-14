# Direct mobile movement: source locomotion animation

## Cause and fix
The mobile view positions its native ActorView directly with UpdateState(..., snap:true).
It has neither snapshot nor prediction motion buffer. ActorView's source animation
selector was gated exclusively by those buffers, so its logical "run" selected the
old provisional glTF alias instead of the recovered source Run state.

The view now enables an idempotent animation-only selection flag before presenting
motion. It reuses the existing body/equipment selector. First activation invalidates
only cached idle/run aliases; subsequent frames do not restart the animation.
Skills, hurt/death and training aliases are untouched. No second movement buffer,
speed, position, protocol, timer, path, or authority change is introduced.

## Original basis
Original client: balbalbal-tech/jian2Code at
28a9d045635b830e32b03ef55364de13c1c4f6d8:
- Unit.cs 744–756: moving/turning requests STATE_ID.Run.
- STATE_ID.cs: Normal_Stand=0, Walk=2, Run=3.
- AnimationComponent.cs 310–316: Run/Walk/stand loop.
- AnimationComponent.cs 350–409: weapon Get3rdClass, walk flag 22/2048,
  body*10000 + weaponThirdClass*100 + state, then play basic_actions entry.name.

This patch reuses the already recovered finite selector and exported assets, rather
than deriving animation names from English. In particular Run uses k_walk_m1/w1
unarmed, d_walk_m1/w1 for the supported sword/blade variants, and c_walk_m1 for
male staff. Existing female staff row 20903 is empty and retains its explicit
diagnostic/unarmed fallback; no missing original animation is invented.
Full original walk-toggle/other weapon/state support is outside this fix.

Reconstruction baseline: balbalbal-tech/xinWuLin at
5b9cb988e1f0629380c1727dc102c7c8fa31f1cf.
tools/avatar-locomotion/export_verified_states.py pins Run state 3 to k_walk and
preserves the actual 0.6333334-second legacy curve cycle, without padding to 1 second.
client/World/EquippedLocomotionClips.cs retains source Duration and linear looping.
Original animation asset manifest pins jianxia2 commit
10997606fbcb870f23762487239e6a5fa9f7db72.

Local male glTF metadata confirms:
- old run: Assets/Resources/s_move_m1.anim, 1 second.
- selected locomotion_run: Assets/Resources/k_walk_m1.anim, Run/10003,
  weaponThirdClass 0, loop true, 0.6333334 seconds.
The female asset was not locally rendered/inspected in this check.

## Validation and local acceptance
tests/MobileRunAnimation compiles the real selector and animation-only configuration
against explicitly labeled engine-boundary doubles. It checks both bodies, supported
weapon selection, idle/run, repeat configuration without loop restart, unchanged
buffered/legacy behavior and nonlocomotion actions. It is not a rendering test.
Godot client Debug and ExportRelease must also compile successfully.

Local acceptance: start the existing repeated experiment client/server, click a
destination unarmed and with supported equipped weapons, confirm source running
cycle continues without restarting on each frame, stops to idle on arrival, and
position/speed remain the already validated behavior. No video or physical-client
animation acceptance is claimed by the automated checks.
