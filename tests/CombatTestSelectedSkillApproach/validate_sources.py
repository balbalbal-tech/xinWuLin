"""Read-only source/record validation. Never invokes a compiler or loads an assembly."""
import argparse, hashlib, json, pathlib, re
HERE = pathlib.Path(__file__).resolve().parent

def digest(data):
    return hashlib.sha256(data).hexdigest()

def method(text, signature):
    start = text.index("    " + signature)
    end = text.index("{", start) + 1
    depth = 1
    while depth:
        if text[end] == "{": depth += 1
        elif text[end] == "}": depth -= 1
        end += 1
    return text[start:end]

def check_file(path, row):
    data = path.read_bytes()
    assert len(data) == row["bytes"] and digest(data) == row["sha256"], str(path)

def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--repo", type=pathlib.Path, help="Explicit source root. Omitting it checks only recorded fixture/log identities.")
    ap.add_argument("--shared", type=pathlib.Path, help="Optional real Shared assembly directory; exact recorded library identities are required.")
    args = ap.parse_args()
    b = json.loads((HERE / "SOURCE-BINDINGS.json").read_text())
    r = json.loads((HERE / "RECORDED.json").read_text())
    for row in b["fixture_files"] + r["logs"]: check_file(HERE / row["path"], row)
    expected = "".join("PASS " + g + "\n" for g in r["groups"]) + "RESULT groups=6\n"
    assert (HERE / "checks.stdout.log").read_text() == expected
    assert not (HERE / "checks.stderr.log").read_bytes()
    diagnostics = (HERE / "compile.stdout.log").read_text() + (HERE / "compile.stderr.log").read_text()
    assert {k: len(re.findall(r": " + k + r" [A-Z]+[0-9]+:", diagnostics)) for k in ["warning", "error", "info"]} == r["diagnostic_counts"]
    assert r["group_count"] == 6 and all(s["exit_code"] == 0 and s["group_closed"] and s["leader_reaped"] for s in r["stages"])
    api = r["joint_Client_API"]
    assert api["status"] == "API_COMPILE_ACCEPTED" and api["exact_combat_inputs"] == b["production"]
    assert api["stage_exit_code"] == 0 and api["group_closed"] and api["inputs_unchanged"] and api["outputs_not_executed"]
    assert api["diagnostics"] == {"warning": 0, "error": 0, "info": 12}
    if args.repo:
        root = args.repo.resolve()
        for row in b["production"] + [b["real_linked_reference"]]: check_file(root / row["path"], row)
        types = []
        for row, name in zip(b["type_declaration_sources"], ["CombatTestAttackChoice", "CombatTestTargetRef"]):
            # Match by actual source file rather than depending on JSON row order.
            name = "CombatTestTargetRef" if row["path"].endswith("CombatTestMonsterProjection.cs") else "CombatTestAttackChoice"
            text = (root / row["path"]).read_text()
            types.append((name, re.search(r"internal sealed record " + name + r"[^;]+;", text).group()))
        types = dict(types)
        methods = [method((root / path).read_text(), sig) for path, sigs in b["extracted_methods"].items() for sig in sigs]
        assembled = "using Godot;\nusing Jianxia2.Shared;\nnamespace Jianxia2.Client.Business;\n" + types["CombatTestTargetRef"] + "\n" + types["CombatTestAttackChoice"] + "\npublic partial class BusinessMain\n{\n" + "\n".join(methods) + "\n}\n"
        assert assembled == (HERE / "RealMethods.cs").read_text(), "real method/type drift"
        slice_info = b["feedback_slice"]
        ui = (root / slice_info["path"]).read_text()
        start = ui.index(slice_info["start"]); end = ui.index(slice_info["end"], start)
        feedback = "using Godot;\nnamespace Jianxia2.Client.Business;\npublic partial class BusinessMain\n{\n    internal sealed partial class Ui\n    {\n" + ui[start:end] + "    }\n}\n"
        assert feedback == (HERE / "FeedbackMethods.cs").read_text(), "real feedback method drift"

    if args.shared:
        for row in r["compile_inputs"]["shared_libraries"]: check_file(args.shared / row["path"], row)
    print(json.dumps({"recorded": "PASS", "real_source_binding": bool(args.repo), "real_shared_binding": bool(args.shared), "compiler_invoked": False}))

if __name__ == "__main__": main()
