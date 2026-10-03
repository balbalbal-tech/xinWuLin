#!/usr/bin/env python3
"""Offline evidence checks only. Never load/execute GS, Lua, or archive binaries."""
import argparse
import base64
import hashlib
import json
from pathlib import Path
import struct

ROOT = Path(__file__).resolve().parent
PIN = "5988037fa7f800370581c30c23d3b12a37655a9c"


def sha(data):
    return hashlib.sha256(data).hexdigest()


def blob(data):
    return hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()


def decode_random_sample(data):
    """Bounded literal layout of LoadRandomNpc; no inferred coordinate transform."""
    if len(data) < 12:
        raise ValueError("truncated header")
    count, unknown1, unknown2 = struct.unpack_from("<3I", data)
    if count > 10000:
        raise ValueError("unbounded count")
    offset, rows = 12, []
    for _ in range(count):
        if offset + 72 > len(data):
            raise ValueError("truncated fixed record")
        fixed = data[offset:offset + 72]
        point_count, script_length = struct.unpack_from("<HH", fixed, 68)
        if script_length > 127:
            raise ValueError("script exceeds original bound")
        offset += 72
        if offset + script_length + point_count * 8 > len(data):
            raise ValueError("truncated variable record")
        script_payload = data[offset:offset + script_length]
        script = script_payload.split(b"\0")[0].decode("gbk")
        offset += script_length
        points = [struct.unpack_from("<ii", data, offset + i * 8) for i in range(point_count)]
        offset += point_count * 8
        rows.append({"template": fixed[:32].split(b"\0")[0].decode("gbk"),
                     "name": fixed[32:64].split(b"\0")[0].decode("gbk"),
                     "unknown64_67": fixed[64:68].hex(), "script": script,
                     "script_payload_hex": script_payload.hex(), "points": points})
    if offset != len(data):
        raise ValueError("trailing bytes")
    return rows


def elf_reader(data):
    if data[:6] != b"\x7fELF\x02\x01":
        raise ValueError("expected little-endian ELF64")
    phoff = struct.unpack_from("<Q", data, 32)[0]
    size, count = struct.unpack_from("<HH", data, 54)
    segments = []
    for i in range(count):
        kind, flags, off, va, paddr, filesz, memsz, align = struct.unpack_from("<II6Q", data, phoff + i * size)
        if kind == 1:
            segments.append((va, off, filesz))
    def read(address, length):
        for va, off, size in segments:
            if va <= address and address + length <= va + size:
                return data[off + address - va:off + address - va + length]
        raise ValueError("unmapped witness")
    return read


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", type=Path)
    parser.add_argument("--source-dir", type=Path)
    args = parser.parse_args()
    evidence = ROOT / "evidence"
    sources = json.loads((evidence / "source-provenance.json").read_text())["files"]
    excerpts = json.loads((evidence / "source-excerpts.json").read_text())
    count = 0
    def check(value, label):
        nonlocal count
        if not value:
            raise AssertionError(label)
        count += 1
    by_path = {s["path"]: s for s in sources}
    check(len(by_path) == len(sources) == 38, "38 unique source files")
    for s in sources:
        check(s["commit"] == PIN and s["original_git_blob_verified"], "pinned source " + s["path"])
        if args.source_dir:
            raw = (args.source_dir / s["path"]).read_bytes()
            check(len(raw) == s["original_bytes"] and sha(raw) == s["original_sha256"] and blob(raw) == s["git_blob_sha1"], "exact original source bytes " + s["path"])
    for e in excerpts:
        check(e["path"] in by_path and sha(e["text"].encode()) == e["utf8_excerpt_sha256"], "excerpt integrity")
        check(len(e["text"].splitlines()) == e["end_line"] - e["start_line"] + 1, "excerpt line range")
        if args.source_dir:
            s = by_path[e["path"]]
            lines = (args.source_dir / e["path"]).read_bytes().decode(s["reversible_connector_encoding"]).splitlines()
            check("\n".join(lines[e["start_line"]-1:e["end_line"]])+"\n" == e["text"], "excerpt matches source")
    def text(path):
        return "\n".join(e["text"] for e in excerpts if e["path"] == path)
    check('do return end' in text('script/江南区/泉州/npc/野叟.lua').split('function main()')[1].split('local nLevel')[0], "elder main early return")
    collection = text('script/task/collection/task_head.lua').split('function createCollectTalk(strName)')[1]
    check(collection.index('do return end') < collection.index('local aryColl_ID'), "collection dialogue early return")
    startup = text('script/global/autoexec.lua')
    check('Addsh();' in startup and 'CreateNpc("挑担的", "行脚商人", 100, 1462, 2922)' in startup, "merchant actual startup constructor")
    check('Addtj();' in startup and 'CreateNpc("官府衙役", "捕头", 100, 1518, 2988)' in startup, "constable actual startup constructor")
    check('Sale(33)' in text('script/江南区/泉州/npc/武器店老板.lua'), "weapon shop main is sale")
    check('400\t0\t1800' in text('settings/trigger/time.txt'), "original timer400 definition")
    check('1600\t0\t204' in text('settings/trigger/rect.txt'), "map204 trigger1600")
    killer = text('script/task/killer/killer_fight.lua')
    check('nState == 1 and nKillerIndex == NpcIndex' in killer and 'SetTask(TASK_KILLER_STATE_ID,2)' in killer, "owned target death guard")
    sample = json.loads((evidence / "lofu-spawn-sample.json").read_text())
    raw = base64.b64decode(sample['content'])
    check(len(raw) == 247 and blob(raw) == sample['git_blob_sha1'], "exact247B spawn sample")
    rows = decode_random_sample(raw)
    check(len(rows) == 1 and rows[0]['template'] == '山熊' and rows[0]['name'] == '山熊', "original GBK names")
    check(len(rows[0]['points']) == 16 and rows[0]['script'] == '\\script\\江南区\\罗浮山\\npc\\山熊.lua', "original script and16 point pairs")
    check(rows[0]['points'][0] == (46848, 92672) and len(bytes.fromhex(rows[0]['script_payload_hex'])) == 35, "unscaled original coordinate pair and script payload")
    for bad in [raw[:11], raw[:-1], raw + b'\0', raw[:82] + b'\xff\xff' + raw[84:]]:
        try:
            decode_random_sample(bad)
        except ValueError:
            check(True, "malformed sample rejected")
        else:
            raise AssertionError("malformed sample accepted")
    if args.elf:
        spec = json.loads((evidence / 'elf-witness.json').read_text())
        raw = args.elf.read_bytes()
        check(len(raw) == spec['elf_bytes'] and sha(raw) == spec['elf_sha256'], "exact original derived ELF hash")
        read = elf_reader(raw)
        for w in spec['witnesses']:
            site = int(w['site'], 16)
            expected = w['text'].encode() + b'\0' if w['kind'] == 'cstring' else bytes.fromhex(w['hex'])
            check(read(site, len(expected)) == expected, "ELF bytes at " + w['site'])
            if w['kind'] == 'call_rel32':
                check(expected[0] == 0xe8 and site + 5 + struct.unpack('<i', expected[1:])[0] == int(w['target'],16), "direct call target")
    print(f"PASS {count} static evidence checks; no GS/Lua execution")
    print(f"Original source bytes: {'verified' if args.source_dir else 'not requested'}; ELF bytes: {'verified' if args.elf else 'not requested'}")


if __name__ == '__main__':
    main()
