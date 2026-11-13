# NEW cue-age Clock regression

Recorded result: 3 groups / 10 assertions, compiler and fixture exit 0, 1.251 s total; both compiler logs empty, zero warnings/errors. Production changes: 0.

Four exact fixture files are preserved. ControllerMethods contains the complete current Clock and TryGetCueAgeMilliseconds methods; Strike contains the real record declaration. SOURCE-BINDINGS pins both complete original source files and the exact slices. No full Host or old test bundle is included.

Coverage: exact elapsed 0 / 249 / 250; fractional 249.999 / 250.001 and nonzero consumed 37; one-microsecond rollback through this entry, then persistent retirement rejection. The conservative +1 cue-age policy is distinct from inclusive 250-ms impact lateness.

The TimeProvider timestamp/frequency and controller initialization/state are controlled. GetElapsedTime/TimeSpan conversion are real BCL. Retire is only an observable double, not real windup/slot/aggro cleanup; MonsterRow is inert. No permit consumption, ownership authorization, actual health, Host/Core/Store, native, original factory or runtime resource access is tested. No production bug is claimed.

Run python -B validate_recorded.py --repo <repository-root> to check the recorded bytes, output and current full-source/slice bindings without C# execution. Without --repo it checks recorded evidence only and says source binding is unchecked. The csproj is an explicit four-source reproduction recipe; the recorded execution used pinned offline csc/BCL and a separately bounded runner, not this project recipe. No SDK, DLL/PDB or private execution paths are distributed.
