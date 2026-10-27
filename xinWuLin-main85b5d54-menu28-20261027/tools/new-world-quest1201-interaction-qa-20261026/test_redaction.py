"""Pure schema/redaction tests; no sockets, tokens, saves, or engine touched."""
import json
from capability_redaction import Redactor
r=Redactor();token='FAKE_EXEC_CAP_TEST';nonce='FAKE_COMPLETION_NONCE_TEST';value={'accessToken':token,'capability':token,'snapshot':{'capability':{'action':'Accept','opaqueToken':token,'expiresAfterSeconds':30}},'page':{'deliveryId':'FAKE_DELIVERY_TEST','completionNonce':nonce,'sourceText':'[url=source-only]text[/url]'},'nested':[{'menuToken':token,'readToken':token,'interactionToken':token}]};before=json.dumps(value);v=r.redact(value)
checks=[]
def check(name,ok):checks.append({'name':name,'passed':bool(ok)});assert ok,name
check('does_not_mutate_forwarded_payload',json.dumps(value)==before)
check('no_raw_execution_capability',token not in json.dumps(v))
check('no_raw_completion_nonce',nonce not in json.dumps(v))
check('no_raw_delivery_challenge','FAKE_DELIVERY_TEST' not in json.dumps(v))
check('preserves_capability_action',v['snapshot']['capability']['action']=='Accept')
check('same_capability_alias_across_request_and_snapshot',v['capabilityAlias']==v['snapshot']['capability']['opaqueTokenAlias']==v['accessTokenAlias'])
check('same_alias_reuse_across_calls',r.redact({'opaqueToken':token})['opaqueTokenAlias']==v['capabilityAlias'])
check('different_observer_different_alias',Redactor().redact({'opaqueToken':token})['opaqueTokenAlias']!=v['capabilityAlias'])
check('different_nonce_different_alias',v['page']['completionNonceAlias']!=v['capabilityAlias'])
check('recursive_readonly_capabilities_redacted',v['nested'][0]['menuTokenAlias']==v['capabilityAlias'])
check('source_markup_retained_only_as_text',v['page']['sourceText']==value['page']['sourceText'])
check('nullable_capability_not_fabricated',r.redact({'capability':None})['capability'] is None)
print(json.dumps({'status':'PASS_PURE_ONLY','checks':checks,'socketsStarted':False,'engineStarted':False},indent=2))
