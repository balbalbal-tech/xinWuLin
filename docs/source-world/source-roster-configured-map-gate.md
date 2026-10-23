# Contract-derived source roster map gate

One production file, based on eb1ed16 SourceNpcRoster.cs blob 8f46245be595e86861bb0c22229a09d6550af3a2. This is independent of the fixed-NPC visual capability and future fixed-origin protocol.

Nonempty roster begin now requires a descriptor for this map among the descriptors matched to this exact validated public contract. It does not inspect arbitrary extra catalog bindings. Both chunk admission and commit verify each instance's TemplateOrdinal is in range and its own descriptor.MobileMapId equals the scope instance map. A different valid map elsewhere in the contract cannot authorize that row.

Empty rosters keep the prior cross-map allowance. No mapped templates means no nonempty roster can pass; the existing configuration constructor may reject an empty template contract even earlier, unchanged. No fallback/default map, new descriptor, UID, geometry or server spawn is introduced. Existing mapped map8 inputs retain the same acceptance result. Existing atomic commit, epoch, origin/attempt, runtime identity and retirement rules remain unchanged.

16 Python model assertions cover old map8, newly configured map, wrong-map ordinal, negative/out-of-range ordinal, empty template sets/scopes and unrelated catalog maps. These are static/model checks only: no C# build, protocol execution or game acceptance. Publish this README, MANIFEST and its single production path only.

The original internal Visual(int ordinal) accessor remains unchanged for compatibility. Roster admission and commit do not use it: the new Begin map gate and both VisualForMap row checks remain mandatory. The baseline blob was also verified unchanged at unified a1666a4.
