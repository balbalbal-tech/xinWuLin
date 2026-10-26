#!/usr/bin/env python3
"""NEW worlddb authoring projection, never an original GS map association.
Only existing, pinned converted native navigation gets an entry. No terrain or nav is fabricated.
"""
import argparse
import gzip
import hashlib
import json
from pathlib import Path


def build(chain_path, readiness_path, maps_directory):
    chain = json.loads(gzip.decompress(Path(chain_path).read_bytes()))
    readiness = json.loads(gzip.decompress(Path(readiness_path).read_bytes()))
    by_id = {row['clientMapId']: row for row in readiness['rows']}
    rows = []
    for mapping in chain['maps']:
        status = by_id[mapping['mapId']]
        available = status['manifestStatus'] == 'converted'
        name = mapping['clientLoadAddress']
        if not name or name.strip() != name or any(not (c.isascii() and (c.isalnum() or c in '_ ')) for c in name):
            raise ValueError('Unsafe configured resource basename')
        x = z = digest = None
        if available:
            data = (Path(maps_directory) / name / 'navigation.json.gz').read_bytes()
            if not 1 <= len(data) <= 64 * 1024 * 1024:
                raise ValueError('Navigation payload budget')
            digest = hashlib.sha256(data).hexdigest()
            if digest != status['witnesses']['navigation']['expectedSha256']:
                raise ValueError('Navigation witness changed: ' + name)
            nav = json.loads(gzip.decompress(data))['navigation']
            if nav['kind'] != 'unity-native-navmesh-v16' or nav['source']['scene'] != f'Assets/AssetUse/Scene/{name}.unity' or nav['source']['commit'] != chain['unityRevision']:
                raise ValueError('Navigation source identity changed: ' + name)
            vertices = nav['vertices']
            def area(polygon):
                ids = polygon['vertices']
                return abs(sum(vertices[ids[i] * 2] * vertices[ids[(i + 1) % len(ids)] * 2 + 1] - vertices[ids[(i + 1) % len(ids)] * 2] * vertices[ids[i] * 2 + 1] for i in range(len(ids))))
            ids = max(nav['polygons'], key=area)['vertices']
            x = sum(vertices[i * 2] for i in ids) / len(ids)
            z = sum(vertices[i * 2 + 1] for i in ids) / len(ids)
        rows.append(dict(clientMapId=mapping['mapId'], runtimeMapId=1_000_000 + mapping['mapId'], sceneId=mapping['sceneId'], resourceName=name,
                         displayName=mapping['originalMap']['strName'], isWild=not mapping['originalMap']['flags']['isMainCity'],
                         availability='NativeNavigationAvailable' if available else 'SourceReferenceConversionFailed' if status['manifestStatus'] == 'failed-missing-source-references' else 'NotConverted',
                         navigationSha256=digest, entryX=x, entryZ=z, entryPolicy='NEW-largest-native-polygon-center-v1' if available else None))
    return dict(version=1, profile='new-configured-world-v1', unityRevision=chain['unityRevision'], worlddbSha256=chain['worlddbSha256'],
                mapIdentityPolicy='NEW-client-resource-namespace-not-original-GS', originalGsPairingRecovered=False, maps=rows)


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--resource-chain', required=True)
    parser.add_argument('--readiness', required=True)
    parser.add_argument('--maps-directory', required=True)
    parser.add_argument('--out', required=True)
    args = parser.parse_args()
    result = build(args.resource_chain, args.readiness, args.maps_directory)
    Path(args.out).write_text(json.dumps(result, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')
