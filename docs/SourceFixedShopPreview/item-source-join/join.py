#!/usr/bin/env python3
"""Pinned source-only tuple join. No runtime item creation or transaction."""
import argparse,collections,hashlib,json,os,tempfile
from pathlib import Path
MANIFEST='4855bfbe3ae89b609e94af84218813edd78ca7a84174dc1e56bf32b26b48d4c6'
PINS={'goods.txt':'b368949e7c9bbfacaea258cc0ee4f74e9c11e5fe7130548892f29516d4535a56','buysell.txt':'73d8b0c48bccb5b234cd17662d1b84452055e29e61c159e862cf982780a32bee'}
def sha(b):return hashlib.sha256(b).hexdigest()
def read(p,pin,limit):
 with p.open('rb') as f:b=f.read(limit+1)
 if len(b)>limit or sha(b)!=pin:raise ValueError('source pin/budget '+str(p))
 return b

def compile_join(item_root,shop_root,manifest):
 m=json.loads(read(manifest,MANIFEST,65536));index=collections.defaultdict(list);tables=[]
 if m['commit']!='5988037fa7f800370581c30c23d3b12a37655a9c':raise ValueError('revision')
 expected={f'settings/item/{n}.txt' for n in ('cap','cloth','ring','shoe','usable','weapon')}
 if {t['sourcePath'] for t in m['tables']}!=expected or len(m['tables'])!=6:raise ValueError('table set')
 for t in m['tables']:
  if t['columns'][1:4]!=['大类型','副类型','详细类别']:raise ValueError('item tuple header semantics')
  raw=read(item_root/Path(t['sourcePath']).name,t['sha256'],4194304)
  if len(raw)!=t['bytes']:raise ValueError('size')
  rows=raw.split(b'\r\n');terminated=raw.splitlines(keepends=True);file_sha=sha(raw);header=rows[0]
  if sha(header)!=t['headerSha256'] or header.decode('gb18030').split('\t')!=t['columns']:raise ValueError('header')
  tables.append({'path':t['sourcePath'],'sha256':sha(raw),'headerSha256':sha(header)})
  for line,row in enumerate(rows[1:],2):
   if not row:continue
   cells=row.decode('gb18030').split('\t')
   if len(cells)!=len(t['columns']):raise ValueError('width')
   if not all(s.isascii() and s.isdecimal() for s in cells[1:4]):continue
   key=tuple(map(int,cells[1:4]))
   index[key].append({'path':t['sourcePath'],'physicalLine':line,'rowContentSha256':sha(row),'rowWithTerminatorSha256':sha(terminated[line-1]),'fileSha256':file_sha,'name':cells[0],'tuple':list(key),'rawEffects':[cells[i] for i in (7,9,11,13)] if t['sourcePath'].endswith('/usable.txt') else [],'script':cells[23]})
 goods_raw=read(shop_root/'goods.txt',PINS['goods.txt'],1048576);buy_raw=read(shop_root/'buysell.txt',PINS['buysell.txt'],1048576)
 goods=goods_raw.split(b'\r\n');buy=buy_raw.split(b'\r\n');goods_terminated=goods_raw.splitlines(keepends=True)
 header=goods[0].decode('gb18030').split('\t')
 if header[:3]!=['道具种类','具体类别','详细类别']:raise ValueError('goods header')
 cells=buy[30].decode('gb18030').split('\t')
 if len(cells)!=200:raise ValueError('stock width')
 offers=[]
 for slot,cell in enumerate(cells):
  if cell in ('','-1'):continue
  if not cell.isascii() or not cell.isdecimal() or not 0<int(cell)<len(goods):raise ValueError('reference')
  ref=int(cell);row=goods[ref];fields=row.decode('gb18030').split('\t')
  if len(fields)!=11 or not all(v.isascii() and v.isdecimal() for v in fields[:3]):raise ValueError('goods tuple')
  key=tuple(map(int,fields[:3]));matches=index.get(key,[]);status='unique-source-row' if len(matches)==1 else 'not-in-six-tables' if not matches else 'ambiguous-source-tuple'
  annotation=fields[10];name=matches[0]['name'] if len(matches)==1 else None
  offers.append({'sourceSlot':slot,'goodsReference':ref,'goodsPhysicalLine':ref+1,'goodsRowContentSha256':sha(row),'goodsRowWithTerminatorSha256':sha(goods_terminated[ref]),'sourceTuple':list(key),'sourceAnnotation':annotation,'status':status,'candidateSourceName':name,'annotationAgreement':None if not annotation or name is None else annotation==name,'matches':matches,'runtimeItemCreateVerified':False,'canUse':False,'canTransact':False,'finalPrice':None,'currency':None})
 if len(offers)!=24 or dict(collections.Counter(o['status'] for o in offers))!={'unique-source-row':16,'not-in-six-tables':8}:raise ValueError('pinned Sale30 coverage regression')
 return {'version':1,'kind':'source-only-goods-column123-item-column234-join','sourceRevision':m['commit'],'saleArgument':30,'buysellPhysicalLine':31,'rowHashConvention':'content excludes terminator; withTerminator includes exact source CRLF; preview wire uses withTerminator','buysellRowContentSha256':sha(buy[30]),'buysellRowWithTerminatorSha256':sha(buy_raw.splitlines(keepends=True)[30]),'shopPins':PINS,'itemManifestSha256':MANIFEST,'tables':tables,'goodsTupleHeaders':header[:3],'itemTupleHeaders':['大类型','副类型','详细类别'],'summary':dict(collections.Counter(o['status'] for o in offers)),'offers':offers}
def main():
 p=argparse.ArgumentParser();p.add_argument('--item-root',type=Path,required=True);p.add_argument('--shop-root',type=Path,required=True);p.add_argument('--manifest',type=Path,required=True);p.add_argument('--output',type=Path,required=True);a=p.parse_args()
 result=compile_join(a.item_root,a.shop_root,a.manifest);data=(json.dumps(result,ensure_ascii=False,indent=2)+'\n').encode();a.output.parent.mkdir(parents=True,exist_ok=True)
 # Same-directory temporary file + exclusive hard link: atomic and no overwrite.
 fd,tmp=tempfile.mkstemp(dir=a.output.parent,prefix='.source-join-')
 try:
  with os.fdopen(fd,'wb') as f:f.write(data);f.flush();os.fsync(f.fileno())
  os.link(tmp,a.output)
 finally:os.unlink(tmp)
 print(json.dumps(result['summary']))
if __name__=='__main__':main()
