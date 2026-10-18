#!/usr/bin/env python3
"""Read-only exact source atlas/catalog check; requires Pillow, no game or SDK.

--source-evidence-dir optionally verifies the five original prefab/material/meta
blobs and GUID chain. --asset-root permits checking an isolated resource overlay
against the unchanged production catalog in --root.
"""
import argparse
import csv
import hashlib
import json
import re
from pathlib import Path
from PIL import Image

p = argparse.ArgumentParser()
p.add_argument('--root', type=Path, required=True)
p.add_argument('--asset-root', type=Path)
p.add_argument('--source-evidence-dir', type=Path)
a = p.parse_args()
asset_root = a.asset_root or a.root
pins = json.loads((asset_root / 'docs/equipment-atlas5-restoration/SOURCE_PINS.json').read_text())
count = 0
def check(ok, label):
    global count
    if not ok:
        raise AssertionError(label)
    count += 1
    print(f'PASS {count}: {label}')
def sha(data):
    return hashlib.sha256(data).hexdigest()
def blob(data):
    return hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()

png = asset_root / pins['target_path']
data = png.read_bytes()
check(len(data) == pins['bytes'], 'original PNG exact byte count')
check(sha(data) == pins['sha256'], 'original PNG exact SHA-256')
check(blob(data) == pins['git_blob'], 'original Git blob identity')
check(len(data) < 8 * 1024 * 1024, 'fits existing production AssetFile 8 MiB read limit')
with Image.open(png) as im:
    im.verify()
check(True, 'PNG structural verification')
with Image.open(png) as im:
    im.load()
    check(list(im.size) == pins['dimensions'] and im.mode == pins['mode'], 'complete 2048x2048 RGBA pixel decode')
    catalog = (a.root / pins['catalog_path']).read_text()
    entries = []
    for line in catalog.splitlines():
        m = re.match(r'\s*new\((.*)\),\s*$', line)
        if m:
            row = next(csv.reader([m.group(1)]))
            if row[8] == 'res://assets/ui/source/UI_Item_5_original.png':
                entries.append(row)
    check(len(entries) == 3, 'exactly three existing catalog consumers of this atlas')
    for expected in pins['records']:
        rows = [r for r in entries if int(r[6]) == expected['iconId']]
        check(len(rows) == 1, f"unique catalog icon {expected['iconId']}")
        row = rows[0]
        check([int(x) for x in row[:3]] == expected['gsTuple'] and row[3] == expected['name'], 'unchanged GS presentation identity')
        check(row[7] == 'UI_Item_5:' + expected['sprite'], 'exact original sprite name')
        rect = [int(x) for x in row[9:13]]
        check(rect == expected['rect'], 'catalog rectangle equals pinned original prefab')
        check([int(x) for x in row[13:17]] == expected['padding'], 'catalog left/top/right/bottom padding equals original')
        x, y, width, height = rect
        check(x >= 0 and y >= 0 and width > 0 and height > 0 and x + width <= im.width and y + height <= im.height, 'rectangle lies inside original pixels')
        alpha = im.crop((x, y, x + width, y + height)).getchannel('A')
        check(alpha.getbbox() is not None, 'source rectangle contains nontransparent pixels')
        print('PIXELS ' + json.dumps({'icon_id': expected['iconId'], 'rect': rect, 'alpha_bounds': alpha.getbbox(), 'nonzero_alpha_pixels': sum(1 for v in alpha.tobytes() if v)}, ensure_ascii=False))
    check(re.search(r'7595\s*=>\s*32872', catalog) is not None, 'admitted mobile armor 7595 keeps existing 32872 mapping')

if a.source_evidence_dir:
    for item in pins['source_files']:
        b = (a.source_evidence_dir / item['file']).read_bytes()
        check(len(b) == item['bytes'] and sha(b) == item['sha256'] and blob(b) == item['blob'], 'original source bytes: ' + item['file'])
    prefab = (a.source_evidence_dir / 'UI_Item_5.prefab').read_text()
    mat = (a.source_evidence_dir / 'UI_Item_5.mat').read_text()
    mat_meta = (a.source_evidence_dir / 'UI_Item_5.mat.meta').read_text()
    png_meta = (a.source_evidence_dir / 'UI_Item_5.png.meta').read_text()
    check('material: {fileID: 2100000, guid: ' + pins['material_guid'] + ', type: 2}' in prefab and 'guid: ' + pins['material_guid'] in mat_meta, 'prefab to original material GUID')
    check('m_Texture: {fileID: 2800000, guid: ' + pins['texture_guid'] + ', type: 3}' in mat and 'guid: ' + pins['texture_guid'] in png_meta, 'material to original texture GUID')
    for expected in pins['records']:
        m = re.search(r'^  - name: ' + re.escape(expected['sprite']) + r'\n((?:    [^\n]+\n)+)', prefab, re.M)
        check(m is not None, 'unique source sprite block ' + expected['sprite'])
        fields = dict(re.findall(r'^    (\w+): (\d+)$', m.group(1), re.M))
        check([int(fields[k]) for k in ['x', 'y', 'width', 'height']] == expected['rect'] and [int(fields[k]) for k in ['paddingLeft', 'paddingTop', 'paddingRight', 'paddingBottom']] == expected['padding'], 'raw prefab rectangle/padding equal production catalog')

print(f'FINAL PASS {count}; resource and source metadata only; no Godot UI rendering exercised')
