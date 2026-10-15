# Remote prototype900 Run animation rate

The existing remote Player82/84 snapshot now projects raw F32 slot9 to the same Actor. The fixed original AnimationComponent.PlayAnim505–512 computes Run speed as `1f + (rawF32[9] - prototype.speedWalk)`, in that order. Original char_prototype900 has speedWalk2.0; its independent appearance1011 is not used as a prototype. The source worlddb SHA is53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7. This is the already admitted900 domain.

Only remote Run uses the derived rate. Walk, Idle and other Actor states use their existing default1. Direct skill/training Play calls also keep their default1, since this change uses per-play customSpeed rather than global SpeedScale. There is no positive clamp: zero freezes and negative rates reverse the current loop. Existing ingress still rejects nonfinite/negative movement speed, independently of a derived animation rate that can be zero or negative.

Unchanged animation alias and rate return without Play. A changed rate for the same alias updates customSpeed with zero self-blend and retains the current track position; no Stop or Seek is introduced. Godot4.6 AnimationPlayer.play_section writes the custom scale before its same-assigned-animation return (lines470,480–493): https://github.com/godotengine/godot/blob/4.6/scene/animation/animation_player.cpp . The original implementation assigns AnimationState.speed directly, with no clamp.

Position, path advancement, arrival and server movement are unchanged. This is a presentation hookup, with existing Actor/entry/scope retirement. No new wire message or timer is introduced.

Validation: fresh driver73243 completed normally with Godot Debug zero warnings/errors and11 small checks using actual82/84 decoding/projection. Values4/2/1/0.5/0/3.5 produced rates3/1/0/−0.5/−1/2.5; same entry/position, independent Walk flag,82 refresh and retirement were checked. The earlier57537 monitoring session was lost with no exit marker and is recorded as incomplete. Same-track cursor preservation and default speed on other states were checked in the actual Actor and Godot source; no engine visual or Windows acceptance is claimed.
