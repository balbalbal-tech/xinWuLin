#!/usr/bin/env python3
"""Exact map134 source facts, not a general shader parser or render converter."""
import copy
import gzip
import hashlib
import io
import json
import math
from pathlib import Path, PurePosixPath
import re

UNITY = '10997606fbcb870f23762487239e6a5fa9f7db72'
SHADER_GUID = '90273b91ae034497a243136ba05af062'
SHADER_PATH = 'Assets/Shader/UnlitTransparent.shader'
SHADER_SHA = '43f82b23fac9cdc07c65494bd5019d80fbd5960f9f13c427a3d7e0264546a034'
INPUT_NAME = 'map134-inputs.v1.json.gz'
INPUT_PIN = 'd9b9fe14b5a2d55b6b2a21419f855c7cd0b137a9faad9e8b99a07f441475f20a'
TEXTURES = {'8ee1bba4b86565c4b993343b43eb062e', '57c6ce70f909a2045bcfe940c3006527', 'f273251e293fa234fbbde6e6349be19d'}
FALSE_BOUNDARIES = {
    'declaredRenderingSourceDependenciesByteClosed': False,
    'shaderBehaviorEquivalenceProven': False,
    'originalCompiledShaderEquivalenceProven': False,
    'engineIncludeExpansionVerified': False,
    'runtimeMainTextureBindingProven': False,
    'genericRendererBehaviorProven': False,
    'renderReady': False,
    'runtimeActivation': False,
}

def require(value, message):
    if not value:
        raise ValueError(message)


def sha(raw):
    return hashlib.sha256(raw).hexdigest()


def blob(raw):
    return hashlib.sha1(b'blob ' + str(len(raw)).encode() + b'\0' + raw).hexdigest()


def canonical(value):
    return (json.dumps(value, sort_keys=True, ensure_ascii=False, separators=(',', ':'), allow_nan=False) + '\n').encode()


def compress(value):
    data = gzip.compress(canonical(value), mtime=0)
    return data[:9] + b'\xff' + data[10:]


def unique(pairs):
    result = {}
    for key, value in pairs:
        require(key not in result, 'duplicate_json_property')
        result[key] = value
    return result


def finite_float(value):
    number = float(value)
    require(math.isfinite(number), 'non_finite_json')
    return number


def json_bytes(raw):
    return json.loads(raw, object_pairs_hook=unique, parse_float=finite_float,
        parse_constant=lambda _: (_ for _ in ()).throw(ValueError('non_finite_json')))


def expand(raw, limit):
    with gzip.GzipFile(fileobj=io.BytesIO(raw)) as stream:
        decoded = stream.read(limit + 1)
    require(len(decoded) <= limit, 'decoded_byte_budget')
    return decoded


def read(path, limit):
    with open(path, 'rb') as stream:
        raw = stream.read(limit + 1)
    require(len(raw) <= limit, 'input_byte_budget')
    return raw


def pinned_json(path, pin, limit=128 * 1024, decoded_limit=512 * 1024):
    raw = read(path, limit)
    require(sha(raw) == pin, 'configuration_pin_mismatch')
    return json_bytes(expand(raw, decoded_limit))


def relative(root, name):
    require(isinstance(name, str), 'invalid_source_path')
    p = PurePosixPath(name)
    require(not p.is_absolute() and '\\' not in name and '..' not in p.parts and str(p) == name,
            'invalid_source_path')
    root = Path(root).resolve()
    target = root.joinpath(*p.parts).resolve()
    require(target.is_relative_to(root), 'source_path_escapes_root')
    return target


def check_receipt(raw, row):
    require(type(row['bytes']) is int and len(raw) == row['bytes']
            and sha(raw) == row['sha256'] and blob(raw) == row['gitBlob'], 'source_identity_mismatch')


def inputs(config_root):
    data = pinned_json(Path(config_root) / 'source-material-contract' / INPUT_NAME, INPUT_PIN)
    require(data['unityRevision'] == UNITY and data['version'] == 1
            and data['runtimeActivation'] is False, 'input_scope_mismatch')
    rows = data['supplementalWitnesses']
    require(len(rows) == 43 and len({x['path'] for x in rows}) == 43, 'supplemental_membership')
    require(len(data['materials']) == 17 and len({x['guid'] for x in data['materials']}) == 17,
            'material_membership')
    return data


def strict_yaml(text):
    """Only data via SafeLoader; aliases, directives, explicit tags, duplicate keys rejected."""
    import yaml
    class UniqueSafeLoader(yaml.SafeLoader):
        pass
    def mapping(loader, node, deep=False):
        result = {}
        for key_node, value_node in node.value:
            key = loader.construct_object(key_node, deep=deep)
            require(isinstance(key, (str, int)) and key not in result, 'duplicate_or_invalid_yaml_key')
            result[key] = loader.construct_object(value_node, deep=deep)
        return result
    UniqueSafeLoader.add_constructor(yaml.resolver.BaseResolver.DEFAULT_MAPPING_TAG, mapping)
    try:
        for token in yaml.scan(text):
            require(not isinstance(token, (yaml.tokens.AliasToken, yaml.tokens.AnchorToken,
                    yaml.tokens.TagToken, yaml.tokens.DirectiveToken)), 'unsupported_yaml_token')
        return yaml.load(text, Loader=UniqueSafeLoader)
    except yaml.YAMLError as error:
        raise ValueError('invalid_yaml') from error


def parse_material(raw):
    require(len(raw) <= 4096, 'material_byte_budget')
    prefix = '%YAML 1.1\n%TAG !u! tag:unity3d.com,2011:\n--- !u!21 &2100000\n'
    text = raw.decode('utf8', 'strict')
    require(text.startswith(prefix), 'unsupported_material_header')
    document = strict_yaml(text[len(prefix):])
    require(isinstance(document, dict) and set(document) == {'Material'}, 'material_document_shape')
    material = document['Material']
    require(isinstance(material, dict) and isinstance(material.get('m_Name'), str)
            and material['m_Name'].startswith('Sprites-Default (Instance)'), 'material_name_shape')
    env = {'m_Texture': {'fileID': 0}, 'm_Scale': {'x': 1, 'y': 1}, 'm_Offset': {'x': 0, 'y': 0}}
    white = {'r': 1, 'g': 1, 'b': 1, 'a': 1}
    saved = {'serializedVersion': 3,
        'm_TexEnvs': [{'_AlphaTex': env}, {'_MainTex': env}],
        'm_Floats': [{'PixelSnap': 0}, {'_EnableExternalAlpha': 0}],
        'm_Colors': [{'_Color': white}, {'_Flip': white}, {'_RendererColor': white}]}
    expected = {'serializedVersion': 6, 'm_ObjectHideFlags': 0,
        'm_CorrespondingSourceObject': {'fileID': 0}, 'm_PrefabInstance': {'fileID': 0},
        'm_PrefabAsset': {'fileID': 0}, 'm_Name': material['m_Name'],
        'm_Shader': {'fileID': 4800000, 'guid': SHADER_GUID, 'type': 3},
        'm_ShaderKeywords': 'ETC1_EXTERNAL_ALPHA', 'm_LightmapFlags': 4,
        'm_EnableInstancingVariants': 0, 'm_DoubleSidedGI': 0, 'm_CustomRenderQueue': 3000,
        'stringTagMap': {}, 'disabledShaderPasses': [], 'm_SavedProperties': saved}
    if 'm_BuildTextureStacks' in material:
        expected['m_BuildTextureStacks'] = []
    require(canonical(material) == canonical(expected), 'unrecognized_material_syntax_or_values')
    return material


def parse_shader(raw):
    require(len(raw) <= 4096, 'shader_byte_budget')
    require(len(raw) == 824 and sha(raw) == SHADER_SHA, 'unsupported_shader_identity')
    text = raw.decode('utf8', 'strict')
    # Fixed grammar for this one witnessed source text, not a ShaderLab interpreter.
    grammar = '''Shader "Unlit/Transparent" { Properties {
      _MainTex ("Texture", 2D) = "white" {} _Color ("Tint", Color) = (1,1,1,1)
    } SubShader {
      Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
      Blend SrcAlpha OneMinusSrcAlpha Cull Off Lighting Off ZWrite Off Pass { CGPROGRAM
      #pragma vertex vert #pragma fragment frag #include "UnityCG.cginc"
      sampler2D _MainTex; float4 _MainTex_ST; fixed4 _Color;
      struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
      struct v2f { float2 uv : TEXCOORD0; float4 vertex : SV_POSITION; };
      v2f vert(appdata v) { v2f o; o.vertex = UnityObjectToClipPos(v.vertex); o.uv = TRANSFORM_TEX(v.uv, _MainTex); return o; }
      fixed4 frag(v2f i) : SV_Target { return tex2D(_MainTex, i.uv) * _Color; }
      ENDCG } } }'''
    normalize = lambda value: re.sub(r'\s+', ' ', value).strip()
    require(normalize(text) == normalize(grammar), 'unrecognized_shader_syntax')
    return {'evidenceKind': 'RecoveredSourceTextOnly', 'nameLiteral': 'Unlit/Transparent',
        'properties': {'_MainTex': {'type': '2D', 'displayName': 'Texture', 'defaultLiteral': 'white'},
                       '_Color': {'type': 'Color', 'displayName': 'Tint', 'defaultLiteral': [1, 1, 1, 1]}},
        'subShaderTags': {'Queue': 'Transparent', 'RenderType': 'Transparent', 'IgnoreProjector': 'True'},
        'explicitSubShaderStates': {'Blend': ['SrcAlpha', 'OneMinusSrcAlpha'], 'Cull': 'Off',
                                    'Lighting': 'Off', 'ZWrite': 'Off'},
        'unspecifiedInText': ['ZTest', 'BlendOp', 'ColorMask', 'Stencil', 'Offset', 'LightMode',
                               'ShaderTarget', 'Fallback'],
        'passCount': 1, 'passNameLiteral': None,
        'vertexEntry': 'vert', 'fragmentEntry': 'frag',
        'vertexInputs': [{'type': 'float4', 'name': 'vertex', 'semantic': 'POSITION'},
                         {'type': 'float2', 'name': 'uv', 'semantic': 'TEXCOORD0'}],
        'vertexOutputs': [{'type': 'float2', 'name': 'uv', 'semantic': 'TEXCOORD0'},
                          {'type': 'float4', 'name': 'vertex', 'semantic': 'SV_POSITION'}],
        'uniforms': {'_MainTex': 'sampler2D', '_MainTex_ST': 'float4', '_Color': 'fixed4'},
        'vertexExpressions': {'position': 'UnityObjectToClipPos(v.vertex)', 'uv': 'TRANSFORM_TEX(v.uv, _MainTex)'},
        'fragmentReturnLiteral': 'tex2D(_MainTex, i.uv) * _Color', 'fragmentTarget': 'SV_Target',
        'includes': [{'name': 'UnityCG.cginc', 'bytesPresentInSupplement': False, 'expansionVerified': False}],
        'explicitColorVertexInput': False, 'explicitAlphaClip': False,
        'keywordVariantPragmas': [], 'engineDefaultValuesResolved': False}


def one(pattern, text, message):
    values = re.findall(pattern, text, re.M)
    require(len(values) == 1, message)
    return values[0]


def derive(config_root, source_root, rendering_path):
    identity = inputs(config_root)
    witnessed = {}
    metas = {}
    for row in identity['supplementalWitnesses']:
        raw = read(relative(source_root, row['path']), 8192)
        check_receipt(raw, row)
        witnessed[row['path']] = raw
        if row['path'].endswith('.meta'):
            guid = one(r'^guid: ([0-9a-f]{32})$', raw.decode(), 'meta_guid_cardinality')
            require(guid not in metas, 'duplicate_meta_guid')
            metas[guid] = row['path'][:-5]
    require(metas[SHADER_GUID] == SHADER_PATH, 'shader_meta_identity')
    shader = parse_shader(witnessed[SHADER_PATH])
    scene_row = identity['scene']
    scene = read(relative(source_root, scene_row['path']), 64 * 1024 * 1024)
    check_receipt(scene, scene_row)
    render_raw = read(rendering_path, 2 * 1024 * 1024)
    check_receipt(render_raw, identity['rendering'])
    render = json_bytes(expand(render_raw, 32 * 1024 * 1024))
    require(render['sourceCommit'] == UNITY and render['sourceSceneSha256'] == sha(scene), 'render_scope')
    selected = {x['guid']: x['sourcePath'] for x in identity['materials']}
    require({g for g, m in render['materials'].items() if m['source'].startswith('Assets/')} == set(selected),
            'export_material_membership')
    draws = [d for d in render['draws'] if d['material'] in selected]
    require(len(draws) == 20 and len({d['id'] for d in draws}) == 20, 'draw_membership')
    wanted = {d['id'] for d in draws}
    docs = {}
    all_ids = set()
    for match in re.finditer(r'^--- !u!(\d+) &(-?\d+)(?: stripped)?\r?\n(.*?)(?=^--- !u!|\Z)',
                             scene.decode('utf8', 'strict'), re.M | re.S):
        fid = int(match[2])
        require(fid not in all_ids, 'duplicate_scene_object_id')
        all_ids.add(fid)
        if fid in wanted:
            require(match[1] == '212', 'not_sprite_renderer')
            docs[fid] = match[3]
    require(set(docs) == wanted, 'source_draw_missing')
    draw_facts = []
    for draw in sorted(draws, key=lambda d: d['id']):
        body = docs[draw['id']]
        material_ref = one(r'^  m_Materials:\n((?:  - .*\n)+)', body, 'renderer_material_cardinality')
        require(material_ref == '  - {fileID: 2100000, guid: ' + draw['material'] + ', type: 2}\n',
                'renderer_material_ref_mismatch')
        sprite = one(r'^  m_Sprite: \{fileID: 21300000, guid: ([0-9a-f]{32}), type: 2\}$', body, 'sprite_ref')
        require(sprite == draw['mesh'] and draw['kind'] == 'sprite', 'export_sprite_ref')
        require(one(r'^  m_Color: (.*)$', body, 'renderer_color') == '{r: 1, g: 1, b: 1, a: 1}'
                and one(r'^  m_FlipX: (.*)$', body, 'renderer_flip_x') == '0'
                and one(r'^  m_FlipY: (.*)$', body, 'renderer_flip_y') == '0', 'unexpected_authored_renderer_values')
        require(draw['color'] == [1, 1, 1, 1] and draw['flip'] == [0, 0], 'export_renderer_values')
        texture = render['meshes'][sprite]['texture']
        require(texture in TEXTURES, 'unexpected_exported_texture')
        draw_facts.append({'sourceRendererFileId': draw['id'], 'sourceRendererClassId': 212,
            'materialGuid': draw['material'], 'sourceSpriteGuid': sprite,
            'authoredRendererColor': [1, 1, 1, 1], 'authoredFlip': [0, 0],
            'exportedSpriteTextureGuid': texture,
            'exportedTextureEvidence': 'PinnedRenderingSnapshotMeshTextureReference_NotRuntimeMainTexBinding',
            'serializedPropertyBlockNamedFieldPresent': bool(re.search('property.?block', body, re.I)),
            'runtimeOverridesKnown': False, 'runtimeMainTextureBindingProven': False})
    require({d['exportedSpriteTextureGuid'] for d in draw_facts} == TEXTURES, 'exported_texture_membership')
    receipts = {x['path']: x for x in identity['supplementalWitnesses']}
    rows = []
    for guid, path in sorted(selected.items()):
        require(metas.get(guid) == path, 'material_meta_identity')
        parsed = parse_material(witnessed[path])
        exported = render['materials'][guid]
        require(exported == {'alphaCut': 0.0, 'blend': 'alpha', 'queue': 3000, 'shader': 'Unlit/Transparent',
            'source': path, 'tint': [1., 1., 1., 1.], 'uvTransform': [1, 1, 0, 0],
            'vertexColor': False, 'zwrite': False}, 'unexpected_existing_export')
        rows.append({'key': UNITY + ':' + guid, 'materialGuid': guid, 'sourceIdentity': receipts[path],
            'metaIdentity': receipts[path + '.meta'], 'sourceSavedMaterial': parsed,
            'shaderGuid': SHADER_GUID, 'savedTextureBindingState': 'BothSerializedSlotsNull',
            'shaderMainTextureDefaultLiteral': 'white', 'runtimeMainTextureBinding': 'Unproven',
            'mainTextureScale': [1, 1], 'mainTextureOffset': [0, 0],
            'savedPropertiesWithNoExplicitTextConsumer': ['_AlphaTex', 'PixelSnap', '_EnableExternalAlpha', '_Flip', '_RendererColor'],
            'savedKeywordWithoutExplicitVariantPragma': 'ETC1_EXTERNAL_ALPHA',
            'noTextConsumerIsNotProofOfNoEngineOrRuntimeEffect': True,
            'existingExportedMaterial': exported,
            'exportedUvTransformInterpretation': 'ExistingConverterCoordinates_NotLiteralSavedOffset',
            'draws': [d for d in draw_facts if d['materialGuid'] == guid], **FALSE_BOUNDARIES})
    return {'version': 1, 'kind': 'map134-pinned-material-source-facts', 'unityRevision': UNITY,
        'inputCatalogSha256': INPUT_PIN, 'sourceSceneIdentity': scene_row,
        'renderingIdentity': identity['rendering'], 'converterProvenance': identity['converterProvenance'],
        'supplementalWitnessCount': 43, 'materialCount': 17, 'sourceDrawCount': 20,
        'shaderIdentity': receipts[SHADER_PATH], 'shaderMetaIdentity': receipts[SHADER_PATH + '.meta'],
        'shaderGuid': SHADER_GUID, 'shaderSourceFacts': shader, 'materials': rows,
        'exportedSpriteTextureGuids': sorted(TEXTURES),
        'scope': 'ExactSourceSnapshot_NotOriginalCompiledShaderProof_NotGenericRendererContract',
        'limitations': ['UnityCG.cginc expansion and Unity toolchain semantics unverified',
            'Unspecified engine states remain unspecified; no defaults resolved',
            'Saved null texture, shader white literal, exported sprite texture and runtime binding are distinct',
            'Twenty authored white and unflipped draws do not prove generic renderer behavior',
            'No original compiled shader, GPU, pixel, renderer or gameplay equivalence established',
            'No changes to existing map134 closure or shared checker'], **FALSE_BOUNDARIES}
