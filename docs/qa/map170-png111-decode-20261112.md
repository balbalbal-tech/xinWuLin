# Map 170 PNG decoding, 111 unique contents / 112 references

One official Godot 4.6.3 Image.load_png_from_buffer run decoded each unique PNG sequentially, checked raw SHA256 and decoded dimensions, and released each Image and byte buffer. All 111 content rows cover exactly 112 map texture references. Engine, supervising guard and independent outer verification all exited 0. No ImageTexture, renderer, mesh, collision, full map, Catalog, native-map pairing, server negotiation or player Entry was exercised.

Original engine/report/stdout bytes are included without paths to private machines. Metrics are a path-free projection: 5.849 seconds overall, peak single/group RSS 150,032,384 / 186,159,104 bytes, output 1,327,104 bytes and final external evidence 12,288 bytes. These are measured values, not inferred resource guarantees.

`INPUTS.json` uses repository-relative paths and exact sizes/SHA256. No duplicate PNG assets, tools, font/cache files or binaries are published. The actual observer and project are unchanged. Previous CPU guard/outer failures and subsequent independent CPU content verification are separate historical evidence and are not changed by this PNG result.

`python reproduce.py` performs static package verification. Optional `--repo ROOT --engine ENGINE --out NEW_DIR` checks local original files and prepares an explicit absolute report-path command without executing Godot. That optional preparation path has not been executed; no portable rerun is claimed. Use a separately bounded runtime if reproducing.
