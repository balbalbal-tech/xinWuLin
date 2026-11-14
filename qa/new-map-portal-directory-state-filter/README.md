# NEW portal directory-state filtering

Adds a four-way filter to the existing portal destination list: all, directory marked available, directory marked restricted, and directory not yet confirmed. It intersects with the existing name/map-ID text filter and only changes list-row visibility. Clear resets both controls. No request, travel permission, locator state, map selection or portal target changes.

Classification reads only existing snapshot metadata: known+available, known+not-available, and not-known. Available is not a promise that travel is currently permitted. The catalog rejects available+unknown combinations. In BuildWorldMapCatalog, retained source entries not yet seen in the current roster can be unknown; explicit map restrictions and synthetic guide entries are known restricted, and current roster entries overwrite their corresponding directory state. No new data is fetched.

The state choice is view-local and resets to All on every list rebuild, refresh, close/reopen or map change. Existing text-draft restoration is unchanged. Existing portal intent/waiting notices are outside the filtered row containers and remain visible according to their own lifecycle. The new option popup is not included in the main view's existing resize-popup suppression list; resizing may close/rebuild that popup.

Fresh compile-only coverage: 55 actual sources, including 28 map view partials, plus the existing single explicit throw-only SourcePrefabView.Descendants boundary, using the official Godot API. This is not full Client or native acceptance. No compiled output or engine ran. Native dropdown layout, selection, resize and keyboard interaction remain for the later acceptance pass.
