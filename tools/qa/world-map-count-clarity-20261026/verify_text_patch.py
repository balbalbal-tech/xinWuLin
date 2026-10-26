#!/usr/bin/env python3
"""Read-only, exact-preimage checks for the display-text-only count correction."""
import argparse
import hashlib
import json
import re
from pathlib import Path

HERE = Path(__file__).resolve().parent
parser = argparse.ArgumentParser()
parser.add_argument('--root', type=Path, default=HERE.parents[2])
args = parser.parse_args()
root = args.root.resolve()
contract = json.loads((HERE / 'change-contract.json').read_text())
checks = []

def check(name, passed, **evidence):
    checks.append(dict(name=name, passed=bool(passed), **evidence))

def sha(data):
    return hashlib.sha256(data).hexdigest()

def blob(data):
    return hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()

expected_paths = {
    'client/Business/New_ConfiguredWorldMain.cs',
    'client/UI/ConfiguredWorldMapView.cs',
    'scripts/Start-ConfiguredWorld.ps1',
    'scripts/Start-MobileTestMenu.ps1',
    'docs/configured-world/NEW-PLAYABLE-ENTRY.md',
    'docs/configured-world/INTEGRATION-RESULTS.md',
}
check('six_display_source_and_entry_document_paths_only', {f['path'] for f in contract['files']} == expected_paths)
check('base_is_latest_legacy_launcher_commit', contract['baseCommit'] == '8179136d6127e47f326f85884f06a3086d5dfeb4')
texts = {}
for entry in contract['files']:
    rel = entry['path']
    raw = (root / rel).read_bytes()
    text = raw.decode('utf-8')
    texts[rel] = text
    check(rel + ':patched_sha256', sha(raw) == entry['sha256'])
    check(rel + ':patched_git_blob', blob(raw) == entry['gitBlob'])
    restored = text
    for number, replacement in reversed(list(enumerate(entry['replacements']))):
        before, after = replacement['before'], replacement['after']
        check(f'{rel}:replacement_{number}_occurs_once', restored.count(after) == 1)
        restored = restored.replace(after, before)
    old = restored.encode('utf-8')
    check(rel + ':all_other_bytes_match_8179136_preimage', sha(old) == entry['preimageSha256'])
    check(rel + ':preimage_git_blob', blob(old) == entry['preimageGitBlob'])
    if rel.endswith('.ps1'):
        # The only changed line is an existing Write-Host single-quoted string.
        diffs = [(a, b) for a, b in zip(restored.splitlines(), text.splitlines()) if a != b]
        check(rel + ':exactly_one_display_line_changed', len(diffs) == 1 and len(restored.splitlines()) == len(text.splitlines()))
        literal = re.compile(r"^\s*Write-Host '(?:[^']|'')*'\s*$")
        check(rel + ':powershell_display_quotes_balanced', all(literal.fullmatch(a) and literal.fullmatch(b) for a, b in diffs))

main = texts['client/Business/New_ConfiguredWorldMain.cs']
view = texts['client/UI/ConfiguredWorldMapView.cs']
check('hud_keeps_dynamic_counts_and_no_fraction', '已接入{playable.Count}图；配置目录{configuration.Maps.Length}条（非实装总数）' in main and '{playable.Count}/{configuration.Maps.Length}' not in main)
check('admission_predicate_and_all_catalog_rows_unchanged', 'configuration.Maps.Select(m=>new WorldMapCatalogMap(m.ClientMapId,m.DisplayName,0,playable.Contains(m.ClientMapId)?' in main)
check('unmatched_is_current_resource_reference', '当前资源集未匹配；配置参考（未接入）' in main)
check('world_map_list_uses_entries_not_map_total', '配置目录 {catalog.Maps.Count} 条' in view and '已配置地图 {catalog.Maps.Count} 张' not in view)
check('world_map_explicitly_disclaims_original_game_total', '配置目录条数并非原游戏实装地图总数' in view)
check('unintegrated_entries_explicitly_reference_only', '未接入条目仅作配置参考' in view)
check('search_and_rows_preserved', 'foreach (var map in catalog.Search(_search?.Text))' in view and 'button.Name = "WorldMapSelect_" + map.Id' in view)
check('portal_action_and_admission_preserved', 'PortalWalkRequested?.Invoke(request)' in view and 'action.Disabled = selected.Id != _state.CurrentMapId || !portal.Available' in view)
check('source_font_and_existing_layout_preserved', 'Theme = Ui.MakeTheme();' in view and 'new(224, 0)' in view and 'new(214, 40)' in view)
check('window_close_reopen_owner_fences_preserved', all(s in view for s in ['if (IsOpen) return true;', '_state.Close(); Visible = false; ClearWindow();', 'if (Current(generation)) Close();', 'private bool Current(long generation) => IsOpen && generation == _state.ViewGeneration;']))
check('source_recovery_switch_keys_preserved', all(s in view for s in ['"NativeNavigationAvailable" =>', '"NotConverted" =>', '"SourceReferenceConversionFailed" =>']))
check('launcher_disclaims_installed_total', "Configuration catalog: 189 entries (not the original game''s implemented-map total)" in texts['scripts/Start-ConfiguredWorld.ps1'])
check('menu26_corrects_count_not_compatibility', '已接入29图；配置目录189条（非实装总数）' in texts['scripts/Start-MobileTestMenu.ps1'])
for rel in ('docs/configured-world/NEW-PLAYABLE-ENTRY.md', 'docs/configured-world/INTEGRATION-RESULTS.md'):
    text = texts[rel]
    check(rel + ':configuration_not_completion_denominator', '189 configuration / SceneInstance references' in text and 'completion denominator' in text)
    check(rel + ':old_headless_product_pin_retained', '703a35ef583f58390e02f07d037593750535a3ee' in text and '8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991' in text)
    check(rel + ':not_original_missing_or_unreleased_claim', 'not a count of missing original-game maps' in text)
    check(rel + ':legacy_menu_compatibility_retained', 'Enter preserves its old direct equipment mode' in text and 'Existing1–25, first default8, old saved selection and old saves are unchanged.' in text)
    check(rel + ':no_all189_maps_claim', 'all189 maps open' not in text and 'other160 maps.' not in text)

failures = [c for c in checks if not c['passed']]
print(json.dumps(dict(status='PASS' if not failures else 'FAIL', scope='source/text only; no engine, native PowerShell, full client compilation or GPU acceptance', checks=len(checks), failures=failures, results=checks), ensure_ascii=False, indent=2))
raise SystemExit(bool(failures))
