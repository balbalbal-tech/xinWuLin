#!/usr/bin/env python3
"""Streaming one-case JSON comparison. Never manufactures actual output."""
from pathlib import Path
import argparse,gzip,json,hashlib,importlib.util,itertools
P=Path(__file__).resolve().parent
s=importlib.util.spec_from_file_location('oracle_verifier',P/'oracle-root/gs-checker-composition-oracle-20261013/verify_oracle.py');m=importlib.util.module_from_spec(s);s.loader.exec_module(m)
a=argparse.ArgumentParser();a.add_argument('expected',type=Path);a.add_argument('actual',type=Path);a.add_argument('--output',type=Path,required=True);x=a.parse_args()
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
result={'result':'FAIL','expected':str(x.expected),'actual':str(x.actual)}
try:
 rows=m.compare(x.expected,x.actual);result.update(result='PASS',rows=rows,expected_sha256=sha(x.expected),actual_sha256=sha(x.actual))
except Exception as e:result['error']=str(e)
x.output.write_text(json.dumps(result,indent=2)+'\n');print(json.dumps(result));raise SystemExit(result['result']!='PASS')
