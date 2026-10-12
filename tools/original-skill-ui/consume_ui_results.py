"""Read exact ordered original-skill UI contracts. Does not execute a producer."""
import json,re,pathlib

def require(ok,code):
 if not ok:raise ValueError(code)

def consume(kind,log_path,labels_path,result_path=None):
 require(kind in ('pure','native'),'kind')
 expected=json.loads(pathlib.Path(labels_path).read_text())[kind]
 require(type(expected)is list and expected and all(type(x)is str and x for x in expected) and len(set(expected))==len(expected),'expected_schema')
 raw=pathlib.Path(log_path).read_text()
 require(not re.search(r'(?m)^(?:ERROR:|WARNING:|FAIL\b)',raw),'producer_errors')
 actual=re.findall(r'^PASS (.+)$',raw,re.M)
 require(actual==expected,'ordered_labels')
 tag='SUMMARY' if kind=='pure' else 'ORIGINAL_SKILL_UI_SUMMARY'
 require(re.findall(r'^'+tag+r' ([0-9]+)$',raw,re.M)==[str(len(expected))],'summary')
 if kind=='native':
  require(result_path is not None,'native_result_required')
  d=json.loads(pathlib.Path(result_path).read_text())
  require(set(d)=={'schema','input','checks','count','pass'},'result_keys')
  require(d['schema']=='original-skill-ui-node-probe-v1' and d['input']=='synthetic-saved','result_identity')
  require(type(d['pass'])is bool and d['pass']is True and type(d['count'])is int and d['count']==len(expected),'result_status')
  require(d['checks']==expected,'result_labels')
 return {'contract':kind,'count':len(expected),'coverage':'pure projection' if kind=='pure' else 'actual Godot widgets/pointers, synthetic Saved model, no TCP or pixel claim'}

if __name__=='__main__':
 import sys
 print(json.dumps(consume(*sys.argv[1:]),ensure_ascii=False))
