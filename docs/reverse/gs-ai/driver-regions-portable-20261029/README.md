# Driver entry and callsite disjoint portable test closure

One self-contained net8.0 project. Frozen source, project and assertions are byte-identical to author-tested 14 groups / 87 checks; full expected JSON and receipt included. Independent runtime pending. Build package/tests/DriverRegionsCheck.csproj then run Release/net8.0 DLL. Root verify_portable.py checks all local pins and14 Compile inputs; no external NuGet or original ELF required.

Two internal regions are NOT automatically connected: entry86B returns explicit MiddleRequired or return-tail control outcomes; callsite56B only admits independently established middle-path eligibility. Full28B flags leaf returns raw bits. Tests at callsite use the actual recovered Scheduler/Frame/Tick chain and then mandatory Consumer rejection; no fake consumer execution/success. Main driver3633B and real game scheduling are not claimed restored.

Historical package/verify_source.py requires exact original ELF and recorded relative upstream artifacts for provenance comparison; it is not the portable C# entrypoint. No native ELF, credentials or private absolute paths included. Tests do not execute/emulate original GS, enable production AI, guess clock cadence or create native-to-Unity identity.
