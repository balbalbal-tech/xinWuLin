# Map25 sequential PNG decode evidence

The official Godot 4.6.3 Mono engine decoded 873 distinct PNG contents, covering 887 target references. Each image was checked for decode success, width and height, then released before the next image. Raw input SHA256 and byte counts were checked. Actual observer, project, two logs and report are preserved byte-for-byte.

Run `python -B reproduce.py` for static package checks only. Optional `--repo /path/to/repo --engine /path/to/pinned/godot --out /new/output` verifies local assets and prints a portable invocation. This optional preparation path has not been executed; no portable rerun is claimed. It does not launch Godot or reproduce the original resource supervisor. Use fresh private HOME/TMP/XDG directories and independent resource supervision for any future execution.

INPUTS and TARGET-MAPPING contain repository-relative targets. Git blob values are computed from recovered bytes. Only 20 targets were matched against official metadata at the recorded ref; 867 were outside the limited directory response, not proven missing. The local ZIP recovery and hash closure are complete independently of that metadata coverage. No PNG assets are republished.

This is Image decoding only: no ImageTexture, mesh, renderer, MapLoader, player Entry, Store, full Catalog or GPU rendering result. Summed declared RGBA is not measured peak memory. The Map25 CPU report retains its separate earlier scope.
