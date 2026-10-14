#!/usr/bin/env python3
"""Offline manifest/raw-range integrity only. Does not execute/load/emulate original ELF."""
import hashlib,json,pathlib
root=pathlib.Path(__file__).resolve().parent
pins=json.loads((root/'SOURCE_PINS.json').read_text())
for row in pins['files']:
 p=root/row['path']; assert hashlib.sha256(p.read_bytes()).hexdigest()==row['sha256'],p
count=0
for sub in ['maintenance','effects']:
 ev=json.loads((root/sub/'EVIDENCE.json').read_text()); assert ev['elfSha256']==pins['elfSha256']
 for row in ev['ranges']:
  raw=bytes.fromhex(row['rawHex']); assert len(raw)==row['size']; assert hashlib.sha256(raw).hexdigest()==row['sha256']; count+=1
print(f'PASS: {len(pins["files"])} pinned source files and {count} complete raw ranges; no behavioral or original execution claim.')
