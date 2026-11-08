import json,hashlib,sys
from pathlib import Path
b=Path(sys.argv[1]).read_bytes();assert hashlib.sha256(b).hexdigest()=='914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47'
rows=[]
for i,line in enumerate(b.splitlines()[1:],2):
    c=line.split(b'\t');name=c[0]
    if not name or len(name)>63:continue
    raw=c[2] if len(c)>2 else b''
    value=int(raw) if raw.strip() else 0;state=0
    for j,byte in enumerate(name.lower(),1):
        signed=byte if byte<128 else byte-256
        total=(state+signed*j)%(2**32)
        reduced=total-(0x8000000b if total>=0x8000000b else 0)
        state=(-17*reduced)%(2**32)
    rows.append(dict(sourceRow=i,nameHex=name.hex(),cellHex=raw.hex(),expectedValue=value,expectedKey=state^0x12345678))
Path(sys.argv[2]).write_text(json.dumps(dict(sourceSha256=hashlib.sha256(b).hexdigest(),rows=rows),separators=(',',':'))+'\n')
