# Retained acceptance evidence

These sanitized reports come from actual local tests. They contain no passwords, session tickets, operational saves, OAuth configuration or original production endpoints.

- client-summary.json: final rendered UI/gameplay + actual server process restart, 209 passes
- map-tour-summary.json / map-tour.json: 29 real viewport captures, 585 passes, source-cell accounting, disclosed single missing source texture, ambient voice counts, observational frame/load metrics
- client-source.sha256 / map-payloads.sha256: exact candidate source and map bytes
- network-tests.txt: final 29-scenario / 2,409-assertion standalone TCP result; full manifest is tests/ProtocolServerTests/tested-files.sha256
- Ambient source verification is client/assets/audio/maps/validation.json; the reproducible 694-assertion probe is tests/AmbientAudioProbe

Runtime saves and full verbose logs remain ignored. The reports distinguish synthetic in-engine input, independently connected peer protocols, manual desktop checks and image review. None alone is substituted for all the others. Cloud software-renderer VSync warnings are disclosed. Native export installers, mobile and public hosting are not tested.

A trailing-whitespace-only cleanup in the QA metadata line followed native captures. Native source hashes are retained separately; clean-checkout acceptance verifies the final tracked source.
