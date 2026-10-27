"""Independent QA health-page reconstruction. Never authorizes damage or quest credit."""
import hashlib,json,re
FIELDS=('entityId','generation','lifeId','targetRevision','hp','maxHp')
def snapshot_hash(rows):
    # Exactly .NET default HealthRow serialization, ordered integer-only records.
    records=[{k[0].upper()+k[1:]:r[k] for k in FIELDS} for r in rows]
    return hashlib.sha256(json.dumps(records,separators=(',',':')).encode()).hexdigest()
class HealthEvidence:
    def __init__(self,ids,instance,epoch,registry):
        self.ids=set(ids);assert len(self.ids)==210
        self.instance=instance;self.epoch=epoch;self.registry=registry
        self.revision=-1;self.rows=None;self.pending=None
    def accept(self,p):
        try:
            assert p['version']==1 and p['combatInstanceId']==self.instance and p['mapEpoch']==self.epoch and p['registrySha256']==self.registry,'scope'
            assert p['combatRevision']>self.revision and p['pages']==7 and 0<=p['page']<7,'revision_page'
            assert re.fullmatch('[a-fA-F0-9]{64}',p['snapshotSha256']),'hash_shape'
            assert len(p['rows'])==(18 if p['page']==6 else 32),'page_row_count'
            for row in p['rows']:
                assert all(type(row[k]) is int for k in FIELDS),'integer_row'
                assert row['entityId'] in self.ids and row['generation']>0 and row['lifeId']>0 and row['targetRevision']>0 and 0<=row['hp']<=row['maxHp']==100,'row'
            if self.pending is None:
                assert p['page']==0,'first_page'
                self.pending={'revision':p['combatRevision'],'hash':p['snapshotSha256'],'next':0,'rows':[]}
            state=self.pending
            assert p['page']==state['next'] and p['combatRevision']==state['revision'] and p['snapshotSha256']==state['hash'],'correlation'
            for row in p['rows']:
                assert not state['rows'] or row['entityId']>state['rows'][-1]['entityId'],'identity_order'
                state['rows'].append(dict(row))
            state['next']+=1
            if state['next']<7:return False
            assert len(state['rows'])==210 and {r['entityId'] for r in state['rows']}==self.ids and snapshot_hash(state['rows'])==state['hash'],'complete_snapshot'
            self.rows=state['rows'];self.revision=state['revision'];self.pending=None;return True
        except Exception:
            self.pending=None;raise
