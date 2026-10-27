from pathlib import Path
import hashlib,json,difflib
ROOT=Path(__file__).resolve().parents[1];OUT=Path(__file__).parent
h=lambda p:hashlib.sha256(p.read_bytes()).hexdigest();checks=[];pins={};diffs=[]
for directory in ['all31-motion-launch-delivery-20261026','all31-motion-menu-delivery-20261026']:
 m=ROOT/directory/'manifest.json';pins[str(m.relative_to(ROOT))]=h(m)
 for row in json.loads(m.read_text())['files']:
  p=Path(row['sourcePath']);assert h(p)==row['sha256'] and p.stat().st_size==row['bytes'];pins[str(p.relative_to(ROOT))]=h(p)
 checks.append(directory+'_manifest_bytes_verified')
old=ROOT/'all31-launch-delivery-20261026/overlay/scripts/Start-ConfiguredWorld.ps1';new=ROOT/'all31-motion-launch-delivery-20261026/overlay/scripts/Start-ConfiguredWorld.ps1';a=old.read_text();b=new.read_text();pins[str(old.relative_to(ROOT))]=h(old)
assert h(old)==json.loads((new.parents[2]/'manifest.json').read_text())['baseSha256'];checks.append('launcher_preimage_exact')
lines=b.splitlines(keepends=True);rest=[];block=False
for line in lines:
 if line.strip()=='[switch]$All31Combat,':rest.append(line.replace('$All31Combat,','$All31Combat'));continue
 if line.strip()=='[switch]$All31SourceMotion':continue
 if line.startswith('if ($All31SourceMotion -and -not $All31Combat) { throw '):assert 'requires explicit -All31Combat' in line;continue
 if line.strip()=='if ($All31SourceMotion) {':block=True;continue
 if block:
  if line.strip()=='}':block=False
  continue
 rest.append(line)
assert ''.join(rest)==a;checks.append('all_remaining_launcher_bytes_identical')
server_start=a.index("if ($Target -eq 'Server')");server_end=a.index('$TokenName =');assert a[server_start:server_end]==b[b.index("if ($Target -eq 'Server')"):b.index('$TokenName =')];checks.append('entire_host_branch_identical_no_motion_argument')
assert b.index("--configured-world-all31-source-motion")>b.index('$TokenName =') and "'NEW-all31-receipt-source-finished-v1'" in b;assert '$All31Combat = $true' not in b;checks.append('client_only_exact_mode_no_implicit_gameplay')
for prefix in ['$DefaultSave =','$TokenName =','$IntegratedMaps =']:
 assert [x for x in a.splitlines() if x.startswith(prefix)]==[x for x in b.splitlines() if x.startswith(prefix)]
checks.append('save_token_and_map_selection_unchanged')
diffs+=list(difflib.unified_diff(a.splitlines(),b.splitlines(),fromfile=str(old.relative_to(ROOT)),tofile=str(new.relative_to(ROOT))))
for name in ['Start-MobileTestMenu.ps1','Start-MobileEquipmentCrossMapMenu.ps1']:
 old=ROOT/'all31-menu-delivery-20261026/overlay/scripts'/name;new=ROOT/'all31-motion-menu-delivery-20261026/overlay/scripts'/name;a=old.read_text();b=new.read_text();pins[str(old.relative_to(ROOT))]=h(old)
 rebuilt=b.replace(' -All31Combat -All31SourceMotion\n',' -All31Combat\n').replace('NEW全31地图战斗与源动作＋地图1任务','NEW全31地图战斗＋地图1任务').replace('临时规则与服务器回执后源动作，不是原GS完整恢复。','临时规则，不是原GS完整恢复。')
 assert rebuilt==a;assert b.count(' -All31Combat -All31SourceMotion\n')==1
 start=b.index("if ($Key -ceq 'All31Combat') {");end=b.index("if ($Key -ceq 'ConfiguredWorld') {",start);assert '-All31SourceMotion' in b[start:end] and 'return' in b[start:end];checks.append(name+'_only27flag_and_labels_exactly_reversible');checks.append(name+'_early_return_preserves_old1_to26_defaults_save_records')
 diffs+=list(difflib.unified_diff(a.splitlines(),b.splitlines(),fromfile=str(old.relative_to(ROOT)),tofile=str(new.relative_to(ROOT))))
for directory in ['all31-motion-launch-delivery-20261026','all31-motion-menu-delivery-20261026']:
 assert not any(x['path'].lower().endswith('.bat') for x in json.loads((ROOT/directory/'manifest.json').read_text())['files'])
checks.append('no_BAT_target_in_either_delta')
(OUT/'diff.txt').write_text('\n'.join(diffs)+'\n');(OUT/'results.json').write_text(json.dumps({'status':'PASS_STATIC_ONLY','checks':checks,'count':len(checks),'sourcePins':pins,'WindowsPowerShell':'NOT_RUN','helpersExecuted':False,'meaning':'Menu27 explicit choice opts in source motion; launcher switch requires All31Combat, only Godot client receives new argument. Existing All31 save/config/Host and all old menu behavior unchanged.'},indent=2)+'\n');print('PASS',len(checks))
