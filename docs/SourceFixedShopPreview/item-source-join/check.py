#!/usr/bin/env python3
"""Offline positive and negative checks; never runs native/C#/Lua."""
import argparse,hashlib,importlib.util,json,os,subprocess,sys,tempfile
from pathlib import Path
p=argparse.ArgumentParser();p.add_argument('--item-root',type=Path,required=True);p.add_argument('--shop-root',type=Path,required=True);p.add_argument('--manifest',type=Path,required=True);a=p.parse_args()
here=Path(__file__).resolve().parent
spec=importlib.util.spec_from_file_location('source_join',here/'join.py');module=importlib.util.module_from_spec(spec);spec.loader.exec_module(module)
actual=module.compile_join(a.item_root,a.shop_root,a.manifest);expected=json.loads((here/'sale30.json').read_text())
assert actual==expected
goods=(a.shop_root/'goods.txt').read_bytes().splitlines(keepends=True)
for offer in actual['offers']:
 raw=goods[offer['goodsReference']]
 assert raw.endswith(b'\r\n')
 assert offer['goodsRowWithTerminatorSha256']==hashlib.sha256(raw).hexdigest()
 assert offer['goodsRowContentSha256']==hashlib.sha256(raw[:-2]).hexdigest()
 assert offer['goodsRowContentSha256']!=offer['goodsRowWithTerminatorSha256']
assert len(actual['offers'])==24 and actual['summary']=={'unique-source-row':16,'not-in-six-tables':8}
missing=[o for o in actual['offers'] if o['status']=='not-in-six-tables']
assert len(missing)==8 and all(o['matches']==[] and o['candidateSourceName'] is None and o['annotationAgreement'] is None for o in missing)
assert [o['goodsReference'] for o in missing]==[1374,2605,4795,4796,4797,4798,4800,4801]
assert len({o['sourceSlot'] for o in actual['offers']})==24
assert actual['offers'][9]['sourceTuple']==actual['offers'][10]['sourceTuple'] and actual['offers'][9]['goodsReference']!=actual['offers'][10]['goodsReference']
assert sum(o['annotationAgreement'] is True for o in actual['offers'])==2
assert all(not o['canUse'] and not o['canTransact'] and not o['runtimeItemCreateVerified'] and o['finalPrice'] is None and o['currency'] is None for o in actual['offers'])
with tempfile.TemporaryDirectory() as td:
 root=Path(td);bad=root/'bad-manifest.json';bad.write_bytes(a.manifest.read_bytes()+b' ')
 try:module.compile_join(a.item_root,a.shop_root,bad)
 except ValueError:pass
 else:raise AssertionError('manifest drift accepted')
 output=root/'already.json';output.write_bytes(b'KEEP EXACT USER BYTES')
 command=[sys.executable,str(here/'join.py'),'--item-root',str(a.item_root),'--shop-root',str(a.shop_root),'--manifest',str(a.manifest),'--output',str(output)]
 result=subprocess.run(command,stdout=subprocess.PIPE,stderr=subprocess.PIPE)
 assert result.returncode!=0 and output.read_bytes()==b'KEEP EXACT USER BYTES'
 assert not list(root.glob('.source-join-*'))
print('PASS source output equality,24/16/8,missing remains unknown,duplicate stock preserved,no capability,manifest drift,no overwrite')
