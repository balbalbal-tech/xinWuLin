#!/usr/bin/env python3
"""Mutation tests on redacted raw TCP evidence. No process/socket/game execution."""
import argparse, copy, hashlib, json
from pathlib import Path
from replay_quest_wire import replay

def main():
    ap=argparse.ArgumentParser();ap.add_argument('wire',type=Path);args=ap.parse_args()
    raw=args.wire.read_bytes();rows=[json.loads(line) for line in raw.decode().splitlines()]
    checks=[]
    def mutate(name, action):
        changed=copy.deepcopy(rows);action(changed)
        try: replay(changed,require_ui_lifecycle=False)
        except (AssertionError,KeyError,ValueError): checks.append({'name':name,'passed':True});return
        raise AssertionError('mutation_not_rejected:'+name)
    def commit(r, action):
        return next(x['payload'] for x in r if x['opcode']==63016 and x['payload'].get('status')=='Committed' and x['payload']['snapshot']['receipt']['action']==action)
    def page(r): return next(x['payload']['page'] for x in r if x['opcode']==63016 and x['payload'].get('status')=='PageIssued')
    base=replay(rows,require_ui_lifecycle=False);checks.append({'name':'actual_redacted_tcp_baseline','passed':True})
    mutate('changed_policy',lambda r:commit(r,'Accept').__setitem__('policySha256','0'*64))
    mutate('invented_xp',lambda r:commit(r,'Submit')['snapshot'].__setitem__('experience',140))
    mutate('missing_persistence_ack',lambda r:commit(r,'Submit')['snapshot']['receipt'].__setitem__('persistenceAcknowledged',False))
    mutate('mismatched_receipt_checkpoint',lambda r:commit(r,'Talk')['snapshot']['receipt'].__setitem__('checkpointSha256','0'*64))
    mutate('mismatched_revision',lambda r:commit(r,'Talk')['scope'].__setitem__('questRevision',99))
    mutate('wrong_reward_delta',lambda r:commit(r,'Submit')['snapshot']['receipt'].__setitem__('experienceDelta',140))
    mutate('wrong_source_npc',lambda r:commit(r,'Accept')['scope'].__setitem__('prototypeId',99999))
    mutate('wrong_page_text',lambda r:page(r).__setitem__('sourceText','invented text'))
    mutate('wrong_source_group',lambda r:page(r).__setitem__('sourceGroupId',1201100))
    mutate('leaked_nonce',lambda r:page(r).__setitem__('completionNonce','DO_NOT_PERSIST_BEARER'))
    def bad_ack(r):
        id=commit(r,'Talk')['requestId'];q=next(x['payload'] for x in r if x['direction']=='c2s' and x['opcode']==63014 and x['payload']['requestId']==id);q['completionNonceAlias']='token:'+'0'*64
    mutate('forged_ack_nonce',bad_ack)
    def no_submit(r): r[:]=[x for x in r if not (x['opcode']==63016 and x['payload'].get('status')=='Committed' and x['payload']['snapshot']['receipt']['action']=='Submit')]
    mutate('missing_actual_submit',no_submit)
    print(json.dumps({'status':'PASS_PURE_REPLAY_MUTATION_TESTS','inputSha256':hashlib.sha256(raw).hexdigest(),'checks':checks,'baseline':base,'engineStarted':False,'listenersStarted':False},indent=2))
if __name__=='__main__':main()
