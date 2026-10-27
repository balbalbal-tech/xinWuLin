"""Per-process irreversible aliases for protocol bearer values. Audit IDs remain readable."""
import hashlib,hmac,os,re

def bearer_key(key):
    normalized=re.sub(r'[_\-\s]','',key.casefold())
    return normalized in {'authorization','bearer','credential','password','secret','deliveryid'} or normalized.endswith(('token','nonce','capability'))

def bearer_collection_key(key):
    normalized=re.sub(r'[_\-\s]','',key.casefold())
    return normalized.endswith(('tokens','nonces','capabilities'))

class Redactor:
    def __init__(self):self._key=os.urandom(32)
    def _alias(self,value):return 'token:'+hmac.new(self._key,str(value).encode(),hashlib.sha256).hexdigest()
    def redact(self,value):
        if isinstance(value,list):return [self.redact(v) for v in value]
        if not isinstance(value,dict):return value
        out={}
        for key,item in value.items():
            if bearer_key(key) and not isinstance(item,(dict,list)) and item is not None:
                out[key]='[REDACTED]';out[key+'Present']=bool(item)
                if item:out[key+'Alias']=self._alias(item)
            elif bearer_collection_key(key) and isinstance(item,list):
                out[key]=['[REDACTED]' if isinstance(v,(str,int,float,bool)) else self.redact(v) for v in item]
                out[key+'Aliases']=[self._alias(v) if isinstance(v,(str,int,float,bool)) and v else None for v in item]
            else:out[key]=self.redact(item)
        return out

def assert_redacted(value):
    """Independent export guard; rejects raw bearer values even under nested containers."""
    if isinstance(value,list):
        for child in value:assert_redacted(child)
    elif isinstance(value,dict):
        for key,item in value.items():
            if bearer_key(key) and not isinstance(item,(dict,list)) and item is not None:
                assert item=='[REDACTED]','unredacted_bearer_'+key
                if value.get(key+'Present'):
                    assert re.fullmatch(r'token:[a-f0-9]{64}',value.get(key+'Alias','')),'missing_bearer_alias_'+key
            elif bearer_collection_key(key) and isinstance(item,list):
                for child in item:
                    if isinstance(child,(str,int,float,bool)):assert child=='[REDACTED]','unredacted_bearer_collection_'+key
                    else:assert_redacted(child)
            else:assert_redacted(item)
