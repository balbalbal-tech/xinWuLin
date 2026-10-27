import copy,json
from capability_redaction import Redactor,assert_redacted
checks=[]
fields=['deliveryId','accessToken','menuToken','Token','Nonce','submitNonce','submissionNonce','oneUseToken','submitCapability','Capability','opaqueToken','completionNonce','read_token','one-use-capability']
for field in fields:
    raw={'envelope':[{'nested':{field:'SYNTHETIC_BEARER_'+field}}],'deathId':'audit-death-1','deathReceiptId':'audit-receipt-1','combatInstanceId':'audit-instance-1','nonceHash':'a'*64}
    original=copy.deepcopy(raw);redactor=Redactor();masked=redactor.redact(raw)
    assert raw==original and 'SYNTHETIC_BEARER_' not in json.dumps(masked);assert_redacted(masked)
    for key in ('deathId','deathReceiptId','combatInstanceId','nonceHash'):assert masked[key]==raw[key]
    try:assert_redacted(raw)
    except AssertionError:pass
    else:raise AssertionError('plain_bearer_export_accepted:'+field)
    checks.append({'name':field+'_nested_redacted_and_plaintext_rejected','passed':True})
raw={'tokens':['SYNTHETIC_ONE','SYNTHETIC_TWO'],'capabilities':[{'action':'Submit','Nonce':'SYNTHETIC_THREE'}],'capability':{'action':'Submit','opaqueToken':'SYNTHETIC_FOUR'}}
masked=Redactor().redact(raw);assert 'SYNTHETIC_' not in json.dumps(masked);assert_redacted(masked);assert masked['capability']['action']=='Submit';checks.append({'name':'nested_collections_and_typed_capability_metadata','passed':True})
print(json.dumps({'status':'PASS_PURE_BEARER_NAME_AND_NESTING_CONTRACT','checks':checks,'deathAuditIdsPreserved':True,'rawValuesOrHmacKeysPersisted':False,'engineStarted':False,'listenersStarted':False},indent=2))
