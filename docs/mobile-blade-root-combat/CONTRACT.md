# RootCombat integration contract

- Existing2960/2961 and original187/188/193/194/195/197 reused. New auth capability only. RootImpact is nullable; absent in old demo and ordinary current-state replies.
- A witness is {CastSerial,CastInstance,DefinitionId,TargetUid,TargetCreationGeneration,Ordinal=1,AttackResult,Damage,HpBefore,HpAfter,MaximumHp=144}. Surrounding state binds owner/generation/session/scope and monotonic StateSequence. Held client root additionally retains exact entry/creation/RefreshCount. TargetKnown=false after own lethal does not invalidate that already held root.
- Every original176 must match held caster/target/display and witness result/damage/finalHP. Nonnegative zero results are consumed. No HP subtraction or inferred death on client.83/new82 invalidates old receipt authority.
- Host world epoch is `_mobilePracticeWorldEpoch`, not movement-session/token. Persistent epoch enables exact same-process NPC guard without treating cold runtime recreation as old target identity.
- Store owner3 uses nullable new fields only to decode/diagnose old saves, then validates every new field in the v3 domain. Definition identity and RNG replay are immutable. A normal root requires one impact; cancelled roots may have zero or one and preserve all committed values.
- Original source evidence remains the sealed104/109 source readers and existing171/83/82 consumers. Damage admission, private RNG ownership, neutral Series0, root-only execution, range/idle rules, and NEW replacement are explicit restricted test rules.
- Runtime preparation uses original maps_s.pak SHA97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585 and native Lua SHA50a787f0c7d470028fcc31b5534c17ed3ba01ea3f11e88f96d075bd1af2eec4f. No new art/audio or map download.
