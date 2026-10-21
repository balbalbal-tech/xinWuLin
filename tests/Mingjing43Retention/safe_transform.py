from pathlib import Path
import json,base64,hashlib,tarfile,io,re,sys,shutil
DEC=json.JSONDecoder()
def sha(b):return hashlib.sha256(b).hexdigest()
def dump(o):return (json.dumps(o,ensure_ascii=False,indent=2)+'\n').encode()
SENSITIVE=re.compile(r'token|password|secret',re.I)
BINARY_SAFE={47,49,82,83,85,98,99,100,101,102,106,171,172,176,187,188,193,194,195,197,417}
COMPONENT={171,176,187,188,193,194,195,197}
changes=[]
def clean(x,path='$'):
 if isinstance(x,list):
  return [y for i,v in enumerate(x) if (y:=clean(v,f'{path}[{i}]')) is not None]
 if not isinstance(x,dict):return x
 if ('Opcode' in x or 'opcode' in x) and 'payloadBase64' in x:
  op=x.get('Opcode',x.get('opcode')); b=base64.b64decode(x['payloadBase64'],validate=True)
  identity={'OriginalFrameSha256':sha(dump(x)),'OriginalPayloadSha256':sha(b),'OriginalPayloadBytes':len(b)}
  if op in {2432,2433,2434}:
   changes.append({'path':path,'action':'EXCLUDED_LEARNING_FRAME','opcode':op,**identity});return None
  if op==2961 or op not in BINARY_SAFE:
   try:payload=json.loads(b.decode('utf-8'))
   except Exception:
    changes.append({'path':path,'action':'EXCLUDED_NONPUBLIC_OR_UNKNOWN_FRAME','opcode':op,**identity});return None
   result={k:clean(v,path+'.'+k) for k,v in x.items() if k!='payloadBase64' and not SENSITIVE.search(k)}
   result.update({'EvidenceRepresentation':'DERIVED_JSON_RECURSIVELY_REDACTED_NO_RAW_PAYLOAD',**identity,'derivedPayload':clean(payload,path+'.derivedPayload')})
   changes.append({'path':path,'action':'DERIVED_JSON_FRAME','opcode':op,**identity});return result
  # Binary whitelist only. Check any unexpectedly JSON-looking payload recursively.
  try:payload=json.loads(b.decode('utf-8'))
  except Exception:payload=None
  if isinstance(payload,(dict,list)):
   result={k:clean(v,path+'.'+k) for k,v in x.items() if k!='payloadBase64' and not SENSITIVE.search(k)}
   result.update({'EvidenceRepresentation':'DERIVED_JSON_RECURSIVELY_REDACTED_NO_RAW_PAYLOAD',**identity,'derivedPayload':clean(payload,path+'.derivedPayload')});return result
 out={}
 for k,v in x.items():
  if SENSITIVE.search(k):changes.append({'path':path+'.'+k,'action':'REMOVED_SENSITIVE_KEY'});continue
  out[k]=clean(v,path+'.'+k)
 # component pure fixture only needs the exact gameplay binary subset, all176 retained
 if 'rows' in out and isinstance(out.get('wire'),list):
  wire=out['wire'];out['wire']=[f for f in wire if f.get('Opcode') in COMPONENT and 'payloadBase64' in f]
  out['derivedNonComponentWire']=[f for f in wire if f not in out['wire']]
  out['EvidenceRepresentation']='DERIVED_COMPONENT_BINARY_PROJECTION_ALL176_RETAINED'
 return out
def text_clean(s):
 # Handle full JSON, concatenated pretty JSON/JSONL, and object JSON embedded in logs.
 out=[];i=0
 while i<len(s):
  m=re.search(r'[\[{]',s[i:])
  if not m:out.append(s[i:]);break
  k=i+m.start();out.append(s[i:k])
  try:x,end=DEC.raw_decode(s,k)
  except ValueError:out.append(s[k]);i=k+1;continue
  y=clean(x);out.append('' if y is None else json.dumps(y,ensure_ascii=False,indent=2));i=end
 return ''.join(out)
def safe_bytes(name,b):
 if Path(name).suffix in {'.json','.jsonl','.log','.txt'}:
  return text_clean(b.decode('utf-8')).encode()
 return b
