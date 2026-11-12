import json
from pathlib import Path
E=json.loads(Path(__file__).with_name('EXPECTED.json').read_text())
def validate(work,engine,exit_code):
 assert type(exit_code) is int and exit_code==0, 'real engine terminal'
 expected=['CHECK '+x for x in E['labels']]+[E['terminal']]
 for data in (work,engine):
  assert isinstance(data,bytes) and len(data)<=65536,'log bound'
  lines=data.decode('utf-8',errors='strict').split('\n')
  assert lines[0]==E['banner'],'one exact initial banner'
  assert [x for x in lines[1:] if x!='']==expected,'full ordered lines; unknown/late diagnostics forbidden'
 assert work==engine,'dual raw equality'
 return True
