#!/usr/bin/env python3
"""Retain the pinned original WarehouseForm without inventing missing art.

Separate from convert_source_ui.py and its shared manifest. The original source
audit must be present locally; this script performs no network or GUI actions.
All provenance and unresolved source bindings are embedded in the output JSON.
"""
from pathlib import Path
import argparse
import hashlib
import json
import re

from convert_source_ui import read_docs, ref, xy, color

COMMIT = '10997606fbcb870f23762487239e6a5fa9f7db72'
FORM = 'Assets/OtherAssets/Gui/WarehouseForm.prefab'
FORM_BLOB = '3cb355de6296a299f24b359677fb5c67edf96faf'
FORM_SHA256 = '0ad1087dcbc0b6a3f39c14c23ee0ae6ee803297058f2bcc9c6e78f78c5a8b303'
FONT_GUID = '0df7027341efc9c41b65d73267543d82'
FONT_SOURCE = 'Assets/Font/UTM CAFETA_55.ttf'
FONT_BLOB = '17e8ea57b11bd91e9f06ac86254de6f128c922ce'
FONT_SHA256 = '04d2424978ab93cd524970aff21200ec88358176992af718ecd9fe96be5ae4b8'
FONT_RETAINED = 'UTM CAFETA_73_04d2424978.ttf'
ATLAS = {
    'UI_BG': ('e71ff7cf3ad0967377f7ab9f0dd1de15dc5d2cfb', 'f2227846de96faf4882a20eedb985b80', 'UI_BG_9edae7ec1a.png', '9edae7ec1a956039676080ebdb6fc1c44f60b7df4c1ec7500682267c270751ec'),
    'UI_BG_1': ('223c19c538b36230f991d3868b678af3cd1cb1e5', '6c825e2f865f55f41ad11fa434ec4d21', 'UI_BG_1_389440ff29.png', '389440ff29add23342494cb3dddca0d53343b608327def6a1c40bb89e4707d89'),
    'UI_BG_2': ('39b30a4e855abdf981e60e88760a3c6c9c0ab2f3', '953a27b91936e1f4dba23e1950387e38', 'UI_BG_2_75b384c0e0.png', '75b384c0e03de4768326c1387ee1d6d6792f3be92d677dbaaf5af9ee43c3855e'),
    'UI_Button': ('f58451abf19dbd3be756c19fcf1430534f6edba2', '142038e97b2569544b9b1f2419417802', 'UI_Button_f88be553bf.png', 'f88be553bf1d7ea72a38559e8f26c27bba15bc17a3c28da92e579f8c9d25cc5e'),
    'UI_Icon': ('49e30969d67ca53d166db5bec94dd25340f19319', '738524c2f845560468a90bbc61fec735', 'UI_Icon_0329f7e3ca.png', '0329f7e3ca3e45a7586e6105ede2308e1d1627cad6df9e97ae6bad7db72c26aa'),
    'UI_Item': ('58b2c69f57062b4e54a21c35d76ae95659783bff', '148a32e1a2a1c014e842682d0cac9170', 'UI_Item_d6c2b728b1.png', 'd6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3'),
    'FaceExpression': ('4548c2646204735051cef8823c702f6132df5cc2', '908261dd59bd87b4fb388716d3f1df6f', None, None),
}

def digest(path):
    return hashlib.sha256(path.read_bytes()).hexdigest()

def blob(path):
    data = path.read_bytes()
    return hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest()

def convert(source, target):
    prefab = source / FORM
    if blob(prefab) != FORM_BLOB or digest(prefab) != FORM_SHA256:
        raise ValueError('WarehouseForm differs from the pinned original source')
    output = target / 'client/assets/ui/source'
    atlases, dependencies, atlas_receipts, gaps = {}, {}, [], []
    for name, (expected_blob, guid, texture, sha) in ATLAS.items():
        path = source / 'Assets/Resources' / (name + '.prefab')
        if blob(path) != expected_blob:
            raise ValueError('Pinned atlas mismatch: ' + name)
        meta = Path(str(path) + '.meta')
        if not re.search(r'^guid: ' + re.escape(guid) + r'$', meta.read_text(), re.M):
            raise ValueError('Original atlas GUID mismatch: ' + name)
        data = next(o['data'] for o in read_docs(path).values() if 'mSprites' in o['data'])
        route = 'res://assets/ui/source/' + texture if texture else None
        if texture:
            if digest(output / texture) != sha:
                raise ValueError('Retained original PNG mismatch: ' + texture)
            dependencies[route] = {'source': 'Assets/Texture2D/' + name + '.png', 'sha256': sha}
        atlases[guid] = ({str(s['name']): s for s in data['mSprites']}, route)
        atlas_receipts.append({'source': path.relative_to(source).as_posix(), 'blob': expected_blob,
                               'sha256': digest(path), 'guid': guid, 'texture': route})
    font_meta = source / (FONT_SOURCE + '.meta')
    if not re.search(r'^guid: ' + FONT_GUID + r'$', font_meta.read_text(), re.M):
        raise ValueError('Original warehouse font GUID mismatch')
    if blob(output / FONT_RETAINED) != FONT_BLOB or digest(output / FONT_RETAINED) != FONT_SHA256:
        raise ValueError('Retained font is not byte-identical to original warehouse font')
    font_route = 'res://assets/ui/source/' + FONT_RETAINED
    dependencies[font_route] = {'source': FONT_SOURCE, 'blob': FONT_BLOB, 'sha256': FONT_SHA256,
                                'guid': FONT_GUID, 'mapping': 'byte-identical original font'}

    def font(value):
        guid = value.get('guid', '')
        if guid and guid != FONT_GUID:
            raise ValueError('Unexpected original font GUID: ' + guid)
        return font_route if guid else ''

    def sprite(data, component_id, line):
        guid = data.get('mAtlas', {}).get('guid', '')
        name = str(data.get('mSpriteName') or '')
        entry, route = atlases.get(guid, ({}, None))
        selected = entry.get(name)
        if not guid or not selected or not route:
            reason = ('null original atlas reference' if not guid else
                      'sprite name absent from original atlas' if not selected else
                      'original atlas texture unavailable')
            gaps.append({'componentId': str(component_id), 'sourceLine': line, 'atlasGuid': guid,
                         'spriteName': name, 'reason': reason})
            return None
        return {'name': name, 'texture': route,
                'rect': [selected[k] for k in ('x', 'y', 'width', 'height')],
                'border': [selected.get('border' + k, 0) for k in ('Left', 'Top', 'Right', 'Bottom')],
                'padding': [selected.get('padding' + k, 0) for k in ('Left', 'Top', 'Right', 'Bottom')],
                'guid': guid}

    docs, nodes = read_docs(prefab), []
    for fid, obj in docs.items():
        if obj['class'] != 1:
            continue
        go = obj['data']
        components = [(ref(c['component']), docs[ref(c['component'])]) for c in go['m_Component']]
        transform = next((i, c['data']) for i, c in components if c['class'] in (4, 224))
        t = dict(transform[1]); t['_fileId'] = str(transform[0])
        node = {'id': str(fid), 'name': str(go['m_Name']), 'line': obj['line'],
                'active': bool(go['m_IsActive']), 'transform': t, 'components': []}
        for cid, component in components:
            if component['class'] in (4, 224):
                continue
            c = component['data']
            item = {'id': str(cid), 'class': component['class'], 'line': component['line'], 'serialized': c}
            if 'mSpriteName' in c:
                item.update(kind='image', sprite=sprite(c, cid, component['line']), color=color(c.get('mColor', {})),
                            imageType=c.get('mType', 0), fill=c.get('mFillAmount', 1),
                            fillMethod=c.get('mFillDirection', 0), fillOrigin=1 if c.get('mInvert') else 0, preserveAspect=False)
            elif 'mText' in c:
                item.update(kind='text', text=str(c.get('mText') or ''), font=font(c.get('mTrueTypeFont', {})),
                            fontSize=c.get('mFontSize', 30), color=color(c.get('mColor', {})),
                            align={0: 1, 1: 2, 2: 4}.get(c.get('mAlignment', 0), 1), vertical=512,
                            wrap=c.get('mOverflow') != 2, overflow=c.get('mOverflow', 0),
                            outline=c.get('mEffectStyle', 0), outlineColor=color(c.get('mEffectColor', {})))
            elif 'inputType' in c and 'label' in c and 'onSubmit' in c:
                label = docs.get(ref(c['label']), {}).get('data', {})
                piv, w, h = label.get('mPivot', 4), label.get('mWidth', 0), label.get('mHeight', 0)
                item.update(kind='input', placeholder=str(label.get('mText') or ''), secret=c.get('inputType') == 2,
                            font=font(label.get('mTrueTypeFont', {})), fontSize=label.get('mFontSize', 30),
                            color=color(c.get('activeTextColor', {})), textComponent=str(ref(c['label'])),
                            maxLength=c.get('characterLimit', 0), rect=[-w * (piv % 3) * .5, -h * (piv // 3) * .5, w, h],
                            depth=label.get('mDepth', 0))
            elif 'onClick' in c or ('startsActive' in c and 'activeSprite' in c):
                collider = next((o['data'] for _, o in components if o['class'] == 65), {})
                size, center = xy(collider.get('m_Size', {})), xy(collider.get('m_Center', {}))
                item.update(kind='button', target='', transition=0, interactable=bool(c.get('m_Enabled', 1)),
                            rect=[center[0] - size[0] / 2, -center[1] - size[1] / 2, *size])
                if 'startsActive' in c:
                    item.update(kind='toggle', graphic=str(ref(c['activeSprite'])), hideGraphic=str(ref(c.get('hideSprite'))),
                                isOn=bool(c.get('startsActive')), group=c.get('group', 0))
            if 'mWidth' in c:
                piv, w, h = c.get('mPivot', 4), c['mWidth'], c['mHeight']
                item.update(rect=[-w * (piv % 3) * .5, -h * (piv // 3) * .5, w, h], depth=c.get('mDepth', 0), flip=c.get('mFlip', 0))
            node['components'].append(item)
        nodes.append(node)
    if len(nodes) != 241 or len(gaps) != 24:
        raise ValueError('Original warehouse retention count changed')
    return {'format': 1, 'sourceCommit': COMMIT, 'source': FORM, 'sha256': FORM_SHA256,
            'runtime': 'NGUI retained original layout; NEW safe controller adapter, original controller unavailable',
            'referenceSize': [1920, 1080], 'nodes': nodes,
            'provenance': {'sourceBlob': FORM_BLOB, 'sourceUrl': 'https://github.com/balbalbal-tech/jianxia2/blob/' + COMMIT + '/' + FORM,
                           'atlases': atlas_receipts, 'dependencies': dependencies,
                           'sourceGaps': gaps, 'originalControllerRecovered': False}}

def main():
    target = Path(__file__).resolve().parents[1]
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--source', type=Path, default=target.parent / 'analysis-inputs/ordinary-storage-ui-20261008/source')
    parser.add_argument('--target', type=Path, default=target)
    parser.add_argument('--check', action='store_true')
    args = parser.parse_args()
    data = convert(args.source.resolve(), args.target.resolve())
    result = args.target / 'client/assets/ui/source/LegacyWarehouseForm.json'
    encoded = (json.dumps(data, ensure_ascii=False, separators=(',', ':')) + '\n').encode()
    if args.check:
        if not result.is_file() or result.read_bytes() != encoded:
            raise ValueError('Stale retained LegacyWarehouseForm.json')
    else:
        result.parent.mkdir(parents=True, exist_ok=True)
        if not result.is_file() or result.read_bytes() != encoded:
            temp = result.with_suffix('.json.tmp'); temp.write_bytes(encoded); temp.replace(result)
    print(json.dumps({'check': args.check, 'source': FORM, 'nodes': len(data['nodes']),
                      'components': sum(len(n['components']) for n in data['nodes']),
                      'sourceGaps': len(data['provenance']['sourceGaps']), 'sha256': hashlib.sha256(encoded).hexdigest()}))

if __name__ == '__main__':
    main()
