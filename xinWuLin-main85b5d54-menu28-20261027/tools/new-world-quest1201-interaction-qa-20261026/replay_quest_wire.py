#!/usr/bin/env python3
"""Portable independent replay of redacted quest frames; does not prove rendering/navigation.
Run separately from the compiled original-navigation auditor. Never reads private save files.
"""
import argparse, hashlib, json, re
from pathlib import Path
POLICY = '84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7'
MODE = 'NEW-worlddb-quest1201-execution-v1'
TEXT = '[00fc00]PlayerName[-]：师傅，我已准备妥当了。'
SECRET = {'accesstoken','menutoken','interactiontoken','readtoken','opaquetoken','completionnonce','deliveryid'}
def alias(obj, field):
    assert obj.get(field) == '[REDACTED]', 'unredacted_' + field
    a = obj.get(field + 'Alias', '')
    assert re.fullmatch(r'token:[a-f0-9]{64}', a), 'invalid_alias_' + field
    return a

def scan(value):
    if isinstance(value, list):
        for child in value: scan(child)
    elif isinstance(value, dict):
        for key, child in value.items():
            secret = key.casefold() in SECRET or key.casefold() == 'capability' and isinstance(child, str)
            if secret:
                assert child == '[REDACTED]', 'unredacted_bearer_' + key
                if value.get(key + 'Present'): alias(value, key)
            else: scan(child)

def replay(rows, reopened=False, require_ui_lifecycle=True):
    requests, pages, caps, consumed = {}, {}, {}, set()
    commits, snapshots = [], []
    cancelled = 0
    for row in rows:
        scan(row)
        p, op, session = row['payload'], row['opcode'], row.get('session', 0)
        if row['direction'] == 'c2s' and 63011 <= op <= 63015:
            key = (session, p['requestId'])
            assert key not in requests or not require_ui_lifecycle, 'duplicate_request'
            requests[key] = (op, p)
            continue
        if row['direction'] != 's2c' or op != 63016: continue
        key = (session, p['requestId'])
        assert key in requests, 'orphan_result'
        request_op, q = requests[key]
        assert p['version'] == 1 and p['questId'] == 1201 and p['mode'] == MODE and p['policySha256'] == POLICY, 'policy'
        status = p['status']
        if status == 'Cancelled':
            assert request_op == 63015, 'cancel_request_opcode'
            cancelled += 1
            for page_key, info in pages.items():
                if page_key[0] == session and info['requestId'] <= q['cancelThroughRequestId']: info['cancelled'] = True
            continue
        if status == 'Rejected': continue
        assert status in ('Snapshot', 'PageIssued', 'Committed'), 'unexpected_success_status'
        scope = p['scope']
        for field in ('mapEpoch','worldRevision','clientMapId','entityId','sourceSpawnId','prototypeId','generation'):
            assert scope[field] == q[field], 'scope_' + field
        assert scope['clientMapId'] == 1 and (scope['entityId'],scope['sourceSpawnId'],scope['prototypeId']) in ((100013154,13154,1001),(100013420,13420,1002)), 'source_npc'
        if status == 'PageIssued':
            page = p['page']
            assert request_op == 63013 and q['action'] == 'BeginTalk', 'page_request'
            assert page['sourceGroupId'] == page['sourceDialogueId'] == 1201200 and page['pageIndex'] == 0 and page['pageCount'] == 1, 'source_page_identity'
            assert page['sourceText'] == TEXT and page['sourceTextSha256'] == hashlib.sha256(TEXT.encode()).hexdigest(), 'source_page_text'
            delivery, nonce = alias(page, 'deliveryId'), alias(page, 'completionNonce')
            assert (session, delivery) not in pages, 'delivery_reissued'
            pages[session,delivery] = {'nonce':nonce,'requestId':q['requestId'],'cancelled':False,'scope':scope,'seconds':row['seconds']}
            continue
        snap = p['snapshot']; phase = snap['phase']; xp = snap['experience']
        assert phase in ('NotAccepted','Active','Ready','Completed'), 'phase'
        assert xp == (70 if phase == 'Completed' else 0), 'experience'
        assert snap['conditionProgress'] == (1 if phase in ('Ready','Completed') else 0), 'condition_progress'
        snapshots.append((phase,xp,scope['questRevision'],scope['checkpointSha256']))
        cap = snap['capability']
        if cap is not None:
            token = alias(cap, 'opaqueToken')
            assert cap['expiresAfterSeconds'] == 30, 'capability_lifetime'
            assert (phase,scope['entityId'],cap['action']) in (('NotAccepted',100013154,'Accept'),('Active',100013420,'BeginTalk'),('Ready',100013420,'Submit')), 'capability_authority'
            caps[session,token] = {'action':cap['action'],'scope':scope,'seconds':row['seconds']}
        if status != 'Committed': continue
        receipt = snap['receipt']; action = 'Talk' if request_op == 63014 else q['action']
        assert action in ('Accept','Talk','Submit'), 'commit_action'
        assert receipt['action'] == action and receipt['persistenceAcknowledged'] is True, 'durable_receipt'
        assert receipt['experienceDelta'] == (70 if action == 'Submit' else 0) and receipt['experienceAfter'] == xp, 'reward_receipt'
        assert receipt['questRevision'] == scope['questRevision'] == q['expectedQuestRevision'] + 1, 'commit_revision'
        assert receipt['checkpointSha256'] == scope['checkpointSha256'], 'commit_checkpoint'
        if action == 'Talk':
            delivery, nonce = alias(q,'deliveryId'), alias(q,'completionNonce')
            page = pages.get((session,delivery))
            assert page and not page['cancelled'] and page['nonce'] == nonce, 'talk_delivery_nonce'
            assert (session,nonce) not in consumed, 'nonce_reused'
            assert row['seconds'] - page['seconds'] < 30, 'expired_talk_committed'
            assert q['pageIndex'] == 0 and page['scope']['questRevision'] == q['expectedQuestRevision'] and page['scope']['checkpointSha256'] == q['expectedCheckpoint'], 'talk_page_scope'
            for field in ('mapEpoch','worldRevision','clientMapId','entityId','sourceSpawnId','prototypeId','generation'):
                assert page['scope'][field] == q[field], 'talk_original_scope_' + field
            consumed.add((session,nonce))
        else:
            token = alias(q,'capability')
            issued = caps.get((session,token))
            assert issued and issued['action'] == action and (session,token) not in consumed, 'capability_not_issued_or_reused'
            assert row['seconds'] - issued['seconds'] < 30, 'expired_capability_committed'
            assert issued['scope']['questRevision'] == q['expectedQuestRevision'] and issued['scope']['checkpointSha256'] == q['expectedCheckpoint'], 'capability_original_checkpoint'
            for field in ('mapEpoch','worldRevision','clientMapId','entityId','sourceSpawnId','prototypeId','generation'):
                assert issued['scope'][field] == q[field], 'capability_original_scope_' + field
            consumed.add((session,token))
        commits.append(action)
    assert snapshots, 'no_snapshots'
    assert commits == ([] if reopened else ['Accept','Talk','Submit']), 'transition_sequence'
    assert snapshots[-1][0:2] == ('Completed',70), 'final_state'
    if require_ui_lifecycle and not reopened:
        assert len(pages) == 4 and cancelled >= 3, 'lifecycle_pages_cancel_count'
    return {'status':'PASS_PORTABLE_WIRE_REPLAY','reopened':reopened,'commits':commits,'rewardWrites':commits.count('Submit'),'pages':len(pages),'cancelled':cancelled,'snapshots':len(snapshots),'finalPhase':snapshots[-1][0],'finalExperience':snapshots[-1][1],'renderingAndNavigationClaim':False}

def main():
    p=argparse.ArgumentParser();p.add_argument('wire',type=Path);p.add_argument('--reopened',action='store_true');p.add_argument('--raw-tcp',action='store_true');a=p.parse_args()
    rows=[json.loads(line) for line in a.wire.read_text().splitlines()]
    print(json.dumps(replay(rows,a.reopened,not a.raw_tcp),indent=2))
if __name__=='__main__':main()
