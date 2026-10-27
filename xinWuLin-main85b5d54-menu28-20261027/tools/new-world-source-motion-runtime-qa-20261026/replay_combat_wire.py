"""Independent bounded replay of the NEW 1201->combat1202 acceptance trace.
Not a server authority, cryptographic log signature, original-balance or engine proof.
"""
import argparse,copy,json,re,math
from pathlib import Path
from health_evidence import HealthEvidence
from capability_redaction import assert_redacted
REGISTRY='9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073'
QUEST='3c348b913aeaed6515a4acb0a2e1e22351818414515c154c48ea239ad22575e6'
NPC='4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4'
MODE='NEW-worlddb-quest1201-combat1202-v1'
# Populated from the separately pinned 210-entry registry, not from observed wire.
IDS=(100013155, 100013156, 100013157, 100013158, 100013159, 100013160, 100013161, 100013162, 100013163, 100013164, 100013165, 100013166, 100013167, 100013168, 100013169, 100013170, 100013171, 100013172, 100013173, 100013174, 100013175, 100013176, 100013177, 100013178, 100013179, 100013185, 100013186, 100013187, 100013188, 100013189, 100013190, 100013192, 100013193, 100013194, 100013195, 100013196, 100013197, 100013198, 100013199, 100013200, 100013201, 100013202, 100013203, 100013204, 100013205, 100013206, 100013207, 100013208, 100013209, 100013210, 100013211, 100013212, 100013213, 100013214, 100013215, 100013216, 100013217, 100013219, 100013220, 100013221, 100013222, 100013223, 100013224, 100013225, 100013226, 100013227, 100013228, 100013229, 100013230, 100013231, 100013234, 100013235, 100013236, 100013237, 100013238, 100013239, 100013240, 100013241, 100013243, 100013244, 100013245, 100013246, 100013249, 100013250, 100013251, 100013253, 100013254, 100013255, 100013256, 100013257, 100013258, 100013259, 100013260, 100013261, 100013262, 100013266, 100013270, 100013271, 100013272, 100013273, 100013274, 100013275, 100013277, 100013280, 100013286, 100013293, 100013294, 100013295, 100013296, 100013297, 100013298, 100013299, 100013300, 100013301, 100013302, 100013303, 100013304, 100013305, 100013306, 100013307, 100013308, 100013309, 100013310, 100013311, 100013312, 100013313, 100013314, 100013315, 100013316, 100013317, 100013318, 100013319, 100013320, 100013321, 100013322, 100013323, 100013324, 100013325, 100013326, 100013327, 100013328, 100013329, 100013330, 100013331, 100013332, 100013333, 100013334, 100013335, 100013336, 100013337, 100013338, 100013339, 100013340, 100013341, 100013342, 100013343, 100013344, 100013345, 100013346, 100013347, 100013348, 100013349, 100013353, 100013354, 100013355, 100013356, 100013357, 100013358, 100013359, 100013361, 100013371, 100013373, 100013379, 100013380, 100013381, 100013382, 100013383, 100013384, 100013385, 100013386, 100013387, 100013388, 100013389, 100013390, 100013391, 100013392, 100013393, 100015349, 100015350, 100015351, 100015352, 100015354, 100015355, 100015357, 100015358, 100015359, 100015361, 100015362, 100015364, 100015365, 100015366, 100046383, 100046387, 100046389, 100046391, 100046399, 100046409, 100046413, 100046417, 100046423)

def need(value,label):
    if not value:raise AssertionError(label)
def alias(p,key):
    need(p.get(key+'Present') is True,'required_bearer_'+key)
    a=p.get(key+'Alias','');need(re.fullmatch('token:[a-f0-9]{64}',a),'alias_shape_'+key);return a

def replay(rows,reopened=False):
    rows=list(rows);need(rows,'empty_wire')
    requests={};caps={};caps1201={};used=set();pages={};acks={};prereq=[];joins={};rosters={};health={};last=None
    instance=None;receipts=set();completed=[];accepted=[];ready=[];damage=[];deaths={};respawns=[];commits={};rejections=[];last_count=0;health_count=0;last_time=-1
    def scoped(row,p):return (row.get('session',1),p.get('mapEpoch'))
    for index,row in enumerate(rows):
        assert_redacted(row);p=row['payload'];op=row['opcode'];direction=row['direction'];session=row.get('session',1);seconds=row.get('seconds')
        need(direction in ('c2s','s2c') and isinstance(p,dict),'wire_shape')
        need(type(seconds) in (int,float) and math.isfinite(seconds) and seconds>=last_time,'monotonic_trace_time');last_time=seconds
        if direction=='c2s':
            if op in (63011,63012,63013,63014,63015,63017,63020):
                key=(session,op,p.get('requestId',p.get('requestSequence')));requests[key]=p
            if op==63014:
                delivery=alias(p,'deliveryId');nonce=alias(p,'completionNonce');need((session,delivery) in pages and pages[(session,delivery)]==nonce,'1201_nonce_not_issued');acks[(session,p['requestId'])]=True
            continue
        if op==63001 and p.get('accepted'):
            need(p['combatMode']==MODE and p['combatRegistrySha256']==REGISTRY,'join_profile');need(p['position']['clientMapId']==1,'join_map');joins[session]=p['position']['mapEpoch']
        elif op==63006:
            key=(session,p['mapEpoch']);need(joins.get(session)==p['mapEpoch'],'roster_epoch')
            bag=rosters.setdefault(key,{})
            for item in p['entities']:
                e=item.get('entity',item);eid=e['entityId'];need(eid not in bag,'duplicate_roster_entity');bag[eid]=e
                if eid in IDS:need(e.get('role')=='Monster' and e.get('prototypeId')==1087 and e.get('sourceId')==eid-100000000,'monster_source_role')
        elif op==63016:
            need(p.get('questId')==1201,'prerequisite_id')
            scope=p.get('scope')or{};page=p.get('page');snap=p.get('snapshot')or{}
            if snap.get('capability'):
                cap=snap['capability'];caps1201[(session,alias(cap,'opaqueToken'))]=(cap['action'],scope.get('entityId'),scope.get('mapEpoch'),scope.get('worldRevision'))
            if page:
                request=requests.get((session,63013,p['requestId']));need(request is not None,'1201_begin_request');lease=caps1201.get((session,alias(request,'capability')));need(lease==('BeginTalk',scope.get('entityId'),scope.get('mapEpoch'),scope.get('worldRevision')),'1201_begin_capability')
                need(p['status']=='PageIssued' and page['sourceGroupId']==1201200 and page['pageIndex']==0 and page['pageCount']==1,'prerequisite_source_page')
                pages[(session,alias(page,'deliveryId'))]=alias(page,'completionNonce')
            if p.get('status') in ('Committed','PageIssued'):
                sourceid=13154 if scope.get('entityId')==100013154 else 13420
                expectedhash='e4a721ee756ebbbe4444f0d496f7a4e59c93f8d9a99ad733511f894650228a17' if sourceid==13154 else NPC
                need(scope.get('entityId')==100000000+sourceid and scope.get('sourceSpawnId')==sourceid and scope.get('prototypeId')==(1001 if sourceid==13154 else 1002) and scope.get('sourceRecordSha256')==expectedhash,'1201_source_identity')
            if p.get('status')=='Committed':
                receipt=snap.get('receipt')or{};action=receipt.get('action');need(receipt.get('persistenceAcknowledged') is True,'prerequisite_durable')
                if action in ('Accept','Submit'):
                    req=requests.get((session,63012,p['requestId']));need(req is not None and req.get('action')==action,'1201_action_request');lease=caps1201.get((session,alias(req,'capability')));need(lease==(action,scope.get('entityId'),scope.get('mapEpoch'),scope.get('worldRevision')),'1201_action_capability')
                if action=='Talk':need((session,p['requestId']) in acks,'prerequisite_ack_missing')
                prereq.append(action)
                if action=='Submit':need(snap['phase']=='Completed' and snap['experience']==70 and receipt['experienceDelta']==70 and prereq==['Accept','Talk','Submit'],'actual_prerequisite_chain')
        elif op==63019:
            key=(session,63017,p['requestSequence']);need(key in requests,'attack_without_request');req=requests[key]
            if p['code']=='Committed':
                key=(session,p['mapEpoch'],p['combatRevision']);need(key not in commits,'duplicate_committed_attack');need(req['mapEpoch']==p['mapEpoch'] and req['worldRevision']==p['worldRevision'],'attack_scope')
                need(req['entityId'] in IDS,'attack_target_source');commits[key]=req
            else:rejections.append(p['code'])
        elif op==63018:
            key=scoped(row,p);need(joins.get(session)==p['mapEpoch'],'health_join_epoch')
            if instance is None:instance=p['combatInstanceId']
            need(p['combatInstanceId']==instance,'combat_instance_reset')
            need(set(IDS)<=set(rosters.get(key,{})),'complete_source_roster_before_health')
            if key not in health:health[key]=HealthEvidence(IDS,instance,p['mapEpoch'],REGISTRY)
            assembler=health[key]
            if assembler.accept(p):
                health_count+=1;now={x['entityId']:x for x in assembler.rows};rev=assembler.revision
                if last is None:
                    if not reopened:need(all(x['hp']==100 and x['generation']==1 and x['targetRevision']==1 for x in now.values()),'fresh_genesis_not_fresh')
                else:
                    old_key,old_rev,old=last
                    changed=[i for i in IDS if old[i]!=now[i]]
                    if old_key!=key:need(not changed and rev==old_rev+1,'resume_reset_or_missing_revision')
                    elif changed:
                        need(rev==old_rev+1,'combat_revision_gap')
                        if all(old[i]['hp']==0 and now[i]['hp']==100 and now[i]['generation']==old[i]['generation']+1 and now[i]['lifeId']==now[i]['generation'] and now[i]['targetRevision']==old[i]['targetRevision']+1 for i in changed):
                            need((session,p['mapEpoch'],rev) not in commits,'respawn_faked_as_attack')
                            for i in changed:
                                life=(i,old[i]['generation']);need(life in deaths,'respawn_without_observed_death')
                                elapsed=None if seconds is None or deaths[life] is None else seconds-deaths[life]
                                if elapsed is not None:need(elapsed>=29.75,'respawn_before_30s_wire_tolerance250ms')
                                respawns.append({'entityId':i,'generation':now[i]['generation'],'wireElapsedSeconds':elapsed})
                        else:
                            need(len(changed)==1,'damage_multiple_targets');i=changed[0];a,b=old[i],now[i]
                            need(a['hp']>0 and b['hp']==a['hp']-25 and b['generation']==a['generation'] and b['lifeId']==a['lifeId'] and b['targetRevision']==a['targetRevision']+1,'illegal_hp_transition')
                            req=commits.get((session,p['mapEpoch'],rev));need(req is not None and req['entityId']==i and req['generation']==a['generation'] and req['targetRevision']==a['targetRevision'],'damage_not_correlated_to_committed_intent')
                            damage.append((session,p['mapEpoch'],rev))
                            if b['hp']==0:need((i,b['generation']) not in deaths,'duplicate_death');deaths[(i,b['generation'])]=seconds
                    else:raise AssertionError('same_epoch_nochange_health')
                last=(key,rev,now)
        elif op==63021:
            need(p['mode']==MODE and p['registrySha256']==REGISTRY and p['sourceQuestSha256']==QUEST and p['mapId']==1,'quest_source_profile')
            need(instance is not None and p['combatInstanceId']==instance,'quest_combat_instance')
            code=p['code'];phase=p['phase'];count=p['killCount'];need(0<=count<=3 and count>=last_count,'kill_count_regression');last_count=count
            if reopened:need(phase=='Completed' and count==3 and p['totalExperience']==270,'reopened_quest_reset')
            elif count:need(count==min(3,len(deaths)),'kill_count_not_from_unique_hp_zero')
            if p.get('sourceSpawnId') or p.get('capabilityPresent') or code in ('Accepted','Completed'):
                need(p['entityId']==100013420 and p['sourceSpawnId']==13420 and p['prototypeId']==1002 and p['sourceNpcRecordSha256']==NPC and p['generation']>0,'source13420_exact')
            if p.get('capabilityPresent'):
                token=alias(p,'capability');need(p['expiresAfterSeconds']==30 and p['capabilityAction'] in ('Accept','Submit'),'capability_scope')
                caps[(session,token)]=(p['capabilityAction'],p['mapEpoch'],p['worldRevision'],p['entityId'],p['generation'],index)
            if code in ('Accepted','Completed'):
                req=requests.get((session,63020,p['requestId']));need(req is not None,'quest_action_without_request');token=alias(req,'capability');lease=caps.get((session,token));need(lease is not None and (session,token) not in used,'quest_unissued_or_replayed_capability')
                need(tuple([req['action'],req['mapEpoch'],req['worldRevision'],req['entityId'],req['generation']])==lease[:5],'quest_capability_fence');used.add((session,token))
                if code=='Accepted':need(not reopened and prereq==['Accept','Talk','Submit'] and phase=='Active' and count==0 and p['totalExperience']==70,'1202_before_genuine1201');accepted.append(index)
                else:need(req['action']=='Submit' and phase=='Completed' and count==3,'submit_shape');completed.append(index)
            if phase=='Ready':need(count==3 and p['totalExperience']==70 and p.get('rewardReceipt') is None,'ready_is_not_reward');ready.append(index)
            reward=p.get('rewardReceipt')
            if reward:
                need(phase=='Completed' and count==3 and p['totalExperience']==270 and reward['persistenceAcknowledged'] is True and reward['action']=='Submit' and reward['experienceDelta']==200 and reward['totalExperienceAfter']==270,'reward200_only')
                need(re.fullmatch('[a-f0-9]{64}',reward['receiptSha256']),'receipt_sha');receipts.add(reward['receiptSha256'])
            elif phase=='Completed':raise AssertionError('completed_without_receipt')
    need(health_count>0 and all(h.pending is None for h in health.values()),'incomplete_health_pages')
    need(len(receipts)==1,'reward_receipt_not_unique');need(len(commits)==len(damage),'committed_attack_without_verified_hp')
    if reopened:need(not commits and not completed and not accepted and not prereq,'reopened_has_new_commit')
    else:need(len(commits)==12 and len(deaths)==3 and len(accepted)==1 and len(completed)==1 and ready and ready[0]<completed[0] and respawns,'fresh_acceptance_scenario_incomplete')
    return {'status':'PASS','reopened':reopened,'rows':len(rows),'acceptedHits':len(commits),'uniqueDeaths':len(deaths),'respawns':respawns,'healthSnapshots':health_count,'rewardReceiptSha256':next(iter(receipts)),'combatInstanceId':instance,'newRewardCommits':len(completed),'totalExperience':270,'redacted':True,'wireTimingToleranceMilliseconds':250,'engineProof':False}

def read_rows(path):return [json.loads(line) for line in Path(path).read_text().splitlines() if line.strip()]
def main():
    p=argparse.ArgumentParser();p.add_argument('wire');p.add_argument('--reopened');p.add_argument('--output');args=p.parse_args();fresh=replay(read_rows(args.wire));result={'fresh':fresh}
    if args.reopened:
        restored=replay(read_rows(args.reopened),True);need(restored['rewardReceiptSha256']==fresh['rewardReceiptSha256'],'restart_receipt_changed');need(restored['combatInstanceId']==fresh['combatInstanceId'],'restart_instance_changed');result['reopened']=restored
    text=json.dumps(result,indent=2)+'\n'
    if args.output:Path(args.output).write_text(text)
    print(text,end='')
if __name__=='__main__':main()
