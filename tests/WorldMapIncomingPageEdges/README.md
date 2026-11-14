# First and last pages for incoming portal references

NEW read-only presentation: when the incoming-portal reference has at least three pages, “首页” and “末页” jump to its first and last pages. One- and two-page lists keep their existing controls. Edge buttons disable at the corresponding endpoint; the existing previous/next buttons remain.

The new controls use the existing Shift callback and its generation, catalog, map, owner, visible-control and ancestry checks. They do not select a map, move, request travel, change availability or reorder entries. This is independent of the ordinary-selection sort-reset candidate and does not include it.

Base: `27dcc010035735316bfc149482f49bf728fbb6d6`; before blob for `ConfiguredWorldMapView.IncomingPages.cs`: `07159a8b5dd4af4b7617cb7d9651678c16402592`.

On 2026-11-14 UTC, direct csc (.NET SDK 8.0.428, 163 net8.0 reference assemblies) compilation and execution both exited 0. Nine checks passed: two-page controls unchanged, initial edges, jump to last/first, middle-state buttons, and hidden/queued/detached/retired-generation callbacks. The 4 compiler warnings belong to the test doubles (three nullable dereferences and one default-null scope field); there were no errors. Both process groups were closed, with no Godot or network execution. The supplied no-package csproj was not the executed build path.

The narrow C# check uses the actual incoming-pages partial and actual paging helper with explicit Godot/catalog doubles. It is not a native UI or complete Client test. In-game acceptance should include three or more pages, repeated first/last navigation, closing and reopening, and narrow-window wrapping.

Tested production SHA-256: `ccd0526c33a5c33cfe094d4f122c7385443ae1bc24a161a017b1dcea0053926c`. Test program SHA-256: `e9336f495f0aa3b3a939fcc53614180f1ca2d8fe40fa439573669b51647b42e6`. The project links the repository sources, not private snapshots.
