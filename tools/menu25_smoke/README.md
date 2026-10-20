# Menu25 manual-assisted smoke (default off)

This is a new MobileBootstrap / BladeRootEndurance scene, **not** the old
CombatTest2359 TumoLiveProbe. It does not change normal launchers or gameplay.

## Compile first; run only when wanted

Compile the current Host and Godot .NET client using the repository's existing
supported build/import process. This helper neither downloads tools nor builds
or imports anything. Native library search paths and original resource paths
must already be configured as for the ordinary menu25 launch. The Godot path
must name the existing .NET-capable graphical executable, not the standard build.

Example (substitute actual existing absolute paths):

    python tools/menu25_smoke/run.py --maps /verified/maps_s.pak --dotnet /tools/dotnet --godot /tools/Godot --output /qa/menu25-plan

This writes only a plan. To actually start the smoke, use the same arguments,
add `--run`, and choose another **nonexistent** output directory. The launcher
starts its own loopback Host with an ephemeral port and output/save; it never
attaches to a separately running Host or reads the normal menu25 save. Host
startup must announce that exact endpoint in its own log. The QA scene requires
that run's owner marker and matching client port. Do not launch the scene directly
or manufacture an owner marker. Existing directories are rejected, not cleaned.

Default selected display skill is1038 (屠魔). `--skill ID` chooses one of the13
current roots, never a matrix. `--portal-roundtrip` additionally waits for the
normal 25→8→25 trip and rebound equipment. No overnight loops or retries.

## What the operator still does

The explicit run registers a random QA account and creates a fresh male character
through the existing normal UI commands. Its generated password is neither
printed nor stored by the harness. In the game:

1. Press I and equip the requested skill's actual weapon from this test save.
2. Walk through the real泉州25→府西8 portal and select a current living target.
3. Press K, select the requested skill, then close K. **Do not press1**: the
   harness submits once through the normal gated command path when ready.
4. If roundtrip was requested, after the skill finishes walk back through the
   real portal to25. Otherwise the client exits after its evidence is collected.

There is no automated navigation, equipment grant/equip bypass, target setter,
resource refill, RNG override, fabricated hit, or synthetic packet. If gates
never become ready the run expires after300seconds. After submission it waits
at most20seconds for the first actual impact and never retries. One skill's
natural multiple impacts are counted according to its existing contract.

## Evidence and limits

`client/RESULT.json` records admitted real receipts (serial/instance/scope,
193/194/195/197 stage names and actual176 impacts), hit or natural Miss, map
sequence, same-skill/single-cast guard, and live equipment identity/socket
predicate at impact. `PASS_MISS` is valid coverage, not a forced success or
proof of the hit branch. Native receipt presentation must be observed and an
unavailable/rejected presentation diagnostic fails the run. The graphical
final-world.png is a review aid, **not** automated pixel or audibility acceptance.

`LAUNCH_RESULT.json`, host.log and client.log retain orchestration outcomes.
The runner stops only its own child Host and leaves the QA save/evidence intact.
Host termination is not a verified graceful logout or cold-save recovery test.
This is manual-assisted registration/setup plus one automatic normal cast, not
one-click end-to-end gameplay coverage. It adds no production rule changes.

Source anchors: MobileBladeRootEndurancePreset.ps1; tests/MobileBladeRootEndurance/
Program.cs for the existing Host profile; BusinessMain.MobileBootstrapAcceptance
for normal registration/creation controls; BusinessMain.MobileTumoDemo for the
normal gated cast; MobileBootstrapClient.BladeRootEndurance for current receipts;
ActorView.EquipmentAppearance for exact live socket binding.
