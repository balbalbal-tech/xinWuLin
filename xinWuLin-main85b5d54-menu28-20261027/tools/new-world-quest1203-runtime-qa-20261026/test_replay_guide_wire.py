"""Independent mutations of actual redacted TCP evidence; does not open sockets."""
import copy,json,sys
from pathlib import Path
from replay_guide_wire import replay,read,compare_reopen
ROOT=Path(__file__).resolve().parent.parent
BASE=ROOT/'new-world-quest1203-host-20261026/results/tcp-guide1203-123319'
fresh=read(BASE/'fresh/wire.jsonl');reopened=read(BASE/'reopened/wire.jsonl');checks=[]
def positive(name,rows,reopen=False):
 result=replay(rows,reopen);checks.append({'name':name,'passed':True});return result
def negative(name,change):
 rows=copy.deepcopy(fresh);change(rows)
 try:replay(rows)
 except (AssertionError,KeyError,ValueError,TypeError) as e:checks.append({'name':name,'passed':True,'rejected':str(e)});return
 raise AssertionError('mutation_admitted:'+name)
def reply(rows,action=None,code=None):
 return next(r['payload'] for r in rows if r['opcode']==63023 and (not code or r['payload']['code']==code) and (not action or (r['payload'].get('prompt')or r['payload'].get('receipt')or{}).get('action')==action))
def set_receipt(rows,k,v):reply(rows,'Submit','committed')['receipt'][k]=v
f=positive('actual_fresh',fresh);r=positive('actual_reopened',reopened,True);assert compare_reopen(f,r);checks.append({'name':'persisted_events_epoch_revision','passed':True})
negative('plaintext_private_token',lambda rows:next(x['payload'] for x in rows if x['opcode']==63022).__setitem__('token','12345678-1234-1234-1234-123456789abc'))
negative('wrong_source_npc',lambda rows:reply(rows,'Accept','prompt')['sourceNpc'].__setitem__('role','Portal'))
negative('wrong_binary_hash_domain',lambda rows:reply(rows,'Accept','prompt')['prompt'].__setitem__('hashDomain','CanonicalDecodedLandmarkRowSha256'))
negative('guide_is_not_npc',lambda rows:reply(rows,'Explore','prompt').__setitem__('sourceNpc',copy.deepcopy(reply(rows,'Accept','prompt')['sourceNpc'])))
negative('wrong_guide_target',lambda rows:reply(rows,'Explore','prompt')['prompt'].__setitem__('sourceTargetId',363))
negative('wrong_original_story_claim',lambda rows:reply(rows,'Explore','prompt')['prompt'].__setitem__('notice','完成原版陪同战斗'))
negative('ttl_not_ten_seconds',lambda rows:reply(rows,'Explore','prompt')['prompt'].__setitem__('expiresAfterMilliseconds',10001))
negative('reward_651',lambda rows:set_receipt(rows,'experienceDelta',651))
negative('reward_total921',lambda rows:set_receipt(rows,'totalExperienceAfter',921))
negative('receipt_other_aggregate',lambda rows:set_receipt(rows,'aggregateSha256','0'*64))
negative('receipt_not_durable',lambda rows:set_receipt(rows,'persistenceAcknowledged',False))
negative('source_generation_changed_at_commit',lambda rows:reply(rows,'Submit','committed')['sourceNpc'].__setitem__('generation',2))
negative('unissued_confirm_capability',lambda rows:next(x['payload'] for x in rows if x['opcode']==63022 and x['payload']['operation']=='Confirm' and x['payload']['requestId']==7 and x['session']==1).__setitem__('tokenAlias','token:'+'0'*64))
negative('open_invents_reward',lambda rows:reply(rows,'Submit','prompt').__setitem__('receipt',copy.deepcopy(reply(rows,'Submit','committed')['receipt'])))
negative('rejected_invents_reward',lambda rows:reply(rows,code='stale_capability').__setitem__('receipt',copy.deepcopy(reply(rows,'Submit','committed')['receipt'])))
negative('read_invents_reward',lambda rows:reply(rows,code='state').__setitem__('receipt',copy.deepcopy(reply(rows,'Submit','committed')['receipt'])))
negative('event_replay',lambda rows:reply(rows,'Submit','committed')['receipt'].__setitem__('eventId',reply(rows,'Accept','committed')['receipt']['eventId']))
negative('cancelled_lease_committed',lambda rows:next(x['payload'] for x in rows if x['opcode']==63022 and x['payload']['operation']=='Confirm' and x['payload']['requestId']==7 and x['session']==1).__setitem__('tokenAlias',reply(rows,'Accept','prompt')['prompt']['tokenAlias']))
negative('wrong_connection_generation',lambda rows:reply(rows,'Submit','committed').__setitem__('serverConnectionGeneration',99))
negative('world_revision_changed',lambda rows:reply(rows,'Explore','prompt')['prompt'].__setitem__('worldRevision',999))
negative('phase_completed_without_confirm',lambda rows:reply(rows,code='state')['view'].__setitem__('phase','Completed'))
def expired_commit(rows):
 for i,r in enumerate(rows):
  if r['opcode']==63022 and r['session']==1 and r['payload']['requestId']==7:
   for later in rows[i:]:later['seconds']+=10.1
   return
negative('expired_success_rejected',expired_commit)
negative('commit_reply_world_revision_drift',lambda rows:reply(rows,'Submit','committed').__setitem__('worldRevision',999))
# Positive UI-like trace does not fabricate malicious Confirm packets after cancel/expiry.
ui=copy.deepcopy(fresh);denied={(x['session'],x['payload']['requestId']) for x in ui if x['opcode']==63023 and not x['payload']['accepted']}
# IDs may repeat for a valid then rejected replay; remove pairs by sequential pairing, not key alone.
remove=set()
for i,x in enumerate(ui):
 if x['opcode']==63023 and not x['payload']['accepted']:
  remove.add(i)
  for j in range(i-1,-1,-1):
   y=ui[j]
   if y['opcode']==63022 and y['session']==x['session'] and y['payload']['requestId']==x['payload']['requestId']:remove.add(j);break
positive('ui_no_malicious_confirm_required',[x for i,x in enumerate(ui) if i not in remove])
# Early read may reflect incomplete 1201/1202 prerequisite, but Accept cannot.
initial=copy.deepcopy(fresh);reply(initial,code='state')['view']['totalExperience']=0;positive('initial_notaccepted_zero_xp_read',initial)
# Reopen may never award again or change persisted public IDs.
bad=copy.deepcopy(r);bad['submissionEvent']='00000000-0000-0000-0000-000000000001'
try:compare_reopen(f,bad)
except AssertionError:checks.append({'name':'reopen_event_swap','passed':True})
else:raise AssertionError('reopen_event_swap_admitted')
result={'passed':True,'checks':checks,'count':len(checks)}
Path(__file__).with_name('independent-guide-replay-tests.json').write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps(result,ensure_ascii=False))
