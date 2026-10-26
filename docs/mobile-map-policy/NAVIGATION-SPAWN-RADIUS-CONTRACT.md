# SampleSpawnPoints radius contract correction

`NavigationMesh.SampleSpawnPoints(origin,count,minDistance,maxDistance)` had a declared maximum radius that was never used. The inspected current server/client source has no callers beyond its definition. This corrects an API contract before future use; it is not a claim of an observed player/spawn defect.

No signature or default parameter changes (there are no optional parameters). Existing `count<=0` remains an empty no-op and intentionally does not validate unused radii. `count>1000` retains its first rejection priority. For positive counts within budget, min/max must be finite and nonnegative and max must be at least min; invalid values throw ArgumentOutOfRangeException naming the appropriate parameter.

Candidates must now satisfy inclusive XZ distance `minDistance <= d <= maxDistance`. Distance is the existing double Length calculation: subtraction and multiplication already promote to double. Neither float radius squaring nor a global Vec3 behavior change is introduced. A very large finite float maximum remains valid. Origin/component behavior, deterministic distance ordering, minimum4m selected-point spacing,2048 attempted-candidate limit and existing FindPath budget are unchanged. No feasible candidate returns an empty list; the method can return fewer than requested, never inventing a point or retrying indefinitely.

The23 pure checks cover exact old output with a sufficiently large maximum, both radius boundaries, zero radius, empty annulus, count0/negative/1000/>1000 priority, negative/NaN/infinite/reversed radii, float.MaxValue bounds, outside-origin behavior and all returned points within the radius. Synthetic native convex polygons and explicit portals are fixtures, not claimed original scene data.

Run from a complete repository:

```
dotnet run --project tools/navigation-spawn-radius-integrity/NavigationSpawnRadiusIntegrity.csproj
dotnet build shared/Jianxia2.Shared.csproj
```

Cloud validation used an isolated source-linked Shared project with171 actual source inputs and original resources plus only this NavigationMesh override. Shared compiled with0 warnings/0 errors; pure checks passed. The shared full-client baseline remained read-only; no client rebuild, Godot run, production map admission, source pairing or save changes occurred.
