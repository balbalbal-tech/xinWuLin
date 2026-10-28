from pathlib import Path
import json, hashlib, math, socket, struct, time
TRACE = []
ZERO = '00000000-0000-0000-0000-000000000000'

def latest(save):
    root = save / 'aggregate'
    c = json.loads(sorted(root.glob('commit-*.json'))[-1].read_text())
    return json.loads((root / c['aggregateFile']).read_text())

def semantic(save):
    s = latest(save)
    out = {k: s[k] for k in ['questSnapshot', 'killQuest', 'guideQuest', 'inventory', 'levelProgress']}
    out = json.loads(json.dumps(out))
    out.get('killQuest', {}).pop('combatTransactions', None)
    return out

class Client:

    def __init__(self, port, token, info, overrides=None):
        self.info = info
        self.maps = {m['mapId']: m for m in info['maps']}
        self.s = socket.create_connection(('127.0.0.1', port), 5)
        self.s.settimeout(10)
        self.position = None
        self.health = {}
        self.pages = {}
        self.instance = None
        self.health_complete = False
        self.seq = 0
        self.pollseq = 0
        self.frame = 0
        self.readseq = 100
        self.player = None
        self.events = []
        self.roster = []
        self.portals = []
        self.entry_count = 0
        self.transfer_sequence = 0
        self.player_messages = []
        self.pending_transfer = None
        TRACE.append(self)
        req = dict(version=1, profile='new-configured-world-v1', account='local', characterName='新侠客', catalogSha256=info['catalogIdentity'], accessToken=token, npcSourceSha256=info['npcIdentity'], questPolicySha256=info['policyIdentity'], combatMode='NEW-all31-source-gated-combat-quest1201-1203-v1', combatRegistrySha256=info['registryIdentity'], guideMode='NEW-worlddb-quest1203-explicit-guide2-test-v1', guidePolicyId='NEW-quest1203-guide2-explicit-confirm-v1', manualLevelMode='NEW-all31-manual-level-durable-v1', fieldAiMode=info['fieldAiMode'], fieldAiPolicyIdentity=info['bundleIdentity'], npcStatusMode=info['npcStatusProfile'])
        if info['playerHealthMode']:
            req['playerHealthMode'] = info['playerHealthMode']
            req['playerHealthTransferEnabled'] = True
        req.update(overrides or {})
        self.send(63000, req)
        op, self.join = self.receive()
        assert op == 63001
        if not self.join['accepted']:
            return
        self.set_position(self.join['position'])
        self.instance = self.join['all31CombatInstanceId']
        self.connection = self.join['fieldAiConnectionGeneration']
        assert self.join['fieldAiPolicyIdentity'] == info['bundleIdentity'] and self.join['fieldAiMode'] == info['fieldAiMode'] and (self.join['all31MapSubsetSha256'] == self.member['expectedCombatSubset']) and (self.join.get('playerHealthMode') == info['playerHealthMode'])
        self.finish_entry()
        if self.player is None:
            self.until(lambda op, p: op == 63042)
        assert self.join.get('playerHealthTransferEnabled') is True and self.player['hp'] == 100 and (self.player['lifeSequence'] == 1)

    @property
    def member(self):
        return self.maps[self.position['clientMapId']]

    def set_position(self, p):
        if self.position is None or (p['clientMapId'], p['mapEpoch']) != (self.position['clientMapId'], self.position['mapEpoch']):
            assert p['clientMapId'] in self.maps and p['runtimeMapId'] == 1000000 + p['clientMapId']
            self.health = {}
            self.pages = {}
            self.health_complete = False
            self.instance = None
            self.frame = 0
            self.roster = []
            self.portals = []
        self.position = p

    def send(self, op, p):
        raw = json.dumps(p, ensure_ascii=False, separators=(',', ':')).encode()
        assert len(raw) + 4 <= 65535
        self.s.sendall(struct.pack('<HH', len(raw) + 4, op) + raw)
        self.events.append({'at': time.monotonic(), 'send': op, 'request': p.get('requestId', p.get('requestSequence')), 'move': {k: p[k] for k in ['mapEpoch', 'revision', 'targetX', 'targetZ']} if op == 63002 else None, 'portalKey': p.get('portalKey')})

    def exact(self, n):
        out = b''
        while len(out) < n:
            x = self.s.recv(n - len(out))
            if not x:
                raise EOFError('closed')
            out += x
        return out

    def receive(self):
        n, op = struct.unpack('<HH', self.exact(4))
        assert 4 <= n <= 65535
        self.payload_size = n - 4
        p = json.loads(self.exact(n - 4))
        assert len(self.events) < 12000
        self.events.append({'at': time.monotonic(), 'receive': op, 'code': p.get('code'), 'request': p.get('requestId', p.get('requestSequence')), 'map': p.get('mapId'), 'epoch': p.get('mapEpoch'), 'page': p.get('page'), 'position': p.get('position'), 'playerState': p.get('state') if op == 63042 else None, 'cueRows': p.get('cues') if op == 63040 else None})
        if op == 63003:
            self.set_position(p['position'])
        elif op == 63029:
            self.health_page(p)
        elif op == 63042:
            assert self.info['playerHealthMode'] and p['version'] == 2 and (p['mode'] == self.info['playerHealthMode'])
            state = p['state']
            scope = state['scope']
            old = self.player
            assert scope['mapId'] in self.maps and scope['runtimeMapId'] == 1000000 + scope['mapId'] and (scope['connectionGeneration'] == self.connection) and (state['maxHp'] == 100) and (0 <= state['hp'] <= 100)
            assert state['phase'] == 'Dead' and len(state['deathNonce']) == 32 if state['hp'] == 0 else state['phase'] == 'Alive' and state['deathNonce'] == ''
            if p['code'] == 'Snapshot':
                assert p['requestId'] == 0 and p['accepted'] and (p['reviveProof'] is None) and (p['transferProof'] is None)
                assert scope['mapId'] == self.position['clientMapId'] and scope['mapEpoch'] == self.position['mapEpoch'] and (scope['instanceId'] == self.instance)
                if old is not None:
                    assert all((state[k] == old[k] for k in ['scope', 'hp', 'lifeSequence', 'healthRevision', 'maxHp', 'phase', 'deathNonce'])), 'Snapshot cannot transfer or heal'
            elif p['code'] == 'ContactDamage':
                assert old is not None and scope == old['scope'] and (state['lifeSequence'] == old['lifeSequence']) and (state['healthRevision'] == old['healthRevision'] + 1) and (state['hp'] == old['hp'] - state['cause']['damage']) and (state['cause']['damage'] == min(self.maps[scope['mapId']]['timing']['damage'], old['hp'])) and (p['transferProof'] is None) and (p['reviveProof'] is None)
                cause = state['cause']
                member = self.maps[scope['mapId']]
                assert cause['entityId'] in member['dynamicEntityIds']
                h = self.health[cause['entityId']]
                assert cause['monsterGeneration'] == h['generation'] and cause['targetRevision'] == h['targetRevision'] and (cause['poseRevision'] >= 1)
            elif p['code'] == 'Transferred':
                proof = p['transferProof']
                assert old is not None and self.pending_transfer is not None and (p['requestId'] == 0) and p['accepted'] and (p['reviveProof'] is None)
                prev, target, portal = self.pending_transfer
                assert proof['previousScope'] == old['scope'] and proof['previousWorldRevision'] == prev['revision'] and (proof['portalKey'] == portal) and (proof['sequence'] == self.transfer_sequence + 1)
                assert proof['bundleIdentity'] == self.info['bundleIdentity'] and proof['sourceMemberIdentity'] == self.maps[prev['clientMapId']]['sourcePolicyIdentity'] and (proof['targetMemberIdentity'] == self.maps[target]['sourcePolicyIdentity'])
                assert scope == proof['destinationScope'] and scope['mapId'] == target and (scope['mapEpoch'] == prev['mapEpoch'] + 1) and (scope['instanceId'] == self.instance) and (state['worldRevision'] == proof['destinationWorldRevision'] == prev['revision'] + 1)
                assert self.health_complete and self.entry_context == self.position and all((proof[k] == state[k] == old[k] for k in ['hp', 'maxHp', 'lifeSequence', 'healthRevision'])) and (state['cause'] is None) and (state['phase'] == 'Alive')
                self.transfer_sequence = proof['sequence']
                self.pending_transfer = None
            elif p['code'] == 'Revived':
                proof = p['reviveProof']
                assert old is not None and old['hp'] == 0 and (p['transferProof'] is None) and p['accepted'] and (p['requestId'] == self.revive_request['requestId']) and self.health_complete
                assert proof == dict(previousScope=old['scope'], previousWorldRevision=self.revive_request['worldRevision'], previousLifeSequence=old['lifeSequence'], previousHealthRevision=old['healthRevision'], deathNonce=old['deathNonce'])
                assert scope['mapId'] == old['scope']['mapId'] and scope['instanceId'] == old['scope']['instanceId'] and (scope['mapEpoch'] == old['scope']['mapEpoch'] + 1) and (state['lifeSequence'] == old['lifeSequence'] + 1) and (state['healthRevision'] == 1) and (state['hp'] == 100) and (state['cause'] is None)
                assert scope == dict(connectionGeneration=self.connection, mapId=self.position['clientMapId'], runtimeMapId=self.position['runtimeMapId'], mapEpoch=self.position['mapEpoch'], instanceId=self.instance) and state['worldRevision'] == self.position['revision'] == self.revive_request['worldRevision'] + 1, 'positive revive exact actual admitted entry'
            elif p['code'].startswith('Rejected:'):
                assert old is not None and (not p['accepted']) and (p['transferProof'] is None) and (p['reviveProof'] is None) and all((state[k] == old[k] for k in ['scope', 'hp', 'lifeSequence', 'healthRevision', 'phase', 'deathNonce']))
            else:
                raise AssertionError('unknown player health code ' + p['code'])
            self.player = state
            self.player_messages.append(p)
        return (op, p)

    def health_page(self, p):
        m = self.member
        assert p['version'] == 1 and p['mapId'] == m['mapId'] and (p['runtimeMapId'] == 1000000 + m['mapId']) and (p['mapEpoch'] == self.position['mapEpoch']) and (p['mapSubsetSha256'] == m['expectedCombatSubset']) and (p['registrySha256'] == self.info['registryIdentity'])
        if self.instance is None:
            self.instance = p['combatInstanceId']
        assert p['combatInstanceId'] == self.instance and p['totalRows'] == m['expectedHealthRows'] and (p['pages'] == (p['totalRows'] + 31) // 32) and (0 <= p['page'] < p['pages']) and (len(p['rows']) == min(32, p['totalRows'] - 32 * p['page']))
        key = p['snapshotSha256']
        pages = self.pages.setdefault(key, {})
        assert p['page'] not in pages
        keys = ['version', 'mapId', 'runtimeMapId', 'mapEpoch', 'worldRevision', 'combatInstanceId', 'combatRevision', 'registrySha256', 'mapSubsetSha256', 'checkpoint']
        for old in pages.values():
            assert all((old[k] == p[k] for k in keys + ['pages', 'totalRows']))
        pages[p['page']] = p
        if len(pages) < p['pages']:
            return
        rows = sum((pages[i]['rows'] for i in range(p['pages'])), [])
        assert [r['entityId'] for r in rows] == [r['entityId'] for r in m['fullSourceRows']]
        for r in rows:
            assert 0 <= r['hp'] <= r['maxHp'] == 100 and r['lifeId'] == f"{self.instance}:{r['entityId']}:{r['generation']}"
        whole = {k: p[k] for k in keys}
        whole['rows'] = rows
        assert hashlib.sha256(json.dumps(whole, separators=(',', ':')).encode()).hexdigest() == key
        self.health = {r['entityId']: r for r in rows}
        self.health_complete = True
        self.pages.clear()

    def until(self, predicate, seconds=15):
        end = time.monotonic() + seconds
        while time.monotonic() < end:
            op, p = self.receive()
            if predicate(op, p):
                return (op, p)
        raise AssertionError('packet deadline')

    def finish_entry(self, first=None, queued=None, hold_last=False):
        expected = 0
        pages = None
        queued_ids = []
        for _ in range(80):
            op, p = first if first is not None else self.receive()
            first = None
            if op == 63006:
                assert p['mapEpoch'] == self.position['mapEpoch'] and p['page'] == expected and (1 <= p['pages'] <= 64)
                if pages is None:
                    pages = p['pages']
                assert p['pages'] == pages and p['playableMapIds'] == ([9, 39, 93] if expected == 0 else [])
                self.roster += p['entities']
                self.portals += p['portals']
                if queued and expected == 0:
                    for opq, q in queued:
                        self.send(opq, q)
                        queued_ids.append(q['requestId'])
                if hold_last and expected == pages - 1:
                    import select
                    assert not select.select([self.s], [], [], 0.12)[0], 'no target proof/health before final ACK'
                self.send(63007, dict(mapEpoch=p['mapEpoch'], page=expected))
                expected += 1
            elif op in (63032, 63033):
                assert p['requestId'] not in queued_ids, 'discarded old readonly produced reply'
            elif op == 63003:
                assert expected == pages and self.health_complete
                break
        else:
            raise AssertionError('entry bounded')
        source = {r['entityId']: r for r in self.member['fullSourceRows']}
        found = {r['entity']['entityId']: r['entity'] for r in self.roster if r['entity']['entityId'] in source}
        assert set(found) == set(source)
        for i, r in source.items():
            assert found[i]['x'] == r['x'] and found[i]['z'] == r['z'] and (found[i]['prototypeId'] == r['prototypeId'])
        if True:
            assert all((x['portal']['sourceClientMapId'] == self.position['clientMapId'] and x['portal']['targetClientMapId'] in self.maps and (x['portal']['sourceClientMapId'] != x['portal']['targetClientMapId']) for x in self.portals))
            assert {f"NEW-guide:{self.position['clientMapId']}:{m}" for m in self.maps if m != self.position['clientMapId']}.issubset({x['portal']['key'] for x in self.portals})
        self.entry_count += 1
        self.entry_context = self.position.copy()

    def poll_request(self):
        self.pollseq += 1
        p = self.position
        return dict(version=4, mode=self.info['fieldAiMode'], requestId=self.pollseq, scope=dict(connectionGeneration=self.connection, mapId=p['clientMapId'], runtimeMapId=p['runtimeMapId'], mapEpoch=p['mapEpoch'], instanceId=self.instance, policyIdentity=self.member['sourcePolicyIdentity']), worldRevision=p['revision'], afterCueSequence=0)

    def poll(self):
        req = self.poll_request()
        self.last_poll_sent_at = time.monotonic()
        self.send(63039, req)
        rows = []
        cues = []
        size = 0
        header = None
        n = self.member['expectedHealthRows']
        parts = (n + 31) // 32
        for i in range(parts):
            _, p = self.until(lambda op, p: op == 63040 and p['requestId'] == req['requestId'])
            h = {k: p[k] for k in ['version', 'mode', 'requestId', 'scope', 'worldRevision', 'frameSequence', 'partCount', 'totalActors']}
            if header is None:
                header = h
            assert h == header and p['scope'] == req['scope'] and (p['worldRevision'] == req['worldRevision']) and (p['version'] == 4) and (p['mode'] == req['mode']) and (p['partIndex'] == i) and (p['partCount'] == parts) and (p['totalActors'] == n) and (len(p['poses']) == min(32, n - i * 32))
            assert self.payload_size <= 32768
            size += self.payload_size
            rows += p['poses']
            cues += p['cues']
        assert size <= 262144 and header['frameSequence'] > self.frame
        self.frame = header['frameSequence']
        sources = {r['entityId']: r for r in self.member['fullSourceRows']}
        actors = {a['entityId']: a for a in self.member['presentationActors']}
        assert [r['entityId'] for r in rows] == sorted(sources)
        for row in rows:
            i = row['entityId']
            s = sources[i]
            a = actors[i]
            h = self.health[i]
            assert row['prototypeId'] == s['prototypeId'] and row['sourceModelId'] == s['modelId'] and (row['motionKind'] == a['motionKind']) and (row['presentationKind'] == a['presentationKind']) and (row['generation'] == h['generation']) and (row['targetRevision'] == h['targetRevision'])
            if i in self.member['staticEntityIds']:
                assert row['poseRevision'] == 1 and (not row['moving']) and (row['x'] == s['x']) and (row['z'] == s['z'])
        assert len({q['sequence'] for q in cues}) == len(cues) and len({q['entityId'] for q in cues}) == len(cues)
        for q in cues:
            row = next((r for r in rows if r['entityId'] == q['entityId']))
            assert q['sequence'] > 0 and q['entityId'] in self.member['dynamicEntityIds'] and all((q[k] == row[k] for k in ['generation', 'targetRevision', 'poseRevision', 'presentationKind'])) and (q['displaySpellId'] == 11971) and (q['sourceLevelRecordId'] == 11989) and (q['sourceAnimation'] == 'act') and (0 <= q['serverAgeMilliseconds'] <= 250)
        return dict(poses=rows, cues=cues, partCount=parts, wireBytes=size)

    def move(self, x, z):
        if math.hypot(self.position['x'] - x, self.position['z'] - z) < 0.001:
            return
        old = self.position.copy()
        self.send(63002, dict(mapEpoch=old['mapEpoch'], revision=old['revision'], targetX=x, targetZ=z))
        self.until(lambda op, p: op == 63003 and p['position']['revision'] > old['revision'])
        self.until(lambda op, p: op == 63003 and math.hypot(p['position']['x'] - x, p['position']['z'] - z) < 0.001, 40)

    def close(self):
        self.s.close()

def revive(c):
    death = c.player.copy()
    pos = c.position.copy()
    assert death['hp'] == 0
    c.revive_request = dict(version=2, mode=c.info['playerHealthMode'], requestId=1, scope=death['scope'], worldRevision=pos['revision'], lifeSequence=death['lifeSequence'], healthRevision=death['healthRevision'], deathNonce=death['deathNonce'])
    c.send(63041, c.revive_request)
    c.until(lambda op, p: op == 63003 and p['position']['mapEpoch'] == pos['mapEpoch'] + 1)
    _, first = c.until(lambda op, p: op == 63006)
    c.finish_entry((63006, first), hold_last=True)
    c.until(lambda op, p: op == 63042 and p['code'] == 'Revived')
    assert c.player['hp'] == 100 and c.player['lifeSequence'] == death['lifeSequence'] + 1 and (c.position['x'] == c.member['safeEntryX']) and (c.position['z'] == c.member['safeEntryZ']), 'real explicit current-map revive'
