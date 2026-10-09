"""Bounded local static proof. No engine, server, network, or gameplay execution.

Rebuilds only the exporter's pure extraction prefix in memory. The only write is
the explicit portable receipt; original and generated assets remain unchanged.
"""
from pathlib import Path
import argparse
import hashlib
import json
import struct

ROOT = Path(__file__).resolve().parents[2]
SOURCE = ROOT / "client/SkillVisual/JiayeSource"


def sha(raw):
    return hashlib.sha256(raw).hexdigest()


# Exact published loader and reviewed audio successors to the GS36 freeze. No paths are
# omitted from the old freeze and unknown edits still fail. Keep --gs35-baseline
# gs36-release for strict historical byte reproduction.
GS35_SUCCESSORS = {'client/SkillVisual/LuohanImpactPlacement.cs': (7405,
                                                 '438a6fd6fd083a38c65afb74ca7b90a3b1fc2788b4cbfd682cb6ffaaafc61dc0',
                                                 7206,
                                                 '57005f63f51aecf59f93d36b2223da258fb5cb93a44a236700c35a3fbee9e9ae',
                                                 'published-source-paths-49b7302'),
 'client/SkillVisual/LuohanSourceData.cs': (7235,
                                            '045892ff40ec2bd5eeed0cbb944cf44b55c551668ff4bf041c0e9ff0a8119087',
                                            9059,
                                            'b52faafc1088744a1a2531cdae9f09cff99ea91695995cb219c74cea99825b4d',
                                            'published-source-paths-49b7302'),
 'client/SkillVisual/LuohanUnityVisuals.cs': (7336,
                                              'd0d1d4f9a286802af97c3b1e08c488115b8138c83887812c6e6325664d88a13c',
                                              9644,
                                              '3fb4d3a7a374c94ac9da3e925b1967768692a9d6112ab95a6a907f24f953b237',
                                              'candidate-reviewed-luohan-hit-audio-v1')}

def gs35_baseline_revision(entry, raw, mode):
    digest = sha(raw)
    if len(raw) == entry["bytes"] and digest == entry["sha256"]:
        return "gs36-release"
    allowed = GS35_SUCCESSORS.get(entry["path"])
    if (mode == "current" and allowed is not None
            and (entry["bytes"], entry["sha256"], len(raw), digest) == allowed[:4]):
        return allowed[4]
    return None


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--receipt", type=Path, required=True)
    parser.add_argument("--gs35-baseline", choices=("current", "gs36-release"), default="current",
                        help="Current exact reviewed source revisions, or strict historical GS36 release bytes")
    args = parser.parse_args()
    checks = []
    inputs = {}

    def check(condition, name):
        if not condition:
            raise ValueError(name)
        checks.append(name)

    def read(path):
        path = path if path.is_absolute() else ROOT / path
        raw = path.read_bytes()
        inputs[path.relative_to(ROOT).as_posix()] = {"bytes": len(raw), "sha256": sha(raw)}
        return raw

    manifest = json.loads(read(SOURCE / "provenance.json"))
    for entry in manifest["original"]:
        raw = read(SOURCE / entry["packagedPath"])
        check(len(raw) == entry["bytes"] and sha(raw) == entry["sha256"], "original_sha256:" + entry["path"])
        check(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == entry["gitBlob"], "original_git_blob:" + entry["path"])
    for entry in manifest["runtimeEvidence"]:
        raw = read(Path(entry["localPath"]))
        check(len(raw) == entry["bytes"] and sha(raw) == entry["sha256"], "runtime_sha256:" + entry["path"])
        check(hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == entry["sha"], "runtime_git_blob:" + entry["path"])
    for entry in manifest["presentationEvidence"]:
        check(sha(read(SOURCE / entry["path"])) == entry["sha256"], "presentation_evidence_hash:" + entry["path"])
    baseline = json.loads(read(SOURCE / "gs35-presentation-baseline.json"))
    gs35_revisions = {}
    for entry in baseline["files"]:
        raw = read(Path(entry["path"]))
        revision = gs35_baseline_revision(entry, raw, args.gs35_baseline)
        if revision is None and args.gs35_baseline == "gs36-release" and gs35_baseline_revision(entry, raw, "current"):
            raise ValueError("historical_gs36_version_mismatch:" + entry["path"] + ": use the historical checkout or --gs35-baseline current")
        check(revision is not None, "unrecognized_gs35_presentation_revision:" + entry["path"])
        gs35_revisions[entry["path"]] = revision
    if "candidate-reviewed-luohan-hit-audio-v1" in gs35_revisions.values():
        audio = read(Path("client/SkillVisual/Source/lhq.ogg"))
        check(len(audio) == 6582 and sha(audio) == "d86dd01345623ba9a663ffc0d881574d04b0c683c7f9ee355311e39a02b1524a",
              "reviewed_luohan_successor_exact_original_audio")

    exporter = ROOT / "tools/jiaye-visual/export.py"
    code = read(exporter).decode()
    marker = "out=DEST/'JiayeSource';out.mkdir(parents=True,exist_ok=True)"
    check(code.count(marker) == 1, "explicit_pure_export_prefix_boundary")
    namespace = {"__file__": str(exporter)}
    # Prefix is reviewed source parsing and assertions only, ending before the
    # first mkdir/write. No complete exporter or external executable is invoked.
    exec(compile(code.split(marker)[0], "jiaye-export-pure-prefix", "exec"), namespace)
    profile = namespace["profile"]
    encoded = (json.dumps(profile, ensure_ascii=False, separators=(",", ":")) + "\n").encode()
    check(encoded == read(SOURCE / "jiaye-unity.json"), "in_memory_reextraction_byte_identical")
    constants = read(Path("client/SkillVisual/JiayeSourceHashes.cs")).decode()
    check('Profile="' + sha(encoded) + '"' in constants and 'Texture="' + manifest["derived"]["yanwu1_12.png"] + '"' in constants,
          "runtime_hash_constants_match_source")
    for name, expected in manifest["derived"].items():
        check(sha(read(SOURCE / name)) == expected, "derived_sha256:" + name)
    check(read(SOURCE / "yanwu1_12.png") == read(SOURCE / "Original/Assets/Texture2D/烟雾1_12.png.source"), "texture_original_byte_identical")
    check(struct.unpack(">II", read(SOURCE / "yanwu1_12.png")[16:24]) == (512, 512), "original_texture_512_square")

    catalogue = json.loads(read(Path("server/data/unity_skills.json")))
    record = next(s for s in catalogue["skills"] if s["native"]["spellID"] == 11070)
    evidence = json.loads(read(SOURCE / "unity11070-cast-evidence.json"))
    check(evidence["record"] == record, "cast_record_matches_complete_pinned_catalogue")
    check(evidence["sourceSha256"] == inputs["server/data/unity_skills.json"]["sha256"], "cast_catalogue_hash")
    check(evidence["url"] == "https://github.com/balbalbal-tech/xinWuLin/blob/bab31f21e19f84fff887ca24a2725df02c8ebb85/server/data/unity_skills.json", "pinned_cast_catalogue_link")
    cast = record["casts"][0]
    check(cast["animIdChant"] == "skill_sl_3010" and cast["spellHurtSfx"] == "sfx_sl_skr3010_hit|1" and cast["spellSoundCatalog"] == "jyt", "row11070_action_hit_socket_and_sound")
    check(record["native"]["spellIconId"] == 30098, "row11070_icon30098")
    ui = json.loads(read(Path("client/assets/ui/source/runtime-skill-ui.json")))
    icon = ui["icons"]["UI_Skill:jia_ye_tui"]
    check(ui["skills"]["11070"]["iconKey"] == "UI_Skill:jia_ye_tui", "icon30098_original_atlas_join")
    check(icon["rect"] == [710, 1202, 48, 48], "icon_original_rectangle")
    check(sha(read(Path("client") / icon["texture"].removeprefix("res://"))) == icon["sourceTextureSha256"], "icon_original_texture_hash")

    bindings = []
    sockets = []
    for model in ("player_unity_1011", "monster_10001", "monster_10025"):
        gltf = json.loads(read(Path("client/assets/characters") / (model + ".gltf")))
        nodes = gltf["nodes"]
        parent = {child: i for i, n in enumerate(nodes) for child in n.get("children", [])}

        def chain(i):
            return (chain(parent[i]) + "/" if i in parent else "") + nodes[i]["name"]

        if model == "player_unity_1011":
            for path in sorted(set(t["Path"] for t in profile["Tracks"])):
                found = [i for i in range(len(nodes)) if chain(i) == model + "/skeleton_m1/" + path]
                check(len(found) == 1, "unique_full_avatar_path:" + path)
                bindings.append({"sourcePath": path, "gltfNode": found[0], "gltfPath": chain(found[0])})
        else:
            index = 55 if model == "monster_10001" else 39
            node = nodes[index]
            check(chain(index) == model + "/" + model + "/$hit/1", "defender_named_hit1:" + model)
            expected = [0, -.065, 0] if model == "monster_10001" else [0, .0394, 0]
            check(node["translation"] == expected and node["scale"] == [1, 1, 1], "defender_hit1_local_transform:" + model)
            sockets.append({"model": model, "node": index, "path": chain(index), "localPosition": node["translation"], "sourceParent": nodes[parent[index]]})
    check(len(bindings) == 41 and len(profile["Tracks"]) == 123, "full_avatar_path_and_track_coverage")
    check(profile["ClipDuration"] == .6 and profile["SerializedClipStopTime"] == 1, "distinct_transform_extent_and_serialized_stop")
    particles = [p for p in profile["Particles"] if p["Capacity"]]
    check([p["Delay"] for p in particles] == [0, .1, .25] and all(p["Lifetime"] == .2 for p in particles), "original_three_emitter_schedule")
    check(len(profile["MeshVertices"]) == 24 and len(profile["MeshIndices"]) == 36, "original_mesh_24_vertices_36_indices")
    placement_path=Path("client/SkillVisual/Presentation/jiaye-rabbit-impact-placement-v1.json")
    placement_raw=read(placement_path)
    placement=json.loads(placement_raw)
    expected=[-particles[0]["Position"][0],-particles[0]["Position"][1],particles[0]["Position"][2]]
    check(placement["Id"]=="new-gs36-rabbit-hit1-anchor-v1" and placement["RootTranslation"]==expected and particles[0]["Position"]==particles[2]["Position"],
          "new36_rabbit_offset_cancels_only_own_first_third_emitters")
    placement_code=read(Path("client/SkillVisual/JiayeImpactPlacement.cs")).decode()
    # 49b7302 intentionally removed runtime digest gates in favor of safe path
    # loading and structural parsing. Retain exact ORIGINAL config verification
    # here and accept only the exact published loader successor, not arbitrary code.
    check(sha(placement_raw) == "047d0fbdcabe80343d97cbd0f5b44606c5ea0a9e8503403a7ba54c31e953fe65", "original36_rabbit_config_exact_source")
    historical_config_gate = 'RabbitConfigSha256="'+sha(placement_raw)+'"' in placement_code
    published_path_loader = len(placement_code.encode()) == 5314 and sha(placement_code.encode()) == "ba68de6e52565540933ec25c6b3ac09d7f7cf8f49994aa8ab3e290c0a8833749"
    check(historical_config_gate or args.gs35_baseline == "current" and published_path_loader, "new36_reviewed_config_loader_version")

    ogg = read(SOURCE / "jyt.ogg")
    check('HitSound="' + sha(ogg) + '"' in constants, "runtime_original_sound_hash_constant")
    check(ogg[:4] == b"OggS", "original_ogg_container")
    position = 0
    granule = 0
    rate = None
    while position < len(ogg):
        check(ogg[position:position + 4] == b"OggS", "ogg_page:" + str(position))
        segments = ogg[position + 26]
        payload_at = position + 27 + segments
        size = sum(ogg[position + 27:payload_at])
        body = ogg[payload_at:payload_at + size]
        if body.startswith(b"\x01vorbis"):
            rate = struct.unpack_from("<I", body, 12)[0]
        page_granule = struct.unpack_from("<Q", ogg, position + 6)[0]
        if page_granule != 2**64 - 1:
            granule = page_granule
        position = payload_at + size
    check(rate == 11000 and granule == 3968, "original_ogg_granule_duration")
    receipt = {
        "success": True,
        "scope": "Static original-source and deterministic extraction proof only. No engine, native raster, audio playback, live server, or original gameplay parity claim.",
        "checks": checks,
        "gs35Presentation": {"requestedBaseline": args.gs35_baseline, "revisions": gs35_revisions,
                             "historicalByteIdentical": all(v == "gs36-release" for v in gs35_revisions.values())},
        "inputs": dict(sorted(inputs.items())),
        "avatarBindings": bindings,
        "defenderSockets": sockets,
        "icon": icon,
        "hitSound": {"source": "Audio/jyt.ogg", "sampleRate": rate, "finalGranule": granule, "seconds": granule / rate},
        "placement": {"policy": "jiaye-raw-source-hit1-v1", "translation": [0, 0, 0], "rootRotation": "HealthComponent resets actual defender $hit/1 and instantiated effect world rotation; source child transforms retained", "originalChildren": [{k: p[k] for k in ("Id", "Position", "Rotation", "Scale", "Delay", "Lifetime")} for p in particles]},
        "rabbitAdaptation": {"policy": placement["Id"], "config": placement_path.as_posix(), "sha256": sha(placement_raw), "translation": expected,
            "boundary": "Separately named NEW rabbit-only port adjustment after blocked raw-render evidence. Original scale, mesh, timing and relative emitters unchanged; no native Unity parity claim."},
        "pending": ["Client compile", "Native imported binding and visual lifecycle acceptance", "Rendered practice and borrowed-rabbit placement", "Actual teacher UI and GS35 render regression", "Real-server GS36 client journey"]
    }
    args.receipt.parent.mkdir(parents=True, exist_ok=True)
    args.receipt.write_text(json.dumps(receipt, ensure_ascii=False, indent=2) + "\n")
    print(json.dumps({"success": True, "checks": len(checks), "inputs": len(inputs), "tracks": 123, "paths": 41, "socketNodes": [55, 39], "nativeExecution": False}))


if __name__ == "__main__":
    main()
