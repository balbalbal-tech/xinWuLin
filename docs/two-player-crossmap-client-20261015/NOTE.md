# Finite two-player cross-map client

Exact new profile: new-mobile-two-player-crossmap-v1. Client CLI adds --mobile-two-player-crossmap-v1 alongside --mobile-ordinary-creature-v1 and --mobile-repeated-v1. It rejects simultaneous legacy --mobile-two-player-v1 or --mobile-crossmap-v1. Old two-player remains map25 only; old single-player cross-map is unchanged.

Only the new capability admits remote Player scopes on maps25/8. Each remote scope still has capacity1, separate from the finite configured NPC scope; prototype900, appearance1011, model0 and empty-equipment admission remain unchanged. Shared remote movement/turn/attributes and renderer are reused with complete instance/scope/creation identity. No new wire protocol or full AOI is claimed.

43 retains old map entities and stops local Hero input;44 retires all old scopes/movement/attributes, including same-instance reloads. Existing geometry-ready binding attaches the new remote scope before45.42 precedes own Hero82 and remote82. Late remote47/48/49 outside InMap still fail; paired server must revoke old recipient authority before43 and preserve FIFO ordering.83 carries no wire epoch, so server lease/outbox ordering prevents old deletion from reaching a reunited creation; the client does not invent replay recognition.

The three production files were used unchanged by the paired actual TCP test:35 checks passed, including two pending portal transitions in one accepted frame, separate maps and reunion, real old83 delivery. These results belong to the paired server implementation (including its deferred departure outbox fix), not this client alone. The paired actual Godot client Debug build also completed with zero warnings/errors; driver24472 exited normally with code0. No visual/window-input acceptance is claimed.

Preimages: facade and BusinessMain are officialbea20 bytes; projection is the subsequently published prototype900 commit1a5764f5 SHA6732dd243e94b7e1f495561b2fb9278335e2bf91529fbc67584ab65055998ef0. Publish atomically with the paired server profile and its tests; no independent live flag enablement.
