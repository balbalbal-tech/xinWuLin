# NEW SourcePreview Model paging coverage

This test-only package adds two controlled groups, not production code or a protocol change. Whole Model and protocol bytes are fixed at de338110; the Model remained identical at 24bd730a.

Actual: one compiler stage and one fixture stage, exit 0; 1.408 seconds total; two CHECK lines plus PASS; 129-byte compiler banner, 143-byte model log, empty stderr; two same-window process groups closed. See [test README](../../tests/NpcSourcePreviewModel/README.md) and its evidence reader.

The first group checks Preview first/middle/last navigation, Back and duplicate Pending. The second checks synthetic replacement with fewer pages/new key, retired callbacks and three invalid page contracts. Real catalog validation separately requires exact Pages and content, so this is not evidence that a changed server total is accepted.

No native/View/Main/catalog/network/server or full-Client execution was performed. Existing Close1, Footer8 and original catalog tests are historical separate scopes. No SDK rerun was used to package evidence. Old 89156 remains unknown after environment loss.
