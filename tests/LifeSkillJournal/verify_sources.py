#!/usr/bin/env python3
"""Lightweight exact-input and category assertions; no build or host."""
from pathlib import Path
import hashlib,json,base64
root=Path(__file__).resolve().parents[2]
def blob(b):return hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()
meta=json.loads((root/'docs/original-skill-journal/source-manifest.json').read_text());raw=(root/'docs/original-skill-journal/source/ShengHuoPage.cs').read_bytes()
assert blob(raw)==meta['blob'];assert hashlib.sha256(raw).hexdigest()==meta['sha256'];assert b'\n' not in raw.replace(b'\r\n',b'')
assert '/docs/original-skill-journal/source/ShengHuoPage.cs -text' in (root/'.gitattributes').read_text()
assert b'(m_pageCurValue - 1) * 3' in raw and b'LifeSkillRefreshLean' in raw
source=root/'server-business/ModernLua/data/npc-learning';proof=json.loads((root/'docs/original-skill-journal/gs-category-proof.json').read_text())
for stem in ['learning','gather-skills']:
 b=base64.b64decode((source/(stem+'.source.base64')).read_bytes());assert any(blob(b)==entry['gitBlob'] for entry in proof['files'])
learning=base64.b64decode((source/'learning.source.base64').read_bytes()).decode('gbk')
assert 'nGen' in learning and 'nSkillId' in learning and '学习桑耕技能' in learning
craft=root/'server-business/Online/OrdinaryCrafting/Resources'
def rows(p):
 lines=p.read_bytes().decode('gbk').splitlines();keys=lines[0].split('\t');return [dict(zip(keys,line.split('\t'))) for line in lines[1:]]
for name in ['skills_compose.txt','recipe.txt']:
 b=(craft/name).read_bytes();assert any(blob(b)==entry['gitBlob'] for entry in proof['files'])
family=rows(craft/'skills_compose.txt');recipe=rows(craft/'recipe.txt')
assert family[0]['ID']=='1' and family[0]['Name']=='家传技艺';assert family[2]['ID']=='3' and family[2]['Name']=='短兵器锻造'
assert recipe[0]['ID']=='1' and recipe[0]['Name']=='窝头' and recipe[0]['Belong']=='1'
gather=base64.b64decode((source/'gather-skills.source.base64').read_bytes()).decode('gbk').splitlines()[3].split('\t');assert gather[:2]==['3','收耕']
closure=json.loads((root/'docs/original-skill-journal/resource-closure.json').read_text())
for item in closure['dependencies']:assert hashlib.sha256((root/item['path']).read_bytes()).hexdigest()==item['sha256']
print('PASS original CRLF Git blob/-text, four pinned GS blobs, GS genre/name difference, retained resource closure')
