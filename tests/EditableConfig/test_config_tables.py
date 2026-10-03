"""Current-checkout tests: no private source tree, extraction cache or old logs."""
import csv
import io
import json
from pathlib import Path
import shutil
import sys
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
sys.path.insert(0, str(ROOT / "tools"))
import compile_config_tables as config


class EditableConfigTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory(prefix="jianxia-config-tests-")
        self.root = Path(self.temp.name)
        self.tables = self.root / "config"
        shutil.copytree(ROOT / "server/config", self.tables)
        self.baseline = ROOT / "server/data"

    def tearDown(self):
        self.temp.cleanup()

    def read(self, name):
        with (self.tables / (name + ".csv")).open(encoding="utf-8", newline="") as f:
            reader = csv.DictReader(f)
            return reader.fieldnames, list(reader)

    def write(self, name, header, rows):
        with (self.tables / (name + ".csv")).open("w", encoding="utf-8", newline="") as f:
            writer = csv.DictWriter(f, fieldnames=header, lineterminator="\n")
            writer.writeheader()
            writer.writerows(rows)

    def edit(self, name, identity, changes, *, mark=True):
        header, rows = self.read(name)
        row = next(r for r in rows if r[header[0]] == str(identity))
        row.update(changes)
        if mark:
            row.update(origin="NEW", reason="Current-checkout synthetic validation edit")
        self.write(name, header, rows)

    def compile(self):
        return config.compile_tables(self.baseline, self.tables)

    def rejects(self, text):
        with self.assertRaisesRegex(config.ConfigError, text):
            self.compile()

    def test_baseline_roundtrip_is_byte_exact_for_every_runtime_file(self):
        output, report = self.compile()
        self.assertEqual("Unity-unmodified", report["valueAuthority"])
        self.assertEqual([], report["changes"])
        self.assertEqual({"npcs": 61, "spawns": 278, "quests": 3, "items": 23,
                          "skills": 473, "skill_levels_reference": 482}, report["counts"])
        for filename in config.FILES:
            self.assertEqual((self.baseline / filename).read_bytes(), output[filename], filename)

    def test_initialize_reproduces_all_checked_in_csv_and_lock_bytes(self):
        target = self.root / "fresh"
        config.initialize(self.baseline, target)
        for file in target.iterdir():
            self.assertEqual(file.read_bytes(), (self.tables / file.name).read_bytes(), file.name)

    def test_repeat_compile_is_byte_deterministic(self):
        self.edit("items", 1001, {"name": "验证戒刀"})
        self.assertEqual(self.compile(), self.compile())

    def test_csv_row_order_bom_and_line_endings_do_not_change_build(self):
        self.edit("npcs", 1001, {"name": "验证方丈"})
        before = self.compile()
        for file in self.tables.glob("*.csv"):
            header, rows = self.read(file.stem)
            self.write(file.stem, header, list(reversed(rows)))
            raw = file.read_text(encoding="utf-8")
            file.write_bytes(("\ufeff" + raw.replace("\n", "\r\n")).encode("utf-8"))
        self.assertEqual(before, self.compile())

    def test_npc_edit_updates_all_shared_prototypes_and_text_aliases(self):
        _, docs, _ = config.source_snapshot(self.baseline)
        counts = {}
        for row in docs["unity_npcs.json"]["npcs"]:
            i = row["prototype"]["charTypeId"]
            counts[i] = counts.get(i, 0) + 1
        identity = next(i for i, n in counts.items() if n > 1)
        self.edit("npcs", identity, {"name": "共同原型测试", "interactiveBestDist": "2.5"})
        output, report = self.compile()
        rows = json.loads(output["unity_npcs.json"])["npcs"]
        changed = [r for r in rows if r["prototype"]["charTypeId"] == identity]
        self.assertEqual(counts[identity], len(changed))
        for row in changed:
            self.assertEqual("共同原型测试", row["name"])
            self.assertEqual(row["name"], row["nameText"]["stringCN"])
            self.assertEqual(2.5, row["prototype"]["interactiveBestDist"])
        self.assertEqual(2, len(report["changes"]))

    def test_spawn_edits_use_original_ids_without_coordinate_projection(self):
        self.edit("spawns", 13154, {"x": "-23.25", "o": "91.5"})
        output, _ = self.compile()
        row = next(r for r in json.loads(output["unity_npcs.json"])["npcs"] if r["spawn"]["spawnId"] == 13154)
        self.assertEqual(-23.25, row["spawn"]["x"])
        self.assertEqual(91.5, row["spawn"]["o"])
        self.assertEqual(1001, row["spawn"]["entry"])

    def test_monster_spawn_edit_preserves_unresolved_ai_and_source_timing(self):
        self.edit("spawns", 13155, {"o": "81"})
        output, _ = self.compile()
        original = json.loads((self.baseline / "unity_monsters.json").read_bytes())["monsters"][0]
        effective = json.loads(output["unity_monsters.json"])["monsters"][0]
        self.assertEqual(original["prototype"], effective["prototype"])
        self.assertEqual(81, effective["spawns"][0]["o"])

    def test_quest_reward_and_name_edit_preserves_blocked_condition8(self):
        self.edit("quests", 1201, {"name": "测试任务", "rewardExp": "71"})
        output, _ = self.compile()
        rows = json.loads(output["unity_quests.json"])["quests"]
        self.assertEqual("测试任务", rows[0]["texts"]["QUEST_NAME"]["stringCN"])
        self.assertEqual(71, rows[0]["native"]["questRewardCheques"][0]["chequeValue"])
        original = json.loads((self.baseline / "unity_quests.json").read_bytes())["quests"]
        self.assertEqual(original[2], rows[2])

    def test_item_edit_affects_native_metadata_and_display_alias(self):
        self.edit("items", 1001, {"name": "测试戒刀", "itemReqLevel": "2", "itemStack": "2"})
        output, _ = self.compile()
        row = json.loads(output["unity_items.json"])["items"][0]
        self.assertEqual("测试戒刀", row["nameText"]["stringCN"])
        self.assertEqual(2, row["native"]["itemReqLevel"])
        self.assertEqual(2, row["native"]["itemStack"])

    def test_skill_display_edit_preserves_every_unresolved_numeric_field(self):
        self.edit("skills", 1027, {"name": "测试轻功", "description": "测试,逗号\n换行"})
        output, _ = self.compile()
        before = json.loads((self.baseline / "unity_skills.json").read_bytes())["skills"][0]
        after = json.loads(output["unity_skills.json"])["skills"][0]
        for field in ("native", "levels", "casts", "effects", "study", "studyCosts"):
            self.assertEqual(before[field], after[field], field)
        self.assertEqual("测试,逗号\n换行", after["descriptionText"]["stringCN"])

    def test_changed_output_has_honest_per_file_and_field_provenance(self):
        self.edit("quests", 1201, {"rewardExp": "77"})
        output, report = self.compile()
        self.assertEqual("NEW-over-Unity", report["valueAuthority"])
        change = report["changes"][0]
        self.assertEqual((70, 77, "NEW"), (change["original"], change["effective"], change["origin"]))
        for name in config.FILES:
            p = json.loads(output[name])["configurationProvenance"]
            self.assertEqual("NEW-over-Unity", p["valueAuthority"])
            self.assertEqual(config.digest((self.baseline / name).read_bytes()), p["baselineSha256"])
            self.assertEqual(config.digest(output[name]), report["outputs"][name])
        self.assertIn("no GS-to-Unity", report["baseline"]["authorities"]["GS"])

    def test_edit_without_new_marker_is_rejected(self):
        self.edit("items", 1001, {"name": "Changed"}, mark=False)
        self.rejects("require origin=NEW")

    def test_false_gs_provenance_is_rejected(self):
        self.edit("items", 1001, {"name": "Changed", "origin": "GS"}, mark=False)
        self.rejects("GS mappings")

    def test_new_marker_requires_meaningful_reason(self):
        self.edit("items", 1001, {"name": "Changed"})
        self.edit("items", 1001, {"reason": " "}, mark=False)
        self.rejects("a reason")

    def test_unchanged_new_row_is_rejected(self):
        self.edit("items", 1001, {})
        self.rejects("unchanged row")

    def test_duplicate_id_is_rejected(self):
        header, rows = self.read("items")
        self.write("items", header, rows + [rows[0]])
        self.rejects("duplicate ID")

    def test_missing_id_is_rejected(self):
        header, rows = self.read("items")
        self.write("items", header, rows[1:])
        self.rejects("missing original IDs")

    def test_new_id_is_rejected(self):
        self.edit("items", 1001, {"itemTypeID": "4294967295"})
        self.rejects("unknown original ID")

    def test_header_mismatch_is_rejected(self):
        file = self.tables / "items.csv"
        file.write_text(file.read_text().replace("itemStack", "itemSellPrice", 1))
        self.rejects("header must be exactly")

    def test_extra_or_missing_cell_is_rejected(self):
        file = self.tables / "items.csv"
        file.write_text(file.read_text().replace("1001,戒刀,1,1,Unity,", "1001,戒刀,1,1,Unity,,extra"))
        self.rejects("extra CSV cell")

    def test_nonfinite_and_out_of_range_floats_are_rejected(self):
        for value in ("NaN", "Infinity", "-Infinity", "1e999", "1000001", "-1000001"):
            with self.subTest(value=value):
                self.edit("spawns", 13154, {"x": value})
                with self.assertRaises(config.ConfigError):
                    self.compile()

    def test_numeric_type_confusion_and_noncanonical_ids_are_rejected(self):
        for value in ("-1", "1.0", "01", "true", " 1", "2147483648"):
            with self.subTest(value=value):
                self.edit("quests", 1201, {"rewardExp": value})
                with self.assertRaises(config.ConfigError):
                    self.compile()

    def test_scene_bounds_are_enforced(self):
        self.edit("spawns", 13154, {"x": "1000"})
        self.rejects("scene bounds")

    def test_invalid_npc_foreign_key_is_rejected(self):
        for value in ("999999", "13155"):
            with self.subTest(value=value):
                self.edit("quests", 1201, {"questVerifier": value})
                self.rejects("unresolved NPC spawn")

    def test_inverted_quest_level_bounds_are_rejected(self):
        self.edit("quests", 1201, {"questReqMinLv": "3", "questReqMaxLv": "2"})
        self.rejects("maximum level below minimum")

    def test_unsupported_condition_semantics_cannot_be_modified(self):
        for field, value in (("conditionType", "1"), ("conditionTargetId", "1087"), ("conditionNum", "2")):
            with self.subTest(field=field):
                self.edit("quests", 1203, {field: value})
                self.rejects("unsupported semantics")
                shutil.copyfile(ROOT / "server/config/quests.csv", self.tables / "quests.csv")

    def test_original_spawn_map_entry_y_are_immutable(self):
        for field, value in (("map_id", "25"), ("entry", "1116"), ("y", "1")):
            with self.subTest(field=field):
                self.edit("spawns", 13154, {field: value})
                self.rejects("immutable")
                shutil.copyfile(ROOT / "server/config/spawns.csv", self.tables / "spawns.csv")

    def test_skill_numeric_and_reference_fields_are_read_only(self):
        for field, value in (("spellCDTime", "999"), ("spellID", "11017")):
            with self.subTest(field=field):
                self.edit("skill_levels_reference", 1027, {field: value})
                self.rejects("immutable")
                shutil.copyfile(ROOT / "server/config/skill_levels_reference.csv", self.tables / "skill_levels_reference.csv")

    def test_zero_original_item_stacks_are_preserved_but_not_newly_invented(self):
        output, _ = self.compile()
        rows = json.loads(output["unity_items.json"])["items"]
        self.assertEqual([34901, 34925], [r["native"]["itemTypeID"] for r in rows if r["native"]["itemStack"] == 0])
        self.edit("items", 1001, {"itemStack": "0"})
        self.rejects("smaller than original role")

    def test_changed_source_hash_fails_without_touching_edits(self):
        self.edit("items", 1001, {"name": "Keep my edit"})
        before = (self.tables / "items.csv").read_bytes()
        self.baseline = self.root / "baseline"
        self.baseline.mkdir()
        for name in config.FILES:
            shutil.copyfile(ROOT / "server/data" / name, self.baseline / name)
        file = self.baseline / "unity_items.json"
        file.write_bytes(file.read_bytes() + b"\n")
        self.rejects("source hash/provenance changed")
        self.assertEqual(before, (self.tables / "items.csv").read_bytes())

    def test_reinitialization_never_overwrites_existing_tables(self):
        self.edit("items", 1001, {"name": "Keep my edit"})
        before = {p.name: p.read_bytes() for p in self.tables.iterdir()}
        with self.assertRaisesRegex(config.ConfigError, "destination exists"):
            config.initialize(self.baseline, self.tables)
        self.assertEqual(before, {p.name: p.read_bytes() for p in self.tables.iterdir()})

    def test_protected_inputs_and_existing_outputs_cannot_be_overwritten(self):
        output, _ = self.compile()
        for path in (self.baseline, self.baseline / "generated", self.tables, self.tables.parent):
            with self.subTest(path=path), self.assertRaisesRegex(config.ConfigError, "overlaps protected"):
                config.publish_new_directory(path, output, [self.baseline, self.tables])
        target = self.root / "build"
        config.publish_new_directory(target, output, [self.baseline, self.tables])
        with self.assertRaisesRegex(config.ConfigError, "destination exists"):
            config.publish_new_directory(target, output, [self.baseline, self.tables])

    def test_invalid_compile_publishes_no_partial_directory(self):
        self.edit("quests", 1201, {"questVerifier": "999999"})
        target = self.root / "must-not-exist"
        from contextlib import redirect_stdout
        with redirect_stdout(io.StringIO()):
            status = config.main(["compile", "--baseline", str(self.baseline), "--config", str(self.tables), "--output", str(target)])
        self.assertEqual(2, status)
        self.assertFalse(target.exists())

    def test_compiled_new_data_cannot_be_used_as_original_baseline(self):
        self.edit("items", 1001, {"name": "Changed"})
        output, _ = self.compile()
        target = self.root / "build"
        config.publish_new_directory(target, output, [self.baseline, self.tables])
        with self.assertRaisesRegex(config.ConfigError, "compiled directory"):
            config.initialize(target, self.root / "bad-config")

    def test_json_duplicate_keys_and_nonfinite_numbers_fail_closed(self):
        for raw in (b'{"a":1,"a":2}', b'{"a":NaN}', b'{"a":Infinity}'):
            with self.subTest(raw=raw), self.assertRaises(config.ConfigError):
                config.read_json(raw)


if __name__ == "__main__":
    unittest.main()
