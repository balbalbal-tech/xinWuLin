# MobileV2 task-variable preflight: terminal Int32 upper bound

## Real configuration/save mismatch

A valid NEW task262 override can reference two supported Tv actions on the already admitted variable3359: add2147483647 and add1. The source compiler admits both. Pure zero-start arithmetic yields2147483648, which survives a JSON long roundtrip. The existing MobileV2 preflight only rejected negative terminal values, so this result could reach the later general save validation and fail there.

The correction is one line in StarterStoryService.MobileV2.cs: `variables.Values.Any(x=>x is <0 or >int.MaxValue)`, preserving `mobile_task_v2_variable_domain`. It rejects the impossible persisted upper value before transaction execution. No task, variable, Item or action is newly admitted.

## Exact domain and scope

AdventureCreationService.Validate checks the same player task values against general signed Int32 (`int.MinValue..int.MaxValue`), NOT a universal nonnegative domain. MobileV2 already separately rejected every negative terminal value. Its structural profile requires exactly AdventureInitialPolicy.TaskIds; current Tv capabilities3359/3378 use nonnegative amounts, and this profile uses a31-bit completion bitmap. This patch intersects the existing NEW MobileV2 nonnegative domain with general signed-Int32 persistence:0..int.MaxValue.

Other modes, the general validator, potentially negative original words, source initialization, and original GS integer semantics are unchanged. This guarantees only the preflight terminal variable domain. It does not prohibit every out-of-range intermediate long later reset by a supported assignment, or claim recovery of original word/arithmetic semantics.

## Focused validation without executing a service

The changed service and its twelve companion source files compile against stable Host `086c7375661d0f4d46824e91efcfc28ffbad6c13015f494ad61e967a10785305`: zero warnings/errors. The checker verifies the exact production predicate text and separately exercises the identical pure predicate; it does not invoke service methods or instantiate a service. Boundaries0/max remain accepted, -1 remains rejected, max+1 is the only new boundary rejection. A valid NEW override is compiled, its supported actions are simulated arithmetically, and the long is serialized/deserialized as a private dictionary. The existing261–263 default variable projection remains3359=3,3378=0. A later reset-to-zero example explicitly demonstrates terminal-only semantics.

Source inversion restores the entire old file by removing only the added upper predicate; configuration/action compiler, general validation and MobileV2 storage profile files remain untouched. No accept/finish, grant, user save, gameplay, Lua or old GS execution occurs. Actual integrated Host compile remains parent work. The previously delivered bounded-reader packet is frozen and untouched.

```sh
dotnet build tools/task-variable-int32-preflight/TaskVariableInt32Preflight.csproj -c Release -p:BaselineHostDirectory=/absolute/stable/host/output
dotnet tools/task-variable-int32-preflight/bin/Release/net8.0/Jianxia2.BusinessHost.Tests.dll /absolute/source/root /absolute/private/fixture/parent /absolute/source/root/server-business/Online/StarterStory/StarterStoryService.MobileV2.cs
```

`TaskServiceSourceDirectory` can select the isolated copied service-partial directory. Generated bin/obj/fixtures are excluded from publication.
