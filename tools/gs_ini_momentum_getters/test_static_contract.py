#!/usr/bin/env python3
import argparse,copy,hashlib,importlib.util,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
s=importlib.util.spec_from_file_location('v',Path(__file__).with_name('verify_elf.py'));v=importlib.util.module_from_spec(s);s.loader.exec_module(v)
p=argparse.ArgumentParser();p.add_argument('--elf',required=True,type=Path);a=p.parse_args();doc=v.build(a.elf,v.ROOT/'tools/gs_network/verify_elf.py');v.require(json.loads((v.E/'getter-contract.json').read_text())==doc,'exact frozen evidence');count=0

def reject(f):
 global count
 d=copy.deepcopy(doc);f(d)
 try:v.validate(d)
 except (ValueError,KeyError,IndexError):count+=1;return
 raise ValueError('negative evidence accepted')
for key,value in [('capacity',32),('maximumDataBytes',64),('missingOutputWrites',['first']),('noCommaOutputWrites',[]),('noCommaStatus',1),('commaOutputWrites',['first','second']),('firstCommaOnly',False),('managedFailureAtomic',True),('unknownPriorDefaultProvided',True)]:reject(lambda d,k=key,v=value:d['pair'].__setitem__(k,v))
for key,value in [('hashOnlyIdentity',False),('emptyHeadingCreatesNode',True),('missing',1)]:reject(lambda d,k=key,v=value:d['section'].__setitem__(k,v))
for key,value in [('rejectHighBytesPerExecutedConversion',False),('overflowThrows',False),('partialEarlierWritesRetained',False),('momentumLoaderClosed',True)]:reject(lambda d,k=key,v=value:d['newPolicy'].__setitem__(k,v))
reject(lambda d:d['vtable']['slots'][2].__setitem__('target',0xf57e12))
reject(lambda d:d['imports'][4].__setitem__('symbol','strtoul'))
reject(lambda d:d['functions'].pop())
reject(lambda d:d['functions'][0].__setitem__('endExclusive',0xf572ce))

def instruction(d,site,text):
 for f in d['functions']:
  for row in f['instructions']:
   if row[0]==site:row[2]=text;return
 raise ValueError('missing fixture site')
for site,text in [(0xf57f39,'mov    r8d,0x20'),(0xf57f6d,'je     f57fae'),(0xf57f8d,'nop'),(0xf57f9f,'nop'),(0xf5755c,'cmp    eax,0x0'),(0xf5728c,'je     f572aa'),(0xf57f86,'mov    rdx,QWORD PTR [rbp-0x80]'),(0xf57f9b,'mov    rdx,QWORD PTR [rbp-0x88]')]:reject(lambda d,a=site,t=text:instruction(d,a,t))
print(f'PASS: {count} static contract negatives; full frozen instruction/byte evidence reproduced')
