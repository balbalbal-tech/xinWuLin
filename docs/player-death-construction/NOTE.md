# Independent complete Player-death root construction

Original oldSys on_add_watches registers this fifth external target for event_player_death: \script\global\player_death_punish.lua, handle_event, extra argument -1. This batch does not register it early or invoke that handler.

The root includes first_tong_func, battlefield_callback, zgc_public_fun and zgc_public_virable; first_tong_func includes first_tong_head. All six complete original byte sequences are preserved and checked by size/SHA before loading. No function body is removed and no gameplay API is mocked. Construction declares functions and initializes constants; actual death punishment, world operations and database operations stay inside their uncalled original bodies.

The reader uses the existing verified Include semantics and live function-reference owner. This is an independent external-root construction capability, not completion of all oldSys roots or the original registration sequence. The existing dynamic environment/import and no-Player provider implementation is reused without native changes.

Fixed GS source 5988037fa7f800370581c30c23d3b12a37655a9c identities:
- script/global/player_death_punish.lua | 6714 B | Git 29968af346d28a684c64ef2884c2403cb0ff9778 | SHA256 2ac294353f2d20a0b000fd22aad648ffd0c06669631048020eb921f58b33d99c
- script/global/battlefield_callback.lua | 3015 B | Git 4ac6fdf2c162aa4a0c507c2fc596b20a4c9e236d | SHA256 0720e0ee0d67ea5e36e72220a4d88793dcb6dc4ce543ca60037572c2f90043c9
- script/online/zgc_public_fun.lua | 25859 B | Git 7605973951eec7a6d9f2dbd791b26c9f17841aa2 | SHA256 a275a80b3d0fe3cd004abae4a927f53e73928846fddbb4700a4e4b3897a31849
- script/online/jpz_event/first_tong/first_tong_func.lua | 1845 B | Git 2ebc9893befc611983d7a3b3bfcf27f6f3766b9f | SHA256 d5289d0c927b83fff77832b347db4d81f7afa33bcf815ccee240ad39dcd7f261
- script/online/zgc_public_virable.lua | 11422 B | Git 00365f71eaae10eabeaaeda96533bd682aa30dc3 | SHA256 d359c806bf92fdeb0418f4d4f1531c598edd27eea988f253717f4bd8cb590440
- script/online/jpz_event/first_tong/first_tong_head.lua | 848 B | Git 9f2fc0bfa10acec6951c92f314fcceb0ac214680 | SHA256 45ac694e100093232776dacf5e65f39dd501bdfe40388dcd880635ef637b4f6b

Validation: one Debug build completed with zero warnings/errors. The full original root plus all five transitive Include bodies loaded successfully as one module. CaptureFunction(module,"handle_event") and ValidateFunction verified the actual live function reference. No death handler was invoked.
