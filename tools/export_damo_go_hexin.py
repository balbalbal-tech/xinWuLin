#!/usr/bin/env python3
"""Extract only the two source-closed Damo hexin layers; never synthesize assets.

Usage: export_damo_go_hexin.py ORIGINAL_DIRECTORY MATERIAL_DIRECTORY OUTPUT [--check]
Requires PyYAML. All inputs are pinned to original repository bytes, not the manifest.
"""
import argparse
import hashlib
import json
import math
import re
import struct
from pathlib import Path

import yaml


PINS = {
    # filename: (Git blob identity, SHA-256)
    "sfx_sl_skr1006_sf.prefab": ("9b7dbd15ff9c42e458efc530469c7b9c6e7aa24d", "508cf1b7dbd886f1fc0b440d68207e748fbb84aa50571ccae1f55be109db744b"),
    "FBX_Cylinder_601_1.asset": ("e8aaa3b164bae659fa3b686d4e9da5b970b8b145", "0924ac04ba26f44653543216d98db2e7b3731bea857651ac4a655ceb27132531"),
    "FBX_Cylinder_601_1.asset.meta": ("7f718f4bc42a7ab95a6718408ab579c80f90dd97", "31b6746cd591f53fd8b4fa8eee196c86d45ff5f9e02e8a08c4a568e5d92fa92d"),
    "FBX_Cylinder_06.asset": ("4a92efc0390531449d3aeaf2a925bc3a936a5144", "c737d44178c44e85e93e65e02298d8a10d6ebdbfec1925eda04d64704b38d66a"),
    "FBX_Cylinder_06.asset.meta": ("e7c057b61980a67b222b9cbabf6751a61dc9b4c0", "f35546a5e5dfdb9678a91988e67e56ca9f4edbb3a70f8618708e9254314cd680"),
    "光束01_1_4.mat": ("b7dd38d535f33482cf1b0abd017e4012914ea39b", "c2ca384c8c84f2f0f2ad916740b5030c29345a28441601b6e08c19c07dda3df0"),
    "光束01_1_4.mat.meta": ("77fd3e7d0d1108002141242aa92d667c3d90b77c", "54fe009bbfb052341b875172bb4c5d4139b57d2ae38ed9adfdc13fbb8a6511d9"),
    "光束01_1_6.png": ("8da4ab2b30b3277715279786563804fb67d1d7f9", "715b7ce27f1bdb1fb0eac7d249fe09809831e90c8498e75409e4b85e114b67eb"),
    "光束01_1_6.png.meta": ("de0ab73a88bd28d6fe42bb7205ec72b4f0cf27c0", "82980da5cacced9a18c32bd51595bfd245758d45a769949a15804f406048e2c5"),
    "UnlitTransparent.shader": ("9e010fc06967e2a399f2496d11df9a272ccca200", "43f82b23fac9cdc07c65494bd5019d80fbd5960f9f13c427a3d7e0264546a034"),
    "UnlitTransparent.shader.meta": ("cbe0ff5482f95748f1f0c9abeb968cc3e28dd627", "e131235bf8aba99e821f6ea576e8253208bf52639b741c648f695c9ace4876f8"),
}
MATERIAL_GUID = "e7b4a3b25ab55e340ac6cce51dabe5d2"
TEXTURE_GUID = "b07238a573ff4544eb6721dec3ad8836"
SHADER_GUID = "90273b91ae034497a243136ba05af062"


def require(condition, reason):
    if not condition:
        raise ValueError(reason)


def sha(data):
    return hashlib.sha256(data).hexdigest()


def docs(data):
    text = re.sub(r"^%.*\n", "", data.decode("utf-8"), flags=re.M)
    return {int(m[2]): (int(m[1]), yaml.safe_load(m[3]))
            for m in re.finditer(r"^--- !u!(\d+) &(\d+)\n(.*?)(?=^---|\Z)", text, re.M | re.S)}


def vec(value, axes="xyz"):
    return [value[axis] for axis in axes]


def scalar(value):
    require(value["minMaxState"] == 0, "nonconstant scalar")
    return value["scalar"]


def extract(source, material):
    inputs = {}
    for name, (blob, digest) in PINS.items():
        directory = source if name.endswith((".asset", ".asset.meta", ".prefab")) else material
        data = (directory / name).read_bytes()
        oid = hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()
        require(oid == blob and sha(data) == digest, name + ": source identity mismatch")
        inputs[name] = data
    for name, guid in (("光束01_1_4.mat.meta", MATERIAL_GUID), ("光束01_1_6.png.meta", TEXTURE_GUID),
                       ("UnlitTransparent.shader.meta", SHADER_GUID)):
        require(yaml.safe_load(inputs[name])["guid"] == guid, name + ": GUID")
    mat = docs(inputs["光束01_1_4.mat"])[2100000][1]["Material"]
    properties = mat["m_SavedProperties"]
    require(len(properties["m_TexEnvs"]) == 1, "material texture count")
    texture = properties["m_TexEnvs"][0]["_MainTex"]
    require(mat["m_Shader"]["guid"] == SHADER_GUID and texture["m_Texture"]["guid"] == TEXTURE_GUID, "material references")
    require(vec(texture["m_Scale"], "xy") == [2, 1] and vec(texture["m_Offset"], "xy") == [0, 0], "texture transform")
    require(not properties["m_Floats"] and not properties["m_Colors"] and not mat["m_ShaderKeywords"], "material overrides")
    require(mat["m_CustomRenderQueue"] == -1, "material queue")
    shader = inputs["UnlitTransparent.shader"].decode()
    require("COLOR" not in shader and "tex2D(_MainTex, i.uv) * _Color" in shader, "shader vertex-color contract")

    prefab = docs(inputs["sfx_sl_skr1006_sf.prefab"])

    def component(go, kind, name):
        matches = [(key, value[name]) for key, (tag, value) in prefab.items()
                   if tag == kind and value[name]["m_GameObject"]["fileID"] == go]
        require(len(matches) == 1, name + ": component count")
        return matches[0]

    layers = []
    specifications = (
        ("hexin1", 1517579241313440, "FBX_Cylinder_601_1.asset", "505ce12f655195b4daaee035feb52bfa", 114, 540, 52, 44, 0.4, 0.3),
        ("hexin2", 1599440528691556, "FBX_Cylinder_06.asset", "b8c8e576162b9c74c995dafc9bc11e23", 231, 1200, 48, 40, 0.35, 0.65),
    )
    for name, go, mesh_name, guid, count, index_count, stride, uv_offset, delay, lifetime in specifications:
        require(prefab[go][1]["GameObject"]["m_Name"] == name and prefab[go][1]["GameObject"]["m_IsActive"] == 1, "layer identity")
        tid, transform = component(go, 4, "Transform")
        sid, system = component(go, 198, "ParticleSystem")
        rid, renderer = component(go, 199, "ParticleSystemRenderer")
        parent = transform["m_Father"]["fileID"]
        while parent:
            tr = prefab[parent][1]["Transform"]
            require(vec(tr["m_LocalPosition"]) == [0, 0, 0] and vec(tr["m_LocalRotation"], "xyzw") == [0, 0, 0, 1]
                    and vec(tr["m_LocalScale"]) == [1, 1, 1], "nonidentity parent")
            parent = tr["m_Father"]["fileID"]
        require(vec(transform["m_LocalScale"]) == [1, 1, 1], "layer scale")
        require(renderer["m_Enabled"] == 1 and renderer["m_RenderMode"] == 4 and renderer["m_RenderAlignment"] == 2, "renderer mode")
        require(renderer["m_Mesh"]["guid"] == guid and len(renderer["m_Materials"]) == 2
                and all(m["guid"] == MATERIAL_GUID for m in renderer["m_Materials"]), "renderer references")
        require(vec(renderer["m_Pivot"]) == vec(renderer["m_Flip"]) == [0, 0, 0]
                and all(renderer[k]["fileID"] == 0 for k in ("m_Mesh1", "m_Mesh2", "m_Mesh3")), "renderer geometry")
        enabled = {k for k, v in system.items() if isinstance(v, dict) and v.get("enabled")}
        require(enabled == {"InitialModule", "EmissionModule", "SizeModule", "ColorModule"}, "unsupported active module")
        require(system["moveWithTransform"] == 0 and system["scalingMode"] == system["simulationSpeed"] == 1
                and not system["looping"] and scalar(system["startDelay"]) == delay, "simulation")
        initial, emission, size = (system[k] for k in ("InitialModule", "EmissionModule", "SizeModule"))
        require(initial["size3D"] == initial["maxNumParticles"] == 1 and initial["rotation3D"] == 0, "initial mode")
        require(scalar(initial["startLifetime"]) == lifetime and scalar(initial["startSpeed"]) == scalar(initial["gravityModifier"]) == 0
                and initial["randomizeRotationDirection"] == 0, "initial motion/lifetime")
        require([scalar(initial[k]) for k in ("startRotationX", "startRotationY", "startRotation")] == [0, 0, 0], "initial rotation")
        require(scalar(emission["rateOverTime"]) == scalar(emission["rateOverDistance"]) == 0
                and emission["m_BurstCount"] == len(emission["m_Bursts"]) == 1, "emission")
        burst = emission["m_Bursts"][0]
        require(burst["time"] == 0 and scalar(burst["countCurve"]) == burst["cycleCount"] == burst["probability"] == 1, "burst")
        require(size["separateAxes"] == 1, "size separate axes")
        curves = []
        for axis, key in zip("xyz", ("curve", "y", "z")):
            curve = size[key]
            maximum = curve["maxCurve"]
            keys = maximum["m_Curve"]
            require(curve["minMaxState"] == 1 and curve["scalar"] == 1 and not curve["minCurve"]["m_Curve"], "size curve mode")
            require(len(keys) == 2 and [k["time"] for k in keys] == [0, 1], "size curve keys")
            require(maximum["m_PreInfinity"] == maximum["m_PostInfinity"] == 2 and maximum["m_RotationOrder"] == 4, "curve wrap")
            require(all(k["weightedMode"] == k["tangentMode"] == 0 for k in keys), "weighted/unsupported tangents")
            curves.append(dict(Axis=axis, Mode=curve["minMaxState"], Scalar=curve["scalar"],
                               PreInfinity=maximum["m_PreInfinity"], PostInfinity=maximum["m_PostInfinity"],
                               Keys=[{field[0].upper() + field[1:]: k[field] for field in
                                      ("time", "value", "inSlope", "outSlope", "tangentMode", "weightedMode", "inWeight", "outWeight")} for k in keys]))
        mesh = docs(inputs[mesh_name])[4300000][1]["Mesh"]
        data = mesh["m_VertexData"]
        raw = bytes.fromhex(data["_typelessdata"])
        raw_indices = bytes.fromhex(mesh["m_IndexBuffer"])
        require(yaml.safe_load(inputs[mesh_name + ".meta"])["guid"] == guid, "mesh GUID")
        require(mesh["m_IndexFormat"] == mesh["m_MeshCompression"] == 0 and data["m_VertexCount"] == count
                and data["m_DataSize"] == len(raw) == count * stride and len(raw_indices) == index_count * 2, "mesh shape")
        channels = data["m_Channels"]
        expected = [(0, 0, 0, 3), (0, 12, 0, 3), (0, 24, 0, 4),
                    (0, 40, 2, 4) if stride == 52 else (0, 0, 0, 0), (0, uv_offset, 0, 2)] + [(0, 0, 0, 0)] * 9
        require([tuple(c[k] for k in ("stream", "offset", "format", "dimension")) for c in channels] == expected, "mesh channels")
        require(len(mesh["m_SubMeshes"]) == 1, "submesh count")
        sub = mesh["m_SubMeshes"][0]
        require([sub[k] for k in ("firstByte", "indexCount", "topology", "baseVertex", "firstVertex", "vertexCount")]
                == [0, index_count, 0, 0, 0, count], "submesh shape")
        vertices = [list(struct.unpack_from("<10f", raw, n * stride)) +
                    list(struct.unpack_from("<2f", raw, n * stride + uv_offset)) for n in range(count)]
        require(all(math.isfinite(v) for row in vertices for v in row), "nonfinite vertex")
        colors = [list(raw[n * stride + 40:n * stride + 44]) for n in range(count)] if stride == 52 else []
        indices = list(struct.unpack("<" + "H" * index_count, raw_indices))
        require(all(i < count for i in indices), "index out of bounds")
        gradient = system["ColorModule"]["gradient"]["maxGradient"]
        layers.append(dict(Name=name, LayerFileId=str(go), TransformFileId=str(tid), ParticleSystemFileId=str(sid), RendererFileId=str(rid),
                           Position=vec(transform["m_LocalPosition"]), Rotation=vec(transform["m_LocalRotation"], "xyzw"),
                           Delay=scalar(system["startDelay"]), Lifetime=scalar(initial["startLifetime"]),
                           StartSize=[scalar(initial[k]) for k in ("startSize", "startSizeY", "startSizeZ")],
                           BurstCount=1, LocalVelocity=[0, 0, 0], AngularVelocity=[0, 0, 0], SizeSeparateAxes=True, SizeCurves=curves,
                           SortingOrder=renderer["m_SortingOrder"], StartColor=vec(initial["startColor"]["maxColor"], "rgba"),
                           ColorOverLifetimeEnabled=True,
                           IgnoredSourceAlphaKeys=[[gradient["atime" + str(n)], gradient["key" + str(n)]["a"]] for n in range(gradient["m_NumAlphaKeys"])],
                           Mesh=dict(Name=mesh["m_Name"], Guid=guid, Stride=stride, Color32Offset=40 if stride == 52 else -1,
                                     UvOffset=uv_offset, VertexCount=count, IndexCount=index_count,
                                     VertexStreamSha256=sha(raw), IndexStreamSha256=sha(raw_indices),
                                     Vertices=vertices, Colors32=colors, Indices=indices)))
    return dict(Version=1, UnitySpellId=11038, Effect="sfx_sl_skr1006_sf", SfxGo="sfx_sl_skr1006_sf|true", CasterType=0,
                SupportedLayers=2, VisibleSourceLayers=6, MaterialGuid=MATERIAL_GUID, Texture="光束01_1_6.png", TextureGuid=TEXTURE_GUID,
                ShaderGuid=SHADER_GUID, TextureScale=[2, 1], TextureOffset=[0, 0], ShaderConsumesVertexColor=False,
                SourceCommit="10997606fbcb870f23762487239e6a5fa9f7db72",
                SourceGitBlobs={name: pin[0] for name, pin in PINS.items()},
                SourceSha256={name: pin[1] for name, pin in PINS.items()}, Layers=layers)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    for key in ("source", "material", "output"):
        parser.add_argument(key, type=Path)
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    profile = extract(args.source, args.material)
    output = (json.dumps(profile, ensure_ascii=False, separators=(",", ":"), allow_nan=False) + "\n").encode("utf-8")
    if args.check:
        require(args.output.read_bytes() == output, "derived_profile_drift")
    else:
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_bytes(output)
    print(json.dumps(dict(profileSha256=sha(output), bytes=len(output), addedParticles=2, check=args.check)))


if __name__ == "__main__":
    main()
