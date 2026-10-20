#!/usr/bin/env python3
"""Pin original Unity source and export only GS51 Ready guangdai1..4.
Usage: export_indra_ready.py SOURCE_DIRECTORY OUTPUT.json [--check]
Original mesh is decoded losslessly; no resampling, invented primitives or particle tint.
"""
import argparse, hashlib, json, re, struct
from pathlib import Path
import yaml

PINS = {
    "sfx_sl_skr2008_sf.prefab": "a78032184d2c8311f5cc8a381f9f895da4aa7d32",
    "sl_skr2002_huxing_0.asset": "97bc95424c71c09c37dfab1e674d426ba973c344",
    "sl_skr2002_huxing_0.asset.meta": "d17650c2651edbfdd4819d796adafb1d74238d26",
    "因陀罗雷印破B.mat": "f7ea1f37bdb3a9af5d743f82a6b37fe71697b475",
    "因陀罗雷印破B.mat.meta": "0519069c911b97409e0ebed89aad99b9c5fa568c",
    "因陀罗雷印破B.png": "ddfb06b16ea8792b597ecf9fff1505bca2fc2204",
    "因陀罗雷印破B.png.meta": "bd7cf346f5780b6a18b6a51dc0905ac536088a11",
    "UnlitTransparent.shader": "9e010fc06967e2a399f2496d11df9a272ccca200",
    "UnlitTransparent.shader.meta": "cbe0ff5482f95748f1f0c9abeb968cc3e28dd627",
}
p = argparse.ArgumentParser()
p.add_argument("source", type=Path); p.add_argument("output", type=Path); p.add_argument("--check", action="store_true")
a = p.parse_args()
raw = {n: (a.source / n).read_bytes() for n in PINS}
for n, b in raw.items():
    assert hashlib.sha1(b"blob " + str(len(b)).encode() + b"\0" + b).hexdigest() == PINS[n], n
def docs(name):
    return [(int(i), yaml.safe_load(s)) for i, s in re.findall(
        r"--- !u!\d+ &(\d+)\n(.*?)(?=--- !u!|\Z)", raw[name].decode(), re.S)]
def vector(v, axes="xyz"):
    return [v[c] for c in axes]
def constant(c):
    assert c["minMaxState"] == 0
    return c["scalar"]
def transform(t):
    return dict(Position=vector(t["m_LocalPosition"]), Rotation=vector(t["m_LocalRotation"], "xyzw"),
                Scale=vector(t["m_LocalScale"]))
all_docs = dict(docs("sfx_sl_skr2008_sf.prefab"))
objects = {i: v["GameObject"] for i, v in all_docs.items() if "GameObject" in v}
transforms = {i: v["Transform"] for i, v in all_docs.items() if "Transform" in v}
systems = {i: v["ParticleSystem"] for i, v in all_docs.items() if "ParticleSystem" in v}
renderers = {i: v["ParticleSystemRenderer"] for i, v in all_docs.items() if "ParticleSystemRenderer" in v}
behaviour = next(v["MonoBehaviour"] for v in all_docs.values() if "MonoBehaviour" in v)
assert behaviour["m_fDuration"] == 1.5 and behaviour["m_bLoop"] == 0 and behaviour["m_UseSelfScale"] == 0
assert len(systems) == 6
excluded = [s for s in systems.values() if objects[s["m_GameObject"]["fileID"]]["m_Name"] in ["Particle System", "Particle System (1)"]]
assert len(excluded) == 2 and all(s["InitialModule"]["maxNumParticles"] == 0 for s in excluded)
layers = []
for index in range(1, 5):
    name = "guangdai" + str(index)
    go = next(i for i, v in objects.items() if v["m_Name"] == name)
    pid, s = next((i, v) for i, v in systems.items() if v["m_GameObject"]["fileID"] == go)
    rid, r = next((i, v) for i, v in renderers.items() if v["m_GameObject"]["fileID"] == go)
    tid, t = next((i, v) for i, v in transforms.items() if v["m_GameObject"]["fileID"] == go)
    chain = []; c = t
    while True:
        chain.insert(0, transform(c))
        parent = c["m_Father"]["fileID"]
        if not parent: break
        c = transforms[parent]
    initial, emission, shape = s["InitialModule"], s["EmissionModule"], s["ShapeModule"]
    assert s["looping"] == s["prewarm"] == s["moveWithTransform"] == 0
    assert s["simulationSpeed"] == s["scalingMode"] == s["playOnAwake"] == s["autoRandomSeed"] == 1
    assert constant(s["startDelay"]) == 0 and initial["maxNumParticles"] == 2
    assert initial["size3D"] == initial["rotation3D"] == 1 and initial["randomizeRotationDirection"] == 0
    assert constant(initial["startLifetime"]) == 1 and constant(initial["startSpeed"]) == -.5
    assert constant(initial["gravityModifier"]) == 0
    assert constant(emission["rateOverTime"]) == constant(emission["rateOverDistance"]) == 0
    assert emission["m_BurstCount"] == 1
    burst = emission["m_Bursts"][0]
    assert burst["time"] == 0 and burst["cycleCount"] == 1 and burst["probability"] == 1 and constant(burst["countCurve"]) == 2
    enabled = {k for k, v in s.items() if isinstance(v, dict) and v.get("enabled") == 1}
    assert enabled == {"InitialModule", "EmissionModule", "ShapeModule", "SizeModule", "RotationModule", "ColorModule", "ForceModule"}
    assert shape["type"] == 4 and shape["angle"] == 13.36 and shape["radius"]["value"] == .0001
    assert shape["radiusThickness"] == .9 and shape["arc"]["value"] == 360 and shape["arc"]["mode"] == 3
    assert shape["alignToDirection"] == shape["randomDirectionAmount"] == shape["sphericalDirectionAmount"] == shape["randomPositionAmount"] == 0
    assert s["SizeModule"]["separateAxes"] == 0 and s["SizeModule"]["curve"]["minMaxState"] == 1
    assert s["RotationModule"]["separateAxes"] == s["ForceModule"]["inWorldSpace"] == 1
    assert s["ForceModule"]["randomizePerFrame"] == 0
    assert r["m_RenderMode"] == 4 and r["m_RenderAlignment"] == 2
    assert r["m_Mesh"]["guid"] == "027a99211b732104c9e33cb1c272c3c3"
    assert all(v["guid"] == "6462fa0fb0ce0554eb0d51c8a13fcd9c" for v in r["m_Materials"])
    layers.append(dict(Name=name, GameObjectId=str(go), TransformId=str(tid), ParticleId=str(pid), RendererId=str(rid),
        TransformChain=chain, InitialModule=initial, ShapeModule=shape, EmissionModule=emission,
        SizeModule=s["SizeModule"], RotationModule=s["RotationModule"], ColorModule=s["ColorModule"],
        ForceModule=s["ForceModule"], MoveWithTransform=s["moveWithTransform"],
        RenderAlignment=r["m_RenderAlignment"], OriginalSortingOrder=r["m_SortingOrder"]))
mesh = docs("sl_skr2002_huxing_0.asset")[0][1]["Mesh"]
vb = bytes.fromhex(mesh["m_VertexData"]["_typelessdata"]); ib = bytes.fromhex(mesh["m_IndexBuffer"])
assert len(vb) == 720 and len(ib) == 48 and mesh["m_VertexData"]["m_VertexCount"] == 15
vertices = [list(struct.unpack_from("<12f", vb, i * 48)) for i in range(15)]
indices = list(struct.unpack("<24H", ib))
assert b"".join(struct.pack("<12f", *v) for v in vertices) == vb and struct.pack("<24H", *indices) == ib
assert all(i < 15 for i in indices) and len(mesh["m_SubMeshes"]) == 1
material = docs("因陀罗雷印破B.mat")[0][1]["Material"]
assert material["m_Shader"]["guid"] == "90273b91ae034497a243136ba05af062"
texture = material["m_SavedProperties"]["m_TexEnvs"][0]["_MainTex"]
assert texture["m_Texture"]["guid"] == "a62bf01c29ef8b84c8631ab30bb62b19"
assert texture["m_Scale"] == dict(x=1, y=1) and texture["m_Offset"] == dict(x=0, y=0)
assert not material["m_SavedProperties"]["m_Colors"] and b"COLOR" not in raw["UnlitTransparent.shader"]
profile = dict(Version=1, GsSkillId=51, ClientSkillId=11058, Effect="sfx_sl_skr2008_sf",
    Binding="sfx_sl_skr2008_sf|true|self", SourceCommit="10997606fbcb870f23762487239e6a5fa9f7db72",
    SourceGitBlobs=PINS, SourceSha256={n: hashlib.sha256(b).hexdigest() for n, b in raw.items()},
    SourceSystemCount=6, SupportedSystemCount=4, BurstParticleCount=8, RootDuration=1.5,
    ExcludedSystems=[dict(Name=o["m_Name"], Reason="builtin material; not implemented; original maxNumParticles=0")
        for o in objects.values() if o["m_Name"] in ["Particle System", "Particle System (1)"]],
    Texture="因陀罗雷印破B.png", ShaderConsumesParticleColor=False, TextureScale=[1, 1], TextureOffset=[0, 0],
    ShaderGuid="90273b91ae034497a243136ba05af062", MaterialGuid="6462fa0fb0ce0554eb0d51c8a13fcd9c",
    Mesh=dict(Name="sl_skr2002_huxing_0", VertexStride=48, VertexBufferSha256=hashlib.sha256(vb).hexdigest(),
        IndexBufferSha256=hashlib.sha256(ib).hexdigest(), Vertices=vertices, Indices=indices),
    Layers=layers)
output = (json.dumps(profile, ensure_ascii=False, separators=(",", ":"), allow_nan=False) + "\n").encode()
if a.check: assert a.output.read_bytes() == output, "profile drift"
else: a.output.parent.mkdir(parents=True, exist_ok=True); a.output.write_bytes(output)
print(json.dumps(dict(check=a.check, bytes=len(output), sha256=hashlib.sha256(output).hexdigest(),
                     sourceSystems=6, supportedSystems=4, burstParticles=8, vertices=15, indices=24)))
