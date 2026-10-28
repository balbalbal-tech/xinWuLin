from pathlib import Path
import hashlib,json,lzma,re,struct,subprocess
import recover as r
sha=lambda b:hashlib.sha256(b).hexdigest()
source=r.ELF.parent/'SO2GameSvrD.data'; packed=source.read_bytes()
assert sha(packed)=='882c89f3d328fbfcabe0d80746c3c6ee122270928dcc71a3c1a4ab5e27dbe884'
blob=hashlib.sha1(b'blob '+str(len(packed)).encode()+b'\0'+packed).hexdigest();assert blob=='dc8bf07d56e203fba4999f2c08d2f87ad8c903cc'
transport=json.loads((r.ELF.parent/'static-unpack-original.json.transport.json').read_text()); raw=transport['content'].encode()
assert hashlib.sha1(b'blob '+str(len(raw)).encode()+b'\0'+raw).hexdigest()==transport['sha']
meta=json.loads(raw); decoded=bytearray(meta['outputSize'])
for x in meta['blocks']:
 pos=int(x['packedHeaderOffset'],16);size,compressed,method,filt,_,_=struct.unpack_from('<IIBBBB',packed,pos)
 assert (size,compressed,method,filt)==(x['uncompressedBytes'],x['compressedBytes'],14,0)
 d=lzma.LZMADecompressor(format=lzma.FORMAT_RAW,filters=[{'id':lzma.FILTER_LZMA1,'dict_size':1<<26,'lc':x['lc'],'lp':x['lp'],'pb':x['pb']}]).decompress(packed[pos+14:pos+12+compressed],max_length=size)
 assert len(d)==size and sha(d)==x['sha256'];start=int(x['outputOffset'],16);decoded[start:start+size]=d
assert decoded==r.b # independent in-memory extraction, no additional ELF written
freshframes=subprocess.check_output(['readelf','-wf',str(r.ELF)],text=True)
fresh=sorted(set((int(a,16),int(z,16))for a,z in re.findall(r'pc=([0-9a-f]+)\.\.([0-9a-f]+)',freshframes)))
assert fresh==r.ranges
functions=[]; instructions={};checked=0
for p in sorted((r.ROOT/'evidence').glob('*.asm')):
 start=int(p.stem,16);a,z=next((a,z)for a,z in fresh if a==start);cursor=a
 for line in p.read_text().splitlines():
  parts=line.split('\t')
  if len(parts)<2 or not re.match(r'^\s*[0-9a-f]+:$',parts[0]):continue
  va=int(parts[0].strip()[:-1],16);bytes_=bytes.fromhex(parts[1].strip());assert va==cursor,(p,hex(va),hex(cursor));cursor+=len(bytes_)
  assert r.b[r.off(va):r.off(va)+len(bytes_)]==bytes_;checked+=len(bytes_)
  if len(parts)>2:instructions[va]=parts[2].strip()
 assert cursor==z,(p,hex(cursor),hex(z))
 data=r.b[r.off(a):r.off(a)+z-a];functions.append(dict(start=hex(a),endExclusive=hex(z),bytes=len(data),fileOffset=hex(r.off(a)),sha256=sha(data)))
edges=[(0x4b0b30,0x554718),(0x55491e,0xdfcec0),(0x554bac,0x566a70),(0x5a90a9,0x58b040),(0x5a9908,0x58b040),(0x58b1b4,0x58b22a),(0x5adeb1,0x4f2eee),(0x5adecc,0x58b1bc),(0x4538c8,0x67b442),(0x67b698,0x6e7f4e),(0x6e8306,0x6d9762),(0x6d97fd,0x6ce6a4),(0x6ce992,0x5aa094),(0x6ceaf0,0x5aa094),(0x6d9864,0x5aa094),(0x5aaa5e,0x58b392),(0xe0a690,0x641c32),(0x641c68,0x641ab4),(0x641b3d,0x6422fe),(0x641bef,0x6422fe),(0xe09e6f,0x58b442),(0xe0b630,0x58b248),(0xe090eb,0x58b2a4)]
edgepins=[]
for pc,target in edges:
 data=r.b[r.off(pc):r.off(pc)+5];assert data[0]==0xe8 and pc+5+struct.unpack_from('<i',data,1)[0]==target
 assert instructions[pc].split()[0]=='call' and int(instructions[pc].split()[1],16)==target
 edgepins.append(dict(call=hex(pc),target=hex(target),hex=data.hex(),verifiedInstruction=True))
relocations=subprocess.check_output(['readelf','-rW',str(r.ELF)],text=True)
selected=[s for s in relocations.splitlines()if any(f'{v:016x} ' in s for v in [0x1e8c8c0,0x1e8c390,0x1e8c0e0,0x1e8c9e8,0x1e8e4c8,0x1e8df68])]
assert len(selected)==6
imports=[]
for name,plt,got in [('sqrt',0x44b538,0x1e8e940),('rand',0x44bee8,0x1e8ee18)]:
 data=r.b[r.off(plt):r.off(plt)+6];assert data[:2]==b'\xff\x25' and plt+6+struct.unpack_from('<i',data,2)[0]==got
 rel=next(line for line in relocations.splitlines()if f'{got:016x} 'in line);assert name+'@GLIBC_2.2.5' in rel
 imports.append(dict(name=name,plt=hex(plt),got=hex(got),hex=data.hex(),relocation=rel))
vt=[]
for name,va in [('KActiveAttack2AI',0x1c25ad0),('KEscapeAI',0x1c217b0),('KNpc',0x1c22570)]:
 slots=range(0,0xf8,8)if name!='KNpc'else range(0,32,8)
 vt.append(dict(name=name,addressPoint=hex(va),slots=[dict(offset=hex(i),address=hex(va+i),hex=r.b[r.off(va+i):r.off(va+i)+8].hex(),target=hex(struct.unpack_from('<Q',r.b,r.off(va+i))[0]))for i in slots]))
jumpva=0x13876f0;jump=[jumpva+struct.unpack_from('<i',r.b,r.off(jumpva+4*i))[0]for i in range(9)];assert jump[5]==0x5ade9e
summary=dict(status='PASS',source=dict(repository='balbalbal-tech/gs',revision='5988037fa7f800370581c30c23d3b12a37655a9c',path='SO2GameSvrD',localPath=str(source),bytes=len(packed),sha256=sha(packed),gitBlob=blob),derived=dict(path=str(r.ELF),bytes=len(r.b),sha256=sha(r.b),inMemoryUnpackReproduced=True,elfClass=64,endian='little',machine='x86-64',type='EXEC',entry='0x44c2f0',gnuBuildId='89802bf6f9431c8a89b21b19955acd50bf4a07c7'),originalExecuted=False,originalCodeEmulated=False,functions=functions,asmBytesCompared=checked,freshReadelfFdesMatch=True,directEdges=edgepins,relocations=selected,imports=imports,vtables=vt,tableAiSwitch=dict(va=hex(jumpva),hex=r.b[r.off(jumpva):r.off(jumpva)+36].hex(),targets=[hex(x)for x in jump]),scope='static byte/call/vtable/control-flow evidence; no native-state observations')
(r.ROOT/'evidence/verified-native-map.json').write_text(json.dumps(summary,indent=2)+'\n')
print(json.dumps(dict(status='PASS',functions=len(functions),asmBytesCompared=checked,directEdges=len(edgepins),vtables=len(vt),freshReadelfFdesMatch=True,inMemoryUnpackReproduced=True)))
