# Isolated actual-theme control fixture

Use only after coordinator grants the shared runtime lock/time slot. Compile the
small Layout.csproj with cached Godot.NET.Sdk 4.6.3, never the full Client. Run
prepare.py first; it fingerprints the exact source method and links the unmodified
source font. Configure the offline local Godot Tools/nupkgs source in NuGet.Config.
For runtime use XDG_DATA_HOME, XDG_CONFIG_HOME and XDG_CACHE_HOME under this fixture
(user-data, user-config, user-cache), after verifying resolved paths stay within the
authorized writable workspace. Do not use the default home data directory or editor.
Use existing tests/qa/active-click-current/run_bounded.py at 120s/1024MiB/768MiB,
under /workspace/scratch/82170c2f696a/recovery-2350/runtime.lock. Retain 2GiB free,
meet the existing 2.25GiB preflight, and budget at most 20MiB new output.

The probe measures actual label/panel geometry at 1280,640,360 widths for baseline,
small and long health labels, and cleared selection text. It emits measured containment
booleans rather than equating successful execution with a layout pass. It uses the
real production theme and exact extracted constructor, but does not instantiate Main
or perform network, gameplay or pixel acceptance.

The current probe also checks long→short→cleared on one retained control at width360.
Every measurement records panel containment, complete text and visible/total line
counts. It exits2 if any containment/completeness check fails. Initial evidence used
a measurement-only probe; preserve its recorded failures and original method hashes.
Current preparation writes inputs-current.json rather than overwriting inputs.json.
