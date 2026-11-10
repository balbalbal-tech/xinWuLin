#!/usr/bin/env python3
"""Read-only source-map coverage and pinned asset integrity audit; no game run."""
import argparse, hashlib, json, math, pathlib, re, struct

CALIBRATION = re.compile(r'^\s*\[(\d+)\] = new\((\d+), (\d+), "([^"]*)", ([^,]+), ([^,]+), ([^,]+), ([^,]+), (\d+), (\d+)\),$', re.M)
REGION = re.compile(r'^\s*new\((\d+), ([^,]+), ([^,]+), ([^,]+), ([^)]+)\),$', re.M)

def require(condition, reason):
    if not condition:
        raise ValueError(reason)

def parse_calibrations(text):
    rows = {}
    declarations = re.findall(r'^\s*\[\d+\]\s*=', text, re.M)
    matches = list(CALIBRATION.finditer(text))
    require(len(matches) == len(declarations) and matches, 'unparsed_calibration_declaration')
    for match in matches:
        key, ident, scene, name, x0, z0, x1, z1, width, height = match.groups()
        ident, scene, width, height = map(int, (ident, scene, width, height))
        bounds = list(map(float, (x0, z0, x1, z1)))
        require(int(key) == ident and ident not in rows and ident > 0 and scene > 0, 'calibration_identity')
        require(all(map(math.isfinite, bounds)) and bounds[0] < bounds[2] and bounds[1] < bounds[3], 'calibration_bounds')
        require(width > 0 and height > 0, 'calibration_dimensions')
        rows[ident] = dict(sceneId=scene, name=name, bounds=bounds, logicalSize=[width, height])
    return rows

def verify_asset(root, entry):
    relative = pathlib.PurePosixPath(entry['destination'])
    require(not relative.is_absolute() and '..' not in relative.parts and
            len(relative.parts)>=6 and relative.parts[:5] == ('client', 'assets', 'ui', 'source', 'worldmap'), 'asset_destination')
    # A pinned PNG/blob is not enough to prove which original scene it belongs to.
    # Keep the local destination and retained original mapbound path bound together.
    if len(relative.parts) > 5 and relative.parts[5] == 'local':
        scene = relative.stem
        require(len(relative.parts) == 7 and relative.suffix == '.png' and
                scene.isascii() and scene.isdigit() and 0 < int(scene) <= 0xffffffff and
                str(int(scene)) == scene, 'asset_local_scene_identity')
        require(entry.get('sourcePath') == f'Assets/OtherAssets/Texture/mapbound/{scene}.png',
                'asset_source_scene_path')
    path = root.joinpath(*relative.parts)
    require(path.resolve().is_relative_to(root.resolve()), 'asset_outside_root')
    data = path.read_bytes()
    require(len(data) == entry['bytes'], 'asset_byte_count')
    require(hashlib.sha256(data).hexdigest() == entry['sha256'], 'asset_sha256')
    require(hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest() == entry['gitBlob'], 'asset_git_blob')
    require(len(data) >= 24 and data[:8] == b'\x89PNG\r\n\x1a\n' and data[12:16] == b'IHDR', 'asset_png_header')
    size = list(struct.unpack('>II', data[16:24]))
    require(size == entry['pixelSize'] and min(size) > 0, 'asset_pixel_size')
    return size

def audit(root):
    manifest_path = root/'client/assets/ui/source/worldmap/provenance.json'
    manifest = json.loads(manifest_path.read_text())
    calibration_path = root/'client/UI/OriginalWorldMapLocalMap.cs'
    calibrations = parse_calibrations(calibration_path.read_text())
    require(len(calibrations) == manifest['sourceCalibratedLocalMaps'], 'calibration_count')
    region_path = root/'client/UI/OriginalWorldMapRegions.cs'
    regions = list(REGION.finditer(region_path.read_text()))
    region_ids = [int(m[1]) for m in regions]
    require(len(regions) == manifest['sourceRegionCount'] and len(set(region_ids)) == len(regions), 'region_count_or_duplicates')
    for m in regions:
        x, y, width, height = map(float, m.groups()[1:])
        require(all(map(math.isfinite, (x, y, width, height))) and width > 0 and height > 0, 'region_geometry')
        require(0 <= x <= manifest['originalWorldCanvas'][0] and 0 <= y <= manifest['originalWorldCanvas'][1], 'region_anchor_outside_canvas')
    seen = set()
    images = {}
    for entry in manifest['assets']:
        require(entry['destination'] not in seen, 'duplicate_asset')
        seen.add(entry['destination'])
        size = verify_asset(root, entry)
        relative = pathlib.PurePosixPath(entry['destination'])
        if relative.parent.name == 'local':
            scene = int(relative.stem)
            require(scene not in images, 'duplicate_scene_image')
            images[scene] = size
    actual = {str(p.relative_to(root)) for p in (root/'client/assets/ui/source/worldmap').rglob('*.png')}
    require(actual == seen, 'untracked_or_missing_manifest_image')
    profiles = {}
    rows_by_profile = {}
    input_paths = [manifest_path, calibration_path, region_path]
    for path in sorted((root/'config/configured-world').glob('maps*.json')):
        config = json.loads(path.read_text()); input_paths.append(path)
        require(config['worlddbSha256'] == manifest['worlddbSha256'] and config['unityRevision'] == manifest['sourceRevision'], 'profile_source_pin')
        rows = config['maps']; ids = [r['clientMapId'] for r in rows]
        require(len(ids) == len(set(ids)), 'duplicate_config_map')
        detailed = []
        for row in rows:
            ident = row['clientMapId']; calibration = calibrations.get(ident)
            if calibration:
                require(calibration['sceneId'] == row['sceneId'], 'configured_scene_mismatch')
            image = images.get(row['sceneId'])
            has_map = bool(calibration and image)
            native = row['availability'] == 'NativeNavigationAvailable'
            require(not native or has_map, 'native_map_missing_source_image')
            detailed.append(dict(clientMapId=ident, name=row['displayName'], sceneId=row['sceneId'],
                availability=row['availability'], experimentalNavigation=bool(row.get('experimentalNavigation')),
                calibrationPresent=bool(calibration), imagePresent=bool(image), detailImageReady=has_map,
                overviewAnchorPresent=ident in region_ids,
                logicalSize=calibration['logicalSize'] if calibration else None, imagePixelSize=image,
                logicalAndPixelSizeDiffer=bool(calibration and image and calibration['logicalSize']!=image)))
        profiles[path.name] = dict(configuredMaps=len(rows), nativeMaps=sum(r['availability']=='NativeNavigationAvailable' for r in rows),
            experimentalMapIds=[r['clientMapId'] for r in detailed if r['experimentalNavigation']],
            usableSourceImageMaps=sum(r['detailImageReady'] for r in detailed),
            mapsMissingSourceImage=[r['clientMapId'] for r in detailed if not r['detailImageReady']],
            experimentalMapsMissingSourceImage=[r['clientMapId'] for r in detailed if r['experimentalNavigation'] and not r['detailImageReady']],
            mapsWithoutCalibration=[r['clientMapId'] for r in detailed if not r['calibrationPresent']],
            nativeMapsWithoutOverviewAnchor=[r['clientMapId'] for r in detailed if r['availability']=='NativeNavigationAvailable' and not r['overviewAnchorPresent']])
        rows_by_profile[path.name] = detailed
    missing_path = root/'docs/world-map-ui/missing-local-map-resources.json'; input_paths.append(missing_path)
    missing = json.loads(missing_path.read_text())
    require(len({r['clientMapId'] for r in missing}) == len(missing), 'duplicate_missing_report_map')
    base = {r['clientMapId']:r for r in rows_by_profile['maps.v1.json']}
    require({r['clientMapId'] for r in missing} == set(profiles['maps.v1.json']['mapsMissingSourceImage']), 'stale_missing_report_set')
    for row in missing:
        actual_row = base[row['clientMapId']]
        require(row['sceneId'] == actual_row['sceneId'] and row['calibrationPresent'] == actual_row['calibrationPresent'] and
                row['runtimeAvailability'] == actual_row['availability'], 'stale_missing_report_row')
    return dict(status='PASS_STATIC_SOURCE_COVERAGE', sourceRevision=manifest['sourceRevision'], logicRevision=manifest['logicRevision'],
        assetCount=len(seen), assetBytes=sum(x['bytes'] for x in manifest['assets']), localImageCount=len(images),
        calibrationCount=len(calibrations), overviewRegionCount=len(regions), profiles=profiles,
        logicalPixelSizeDifferenceMapIds=[r['clientMapId'] for r in rows_by_profile['maps.v1.json'] if r['logicalAndPixelSizeDiffer']],
        baseMapRows=rows_by_profile['maps.v1.json'], inputSha256={str(p.relative_to(root)):hashlib.sha256(p.read_bytes()).hexdigest() for p in input_paths},
        boundaries=['No engine, Host, network, save, navigation or GPU execution.',
            'PNG headers and pinned bytes verified; this is not an independent full pixel decode.',
            'Source auto_map_setting logical dimensions are distinct from PNG pixel dimensions; differences are recorded, not treated as corruption.',
            'Provenance is checked against committed manifest pins, not freshly re-fetched upstream source.',
            'Configured/experimental/native counts are distinct and do not imply original-GS identity or complete playability.'])

if __name__ == '__main__':
    parser = argparse.ArgumentParser(); parser.add_argument('--root', type=pathlib.Path, default=pathlib.Path(__file__).resolve().parents[2]); parser.add_argument('--output',type=pathlib.Path)
    args = parser.parse_args(); result = audit(args.root)
    text = json.dumps(result, ensure_ascii=False, indent=2)+'\n'
    if args.output: args.output.write_text(text)
    else: print(text, end='')
