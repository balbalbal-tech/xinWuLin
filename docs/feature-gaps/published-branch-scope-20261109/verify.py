import subprocess,json,hashlib,pathlib
base='b40e2c87871573553ad2340f415fc12a3b67d7a2'
rows=[
('98cbf1f160312572bf860141424e4ed1436c3fa4', 'shared/New_FieldWindupPresentation.cs', ['NEW-field-windup-presentation-v1', 'StartCueSequence', 'RemainingMilliseconds']),
('98cbf1f160312572bf860141424e4ed1436c3fa4', 'client/World/ActorView.NewFieldAiV4.cs', ['FacePoint(target)']),
('98cbf1f160312572bf860141424e4ed1436c3fa4', 'tests/FieldPresentationAbi/results.json', ['5f888f9446d5173a81b25baf28f4d0db11705bb9a88a99353352ecdb6e0176e9']),
('98cbf1f160312572bf860141424e4ed1436c3fa4', 'tests/FieldPresentationAbi/README.md', ['three fresh processes', 'without recompiling the caller', 'MissingMethodException', 'not execution of the real old Host', 'four-argument versus explicit-null byte equality']),
('6bd4ee5272d86e8678cbca52c8ac1b119889c00c', 'tests/RebindNpcActorSelection/README.md', ['actor-04 final68', 'SubViewport.PushInput', 'not negotiated TLS authority', 'not triangle/collider', 'not a standalone project']),
('6bd4ee5272d86e8678cbca52c8ac1b119889c00c', 'docs/qa/rebind-npc-actor-selection-20261109/README.md', ['statically reviewed only', 'source-ground adjustment', 'not called automatically']),
('28db3581af31793a21b1b4999eb3360918359413', 'docs/qa/rebind-npc-candidate-selection-20261109/README.md', ['exact contained row reference', 'PASS TOTAL 29', '24 checks', 'pre-null-guard version', 'Root remains static-only']),
('40b7bdf368e079448c64441edf62501561e7bbeb', 'docs/qa/rebind-queued-npc-candidates-20261109/README.md', ['At most3 candidates and60KiB', 'not** a separately built old client', 'All72 actual Compile', 'coordinator/root/Actor wiring is not added', 'PASS TOTAL 17']),

('6e286c6dbe626c1fe0b02987183fd4c6de48c4e2', 'docs/qa/rebind-queued-root-guide-20261109/README.md', ['Native r2:42 checks', 'console r2:30 checks', 'No Actor NPC mouse-selection', 'All sends still obtain CurrentObservation', 'Native88 and console68']),

('b8207ce622b0bea52b917bf1abd450831668a902', 'docs/qa/rebind-queued-exchange-20261109/README.md', ['permanent, single presentation claim', 'enableGuide=false', 'PASS TOTAL 46', 'PASS TOTAL 41', 'All68 actual Compile', 'No rendered UI acceptance']),

('d0614abf6e0c14f928bcb4923ffdd65e38098ebc', 'docs/qa/rebind-queued-restore-20261109/README.md', ['**39 checks**', '**37 checks**', 'exited134', 'not automatic recovery of unknown Accept', 'Restore is a durable write']),
('f10627e1541555d95cacb5d5ad5ec6de0f1cfbf7', 'tests/WindupRemainingBar/README.md', ['60 actual assertions', 'Default unnegotiated paths never create', 'No rendered pixels', '500ms case demonstrates expiry']),

('1aef0c94d5a739922d645e5007dd5d75cd51263b', 'tests/EnrageWindup/README.md', ['core-01:43', 'tcp-01:67', '21 real Bind/preflight', 'PowerShell was not executed', 'not an original GS']),
('6d74fb701dcf4fd8f0ca6790cdd1692b3c694d49', 'docs/qa/rebind-queued-accept-20261109/README.md', ['normal: 52 checks', 'unknown: 50 checks', 'bad-applied: 50 checks', 'not** a general idempotent', 'Positive acceptance of1268/1269']),

('3e1ce9292e5de767375fa6d1d7452e934b45aef5', 'docs/qa/rebind-queued-guide-20261109/README.md', ['60 checks, seven TLS sessions', 'Begin is **not readonly**', 'Actual1268/1269 requests remain rejected', 'No scene or default Main', '66 explicit Compile-input']),
('5cc66a66ecd411fbef6e98c1f87b35c73e9ae663', 'tests/WindupDodgeTcp/README.md', ['407.9228ms', '281 checks', 'do not carry an intent ID', 'notTLS or Main/Actor']),
('efa0cccad634397b213a565ccd3a94133a728cbc', 'tests/WindupPhaseCorrection/README.md', ['41 assertions', '2000 ms DTO', 'Main/TCP/PowerShell were not rerun']),
('3ac034f4d248ee5833c0547f0658f62999000976', 'docs/qa/rebind-queued-task-selector-20261109/README.md', ['Native mouse interaction: 26 checks', '5 + 5 + 7 checks', 'NOT default Main', '82 actual source hashes']),
('22cfdbe84c4be2570eda8427f77fd3d0c9387437','tests/WindupPresentationIntegration/README.md',['2000ms presentation DTO','1067 checks','171 checks','Positive TCP was not rerun','static Main evidence']),
('47b515f50fc869b32b0ec0669bb0b3b376456571','docs/qa/rebind-unified-host-listener-20261109/README.md',['43 checks','missing navigationUse','NOT rebuilt or launched','top-level']),
('551cfcf54a88b536a2fa2f6a7b2dd35be9e2f1d6','docs/qa/queued-session-coordinator-20261109/README.md',['Final73 checks','six real loopback TLS','fixed-character/map/epoch','no default Host dispatch']),
('93227dc698a219fe022f92ebae79b807e60afba5','tests/ActorViewThinBaseline/README.md',['249 actual','46 ActorView','130/130/126/126/126','NOT Main','no stubs']),
('95faaca32cfc71dbc6ab4458315bcac1393d1797','docs/proactive-hit-interrupt-20261109/README.md',['53 actual Loopback TCP','12 actual','eight extra','not executed','not recovered GS AI']),
('40284c7ef40abac477f6079e608001d2096bb5d2','docs/qa/dialogue-dismiss-owner-native-20261109/README.md',['17 actual Godot','controlled exchange','no main client entry','Conversation identity']),
('0c71daa8cb77492d48bc771fbcff20de4c5c4b55','docs/attack-selection-cancel-20261109/README.md',['1,076','129 additional','static input/renderer','no TCP scenario was rerun']),
('29211d1ca5ddd29c816cebf4786f4daf80fda3dc','docs/qa/task-selector-native-20261109/README.md',['30 client checks','exactly4 readonly frames','NOT asserted as real-TLS','1280x720','No protocol expansion']),
('34f9135fe104fd7e2c5dfb5ad3a8968cc6bb9542','tests/MultiPartBagExpiry/README.md',['19 actual schema15','synthetic','not native Godot','not prior49/71']),
('aa59ff1327e4c91413f250e6affce3e3a611f554','tests/WorldMapPortalLocateNative/README.md',['64 checks','events remain zero','synthetic','No rendered-pixel']),
('0ae2ca57973a2e3366f082e0fffd84662cf0b449','tests/WorldMapCoordinateBoundaryNative/README.md',['21 source files','PE/PDB','84 checks passed','not Main']),
('2c97a14c3d77dc68985fdf5990df8f2637d593fb','tests/CombatTestNpc/EQUIPMENT_BAG_PERSISTENCE.md',['465 assertions','86 authentic','capacity was NOT run','does not validate TCP']),
('710af630ef354a3cf90cfd9ee37242e4e6072072','docs/ordinary-nearest-attack-20261109/README.md',['72','No full Client']),
('6bd2c643ffd129f141282c73828f7c845f9f2fbf','tests/CombinedBagExpiryText/evidence/cancel-faults/complete.txt',['PASS 71','synthetic FrameCodec peer']),
('6bd2c643ffd129f141282c73828f7c845f9f2fbf','shared/New_CombinedEquipmentProtocol.cs',['schema16','NEW-combined-owned-claim-movement-v2']),
('8885cb585e16e6a44ad6cdadb852bd7079e3c3bd','docs/qa/task-weak-retention-tls-20261109/README.md',['389','32','not a complete production Main/Host']),
('8885cb585e16e6a44ad6cdadb852bd7079e3c3bd','client/Business/NewRebindTaskFormAdapter.cs',['Optional readonly','action!=NewSourceTaskFormAction.Inspect','client.ReadTasksAsync']),
('04dcee46a1468c85658895cf72e5bfc07b9a8f5a','tests/WorldMapInitialCoordinateDraft/README.md',['7,283','173','1,730','not new native UI acceptance'])]
out=[]
for c,p,need in rows:
 r=subprocess.run(['git','merge-base','--is-ancestor',c,base]);assert r.returncode==1
 b=subprocess.check_output(['git','show',f'{c}:{p}']);s=b.decode()
 assert all(x in s for x in need),(c,p)
 out.append(dict(commit=c,path=p,sha256=hashlib.sha256(b).hexdigest(),not_ancestor_of_main=True))
assert subprocess.check_output(['git','rev-parse','04dcee46a^'],text=True).strip()=='cbef6ded540fee3389c7535366e840a1d311444d'
result=dict(status='PASS',main=base,scope='Fixed Git blobs and ancestry only; no historical tests rerun',sources=out)
pathlib.Path(__file__).with_name('validation.json').write_text(json.dumps(result,indent=2)+'\n')
print(f'PASS: {len(rows)} fixed source/evidence blobs; all outside main; exact old UI parent')
