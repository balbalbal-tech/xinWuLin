#!/usr/bin/env python3
"""Static identity check; actual playback is checked by LuohanHitAudioAcceptance."""
import hashlib
import json
import struct
from pathlib import Path

root = Path(__file__).resolve().parents[1]
checks = []
def check(value, name):
    if not value:
        raise AssertionError(name)
    checks.append(name)

original_root = root / 'client/SkillVisual/Source'
originals = json.loads((original_root / 'provenance.json').read_text())
for entry in originals['original']:
    raw = (original_root / entry['packagedPath']).read_bytes()
    check(len(raw) == entry['bytes'] and hashlib.sha256(raw).hexdigest() == entry['sha256'], 'unchanged_original_asset:' + entry['path'])
asset = root / 'client/SkillVisual/Source/lhq.ogg'
data = asset.read_bytes()
check(len(data) == 6582, 'original_audio_byte_length')
check(hashlib.sha256(data).hexdigest() == 'd86dd01345623ba9a663ffc0d881574d04b0c683c7f9ee355311e39a02b1524a', 'original_audio_sha256')
check(hashlib.sha1(b'blob ' + str(len(data)).encode() + b'\0' + data).hexdigest() == '181ddb5a34eadd25daea008e07883bc1beebba70', 'pinned_original_git_blob')
position = 0
pages = []
while position < len(data):
    check(data[position:position + 4] == b'OggS' and data[position + 4] == 0, 'ogg_page_header_' + str(len(pages)))
    count = data[position + 26]
    end = position + 27 + count + sum(data[position + 27:position + 27 + count])
    check(end <= len(data), 'ogg_page_body_' + str(len(pages)))
    pages.append((position, end, int.from_bytes(data[position + 6:position + 14], 'little')))
    position = end
check(len(pages) == 3 and position == len(data), 'whole_three_page_ogg')
check(data[28:35] == b'\x01vorbis' and data[39] == 2 and struct.unpack_from('<I', data, 40)[0] == 11000 and pages[-1][2] == 3968, 'original_stereo_rate_granule')
row = json.loads((root / 'client/SkillVisual/Source/unity11069-cast-evidence.json').read_text())
check(row['spellId'] == 11069 and row['casts'][0]['spellSoundCatalog'] == 'lhq' and row['casts'][0]['soundGo'] is None, 'retained_original11069_hit_catalog_no_cast_sound')
manifest = json.loads((root / 'client/SkillVisual/OriginalCode/manifest.json').read_text())
health = next(x for x in manifest if x['path'] == 'HealthComponent.cs')
health_bytes = (root / 'client/SkillVisual/OriginalCode/HealthComponent.cs.txt').read_bytes()
check(hashlib.sha256(health_bytes).hexdigest() == health['sha256'], 'original_health_code_hash')
text = health_bytes.decode()
check('if (combatLog.m_damage != 0L)' in text and 'PlaySound(SoundType.hit, combatLog.m_spellId, proto.modelId);' in text, 'original_nonzero_per_combatlog_sound_seam')
check('text = entry.spellSoundCatalog;' in text and 'AudioController.Play(text);' in text, 'original_catalog_dispatch')
print(json.dumps({'passed': True, 'count': len(checks), 'checks': checks, 'scope': 'static original source/audio integrity only; no playback or native execution'}, indent=2))
