#!/usr/bin/env python3
"""Keep frozen source comparator; additionally require root case order."""
from pathlib import Path
import importlib.util,json,sys
P=Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location('frozen_tail_compare',P/'independent/compare.py');m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
try:
 assert len(sys.argv)==3,'usage compare_exact.py EXPECTED.json ACTUAL.json'
 e=json.loads(Path(sys.argv[1]).read_text());a=json.loads(Path(sys.argv[2]).read_text())
 m.unique(e,'expected');m.unique(a,'actual')
 assert [r['id'] for r in e['cases']]==[r['id'] for r in a['cases']],'case ordering or missing/extra IDs'
 print(json.dumps(m.compare(e,a)))
except Exception as ex:
 print(json.dumps({'status':'FAIL','error':str(ex)}));sys.exit(1)
