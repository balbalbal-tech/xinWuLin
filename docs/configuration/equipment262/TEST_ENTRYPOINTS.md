# Equipment 262 test and document classification

`FINAL_TEST_DOC_MANIFEST.json` is the final delivery index, with repository-relative
paths and baseline-before / delivered-after SHA256 values. It supplements, and
must not replace or modify, the frozen 31-file production manifest and exact hooks.

`EQUIPMENT262_MANIFEST.json` is the retained initial six-file offline prototype
manifest, NOT the final implementation or current acceptance manifest.

The two isolated ConfiguredEquipmentCombatHost/Tcp projects are historical
catalog45/world53 evidence runners. They now require explicit historical opt-in
and refuse a different current catalog before loading input, starting a Host, or
mutating a test directory. Do not include them in the default current test matrix.
Their support classes and source-variation generator are separately reusable.

Current46/world56 + equipment owner5 + medicine owner3 validation is owned by the
root's separate RootCurrent cross-current project. That project was prepared but
not yet compiled/verified when this index was written. Its eventual repository
path and final result are supplied by root, not asserted here.

The original runs and failures remain recorded. No old-save/client compatibility
work or frozen production change is introduced by this documentation/test guard.
