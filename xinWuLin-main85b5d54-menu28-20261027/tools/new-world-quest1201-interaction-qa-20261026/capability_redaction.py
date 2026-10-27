"""Per-process, irreversible capability aliases; no key or bearer value persistence."""
import hashlib,hmac,os
class Redactor:
 def __init__(self):self._key=os.urandom(32)
 def redact(self,value):
  if isinstance(value,list):return [self.redact(v) for v in value]
  if not isinstance(value,dict):return value
  out={}
  for key,item in value.items():
   secret=key.casefold() in {'accesstoken','menutoken','interactiontoken','readtoken','opaquetoken','completionnonce','deliveryid'} or key.casefold()=='capability' and isinstance(item,str)
   if secret:
    out[key]='[REDACTED]';out[key+'Present']=bool(item)
    if item:out[key+'Alias']='token:'+hmac.new(self._key,str(item).encode(),hashlib.sha256).hexdigest()
   else:out[key]=self.redact(item)
  return out
