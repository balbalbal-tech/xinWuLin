# Main original-map image chain integration

Published c4ed03555 includes its a531285b4,45225065f and da0e569b5 image ancestors. All27 changed paths match the published head byte-for-byte. It was merged without overriding newer map interaction code.

Current validation:18 existing source audit tests and full Pillow verify+load of all37 manifest PNG files passed, with exact hashes and pixel sizes. The tests read the repository inputs directly, without copying33.5MiB of images into the validation stage. Original input/source pins are retained. Guard exit0 in1.00s, group22752KiB/process20936KiB, final stage126976B; original integration memory/time/disk limits and shared lock apply.

PNG decoding is not a rendered game test. Map6 pixels1120x512 and map17 pixels1024x512 do not replace their authored logical calibrations (map17 remains1200x912). Both retain NotConverted/no navigation/no entry status; image availability does not grant travel or map admission. No Godot, Main or Host was run. Historical decode evidence is not relabeled as this run.

The exact cloud decode script, current audit, asset identities and guard measurements are retained here. Its absolute paths describe the executed stage rather than a portable test command. No original upstream bundle or new map-opening rule is added.
