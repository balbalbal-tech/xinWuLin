# Read-only task entry error feedback

The adapter already exposes ReadError, but the entry previously only closed its form when Current became null. No other client code consumes that error. This change mounts an input-transparent, word-wrapped Label under the existing optional entry, shows the exact existing error, clears it after a successful explicit reopen, and clears/unsubscribes on exit. It adds no retry capability, protocol action, save writes or Main registration.

## Verification

12 checks passed against the actual NewRebindTaskFormAdapter and NewRebindSourceTaskEntry. Godot controls, Ui.Fill and retained-form view are explicit non-rendering doubles. Covers initial silence, failure text, no stale task display, layout properties, successful selection/reopen, repeated failure, exit unsubscribe/clear, detached entry and single-bind guard. This proves component logic, not native scene rendering, assets, layout visibility, integration or full Client acceptance.

Static layout review: real Ui.Fill calls FullRect anchors/offsets. Label is a direct sibling added after the form, uses 24px margins and WordSmart wrapping, with MouseFilter.Ignore. Error state closes the form. Entry remains opt-in and is not mounted by Main. Native visual acceptance remains outstanding; this slice does not claim it.

Original reused stage preserves Program.cs/Test.csproj/manifest.json under before-read-error-feedback-20261109 with hashes. Prior fixture baseline include is removed from this test compilation, no production substitution. Manifest lists all compiled source hashes, rechecked after run. Existing dependency DLLs are not independently re-audited here.

Original runtime.lock and unmodified guard: 120s,1024MiB group,768MiB process. Exit0, no bounded failure, 9.55s, peak466816/292424KiB. Original2.25GiB preparation gate passed. Before free2441588736 bytes; after free2438238208 bytes. No network or save creation. The fixture reuses build outputs; new source/evidence footprint is below2MiB. No existing result removed.
