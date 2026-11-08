# Nonnull-target replacement display-clear prefix

60b7d0's original replacement loop scans40 DWORDs B28..BC4. Only B28..B4C are the10 initialized display fields. B50/B54 are other scalars, B58 is the actual linked-list representation, B88 a tree and BB8 another tree header. This implementation never treats those bytes as30 more safe display slots.

The reached60bec3 prefix operates on the existing finite ten-field owner after original9C0=1 and a saved nonnull target. It loads each field before freshly reading oldNode18, compares, uses original139e1c0 codes154..163 to send the real7-byte4D clear, then clears the field after the callback returns without rechecking. A callback can change old ID, recipient or field contents. Failed sends retain prior mutations and do not clear the failing field.

At index10 it returns an explicit incomplete-native-scan boundary: next offsetB50. This is a NEW safety stop, not an original return. It does not erase AF8, revoke, copy a replacement, clear9C0, release incoming or claim successful registration. The original ten-slot60c60c API remains separate because it has a different loop bound/continuation and takes a captured skill ID.

Source: full60b7d0 evidence at60bec3..60bf87; original10-code table and64c560 mode0/64c4f2 already pinned by the prior clear component. No scripts, frozen constructors or Host calls are made. The send callback remains an explicit transport dependency; tests do not claim network delivery.

Validation:22531 new-prefix checks passed in3.01s. Old ten-slot regression initially failed normally because the test invocation omitted its required original-table argument; that failed log is retained and production/assertions were unchanged. Corrected invocation with the existing pinned view-slot-ids.bin passed22542 checks in1.25s. No guard trigger. New coverage includes all1024 match masks, exact4D bytes, live old-ID/slot changes, after-send clearing, partial send failure and no prefix replay.
