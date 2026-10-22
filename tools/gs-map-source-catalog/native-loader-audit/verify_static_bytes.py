"""Self-authored, recipe-driven data decompression. Does not execute or load any source/derived ELF."""
from pathlib import Path
import hashlib,lzma,json,struct,zipfile,os
root=Path(os.environ['GS_STATIC_INPUT_ROOT']); out=Path(__file__).parent
packed=(root/'SO2GameSvrD').read_bytes(); derived=(root/'static/SO2GameSvrD.unpacked.elf').read_bytes()
archive=root/'Jianxia-GS-Static-Unpacked-Recovery-20261014.zip'
sha=lambda v:hashlib.sha256(v).hexdigest()
with zipfile.ZipFile(archive) as z:
 recipe=z.read('static/static-unpack.json'); original_script=z.read('static/recover_static.py')
m=json.loads(recipe); buf=bytearray(m['outputSize']); blocks=[]
assert sha(packed)==m['sourceSha256']
for blk in m['blocks']:
 h=int(blk['packedHeaderOffset'],16);p=int(blk['packedPayloadOffset'],16);n=blk['compressedBytes'];u=blk['uncompressedBytes'];dst=int(blk['outputOffset'],16)
 assert struct.unpack_from('<III',packed,h)==(u,n,14)
 assert packed[p:p+2]==bytes.fromhex('1a03')
 dc=lzma.LZMADecompressor(format=lzma.FORMAT_RAW,filters=[dict(id=lzma.FILTER_LZMA1,dict_size=33554432,lc=blk['lc'],lp=blk['lp'],pb=blk['pb'])])
 raw=dc.decompress(packed[p+2:p+n],max_length=u)
 assert len(raw)==u and sha(raw)==blk['sha256']
 assert raw==derived[dst:dst+u]
 buf[dst:dst+u]=raw
 blocks.append(dict(packedHeaderOffset=hex(h),packedPayloadOffset=hex(p),compressedBytes=n,outputOffset=hex(dst),uncompressedBytes=u,sha256=sha(raw),recordedHashMatches=True,existingDerivedBytesMatch=True))
assert bytes(buf)==derived and sha(buf)==m['outputSha256']
r=dict(method='Independent recipe-driven in-memory LZMA1 decompression using Python stdlib; archive code only read, not run; whole rebuilt byte array equals existing derived file.',sourceSha256=sha(packed),sourceGitBlobCalculated=hashlib.sha1(b'blob '+str(len(packed)).encode()+b'\0'+packed).hexdigest(),derivedSha256=sha(derived),derivedSize=len(derived),allBytesMatch=True,sourceUnchanged=sha((root/'SO2GameSvrD').read_bytes())==sha(packed),packedExecuted=False,derivedExecuted=False,additionalLargeElfWritten=False,archiveSha256=sha(archive.read_bytes()),recipeArchiveMember='static/static-unpack.json',recipeSha256=sha(recipe),referenceScriptArchiveMember='static/recover_static.py',referenceScriptSha256=sha(original_script),blocks=blocks)
(out/'static-byte-verification.json').write_text(json.dumps(r,indent=2)+'\n')
print(json.dumps({k:v for k,v in r.items() if k!='blocks'},indent=2))
