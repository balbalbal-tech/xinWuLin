import hashlib,json,sys
from pathlib import Path
b=Path(sys.argv[1]).read_bytes()
assert hashlib.sha256(b).hexdigest()=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47'
assert hashlib.sha1(b'blob '+str(len(b)).encode()+b'\0'+b).hexdigest()=='5e5d855977571fe3d577b615a24ab88ab1d15c57'
rows=[];blanks=0
for i,line in enumerate(b.decode('gbk').splitlines()[1:],2):
    c=line.split('\t')
    if not c[0] or len(c[0].encode('gbk'))>63:continue
    v=c[2].strip() if len(c)>2 else ''
    if not v:blanks+=1;continue
    assert v.lstrip('-').isdigit()
    rows.append(dict(sourceRow=i,column3=int(v)))
Path(sys.argv[2]).write_text(json.dumps(dict(sourceSha256=hashlib.sha256(b).hexdigest(),sourceBlob='5e5d855977571fe3d577b615a24ab88ab1d15c57',blankCellsNotEvaluated=blanks,rows=rows),separators=(',',':'))+'\n')
