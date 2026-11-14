# NEW read-only coordinate text session

Only preserves the independent read-only X/Z strings on same-map, same-catalog, same-owner rebuilds within an open map session. Fresh controls receive the strings before their callbacks are attached. Old callbacks remain generation-bound and additionally check draft-object identity.

Close, exit, reopening, current-map/owner change, selected-map change, catalog replacement, and explicit catalog refresh discard the draft. The binding is checked at every BuildWindow even if no calibrated image can be built. This is not the existing movement coordinate draft.

No viewport, pan, marker, selected entity, route-return context, coordinate result or operation capability is retained or restored. Restoring text does not locate, send, move or travel. Users must explicitly click the existing read-only locate button again; malformed drafts remain editable strings and are checked by the existing locate action.

## Verification

Source baseline main 40fd5cc610abde081ffb28ab57d5d068422c8db3: View113282d1 and CoordinateInspect086de06a. Source assertions in check_source.py pass. Narrow official GodotSharp4.6.3 API compilation of actual changed CoordinateInspect partial and dependencies with an explicit owner facade passed in0.924s; process group empty, no timeout. Four CS0649 warnings are unused/unassigned facade fields. The main View lifecycle additions were source-reviewed, not included in that narrow compile. No full-client compile, native GUI event/layout test, or networking was run.
