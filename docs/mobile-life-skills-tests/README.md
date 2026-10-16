# Actual life-skill query lifecycle checks

The fixture creates a real fresh character on the existing equipment cross-map Host, uses the production mobile facade and receives the actual603/41 exchange. No original NPC installation or NPC-dialogue flag is required. The actual persisted complete Skills collection is empty; its successful query is distinguished from Unknown, Loading and Error.

Checks cover the exact C2S603 U32 type4 + U64 sequence payload, successful empty authority, single pending query, role leave/reselect invalidation and disconnect retirement. A loopback transport proxy forwards the real conversation and then withholds one actual603 to exercise the real injected-monotonic five-second timeout. It does not invent a skill response or mutate gameplay state. Timeout remains Error while the connection is live; it is not displayed as a successful empty list.

Run the MobileLifeSkills project with arguments: repository source root, actual maps package, and a fresh output directory. The paired native library setup follows the existing Host integration runner. This fixture does not validate nonempty skill mapping, Windows DLL execution, or visual UI rendering.

Combined driver30769 ended naturally with exit0, Debug0 warnings/0 errors, and25 checks. All four test source files match the recorded BUILD_INPUTS_SECOND inputs and actual compiled source tree. The paired client/UI and Host production changes are published with this fixture rather than treating the test alone as a feature.
