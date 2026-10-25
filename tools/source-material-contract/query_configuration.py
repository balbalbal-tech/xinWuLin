#!/usr/bin/env python3
"""Optional, pinned per-material source facts. Never material/runtime admission."""
import argparse
import copy
import json
from pathlib import Path
import re
from source_facts import (UNITY, INPUT_PIN, SHADER_GUID, FALSE_BOUNDARIES, TEXTURES,
                          inputs, pinned_json, require)

CATALOG_NAME = 'map134.v1.json.gz'
CATALOG_PIN = '951dcd979138b0dfbd8118c9f5a2a0390174b33758d41f797bfb74e04f62f9cd'


class MaterialSourceFacts:
    def __init__(self, config_root):
        directory = Path(config_root) / 'source-material-contract'
        self._catalog = None
        self._rows = {}
        if not directory.exists() and not directory.is_symlink():
            return
        # Only whole bundle absence is optional. Partial presence or tampering fails.
        identity = inputs(config_root)
        value = pinned_json(directory / CATALOG_NAME, CATALOG_PIN)
        require(value['version'] == 1 and value['kind'] == 'map134-pinned-material-source-facts'
            and value['unityRevision'] == UNITY and value['inputCatalogSha256'] == INPUT_PIN,
            'catalog_scope_mismatch')
        require(value['materialCount'] == len(value['materials']) == 17
            and value['sourceDrawCount'] == 20 and value['supplementalWitnessCount'] == 43
            and value['shaderGuid'] == SHADER_GUID
            and set(value['exportedSpriteTextureGuids']) == TEXTURES, 'catalog_membership_mismatch')
        for key in FALSE_BOUNDARIES:
            require(value[key] is False, 'catalog_admission_not_allowed')
        expected = {x['guid']: x['sourcePath'] for x in identity['materials']}
        draw_ids = set()
        for row in value['materials']:
            guid = row['materialGuid']
            require(guid in expected and guid not in self._rows and row['key'] == UNITY + ':' + guid
                and row['sourceIdentity']['path'] == expected[guid], 'material_identity_mismatch')
            for key in FALSE_BOUNDARIES:
                require(row[key] is False, 'material_admission_not_allowed')
            for draw in row['draws']:
                require(draw['sourceRendererFileId'] not in draw_ids and draw['materialGuid'] == guid
                    and draw['runtimeMainTextureBindingProven'] is False
                    and draw['runtimeOverridesKnown'] is False, 'draw_identity_or_admission_mismatch')
                draw_ids.add(draw['sourceRendererFileId'])
            self._rows[guid] = row
        require(set(self._rows) == set(expected) and len(draw_ids) == 20, 'catalog_exact_membership')
        self._catalog = value

    def summary(self):
        return {'status': 'MaterialCatalogUnavailable' if self._catalog is None else 'VerifiedPinnedSourceFacts',
            'unityRevision': UNITY, 'materialCount': len(self._rows),
            'sourceDrawCount': 0 if self._catalog is None else 20,
            'catalogSha256': None if self._catalog is None else CATALOG_PIN,
            'scope': 'Map134RecoveredSourceSnapshotOnly', **FALSE_BOUNDARIES}

    def query(self, key):
        require(isinstance(key, str) and re.fullmatch(re.escape(UNITY) + r':[0-9a-f]{32}', key),
            'expected_exact_unity_revision_and_lowercase_material_guid')
        guid = key.split(':')[1]
        if self._catalog is None or guid not in self._rows:
            return {'status': 'MaterialCatalogUnavailable' if self._catalog is None else 'UnknownMaterialInPinnedScope',
                    'key': key, 'material': None, **FALSE_BOUNDARIES}
        return copy.deepcopy({'status': 'VerifiedPinnedSourceFacts', 'key': key,
            'catalogSha256': CATALOG_PIN, 'inputCatalogSha256': INPUT_PIN,
            'material': self._rows[guid], 'shaderIdentity': self._catalog['shaderIdentity'],
            'shaderSourceFacts': self._catalog['shaderSourceFacts'],
            'sourceSceneIdentity': self._catalog['sourceSceneIdentity'],
            'renderingIdentity': self._catalog['renderingIdentity'],
            'limitations': self._catalog['limitations'], **FALSE_BOUNDARIES})


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config-root', required=True)
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument('--key')
    mode.add_argument('--summary', action='store_true')
    args = parser.parse_args()
    facts = MaterialSourceFacts(args.config_root)
    result = facts.summary() if args.summary else facts.query(args.key)
    print(json.dumps(result, ensure_ascii=False, sort_keys=True, indent=2))


if __name__ == '__main__':
    main()
