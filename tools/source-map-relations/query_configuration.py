#!/usr/bin/env python3
"""Read-only, pinned GS/client map configuration queries. Never runtime admission."""
import argparse
import copy
from chunked_evidence import read_logical
import gzip
import hashlib
import io
import json
import posixpath
from pathlib import Path

GS = '5988037fa7f800370581c30c23d3b12a37655a9c'
UNITY = '10997606fbcb870f23762487239e6a5fa9f7db72'
PINS = {
    'source-map-authoring/maps.v1.json.gz': 'cfe12c12aaf22273f53cfca03dc042b0bfaa38b4f0d9ad18364e5cef4e2c94da',
    'source-map-relations/client-relations.v1.json.gz': 'fc05e8f280a6c97af02b2b0568c57af263b61db5bc7be4d49a0bd5376d758405',
    'source-map-relations/blocked-candidates.v1.json.gz': '06144c64d78d6c66c5e9e7eddc6f3263e1414dc59071c4da932c247d97bdbb8e',
}
RESOURCE_PATH = 'source-map-resource-chain/catalog.v1.json.gz'
RESOURCE_PIN = '46b8ac15b46fdc883ec942fa99ed57ed8f8cbc5650a0362af127f149a948b69a'
READINESS_PATH = 'source-map-resource-readiness/readiness.v1.json.gz'
READINESS_PIN = '75f0325569db3a87a815679f0224fd8ae20bbe99d5be680fe241b75e8d96b2b3'
STATIC_CLOSURE_PATH = 'source-map-render-closure/closure.v1.json.gz'
STATIC_CLOSURE_PIN = 'cd0947e1e0edc6142f79794dbbac24ddf7a082e362dcab57a8b3a90988b3bc0f'
STATIC_MAP9_PATH = 'source-map-render-closure-map9/closure.v1.json.gz'
STATIC_MAP9_PIN = 'd9315d1fd1dc882cc0feda47fd7c021955c600d5b35e968762282882875f9dfe'
STATIC_MAP9_SOURCE_PIN = 'c332288f4222c0c21e8c5b7dba1eb79fa9a3b99455a9c397fc7a2334fe3fb22f'
STATIC_MAP9_CONVERTED_PIN = '8e16b187784b982e70e3eeff6a2d3107c10303101db4b3d125f1ad1692cba04d'
STATIC_MAP105_PATH = 'source-map-render-closure-map105/closure.v1.json.gz'
STATIC_MAP105_PIN = '0357f7130a8a8c54c53146e6ac882a22c021f13bfa2dd20e4aafaf3a0799742f'
STATIC_MAP105_SOURCE_PIN = '0d690ca5611efd772c5dd78ce5c62ade878dd04a1c9b1a21c634aff6c8609eb7'
STATIC_MAP105_CONVERTED_PIN = '4386ee8e34d767c8ce30a5a668455dd32dcbfdca378abac8045c9920fca0db3c'
STATIC_MAP67_PATH = 'source-map-render-closure-map67/closure.v1.json.gz'
STATIC_MAP67_PIN = '7c4dd7675854ef1c38d4abc05e0c59b4b619ecc0833782d90ca9d6851e73163f'
STATIC_MAP67_SOURCE_PIN = '74f4367edff4025af4245eff1e847a1f0b37ceab018328afa5f93f464553857e'
STATIC_MAP67_CONVERTED_PIN = '64c417e1210be0f457f2c3e3747b2e5c44837d128eb9591f5140f42504434e1f'
STATIC_MAP38_PATH = 'source-map-render-closure-map38/closure.v1.json.gz'
STATIC_MAP38_PIN = '67b88dd5f1bf4f7ec37f611ef70cdb75623782c9c9af016b87a3b58ecf024272'
STATIC_MAP38_SOURCE_PIN = 'e3b265fcce501e16eed8fcb0891857b010865b613d1eaebaeb0f758df7f7a3bb'
STATIC_MAP38_CONVERTED_PIN = 'a5191e466072a42fbc1eb3e3ad0e58c4e3ab4a4b3adf2ce4c28adfa10c10964c'
STATIC_MAP71_PATH = 'source-map-render-closure-map71/closure.v1.json.gz'
STATIC_MAP71_PIN = '7d80b79fb86588ae10a23a5b99a890661696b5ec43258a444f6d1bf30561de1a'
STATIC_MAP71_SOURCE_PIN = '7b61d8a1894d519cfaf9a1d13e7c69b39f81d769fed6968b00bba9b8d301924b'
STATIC_MAP71_CONVERTED_PIN = '086add1ca9bf6e2b51b057b27cf440b18ef4a417bcbfc30195cd9890ebb05756'
STATIC_MAP86_PATH = 'source-map-render-closure-map86/closure.v1.json.gz'
STATIC_MAP86_PIN = '6f84a57e12ca16d0c7f49e4da2707df60214ec55cce9277c64b5816552a53ca3'
STATIC_MAP86_SOURCE_PIN = 'c9b3ca8b970a9cb1b6b02944e57c7ae4404da71c616f9411b2bce8e5e9c569a8'
STATIC_MAP86_CONVERTED_PIN = 'e2efb184927babbceeab5a42da9fbecaf73d1d6f9bbaf6c5fb213d05b6a324d7'
STATIC_MAP134_PATH = 'source-map-render-closure-map134/closure.v1.json.gz'
STATIC_MAP134_PIN = '99f89fea50b8eafa1a71304fbcf4afc7049554a880982d20fbb0f0224f2d2433'
STATIC_MAP134_SOURCE_PIN = '9b8233211a49e37eee6dc651032df423a9f3133aa967ea1e9ba5d8c57cdf4d82'
STATIC_MAP134_CONVERTED_PIN = '236a9384a87a2efbf002d454c6551f4997717bfc80891ac650feb75c37db3e4e'
STATIC_MAP93_PATH = 'source-map-render-closure-map93/closure.v1.json.gz'
STATIC_MAP93_PIN = 'b87518bb5cd15f3d807fbc987c3b463b98c48d7ae0affb2a969db6288f969725'
STATIC_MAP93_SOURCE_PIN = '674e0c62eff35afe0a269722562bb13ffae6929c5264bffba6a04dd735e77b9a'
STATIC_MAP93_CONVERTED_PIN = 'b2950245a78448f674df727eca691c746a98779dc580cc2d586e15f51b533bc7'
STATIC_MAP107_PATH = 'source-map-render-closure-map107/closure.v1.json.gz'
STATIC_MAP107_PIN = '2c8942cd330c72f61fd4f2bbc2b78a80d2fe7777acc359f68571fcf6292d2488'
STATIC_MAP107_SOURCE_PIN = '3f64d911b42eea2bad17557d7ea0cbd3c1c5b4b533d18ecbc040e612c9bbc816'
STATIC_MAP107_CONVERTED_PIN = '2b2df26c180cb25b07bf19f998028b92d5747f10b858112a0058d1887002c304'
STATIC_MAP33_PATH = 'source-map-render-closure-map33/closure.v1.json.gz'
STATIC_MAP33_PIN = '9d79237f8294694bfbfdf8f4ac3ca34f94edf3aeba0625a6a2ece7facf5dd42d'
STATIC_MAP33_SOURCE_PIN = 'ba8f22a5bb3ee43e8d2f16f1004905a3e816e079733e498c97e9659600508f32'
STATIC_MAP33_CONVERTED_PIN = 'c59b19f836767e5f06e1aa08c6a342a85ec85b58a985541849702809bffea321'
STATIC_MAP29_PATH = 'source-map-render-closure-map29/closure.v1.json.gz'
STATIC_MAP29_PIN = '4d2f1faac2c911cd4ee47250de8900c9cad43d8954a6e8e75f2fa7a00ceb9432'
STATIC_MAP29_SOURCE_PIN = '599de3da6841802c473de866987c56b5c3c2fdadb8cc447567cc775c273fa023'
STATIC_MAP29_CONVERTED_PIN = '468b8c91f617f6aed69ea9cb68139d1c97ed24309f8dff71c8266be373aa8761'
STATIC_MAP3_PATH = 'source-map-render-closure-map3/closure.v1.json.gz'
STATIC_MAP3_PIN = '15d4dcbfba9a45384751056cbd652c19b5dd351ca5b0e9f60f94c7485429efec'
STATIC_MAP3_SOURCE_PIN = '80524ff2bd44feaf0be33c2661fa2b2dc80031ef1fed16f0ab6158b7af45af92'
STATIC_MAP3_CONVERTED_PIN = 'fabb95d2e9130be332a8ef6fb84b44f21d733e0d74b6fdb3ec72447e3886049b'
STATIC_MAP27_PATH = 'source-map-render-closure-map27/closure.v1.json.gz'
STATIC_MAP27_PIN = '5c18f50f1983ac9862006245625ceccf61f8d2f6bd036775b4d49e116dd05fd0'
STATIC_MAP27_SOURCE_PIN = '77d8b6a18a9727e2e864e3b6b1ab1d25aed767a2f5e21086f74776f558b89351'
STATIC_MAP27_CONVERTED_PIN = '60e03a6a868965220e51f43342688242b92a83b2bb952a761ee74a57a389180e'
STATIC_MAP1_PATH = 'source-map-render-closure-map1/closure.v1.json.gz'
STATIC_MAP1_PIN = '08a25fc27226a3d244be43efdbb9589dfdb3fb73bfb4c20993759bc47f25791a'
STATIC_MAP1_SOURCE_PIN = '8f8bc225cabbf0204fe1dbb7acf504a3e4cedc051ab7cdec3df54d4e68e8a779'
STATIC_MAP1_CONVERTED_PIN = '560f5cbef6d2b87db276c6ad3ecd6df1322e13e2a40bd0b9c1643349e2058b6a'
STATIC_MAP34_PATH = 'source-map-render-closure-map34/closure.v1.json.gz'
STATIC_MAP34_PIN = '3634c8105fb4d04012492d03d316979874d1a61c40820bb04bdaf694121c19ca'
STATIC_MAP34_SOURCE_PIN = '9b4e39e73617d6fbb8960ea93e300d387e05e6e27ec26b2a70169497b5f7fb54'
STATIC_MAP34_CONVERTED_PIN = 'ec58d13c245e76f8a6ff62c19a91bc2abfa00931d2dc3b2e52a6a8dad3da2689'
STATIC_MAP5_PATH = 'source-map-render-closure-map5/closure.v1.json.gz'
STATIC_MAP5_PIN = '6ab56319b17b01aeefc24d77588b1062a6ddf7c5f987c2552fafa4dc6f46a13f'
STATIC_MAP5_SOURCE_PIN = '560cbe226dfafb650ad1ade7dd0936d98ab9ab52f7b2de485dd6e2589f057a90'
STATIC_MAP5_CONVERTED_PIN = '2a55f408b6d2c194d2e0ae864b9a3fab778724e817d202b0913c9113f2e790f6'
STATIC_MAP22_PATH = 'source-map-render-closure-map22/closure.v1.json.gz'
STATIC_MAP22_PIN = 'f07b1dc446e3a966d6fb284297db8a3062fb555c8b1e94a2156f27d8e34cff7b'
STATIC_MAP22_SOURCE_PIN = 'd2695469359e696e9d13213e5bf932269fe06939d4fac55061173368f94721f1'
STATIC_MAP22_CONVERTED_PIN = '7361f5c947c1ebcb060ee621886e26eb87b02308fa79309e8f1995d27c538d28'
STATIC_MAP7_PATH = 'source-map-render-closure-map7/closure.v1.json.gz'
STATIC_MAP7_PIN = '664b73c4119cdf0350386a344bd6058154523792fc32afaa7097c2a87fc0f1ab'
STATIC_MAP7_SOURCE_PIN = 'eb1db7e4c2c99645f174e327a6ff97c60d1aa76f733d52c6716c86ffe64bc565'
STATIC_MAP7_CONVERTED_PIN = '54adb4be50152b8829cf40472b362832658e2cbbc1d2658ad83800ba7b9210fa'
STATIC_MAP4_PATH = 'source-map-render-closure-map4/closure.v1.json.gz'
STATIC_MAP4_PIN = 'be82d24b3bfaa75660783dd36ad21abed20fc2cec8a47c090e069e5886fe70e9'
STATIC_MAP4_SOURCE_PIN = '96c8131810cb0c49a377b9b6b941a41fc862b4eb7d966b024fd27187dd18f93f'
STATIC_MAP4_CONVERTED_PIN = 'aa2af836b52fece175628c95488ea631dd9a9fecc62aaea39a8fe8ca35cbf2f4'
STATIC_MAP36_PATH = 'source-map-render-closure-map36/closure.v1.json.gz'
STATIC_MAP36_PIN = '95a4f208f726c4a7270ca4f89c25ef7084f8647c68992f437ed58a8af32b2b29'
STATIC_MAP36_SOURCE_PIN = '3c00559af0ba9d1bf9890c86485e54bd523a76f2b51c18e9bb08682e4783de28'
STATIC_MAP36_CONVERTED_PIN = 'b47d9cf9043559625ae82458b407d5140e19a5e058c0a15487a7c6eb387e956b'
STATIC_MAP37_PATH = 'source-map-render-closure-map37/closure.v1.json.gz'
STATIC_MAP37_PIN = '2c88d286c23516bd42e34b96008c43fa97f5e04c23dcc863bb05324582491ca6'
STATIC_MAP37_SOURCE_PIN = '5881827d36b42c055330f0fde2e9d6d182027909c119af5c06ae2da5d879127f'
STATIC_MAP37_CONVERTED_PIN = 'b15f2ed8af6eebca263c07f622ce8cfd0d17e92ddafc69a2cfafe20934e5388e'
STATIC_MAP35_PATH = 'source-map-render-closure-map35/closure.v1.json.gz'
STATIC_MAP35_PIN = 'bf6686867c552eab742dcfe98987556b0ebe2d6ebda19c5e25959bc677f2680e'
STATIC_MAP35_SOURCE_PIN = 'ed0e721efb5be08d285902c760f94a78190ffe54248f1b7eef7d5535f69bedf0'
STATIC_MAP35_CONVERTED_PIN = '8b4d668d40f3188d2aca6184efb7115f4dda404ddd29753f89d4cd47f13af775'
STATIC_MAP39_PATH = 'source-map-render-closure-map39/closure.v1.json.gz'
STATIC_MAP39_PIN = '857b555a950fa712bd1cc21282f17ffa60f747c2bdec69b4bea51fe229d45dff'
STATIC_MAP39_SOURCE_PIN = 'bae0ec72b46e244e39ec539eecfc6a713193aa0cea99fb6bb6ebc4500555674d'
STATIC_MAP39_CONVERTED_PIN = '53669fb0ec78ad588f3dba681773ba51ee8f17e24b1e55e4dfe2309468aa30cc'
STATIC_MAP41_PATH = 'source-map-render-closure-map41/closure.v1.json.gz'
STATIC_MAP41_PIN = '4e1c80653bdafbeece22ec7a86219d6f758c01ace85527784827b8b490d64b54'
STATIC_MAP41_SOURCE_PIN = 'fc084053636c0cc0e1e613d8c6b6d0491e612a9f91aa276d1d98f33bf6ca70d4'
STATIC_MAP41_CONVERTED_PIN = 'a60c63b094ceda6d24e9cc4ce9d6868cb9ed8c500dc66937191c78d159b1ad2f'
STATIC_MAP2_PATH = 'source-map-render-closure-map2/closure.v1.json.gz'
STATIC_MAP2_PIN = '333fc8219ed6275a99c2ceb7b5aecf8851ea1a6c2dd0e40c0402d5b0b0c200a3'
STATIC_MAP2_SOURCE_PIN = 'fea27ffe53c1ca7a5c5300bfeb8e093240d14082888e8990c5b564aab40d9edc'
STATIC_MAP2_CONVERTED_PIN = 'c223a1e3739e2fdc4be965e37613cdd26c3211965ea3fb33bb48bd7a7fe5a95a'
STATIC_MAP14_PATH = 'source-map-render-closure-map14/closure.v1.json.gz'
STATIC_MAP14_PIN = '1956e030d4d34f84ac109159014c3cab5c26f4cf40aa5e3432a3cfcd89a3e099'
STATIC_MAP14_SOURCE_PIN = '1d5158e584018a5bf44a5454040a8d2a3bbd269af681660c2c210b816559dadb'
STATIC_MAP14_CONVERTED_PIN = '34618d3816b05b53a6edf5ddea8bbacb72935cc79d0d8aa82e907a3c362cd958'
STATIC_MAP12_PATH = 'source-map-render-closure-map12/closure.v1.json.gz'
STATIC_MAP12_PIN = 'b916629adfa769b44841b9f791b968f9d15006a9f4119b68c9ccef1d0323b64e'
STATIC_MAP12_SOURCE_PIN = 'c73bc96e0bad7c9bbe71770b20a7d78c12177d439887218cbb8ec6536eff6eaa'
STATIC_MAP12_CONVERTED_PIN = '2c85ee071f4c801ecf2bc60680b6ca11ce4a04e411b6fb082afad3b01e2c8f88'
STATIC_MAP12_INACTIVE_PATH = 'source-map-render-closure-map12/inactive-original-only-asset-coverage.json.gz'
STATIC_MAP12_INACTIVE_PIN = 'ca212d8ed9f113918dfc4cddf790a622e915f338beec39ea041cd8e3ab78a2d9'
STATIC_MAP12_HIERARCHY_PATH = 'source-map-render-closure-map12/source-hierarchy-evidence.json.gz'
STATIC_MAP12_HIERARCHY_PIN = '5f69b9a2f5d43468de1f88cf120896209924146c765447752b95bcce17c6b9ed'
STATIC_MAP14_INACTIVE_PATH = 'source-map-render-closure-map14/inactive-tilemap-evidence.json.gz'
STATIC_MAP14_INACTIVE_PIN = '65c9a269148db29bc6de5bcc8a4ce924eebdbdf1e5b080b198c481de73290666'
STATIC_MAP2_INACTIVE_PATH = 'source-map-render-closure-map2/inactive-source-instance-asset-coverage.json.gz'
STATIC_MAP2_INACTIVE_PIN = '65bdb6c9e2546d85e0a79bc8f7e8f6ef4ab37092c1c975d80e54ad5623a1621b'
STATIC_MAP2_HIERARCHY_PATH = 'source-map-render-closure-map2/source-hierarchy-evidence.json.gz'
STATIC_MAP2_HIERARCHY_PIN = '6683f043ed7e437ebd081a01c854a624480f6e978358ce433883220948f847df'
STATIC_MAP35_BUDGET_PATH = 'source-map-render-closure-map35/exact-input-budget-evidence.json'
STATIC_MAP35_BUDGET_PIN = '8e05ccd7f81b0acfae5cf64255b7df340a89af2b40f1ba56970162909e143cce'
STATIC_MAP37_NULL_PATH = 'source-map-render-closure-map37/source-null-sprite-renderers.v1.json.gz'
STATIC_MAP37_NULL_PIN = 'c530f2e8ff92311387ccc7349706bf009363e198886e2945cdf6d3b2dabefdbb'
STATIC_MAP37_HIERARCHY_PATH = 'source-map-render-closure-map37/source-hierarchy-evidence.json.gz'
STATIC_MAP37_HIERARCHY_PIN = '738aec87daefabe56a2a76e9382080b3703d99c5a9ea18d5a731bb1be2bfa3e4'
STATIC_MAP37_COVERAGE_PATH = 'source-map-render-closure-map37/source-export-coverage.json.gz'
STATIC_MAP37_COVERAGE_PIN = 'cf6af40f614420178ca7e8b48093a29c38bb44f84161bf80e45996fef2f04aa6'
STATIC_MAP36_HIERARCHY_PATH = 'source-map-render-closure-map36/source-hierarchy-evidence.json.gz'
STATIC_MAP36_HIERARCHY_PIN = '2dcf2051c7b707e6087326ee8be221d8f880f434ca94d82e22323f31c98ecc3f'
STATIC_MAP36_COVERAGE_PATH = 'source-map-render-closure-map36/omitted-source-asset-coverage.json.gz'
STATIC_MAP36_COVERAGE_PIN = 'e5d1f7f3b5bad9372c1ee961c95b5bdb0395e5fe628d13d06646f6200e8389ab'
STATIC_MAP7_HIERARCHY_PATH = 'source-map-render-closure-map7/source-hierarchy-evidence.json.gz'
STATIC_MAP7_HIERARCHY_PIN = 'cae9859e3aa9bab7f215c31226bcd2372c868ea01a98b23caf5258607a79cff4'
STATIC_MAP7_COVERAGE_PATH = 'source-map-render-closure-map7/omitted-source-asset-coverage.json.gz'
STATIC_MAP7_COVERAGE_PIN = '31abde95ffdae9867ca5eabef72ed3eee3d5747d9732c0710782f418e432fc8e'
STATIC_MAP5_MATERIAL_PATH = 'source-map-render-closure-map5/material-evidence.json'
STATIC_MAP5_MATERIAL_PIN = 'a734f924208015d8aa340a287bb59acc88ae6cd39d00f748e79d6fdb541096a9'
STATIC_MAP5_DISCOVERY_PATH = 'source-map-render-closure-map5/material-texture-discovery-boundary.json'
STATIC_MAP5_DISCOVERY_PIN = '86050073ad15e091c82f45d74facbf550c56ff35783be59dba20fd3d3eee17ab'
STATIC_MAP5_SUPPLEMENT_PATH = 'source-map-render-closure-map5/material-source-witnesses.v1.json.gz'
STATIC_MAP5_SUPPLEMENT_PIN = '0b654420a5646fa3ad3a59ab1c720c36cd0d38671342cf179fee7eaaa3a43377'
STATIC_MAP1_MATERIAL_PATH = 'source-map-render-closure-map1/material-evidence.json'
STATIC_MAP1_MATERIAL_PIN = '3eb1e04474d10c10db2cbf9ded44183d7e50c03a3295bc56076d8c9bce9664d4'
STATIC_MAP1_STATES_PATH = 'source-map-render-closure-map1/source-renderer-states.json'
STATIC_MAP1_STATES_PIN = '788d184dae2a53e7565bb55b811f847f778484ffbbebcf515ea8a4f23a2ac7e7'
STATIC_MAP1_EXCLUDED_PATH = 'source-map-render-closure-map1/disabled-mesh-material-boundary.json'
STATIC_MAP1_EXCLUDED_PIN = 'ece4751f990183a07e4218e4ef226773c95b2f5e4aa62223155aa6a8a6bb7ca3'
STATIC_MAP1_SUPPLEMENT_PATH = 'source-map-render-closure-map1/material-source-witnesses.v1.json.gz'
STATIC_MAP1_SUPPLEMENT_PIN = 'ac9ce7c22c3f43f02e155386a5cd656bfb9e81e1c32e140872bcfbbf38887b88'
STATIC_MAP29_BOUNDARY_PATH = 'source-map-render-closure-map29/inactive-tile-boundary.json'
STATIC_MAP29_BOUNDARY_PIN = '59044a7d89dd9e559aa36ab486be099fcc97da082ac8206ba62a0cc5aece04eb'
STATIC_MAP33_NULL_PATH = 'source-map-render-closure-map33/source-null-sprite-renderers.v1.json'
STATIC_MAP33_NULL_PIN = 'e93ed75b480b4a2d65cc457df0a9cca26faa0a7f1b4049e111ef95f2502e8b17'
STATIC_MAP33_UNEXPORTED_PATH = 'source-map-render-closure-map33/unexported-source-evidence.json'
STATIC_MAP33_UNEXPORTED_PIN = '55419f910509aaf5707707ef10f225f8ea837e29e52e4980759f156a2d99d0ea'
STATIC_MAP107_NULL_PATH = 'source-map-render-closure-map107/source-null-sprite-renderers.v1.json'
STATIC_MAP107_NULL_PIN = '09ccd5ebdb91c15e110b45c3c9b6da94e10685c4c9e8e8bb79f90ceb4c06be60'
STATIC_MAP107_MATERIAL_PATH = 'source-map-render-closure-map107/material-evidence.json'
STATIC_MAP107_MATERIAL_PIN = '9c3e8c1eca931c83d6028190dd26679f19508f86a00a03ad8dd4b5cfd6958e4a'
RENDER_DEP_PATH = 'source-map-render-dependencies/dependencies.v1.json.gz'
RENDER_DEP_PIN = '9bcb0e0e5483f3832caca4553bf1c4c414fd4e822468f877bbcf8f58749d04ad'
GUID_PATH = 'source-map-guid-linkage/linkage.v1.json.gz'
GUID_PIN = '969b78f2fa4cdb1756958764f15223b0841372c3e7d401b2d645c4a2b76785bc'
MAX_GZIP = 2 * 1024 * 1024
MAX_JSON = 16 * 1024 * 1024


def unique(pairs):
    result = {}
    for key, value in pairs:
        if key in result:
            raise ValueError('duplicate_json_property')
        result[key] = value
    return result


def read_pinned(root, relative, expected=None):
    # Caller-owned offline configuration path, not a secure runtime filesystem boundary.
    data = read_logical(Path(root) / relative, MAX_GZIP)
    if not data or len(data) > MAX_GZIP:
        raise ValueError('compressed_configuration_budget')
    if hashlib.sha256(data).hexdigest() != (PINS[relative] if expected is None else expected):
        raise ValueError('configuration_pin_mismatch: ' + relative)
    with gzip.GzipFile(fileobj=io.BytesIO(data)) as stream:
        raw = stream.read(MAX_JSON + 1)
    if len(raw) > MAX_JSON:
        raise ValueError('decoded_configuration_budget')
    return json.loads(raw, object_pairs_hook=unique,
                      parse_constant=lambda _: (_ for _ in ()).throw(ValueError('non_finite_json')))


def read_pinned_plain(root, relative, expected):
    raw = read_logical(Path(root) / relative, 64 * 1024)
    if hashlib.sha256(raw).hexdigest() != expected:
        raise ValueError('configuration_pin_mismatch: ' + relative)
    return json.loads(raw, object_pairs_hook=unique,
                      parse_constant=lambda _: (_ for _ in ()).throw(ValueError('non_finite_json')))


def index(rows, field):
    result = {}
    for row in rows:
        key = row[field]
        if type(key) is not int or key in result:
            raise ValueError('duplicate_or_invalid_source_identity: ' + field)
        result[key] = row
    return result


def source_id(key, revision):
    prefix, separator, number = key.partition(':')
    if prefix != revision or separator != ':' or not number.isascii() or not number.isdecimal():
        raise ValueError('expected_full_source_revision_and_decimal_id')
    if str(int(number)) != number:
        raise ValueError('noncanonical_source_key')
    return int(number)


class MapConfiguration:
    """Pinned snapshot with detached results; source namespaces are always explicit."""
    def __init__(self, configuration_root):
        maps, client, candidates = [read_pinned(configuration_root, p) for p in PINS]
        if (maps['sourceRevisionSha1'] != GS or client['unityRevisionSha1'] != UNITY
                or candidates['gsCatalogSha256'] != PINS['source-map-authoring/maps.v1.json.gz']):
            raise ValueError('source_revision_mismatch')
        if any(x['runtimeActivation'] is not False for x in (maps, client, candidates)):
            raise ValueError('runtime_activation_not_allowed')
        self._gs = index(maps['maps'], 'sourceGsMapId')
        self._clients = index(client['maps'], 'clientMapId')
        self._teleports = index(client['teleportPoints'], 'Id')
        self._zones = index(client['zones'], 'Id')
        self._candidates = index(candidates['candidates'], 'sourceGsMapId')
        self._scenes = {}
        for row in self._clients.values():
            scene = row['originalScene']
            sid = row['originalMap']['sceneId']
            if sid != scene['sceneId'] or row['resourceAddress'] != scene['strSceneFile']:
                raise ValueError('scene_relation_mismatch')
            if sid in self._scenes and self._scenes[sid] != scene:
                raise ValueError('conflicting_scene_identity')
            self._scenes[sid] = scene
        for row in list(self._teleports.values()) + list(self._zones.values()):
            if row['map_id'] not in self._clients:
                raise ValueError('unresolved_original_client_map_key')
        for mid, row in self._gs.items():
            if row['key'] != GS + ':' + str(mid):
                raise ValueError('source_map_key_mismatch')
        for mid, candidate in self._candidates.items():
            if (mid not in self._gs or candidate['sourceMapKey'] != self._gs[mid]['key']
                    or candidate['admitted'] is not False
                    or any(cid not in self._clients for cid in candidate['candidateClientMapIds'])):
                raise ValueError('blocked_candidate_relation_mismatch')

        # Additive optional source evidence: old three-file callers remain supported.
        # Presence with invalid bytes fails closed; missing evidence never supplies a guessed key.
        self._resource_chains = None
        self._resource_models = {}
        self._load_key_owners = {}
        if (Path(configuration_root) / RESOURCE_PATH).exists():
            resources = read_pinned(configuration_root, RESOURCE_PATH, RESOURCE_PIN)
            if (resources['unityRevision'] != UNITY or resources['worlddbSha256'] != client['worlddbSha256']
                    or resources['kind'] != 'NEW-original-client-map-resource-chain-v1'
                    or resources['runtimeActivation'] is not False or resources['newGsClientAssociations'] != 0):
                raise ValueError('resource_chain_scope_mismatch')
            self._resource_chains = index(resources['maps'], 'mapId')
            self._resource_models = index(resources['resources'], 'Id')
            if set(self._resource_chains) != set(self._clients):
                raise ValueError('resource_chain_map_membership')
            for mid, chain in self._resource_chains.items():
                old = self._clients[mid]
                resource = self._resource_models[chain['resourceModelId']]
                expected_address = posixpath.splitext(posixpath.basename(resource['strFile']))[0]
                if (chain['key'] != UNITY + ':' + str(mid) or chain['originalMap'] != old['originalMap']
                        or chain['originalScene'] != old['originalScene']
                        or chain['sceneId'] != old['originalMap']['sceneId']
                        or chain['resourceModelId'] != chain['sceneId']
                        or chain['sourceResourceFile'] != resource['strFile']
                        or chain['clientLoadAddress'] != expected_address
                        or chain['sceneInfoFile'] != old['resourceAddress']
                        or chain['sceneInfoBasenameMatches'] != (posixpath.basename(old['resourceAddress']) == expected_address)
                        or chain['gsMapKey'] is not None or chain['nativeProjection'] is not None
                        or any(chain[k] is not False for k in ('runtimeActivation', 'physicalAssetVerified', 'navigationVerified'))):
                    raise ValueError('resource_chain_identity_mismatch')
                self._load_key_owners.setdefault(expected_address, []).append(mid)

        self._resource_readiness = {}
        self._readiness_summary = None
        if (Path(configuration_root) / READINESS_PATH).exists():
            readiness = read_pinned(configuration_root, READINESS_PATH, READINESS_PIN)
            if (self._resource_chains is None or readiness['unityRevision'] != UNITY
                    or readiness['resourceChainSha256'] != RESOURCE_PIN
                    or readiness['kind'] != 'NEW-source-map-resource-readiness-v1'
                    or readiness['runtimeActivation'] is not False):
                raise ValueError('readiness_source_scope_mismatch')
            self._resource_readiness = index(readiness['rows'], 'clientMapId')
            if set(self._resource_readiness) != set(self._resource_chains):
                raise ValueError('readiness_map_membership_mismatch')
            for mid, evidence in self._resource_readiness.items():
                chain = self._resource_chains[mid]
                if (evidence['key'] != chain['key'] or evidence['resourceModelId'] != chain['resourceModelId']
                        or evidence['clientLoadAddress'] != chain['clientLoadAddress']
                        or evidence['runtimeActivation'] is not False or evidence['renderReady'] is not False
                        or evidence['physicalSceneBindingProven'] is not False):
                    raise ValueError('readiness_identity_or_admission_mismatch')
            self._readiness_summary = readiness['summary']

        self._guid_linkage = {}
        self._guid_summary = None
        if (Path(configuration_root) / GUID_PATH).exists():
            linkage = read_pinned(configuration_root, GUID_PATH, GUID_PIN)
            if (self._resource_chains is None or self._readiness_summary is None
                    or linkage['unityRevision'] != UNITY or linkage['readinessSha256'] != READINESS_PIN
                    or linkage['kind'] != 'NEW-source-map-guid-linkage-v1'
                    or linkage['runtimeActivation'] is not False):
                raise ValueError('guid_linkage_scope_mismatch')
            self._guid_linkage = index(linkage['rows'], 'clientMapId')
            if set(self._guid_linkage) != set(self._resource_chains):
                raise ValueError('guid_linkage_membership')
            for mid, evidence in self._guid_linkage.items():
                source = self._resource_chains[mid]
                if (evidence['key'] != source['key'] or evidence['resourceModelId'] != source['resourceModelId']
                        or evidence['clientLoadAddress'] != source['clientLoadAddress']
                        or evidence['runtimeActivation'] is not False or evidence['renderReady'] is not False
                        or evidence['physicalSceneBindingProven'] is not False):
                    raise ValueError('guid_linkage_identity_or_admission_mismatch')
            self._guid_summary = linkage['summary']

        self._render_dependencies = {}
        self._render_dependency_summary = None
        if (Path(configuration_root) / RENDER_DEP_PATH).exists():
            dependencies = read_pinned(configuration_root, RENDER_DEP_PATH, RENDER_DEP_PIN)
            if (dependencies['unityRevision'] != UNITY or self._resource_chains is None
                    or dependencies['kind'] != 'NEW-source-render-dependency-witnesses-v1'
                    or dependencies['runtimeActivation'] is not False):
                raise ValueError('render_dependency_scope_mismatch')
            self._render_dependencies = index(dependencies['rows'], 'clientMapId')
            for mid, evidence in self._render_dependencies.items():
                source = self._guid_linkage.get(mid)
                if (source is None or source.get('sourceSceneSha256') != evidence['sourceSceneSha256']
                        or source.get('sourceScenePath') != evidence['sourceScenePath']
                        or any(evidence[k] is not False for k in ('runtimeActivation', 'renderReady',
                            'physicalSceneBindingProven', 'textureMaterialClosureVerified'))):
                    raise ValueError('render_dependency_identity_or_admission_mismatch')
            self._render_dependency_summary = dependencies['summary']

        self._static_closure = {}
        self._static_closure_summary = None
        bundles = (
            (STATIC_CLOSURE_PATH, STATIC_CLOSURE_PIN, (25, 8),
             'fe6c7c7609b86735244661ff7aa65374876ee7ced717d3424ce1224284a353c0',
             '2060fbf92ca1fd4ed11d4f98736c38cc7f0324ee038e6c02f875d5500895c995'),
            (STATIC_MAP9_PATH, STATIC_MAP9_PIN, (9,), STATIC_MAP9_SOURCE_PIN, STATIC_MAP9_CONVERTED_PIN),
            (STATIC_MAP105_PATH, STATIC_MAP105_PIN, (105,), STATIC_MAP105_SOURCE_PIN, STATIC_MAP105_CONVERTED_PIN),
            (STATIC_MAP67_PATH, STATIC_MAP67_PIN, (67,), STATIC_MAP67_SOURCE_PIN, STATIC_MAP67_CONVERTED_PIN),
            (STATIC_MAP38_PATH, STATIC_MAP38_PIN, (38,), STATIC_MAP38_SOURCE_PIN, STATIC_MAP38_CONVERTED_PIN),
            (STATIC_MAP71_PATH, STATIC_MAP71_PIN, (71,), STATIC_MAP71_SOURCE_PIN, STATIC_MAP71_CONVERTED_PIN),
            (STATIC_MAP86_PATH, STATIC_MAP86_PIN, (86,), STATIC_MAP86_SOURCE_PIN, STATIC_MAP86_CONVERTED_PIN),
            (STATIC_MAP134_PATH, STATIC_MAP134_PIN, (134,), STATIC_MAP134_SOURCE_PIN, STATIC_MAP134_CONVERTED_PIN),
            (STATIC_MAP93_PATH, STATIC_MAP93_PIN, (93,), STATIC_MAP93_SOURCE_PIN, STATIC_MAP93_CONVERTED_PIN),
            (STATIC_MAP107_PATH, STATIC_MAP107_PIN, (107,), STATIC_MAP107_SOURCE_PIN, STATIC_MAP107_CONVERTED_PIN),
            (STATIC_MAP33_PATH, STATIC_MAP33_PIN, (33,), STATIC_MAP33_SOURCE_PIN, STATIC_MAP33_CONVERTED_PIN),
            (STATIC_MAP29_PATH, STATIC_MAP29_PIN, (29,), STATIC_MAP29_SOURCE_PIN, STATIC_MAP29_CONVERTED_PIN),
            (STATIC_MAP3_PATH, STATIC_MAP3_PIN, (3,), STATIC_MAP3_SOURCE_PIN, STATIC_MAP3_CONVERTED_PIN),
            (STATIC_MAP27_PATH, STATIC_MAP27_PIN, (27,), STATIC_MAP27_SOURCE_PIN, STATIC_MAP27_CONVERTED_PIN),
            (STATIC_MAP1_PATH, STATIC_MAP1_PIN, (1,), STATIC_MAP1_SOURCE_PIN, STATIC_MAP1_CONVERTED_PIN),
            (STATIC_MAP34_PATH, STATIC_MAP34_PIN, (34,), STATIC_MAP34_SOURCE_PIN, STATIC_MAP34_CONVERTED_PIN),
            (STATIC_MAP5_PATH, STATIC_MAP5_PIN, (5,), STATIC_MAP5_SOURCE_PIN, STATIC_MAP5_CONVERTED_PIN),
            (STATIC_MAP22_PATH, STATIC_MAP22_PIN, (22,), STATIC_MAP22_SOURCE_PIN, STATIC_MAP22_CONVERTED_PIN),
            (STATIC_MAP7_PATH, STATIC_MAP7_PIN, (7,), STATIC_MAP7_SOURCE_PIN, STATIC_MAP7_CONVERTED_PIN),
            (STATIC_MAP4_PATH, STATIC_MAP4_PIN, (4,), STATIC_MAP4_SOURCE_PIN, STATIC_MAP4_CONVERTED_PIN),
            (STATIC_MAP36_PATH, STATIC_MAP36_PIN, (36,), STATIC_MAP36_SOURCE_PIN, STATIC_MAP36_CONVERTED_PIN),
            (STATIC_MAP37_PATH, STATIC_MAP37_PIN, (37,), STATIC_MAP37_SOURCE_PIN, STATIC_MAP37_CONVERTED_PIN),
            (STATIC_MAP35_PATH, STATIC_MAP35_PIN, (35,), STATIC_MAP35_SOURCE_PIN, STATIC_MAP35_CONVERTED_PIN),
            (STATIC_MAP39_PATH, STATIC_MAP39_PIN, (39,), STATIC_MAP39_SOURCE_PIN, STATIC_MAP39_CONVERTED_PIN),
            (STATIC_MAP41_PATH, STATIC_MAP41_PIN, (41,), STATIC_MAP41_SOURCE_PIN, STATIC_MAP41_CONVERTED_PIN),
            (STATIC_MAP2_PATH, STATIC_MAP2_PIN, (2,), STATIC_MAP2_SOURCE_PIN, STATIC_MAP2_CONVERTED_PIN),
            (STATIC_MAP14_PATH, STATIC_MAP14_PIN, (14,), STATIC_MAP14_SOURCE_PIN, STATIC_MAP14_CONVERTED_PIN),
            (STATIC_MAP12_PATH, STATIC_MAP12_PIN, (12,), STATIC_MAP12_SOURCE_PIN, STATIC_MAP12_CONVERTED_PIN))
        for closure_path, closure_pin, expected_maps, source_pin, converted_pin in bundles:
            if not (Path(configuration_root) / closure_path).parent.exists():
                continue
            # A partially installed bundle is corruption, not optional absence.
            for logical, pin in (
                ('source-witnesses.v1.json.gz', source_pin),
                ('converted-texture-witnesses.v1.json', converted_pin)):
                evidence_raw = read_logical((Path(configuration_root) / closure_path).parent / logical)
                if hashlib.sha256(evidence_raw).hexdigest() != pin:
                    raise ValueError('static_closure_bundle_pin_mismatch')
            closure = read_pinned(configuration_root, closure_path, closure_pin)
            if (closure['unityRevision'] != UNITY or self._resource_chains is None
                    or closure['kind'] != 'NEW-full-static-render-source-dependency-audit-v1'
                    or closure['integrityStatus'] != 'PASS' or closure['gameplayTestsRun'] is not False):
                raise ValueError('static_closure_scope_mismatch')
            current = index(closure['rows'], 'clientMapId')
            if set(current) != set(expected_maps):
                raise ValueError('static_closure_map_scope_mismatch')
            for mid, evidence in current.items():
                source = self._guid_linkage.get(mid)
                if (source is None or source.get('sourceSceneSha256') != evidence['sourceSceneSha256']
                        or evidence['integrityStatus'] != 'PASS'
                        or any(evidence[k] is not False for k in ('runtimeActivation', 'renderReady', 'physicalSceneBindingProven'))):
                    raise ValueError('static_closure_identity_or_admission_mismatch')
            if 7 in current:
                hierarchy = read_pinned(configuration_root, STATIC_MAP7_HIERARCHY_PATH, STATIC_MAP7_HIERARCHY_PIN)
                coverage = read_pinned(configuration_root, STATIC_MAP7_COVERAGE_PATH, STATIC_MAP7_COVERAGE_PIN)
                if (hierarchy.get('schema') != 'map7-exact-serialized-hierarchy-evidence-v1'
                        or hierarchy.get('unityRevision') != UNITY
                        or hierarchy.get('sourceSceneSha256') != current[7]['sourceSceneSha256']
                        or coverage.get('sourceSceneSha256') != current[7]['sourceSceneSha256']
                        or hierarchy.get('unexportedNonNullSpriteCount') != 87
                        or hierarchy.get('allUnexportedSpritesHaveVerifiedInactiveAncestor') is not True
                        or hierarchy.get('sourceHierarchyActiveEnabledMeshRendererCount') != 0
                        or coverage.get('mapPayloadRetainsAll87InactiveSpriteRecords') is not True
                        or coverage.get('mapPayloadRetainsEnabledButInactiveMeshRecord') is not True
                        or len(coverage.get('directOriginalInactiveSpriteTextureEdgesVerified', [])) != 8
                        or coverage.get('inactiveOriginalTexturePathsNotConverted') != 8
                        or any(coverage.get(k) is not False for k in ('renderReady','runtimeActivation','sourceSemanticCompletenessClaimed','globalAssetAbsenceClaimed'))):
                    raise ValueError('map7_inactive_source_boundary_scope_mismatch')
                current[7]['sourceSerializedHierarchyBoundaryEvidence'] = {k:v for k,v in hierarchy.items() if k not in ('unexportedSpriteRows','enabledMeshRendererRows')}
                current[7]['sourceSerializedHierarchyBoundaryEvidence']['detailCatalog'] = {'path': STATIC_MAP7_HIERARCHY_PATH, 'sha256': STATIC_MAP7_HIERARCHY_PIN}
                current[7]['sourceInactiveOriginalAssetCoverageEvidence'] = {k:v for k,v in coverage.items() if k not in ('unexportedSpriteRows','enabledMeshRendererRows','exactCacheMatches','currentDeclaredMetaMatches','directOriginalInactiveSpriteTextureEdgesVerified')}
                current[7]['sourceInactiveOriginalAssetCoverageEvidence']['verifiedOriginalInactiveSpriteTextureEdgeCount'] = 8
                current[7]['sourceInactiveOriginalAssetCoverageEvidence']['detailCatalog'] = {'path': STATIC_MAP7_COVERAGE_PATH, 'sha256': STATIC_MAP7_COVERAGE_PIN}
            if 37 in current:
                null = read_pinned(configuration_root, STATIC_MAP37_NULL_PATH, STATIC_MAP37_NULL_PIN)
                hierarchy = read_pinned(configuration_root, STATIC_MAP37_HIERARCHY_PATH, STATIC_MAP37_HIERARCHY_PIN)
                coverage = read_pinned(configuration_root, STATIC_MAP37_COVERAGE_PATH, STATIC_MAP37_COVERAGE_PIN)
                if (null.get('schema') != 'map37-source-null-sprite-renderer-evidence-v1'
                        or null.get('unityRevision') != UNITY
                        or any(v.get('sourceSceneSha256') != current[37]['sourceSceneSha256'] for v in (null,hierarchy,coverage))
                        or null.get('exactNullSpritePointerCount') != 179
                        or null.get('allNullPointersExactlyFileIdZero') is not True
                        or hierarchy.get('sourceHierarchyActiveEnabledNonnullSpriteCount') != 3623
                        or coverage.get('allNullSpritePointersRetainedAsNullInMapPayload') is not True
                        or coverage.get('nullSpriteRenderersEnabledAndHierarchyActive') != 179
                        or coverage.get('retainedMapSpriteRecords') != 3802
                        or any(coverage.get(k) is not False for k in ('renderReady','runtimeActivation','sourceSemanticCompletenessClaimed','nullPointerReplacementAssetsInvented'))):
                    raise ValueError('map37_null_source_boundary_scope_mismatch')
                for field, value, path, pin, omitted in (
                        ('sourceNullRendererEvidence',null,STATIC_MAP37_NULL_PATH,STATIC_MAP37_NULL_PIN,('nullSpriteRenderers',)),
                        ('sourceSerializedHierarchyBoundaryEvidence',hierarchy,STATIC_MAP37_HIERARCHY_PATH,STATIC_MAP37_HIERARCHY_PIN,('nullSpriteRendererRows','unexportedSpriteRows','enabledMeshRendererRows')),
                        ('sourceNullRecordCoverageEvidence',coverage,STATIC_MAP37_COVERAGE_PATH,STATIC_MAP37_COVERAGE_PIN,('nullSpriteIds',))):
                    current[37][field] = {k:v for k,v in value.items() if k not in omitted}
                    current[37][field]['detailCatalog'] = {'path': path, 'sha256': pin}
            if 36 in current:
                hierarchy = read_pinned(configuration_root, STATIC_MAP36_HIERARCHY_PATH, STATIC_MAP36_HIERARCHY_PIN)
                coverage = read_pinned(configuration_root, STATIC_MAP36_COVERAGE_PATH, STATIC_MAP36_COVERAGE_PIN)
                if (hierarchy.get('schema') != 'map36-exact-serialized-hierarchy-evidence-v1'
                        or hierarchy.get('unityRevision') != UNITY
                        or hierarchy.get('sourceSceneSha256') != current[36]['sourceSceneSha256']
                        or coverage.get('sourceSceneSha256') != current[36]['sourceSceneSha256']
                        or hierarchy.get('unexportedNonNullSpriteCount') != 1
                        or hierarchy.get('allUnexportedSpritesHaveVerifiedInactiveAncestor') is not True
                        or hierarchy.get('sourceHierarchyActiveEnabledMeshRendererCount') != 0
                        or coverage.get('mapPayloadRetainsAllOmittedInactiveSpriteRecords') is not True
                        or coverage.get('mapPayloadRetainsAllEnabledButInactiveMeshRecords') is not True
                        or len(coverage.get('directOriginalInactiveSpriteTextureEdgesVerified', [])) != 1
                        or coverage.get('inactiveOriginalTexturePathsNotConverted') != 1
                        or any(coverage.get(k) is not False for k in ('renderReady','runtimeActivation','sourceSemanticCompletenessClaimed','globalAssetAbsenceClaimed'))):
                    raise ValueError('map36_inactive_source_boundary_scope_mismatch')
                current[36]['sourceSerializedHierarchyBoundaryEvidence'] = {k:v for k,v in hierarchy.items() if k not in ('unexportedSpriteRows','enabledMeshRendererRows')}
                current[36]['sourceSerializedHierarchyBoundaryEvidence']['detailCatalog'] = {'path': STATIC_MAP36_HIERARCHY_PATH, 'sha256': STATIC_MAP36_HIERARCHY_PIN}
                current[36]['sourceInactiveOriginalAssetCoverageEvidence'] = {k:v for k,v in coverage.items() if k not in ('unexportedSpriteRows','enabledMeshRendererRows','exactCacheMatches','currentDeclaredMetaMatches','directOriginalInactiveSpriteTextureEdgesVerified')}
                current[36]['sourceInactiveOriginalAssetCoverageEvidence']['verifiedOriginalInactiveSpriteTextureEdgeCount'] = 1
                current[36]['sourceInactiveOriginalAssetCoverageEvidence']['detailCatalog'] = {'path': STATIC_MAP36_COVERAGE_PATH, 'sha256': STATIC_MAP36_COVERAGE_PIN}
            if 35 in current:
                budget = read_pinned_plain(configuration_root, STATIC_MAP35_BUDGET_PATH, STATIC_MAP35_BUDGET_PIN)
                if (budget.get('schema') != 'map35-exact-payload-read-budget-overlay-evidence-v1'
                        or budget.get('status') != 'PASS'
                        or budget.get('directUnwrappedAuditBudgetPassed') is not False
                        or budget.get('decodedGzipBudgetUnchanged') is not True
                        or budget.get('allOtherReadBudgetsUnchanged') is not True
                        or budget.get('runnerFileUnmodified') is not True
                        or budget.get('renderReady') is not False or budget.get('runtimeActivation') is not False):
                    raise ValueError('map35_exact_input_budget_scope_mismatch')
                current[35]['sourceAuditExactInputBudgetEvidence'] = budget
            if 2 in current:
                hierarchy = read_pinned(configuration_root, STATIC_MAP2_HIERARCHY_PATH, STATIC_MAP2_HIERARCHY_PIN)
                coverage = read_pinned(configuration_root, STATIC_MAP2_INACTIVE_PATH, STATIC_MAP2_INACTIVE_PIN)
                if (hierarchy.get('schema') != 'map2-exact-serialized-hierarchy-evidence-v1'
                        or hierarchy.get('sourceSceneSha256') != current[2]['sourceSceneSha256']
                        or hierarchy.get('unexportedNonNullSpriteCount') != 4
                        or hierarchy.get('sourceHierarchyActiveEnabledSpriteCount') != 6460
                        or coverage.get('schema') != 'map2-inactive-source-instance-exact-asset-coverage-v1'
                        or coverage.get('sourceIndexSha256') != STATIC_MAP2_SOURCE_PIN
                        or coverage.get('sourceSceneReceipt', {}).get('sha256') != current[2]['sourceSceneSha256']
                        or coverage.get('inactiveInstanceCount') != 4 or len(coverage.get('rows', [])) != 4
                        or coverage.get('allInactiveInstanceAssetsAlsoUsedByOtherActiveExportedInstances') is not True
                        or coverage.get('sourceObjectActivationAndAssetCoverageNotConflated') is not True
                        or coverage.get('extraOriginalTexturePathsOutsideConvertedDeclarations') != []
                        or any(coverage.get(k) is not False for k in ('globalAbsenceClaimed','sourceSemanticCompletenessClaimed','futureRuntimeActivityProven','renderReady','runtimeActivation'))):
                    raise ValueError('map2_inactive_instance_asset_scope_mismatch')
                current[2]['sourceSerializedHierarchyBoundaryEvidence'] = {k:v for k,v in hierarchy.items() if k not in ('unexportedSpriteRows','enabledMeshRendererRows')}
                current[2]['sourceSerializedHierarchyBoundaryEvidence']['detailCatalog'] = {'path': STATIC_MAP2_HIERARCHY_PATH, 'sha256': STATIC_MAP2_HIERARCHY_PIN}
                current[2]['sourceInactiveInstanceAssetCoverageEvidence'] = {k:v for k,v in coverage.items() if k != 'rows'}
                current[2]['sourceInactiveInstanceAssetCoverageEvidence']['otherActiveInstanceCounts'] = [len(row['otherActiveExportedInstanceIdsUsingSameSpriteGuid']) for row in coverage['rows']]
                current[2]['sourceInactiveInstanceAssetCoverageEvidence']['detailCatalog'] = {'path': STATIC_MAP2_INACTIVE_PATH, 'sha256': STATIC_MAP2_INACTIVE_PIN}
            if 14 in current:
                tile = read_pinned(configuration_root, STATIC_MAP14_INACTIVE_PATH, STATIC_MAP14_INACTIVE_PIN)
                if (tile.get('schema') != 'map14-inactive-empty-tilemap-evidence-v1'
                        or tile.get('sourceSceneSha256') != current[14]['sourceSceneSha256']
                        or tile.get('sourceTilemapCount') != 9 or tile.get('retainedMapTilemapRecords') != 9
                        or tile.get('serializedHierarchyActiveEnabledTilemaps') != 8
                        or tile.get('exportedTilemapIdsExactlyMatchSerializedActiveSet') is not True
                        or tile.get('inactiveCellCountExactlyVerified') != 0
                        or tile.get('inactiveSpriteAssetObjectGuidEdgeCount') != 0
                        or tile.get('inactiveCellsNotSilentlyDropped') is not True
                        or tile.get('noUnwitnessedInactiveTileAssetEdgeInThisExactEmptyObject') is not True
                        or tile.get('sourceTilemapGuidReferences') != []
                        or tile.get('sourceRendererNonBuiltinGuidReferences') != []
                        or any(tile.get(k) is not False for k in ('globalAssetAbsenceClaimed','sourceSemanticCompletenessClaimed','futureRuntimeActivityProven','renderReady','runtimeActivation'))):
                    raise ValueError('map14_empty_inactive_tilemap_scope_mismatch')
                current[14]['sourceInactiveEmptyTilemapEvidence'] = {k:v for k,v in tile.items() if k not in ('allTilemapStateRows','exactSourceTilemapDocument','exactSourceTilemapRendererDocument')}
                current[14]['sourceInactiveEmptyTilemapEvidence']['detailCatalog'] = {'path': STATIC_MAP14_INACTIVE_PATH, 'sha256': STATIC_MAP14_INACTIVE_PIN}
            if 12 in current:
                hierarchy = read_pinned(configuration_root, STATIC_MAP12_HIERARCHY_PATH, STATIC_MAP12_HIERARCHY_PIN)
                coverage = read_pinned(configuration_root, STATIC_MAP12_INACTIVE_PATH, STATIC_MAP12_INACTIVE_PIN)
                if (hierarchy.get('schema') != 'map12-exact-serialized-hierarchy-evidence-v1'
                        or hierarchy.get('sourceSceneSha256') != current[12]['sourceSceneSha256']
                        or hierarchy.get('unexportedNonNullSpriteCount') != 1
                        or hierarchy.get('sourceHierarchyActiveEnabledSpriteCount') != 7587
                        or coverage.get('schema') != 'map12-inactive-original-only-asset-coverage-v1'
                        or coverage.get('sourceIndexSha256') != STATIC_MAP12_SOURCE_PIN
                        or coverage.get('sourceSceneReceipt', {}).get('sha256') != current[12]['sourceSceneSha256']
                        or coverage.get('inactiveInstanceCount') != 1 or len(coverage.get('rows', [])) != 1
                        or coverage.get('allInactiveInstanceAssetsAlsoUsedByOtherActiveExportedInstances') is not False
                        or coverage.get('sourceObjectActivationAndAssetCoverageNotConflated') is not True
                        or coverage.get('extraOriginalTexturePathsOutsideConvertedDeclarations') != ['Assets/Texture2D/1229-12_0.png']
                        or any(coverage.get(k) is not False for k in ('globalAbsenceClaimed','sourceSemanticCompletenessClaimed','futureRuntimeActivityProven','renderReady','runtimeActivation'))):
                    raise ValueError('map12_inactive_instance_asset_scope_mismatch')
                current[12]['sourceSerializedHierarchyBoundaryEvidence'] = {k:v for k,v in hierarchy.items() if k not in ('unexportedSpriteRows','enabledMeshRendererRows')}
                current[12]['sourceSerializedHierarchyBoundaryEvidence']['detailCatalog'] = {'path': STATIC_MAP12_HIERARCHY_PATH, 'sha256': STATIC_MAP12_HIERARCHY_PIN}
                current[12]['sourceInactiveInstanceAssetCoverageEvidence'] = {k:v for k,v in coverage.items() if k != 'rows'}
                current[12]['sourceInactiveInstanceAssetCoverageEvidence']['otherActiveInstanceCounts'] = [len(row['otherActiveExportedInstanceIdsUsingSameSpriteGuid']) for row in coverage['rows']]
                current[12]['sourceInactiveInstanceAssetCoverageEvidence']['detailCatalog'] = {'path': STATIC_MAP12_INACTIVE_PATH, 'sha256': STATIC_MAP12_INACTIVE_PIN}
            if 5 in current:
                material = read_pinned_plain(configuration_root, STATIC_MAP5_MATERIAL_PATH, STATIC_MAP5_MATERIAL_PIN)
                discovery = read_pinned_plain(configuration_root, STATIC_MAP5_DISCOVERY_PATH, STATIC_MAP5_DISCOVERY_PIN)
                supplement = read_pinned(configuration_root, STATIC_MAP5_SUPPLEMENT_PATH, STATIC_MAP5_SUPPLEMENT_PIN)
                if (material.get('schema') != 'map5-material-source-boundaries-v1'
                        or material.get('unityRevision') != UNITY
                        or [material.get('materialGuid')] != current[5]['unsupportedExportMaterials']
                        or material.get('unresolvedSerializedTextureGuid') != '11ac7136f35c7454db0d726ddd4a38c8'
                        or discovery.get('targetGuid') != material['unresolvedSerializedTextureGuid']
                        or discovery.get('exactOriginalPathKnown') is not False
                        or len(supplement) != 4
                        or current[5]['declaredRenderingSourceDependenciesByteClosed'] is not False
                        or any(material.get(k) is not False for k in ('renderReady','runtimeActivation','runtimeTextureBindingProven','allSourceDependenciesResolved','originalTexturePathKnown'))):
                    raise ValueError('map5_material_boundary_scope_mismatch')
                current[5]['sourceMaterialBoundaryEvidence'] = material
                current[5]['sourceMaterialTextureDiscoveryBoundaryEvidence'] = discovery
                current[5]['supplementalMaterialWitnessCatalog'] = {'path': STATIC_MAP5_SUPPLEMENT_PATH, 'sha256': STATIC_MAP5_SUPPLEMENT_PIN, 'files': 4, 'separateFromDeclaredSourceIndex': True}
            if 1 in current:
                material = read_pinned_plain(configuration_root, STATIC_MAP1_MATERIAL_PATH, STATIC_MAP1_MATERIAL_PIN)
                states = read_pinned_plain(configuration_root, STATIC_MAP1_STATES_PATH, STATIC_MAP1_STATES_PIN)
                excluded = read_pinned_plain(configuration_root, STATIC_MAP1_EXCLUDED_PATH, STATIC_MAP1_EXCLUDED_PIN)
                supplement = read_pinned(configuration_root, STATIC_MAP1_SUPPLEMENT_PATH, STATIC_MAP1_SUPPLEMENT_PIN)
                if (material.get('schema') != 'map1-material-source-boundaries-v1'
                        or material.get('unityRevision') != UNITY
                        or material.get('originalMaterialSourceCount') != 59
                        or {r['materialGuid'] for r in material['materials']} != set(current[1]['unsupportedExportMaterials'])
                        or len(supplement) != 120
                        or states.get('sourceSceneSha256') != current[1]['sourceSceneSha256']
                        or states.get('meshRendererCount') != 134 or states.get('meshRendererEnabledCount') != 1
                        or excluded.get('targetGuid') != '61c15a7735bb07044813cc37e6f3ff4b'
                        or excluded.get('exactSourcePathKnown') is not False
                        or current[1]['declaredRenderingSourceDependenciesByteClosed'] is not False
                        or any(material.get(k) is not False for k in ('renderReady','runtimeActivation','runtimeTextureBindingProven','allSourceDependenciesResolved'))):
                    raise ValueError('map1_material_or_renderer_boundary_scope_mismatch')
                current[1]['sourceMaterialBoundaryEvidence'] = material
                current[1]['sourceLocalRendererStateEvidence'] = states
                current[1]['sourceExcludedMeshMaterialBoundaryEvidence'] = excluded
                current[1]['supplementalMaterialWitnessCatalog'] = {'path': STATIC_MAP1_SUPPLEMENT_PATH, 'sha256': STATIC_MAP1_SUPPLEMENT_PIN, 'files': 120, 'separateFromDeclaredSourceIndex': True}
            if 107 in current:
                null = read_pinned_plain(configuration_root, STATIC_MAP107_NULL_PATH, STATIC_MAP107_NULL_PIN)
                material = read_pinned_plain(configuration_root, STATIC_MAP107_MATERIAL_PATH, STATIC_MAP107_MATERIAL_PIN)
                if (null.get('schema') != 'map107-source-null-sprite-renderer-evidence-v1'
                        or null.get('unityRevision') != UNITY
                        or null.get('sourceSceneSha256') != current[107]['sourceSceneSha256']
                        or null.get('sourceScenePath') != self._guid_linkage[107]['sourceScenePath']
                        or null.get('exactNullSpritePointerCount') != 32
                        or len(null.get('nullSpriteRenderers', [])) != 32
                        or null.get('sourceSemanticCompletenessClaimed') is not False
                        or null.get('replacementSpritesInvented') is not False):
                    raise ValueError('map107_null_renderer_scope_mismatch')
                if (material.get('schema') != 'map107-material-source-boundaries-v1'
                        or material.get('unityRevision') != UNITY
                        or material.get('materialGuid') not in current[107]['unsupportedExportMaterials']
                        or any(material.get(k) is not False for k in ('allSourceDependenciesResolved',
                            'shaderIncludeResolved', 'shaderExecutionProven', 'pixelEquivalenceProven',
                            'renderReady', 'runtimeActivation', 'replacementTextureInvented'))):
                    raise ValueError('map107_material_boundary_scope_mismatch')
                current[107]['sourceNullRendererEvidence'] = {
                    k: v for k, v in null.items() if k != 'nullSpriteRenderers'}
                current[107]['sourceNullRendererEvidence']['detailCatalog'] = {
                    'path': STATIC_MAP107_NULL_PATH, 'sha256': STATIC_MAP107_NULL_PIN}
                current[107]['sourceMaterialBoundaryEvidence'] = material
            if 33 in current:
                null = read_pinned_plain(configuration_root, STATIC_MAP33_NULL_PATH, STATIC_MAP33_NULL_PIN)
                extra = read_pinned_plain(configuration_root, STATIC_MAP33_UNEXPORTED_PATH, STATIC_MAP33_UNEXPORTED_PIN)
                if (null.get('schema') != 'map33-source-null-sprite-renderer-evidence-v1'
                        or null.get('unityRevision') != UNITY
                        or null.get('sourceSceneSha256') != current[33]['sourceSceneSha256']
                        or null.get('sourceScenePath') != self._guid_linkage[33]['sourceScenePath']
                        or null.get('exactNullSpritePointerCount') != 1
                        or len(null.get('nullSpriteRenderers', [])) != 1
                        or null.get('sourceSemanticCompletenessClaimed') is not False
                        or null.get('replacementSpritesInvented') is not False):
                    raise ValueError('map33_null_renderer_scope_mismatch')
                if (extra.get('schema') != 'map33-declared-unexported-source-boundary-v1'
                        or extra.get('sourceSceneSha256') != current[33]['sourceSceneSha256']
                        or extra.get('originalSourceTexturePaths') != 505
                        or extra.get('exportedTextureDeclarations') != 504
                        or extra.get('replacementInvented') is not False
                        or extra.get('runtimeSemanticsClaimed') is not False):
                    raise ValueError('map33_unexported_source_scope_mismatch')
                current[33]['sourceNullRendererEvidence'] = {
                    k: v for k, v in null.items() if k != 'nullSpriteRenderers'}
                current[33]['sourceNullRendererEvidence']['detailCatalog'] = {
                    'path': STATIC_MAP33_NULL_PATH, 'sha256': STATIC_MAP33_NULL_PIN}
                current[33]['sourceUnexportedDependencyEvidence'] = extra
            if 29 in current:
                boundary = read_pinned_plain(configuration_root, STATIC_MAP29_BOUNDARY_PATH, STATIC_MAP29_BOUNDARY_PIN)
                if (boundary.get('schema') != 'map29-undeclared-inactive-tile-sprite-boundary-v1'
                        or boundary.get('sourceSceneSha256') != current[29]['sourceSceneSha256']
                        or boundary.get('sourceScenePath') != self._guid_linkage[29]['sourceScenePath']
                        or boundary.get('edgeClassification') != 'AuthoredInactiveTilemapDependencies'
                        or boundary.get('activityEvidenceScope') != 'SerializedInitialStateOnly'
                        or boundary.get('sourceCellCount') != 14297 or boundary.get('renderedCellCount') != 0
                        or boundary.get('unknownSpriteGuids') != sorted(x['guid'] for x in current[29]['unknownEdges'])
                        or len(boundary.get('unknownSpriteGuids', [])) != 10
                        or current[29]['declaredRenderingSourceDependenciesByteClosed'] is not False
                        or any(boundary.get(k) is not False for k in ('gameObjectLocallyActive',
                            'exportedTilemapActive', 'guidPathIdentityInferred', 'sourceAbsenceClaimed',
                            'declaredSourceIndexMutated', 'closureGateRelaxed', 'renderReady', 'runtimeActivation',
                            'missingCurrentActiveRenderBytesClaimed', 'runtimeCannotActivateLayerClaimed'))):
                    raise ValueError('map29_inactive_tilemap_boundary_scope_mismatch')
                current[29]['sourceInactiveTilemapBoundaryEvidence'] = boundary
            # Keep ordinary authoring queries bounded; full indexed edges stay in the pinned catalog.
            heavy = {'sourceGuidIndex', 'verifiedSourceIdentities', 'verifiedTextureIdentities',
                     'edges', 'independentConvertedPngWitnessGuids'}
            current = {mid: {k: v for k, v in evidence.items() if k not in heavy}
                                    for mid, evidence in current.items()}
            for mid, evidence in current.items():
                evidence['detailCatalog'] = {'path': closure_path, 'sha256': closure_pin,
                                             'clientMapId': mid}
            self._static_closure.update(current)
            self._static_closure_summary = {
                'auditedMaps': len(self._static_closure),
                'sourceDependencyClosedMaps': sum(e['declaredRenderingSourceDependenciesByteClosed'] for e in self._static_closure.values()),
                'renderReady': 0, 'runtimeActivation': False}


    def _resource_detail(self, mid):
        if self._resource_chains is None:
            return {'status': 'ResourceCatalogUnavailable', 'clientMapKey': UNITY + ':' + str(mid),
                    'resourceModelId': None, 'clientLoadAddress': None,
                    'ambiguityStatus': 'Unverified', 'runtimeActivation': False}
        chain = self._resource_chains[mid]
        owners = self._load_key_owners[chain['clientLoadAddress']]
        return {'status': 'VerifiedOriginalClientResourceChain', 'clientMapKey': chain['key'],
                'sceneId': chain['sceneId'], 'resourceModelId': chain['resourceModelId'],
                'sourceResourceFile': chain['sourceResourceFile'], 'clientLoadAddress': chain['clientLoadAddress'],
                'sceneInfoFile': chain['sceneInfoFile'], 'sceneInfoBasenameMatches': chain['sceneInfoBasenameMatches'],
                'loadKeyClientMapIds': owners,
                'ambiguityStatus': 'UniqueClientMapLoadKey' if len(owners) == 1 else 'SharedClientMapLoadKey',
                'physicalAssetVerified': False, 'navigationVerified': False, 'runtimeActivation': False,
                'resourceReadinessEvidence': self._resource_readiness.get(mid),
                'sourceGuidEvidence': self._guid_linkage.get(mid),
                'sourceRenderDependencyEvidence': self._render_dependencies.get(mid),
                'sourceStaticClosureEvidence': self._static_closure.get(mid),
                'readinessEvidenceScope': 'PinnedOfflineWitnessSnapshot_NotCurrentDeployment'}

    def summary(self):
        bindings = sum(row['clientBinding'] is not None for row in self._gs.values())
        return {'gsMaps': len(self._gs), 'selectedServer1': sum(row['selectedByServer1'] for row in self._gs.values()),
                'clientMaps': len(self._clients), 'scenes': len(self._scenes),
                'teleportPoints': len(self._teleports), 'zones': len(self._zones),
                'explicitNewBindings': bindings, 'unknownClientBindings': len(self._gs) - bindings,
                'nameOnlyCandidates': len(self._candidates), 'newAdmittedMappings': 0,
                'runtimeActivation': False, 'functionalTestsRun': False,
                'resourceCatalogStatus': 'Unavailable' if self._resource_chains is None else 'Verified',
                'originalResourceModelRows': len(self._resource_models),
                'resourceReadinessSummary': copy.deepcopy(self._readiness_summary),
                'sourceGuidLinkageSummary': copy.deepcopy(self._guid_summary),
                'sourceRenderDependencySummary': copy.deepcopy(self._render_dependency_summary),
                'sourceStaticClosureSummary': copy.deepcopy(self._static_closure_summary)}

    def query(self, namespace, key):
        if namespace not in ('gs-map', 'client-map', 'scene', 'teleport'):
            raise ValueError('unknown_source_namespace')
        identity = source_id(key, GS if namespace == 'gs-map' else UNITY)
        result = {'namespace': namespace, 'key': key, 'runtimeActivation': False,
                  'gsForeignKeyProven': False, 'nativeProjection': None,
                  'physicalSceneAssetVerified': False}
        rows = {'gs-map': self._gs, 'client-map': self._clients,
                'scene': self._scenes, 'teleport': self._teleports}[namespace]
        if identity not in rows:
            return {**result, 'status': 'NotFoundInPinnedCatalog', 'configuration': None}
        result.update(status='Configured', configuration=rows[identity])
        if namespace == 'gs-map':
            row = rows[identity]
            result['blockedNameCandidate'] = self._candidates.get(identity)
            result['bindingStatus'] = ('UnknownClientAssociation' if row['clientBinding'] is None
                                       else 'ExplicitNewSemanticAssociationNotOriginalForeignKey')
            result['unresolved'] = [row['readiness']]
            # A name-only candidate or NEW binding does not authorize a cross-version join.
            result['clientRelations'] = None
            candidate = self._candidates.get(identity)
            ids = [] if candidate is None else candidate['candidateClientMapIds']
            binding = row['clientBinding']
            result['resourceEvidence'] = {
                'explicitNewBindingResource': None if binding is None else self._resource_detail(binding['clientMapId']),
                'blockedNameCandidateResources': [self._resource_detail(mid) for mid in ids],
                'candidateAmbiguityStatus': ('NoNameCandidate' if not ids else
                                            'SingleNameCandidateNotIdentityProof' if len(ids) == 1 else
                                            'MultipleNameCandidatesNotIdentityProof'),
                'gsForeignKeyProven': False, 'newAdmittedMappings': 0, 'runtimeActivation': False}

        elif namespace == 'client-map':
            result['resourceEvidence'] = self._resource_detail(identity)
            result['teleportPoints'] = [row for row in self._teleports.values() if row['map_id'] == identity]
            result['zones'] = [row for row in self._zones.values() if row['map_id'] == identity]
            result['sceneKey'] = UNITY + ':' + str(rows[identity]['originalMap']['sceneId'])
            result['unresolved'] = ['GSForeignKey', 'NativeProjection', 'PhysicalSceneAssetClosure', 'RuntimeAdmission']
        elif namespace == 'scene':
            result['resourceEvidence'] = [self._resource_detail(mid) for mid, row in self._clients.items()
                                          if row['originalMap']['sceneId'] == identity]
            result['clientMapKeys'] = [UNITY + ':' + str(mid) for mid, row in self._clients.items()
                                       if row['originalMap']['sceneId'] == identity]
            result['unresolved'] = ['PhysicalSceneAssetClosure', 'NativeProjection', 'RuntimeAdmission']
        else:
            result['resourceEvidence'] = self._resource_detail(rows[identity]['map_id'])
            result['clientMapKey'] = UNITY + ':' + str(rows[identity]['map_id'])
            result['unresolved'] = ['GSTransferRelation', 'NativeCoordinates', 'FreshEntryPolicy', 'RuntimeAdmission']
            result['coordinateNamespace'] = 'OriginalUnityClientTableNotGSNative'
        return copy.deepcopy(result)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--config-root', required=True, type=Path)
    parser.add_argument('--namespace', choices=['gs-map', 'client-map', 'scene', 'teleport'])
    parser.add_argument('--key')
    args = parser.parse_args()
    if (args.namespace is None) != (args.key is None):
        parser.error('--namespace and --key must be supplied together')
    try:
        catalog = MapConfiguration(args.config_root)
        result = catalog.summary() if args.namespace is None else catalog.query(args.namespace, args.key)
    except (OSError, ValueError, KeyError) as error:
        parser.exit(2, 'configuration query rejected: ' + str(error) + '\n')
    print(json.dumps(result, ensure_ascii=False, sort_keys=True, allow_nan=False))


if __name__ == '__main__':
    main()
