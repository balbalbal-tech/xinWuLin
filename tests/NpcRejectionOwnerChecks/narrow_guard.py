#!/usr/bin/env python3
"""Read-only narrow patch guard. Does not write a source file."""
import difflib,hashlib,json,sys
from pathlib import Path
R=Path(__file__).resolve().parent
def derive(before):
 c=json.loads((R/'PATCH.json').read_bytes());old=c['before_prefix'].encode();new=c['candidate_prefix'].encode()
 assert hashlib.sha256(old).hexdigest()==c['before_prefix_sha256']
 assert hashlib.sha256(new).hexdigest()==c['candidate_prefix_sha256']
 assert before.count(old)==1,'missing/duplicate or changed rejection prefix'
 assert c['new_line'].encode() not in before,'already patched or conflicting guard'
 start=before.index(old);after=before[:start]+new+before[start+len(old):]
 assert after.replace(new,old,1)==before and len(after.splitlines())==len(before.splitlines())
 return after
def check(before,candidate):assert derive(before)==candidate,'extra edit or stale whole-Main overwrite'
def selftest():
 c=json.loads((R/'PATCH.json').read_bytes());before=b'// unrelated method before\n'+c['before_prefix'].encode()+b'// unrelated method after\n'
 after=derive(before);check(before,after)
 future=before+b'// future other-method change\n';check(future,derive(future))
 rejected=0
 for a,b in [(after,None),(before+c['before_prefix'].encode(),None),(b'no prefix',None),(before.replace(b'npcClient.Reject(rejected)',b'npcClient.Reject(other)'),None),(before,after+b'// extra'),(future,after)]:
  try:derive(a) if b is None else check(a,b)
  except AssertionError:rejected+=1;continue
  raise AssertionError('negative accepted')
 return {'positive':2,'negative':rejected}
if __name__=='__main__':
 if len(sys.argv)==1:print(json.dumps(selftest()))
 else:
  assert len(sys.argv)==3,'usage: narrow_guard.py current-Main candidate-Main'
  a=Path(sys.argv[1]).read_bytes();b=Path(sys.argv[2]).read_bytes();check(a,b)
  print(json.dumps({'status':'EXACT_NARROW_DELTA','before_sha256':hashlib.sha256(a).hexdigest(),'after_sha256':hashlib.sha256(b).hexdigest()}))
