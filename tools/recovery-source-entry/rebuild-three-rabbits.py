"""Rebuild three pinned original model outputs in a new isolated directory."""
from pathlib import Path
import argparse
import hashlib
import importlib.util
import json
import platform
import shutil
import sys
import time

sys.dont_write_bytecode = True


def load_module(name, path):
    spec = importlib.util.spec_from_file_location(name, path)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def main():
    here = Path(__file__).resolve().parent
    verify = load_module("recovery_verify", here / "verify-inputs.py")
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--converter", type=Path, required=True)
    parser.add_argument("--visual-root", type=Path, required=True, help="Directory containing the two pinned visual JSON files")
    parser.add_argument("--unity-root", type=Path, required=True)
    parser.add_argument("--work-dir", type=Path, required=True)
    args = parser.parse_args()
    pins = verify.load_json(here / "resource-pins.json")
    if pins["schema"] != "verified-recovery-resource-pins-v1":
        raise ValueError("Unsupported pin schema")
    x = pins["xinWuLin"]
    source_rows = pins["originalUnity"]["inputs"]
    visual_rows = [{**r, "path": r["path"].removeprefix("config/")} for r in x["visualInputs"]]
    verify.validate_rows([x["converter"]])
    verify.verify_file(args.converter, x["converter"])
    verify.verify_rows(args.visual_root, visual_rows)
    verify.verify_rows(args.unity_root, source_rows)
    work = verify.new_output(args.work_dir, [here, args.converter.parent, args.visual_root, args.unity_root])
    # Copy only the pinned closure, not arbitrary siblings with conflicting GUIDs.
    work.mkdir(parents=True)
    source = work / "source"
    source.mkdir()
    for row in source_rows:
        target = verify.under(source, row["path"])
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(verify.under(args.unity_root, row["path"]), target)
    verify.verify_rows(source, source_rows)
    generated = work / "generated"
    generated.mkdir()
    converter_copy = work / "convert_characters.py"
    shutil.copyfile(args.converter, converter_copy)
    verify.verify_file(converter_copy, x["converter"])
    converter = load_module("pinned_original_converter", converter_copy)
    import numpy
    import yaml
    started = time.monotonic()
    guids = converter.guid_index(source)
    evidence = verify.load_json(args.visual_root / "source-monster-visual-evidence-v1.json")
    names = pins["rabbitOutputNames"]
    descriptors = [d for d in evidence["clientDescriptors"] if d["resourceName"] in names]
    if len(names) != 3 or len(descriptors) != 3 or {d["resourceName"] for d in descriptors} != set(names):
        raise ValueError("Unexpected three-model descriptor set")
    targets = {r["path"]: r for r in verify.validate_rows(x["modelInputs"])}
    results = []
    for descriptor in descriptors:
        name = descriptor["resourceName"]
        prefab = verify.under(source, next(r["path"] for r in descriptor["originalResources"] if r["role"] == "prefab"))
        export = converter.Export(source, generated, name, guids)
        _, mapping = export.add_skeleton(prefab)
        export.add_prefab_meshes(prefab, mapping)
        clips = converter.clip_for_monster(source, guids, prefab)
        for alias, clip in clips.items():
            export.add_animation(clip, alias)
        info = export.finish()
        if info["warnings"]:
            raise ValueError("Converter reported warnings; do not relax the expected output")
        outputs = []
        for suffix in (".gltf", ".bin"):
            row = targets["client/assets/characters/" + name + suffix]
            verify.verify_file(generated / (name + suffix), row)
            outputs.append(row)
        texture = descriptor["texturePath"].removeprefix("res://assets/characters/")
        row = targets["client/assets/characters/" + texture]
        verify.verify_file(verify.under(generated, texture), row)
        if info["buffer_bytes"] != descriptor["bufferByteLength"]:
            raise ValueError("Buffer length does not match the original visual contract")
        results.append({"model": name, "outputs": outputs, "texture": row, "clipOrder": list(clips)})
    # All original inputs and their isolated copies must still match exact pins.
    verify.verify_rows(args.unity_root, source_rows)
    verify.verify_rows(source, source_rows)
    verify.verify_rows(args.visual_root, visual_rows)
    verify.verify_file(args.converter, x["converter"])
    verify.verify_file(converter_copy, x["converter"])
    result = {"status": "PASS_EXACT_ORIGINAL_CONVERSION", "originalInputs": len(source_rows), "models": results,
              "sourceRevision": pins["originalUnity"]["commit"], "converter": x["converter"],
              "environment": {"python": platform.python_version(), "numpy": numpy.__version__, "PyYAML": yaml.__version__},
              "wallSeconds": time.monotonic() - started, "inputsUnchanged": True,
              "shaderBytesRepaired": False, "runtimeOrGuiAcceptance": False}
    (work / "RESULT.json").write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"status": result["status"], "originalInputs": len(source_rows), "exactOutputs": 6,
                      "inputsUnchanged": True, "runtimeOrGuiAcceptance": False}))


if __name__ == "__main__":
    main()
