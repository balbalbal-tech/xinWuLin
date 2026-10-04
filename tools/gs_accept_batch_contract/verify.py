#!/usr/bin/env python3
"""Read-only bounded batch-contract proof; no original execution or .NET."""
import argparse,copy,hashlib,importlib.util,json,struct,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2]
DOC=ROOT/'docs/gs-foundation/accept-batch-contract'
def need(value,message):
 if not value:raise ValueError(message)
def sha(data):return hashlib.sha256(data).hexdigest()
def branch(elf,address,size,expected):
 data=elf.read(address,size)
 if size==6:offset=struct.unpack('<i',data[2:])[0]
 elif size==2:offset=struct.unpack('<b',data[1:])[0]
 else:raise ValueError('unsupported fixed branch')
 need(address+size+offset==expected,'branch target')
def verify(elf,evidence):
 for row in evidence['regions']:
  expected=bytes.fromhex(row['bytes']);need(elf.read(int(row['address'],16),len(expected))==expected,row['meaning'])
 for row in evidence['calls']:
  va=int(row['address'],16);data=elf.read(va,5)
  need(data[0]==0xe8 and va+5+struct.unpack('<i',data[1:])[0]==int(row['target'],16),'direct call')
 for row in evidence['functions']:
  need(sha(elf.read(int(row['address'],16),row['size']))==row['sha256'],row['name'])
 for row in evidence['indirectCalls']:
  need(row['bytes']=='ffd0' and elf.read(int(row['address'],16),2)==bytes.fromhex(row['bytes']),'indirect call instruction')
 need(elf.read(0x4ab896,6).hex()=='c70000008000','accepted marker800000')
 need(elf.read(0x4ab8b0,4).hex()=='48895008','accepted stream at row+8')
 need(elf.read(0x4ab953,6).hex()=='c70000000000','rollback flags0 before Release')
 need(elf.read(0x4ab981,8).hex()=='48c7400800000000','rollback pointer0 before Release')
 need(elf.read(0x4abac0,5).hex()=='b900000000','actual poll timeout0')
 need(elf.read(0x4abb06,4).hex()=='488b5204' and elf.read(0x4abb0e,5).hex()=='488345e80c','packed event data+4/stride12')
 need(elf.read(0x4ac0b6,6).hex()=='899098000000','real stream+98 DWORD store')
 need(elf.read(0x4ab40e,7).hex()=='c7404000000000','explicit source+40 zero after epoll success')
 need(elf.read(0x4ab349,3).hex()=='895008','source parameter08 store')
 need(struct.unpack('<3Q',elf.read(0x1c20750,24))==(0x4ab2f8,0x4ab472,0x4abb42),'acceptor vtable entry identity')
 need(struct.unpack('<Q',elf.read(0x1c207a0,8))[0]==0x4aa144,'stream Release slot10')
 need(struct.unpack('<Q',elf.read(0x1c207c8,8))[0]==0x4aab84,'stream receive slot38')
 branch(elf,0x4ab858,6,0x4ab8f1);branch(elf,0x4ab862,6,0x4ab8fc)
 branch(elf,0x4abad6,2,0x4abb38);branch(elf,0x4abbc8,2,0x4abbd1)
 branch(elf,0x4ab408,2,0x4ab41c)
 # The complete combined body contains only the two provider calls and no
 # indirect application callback. These exact bytes are independently hashed.
 combined=elf.read(0x4abb42,0x99)
 need(combined.count(b'\xe8\xeb\xfb\xff\xff')==1 and combined.count(b'\xe8\x0d\xfe\xff\xff')==1 and b'\xff\xd0' not in combined,'fixed combined provider calls')
 return {'ranges':len(evidence['regions']),'directCalls':len(evidence['calls']),'indirectSites':len(evidence['indirectCalls']),'functions':len(evidence['functions'])}
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,required=True);p.add_argument('--target',type=Path);a=p.parse_args()
 evidence=json.loads((DOC/'evidence.json').read_text());need(sha(a.reader.read_bytes())==evidence['readerSha256'],'reader pin')
 spec=importlib.util.spec_from_file_location('gs_static_reader',a.reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 need(m.PIN==evidence['elfSha256'],'ELF pin');elf=m.Elf(a.elf);result=verify(elf,evidence)
 # Negative evidence inputs only; no native call, simulated socket or runtime.
 negatives=[]
 for key,field,value in [('regions','bytes','90'),('calls','target','0x4ab78a'),('functions','sha256','0'*64),('indirectCalls','bytes','ffd1')]:
  altered=copy.deepcopy(evidence);altered[key][0][field]=value;negatives.append(altered)
 for altered in negatives:
  try:verify(elf,altered)
  except ValueError:pass
  else:raise ValueError('corrupted evidence accepted')
 if a.target:
  scope=json.loads((DOC/'proposed-scope.json').read_text())
  for row in scope['proposedShared']+scope['readOnlyDependencies']:
   need(sha((a.target/row['path']).read_bytes())==row.get('beforeSha256',row.get('sha256')),'managed source pin '+row['path'])
  text=(a.target/'server/GS/SetupSendLinuxX64/Recovered_KG_SocketServerAcceptor.cs').read_text()
  need('private int? field08, field0c, field10, field18, field1c, field20, field40;' in text,'nullable Unknown source fields')
  need(text.index('if (actualFd == -1)')<text.index('candidate.field40 = 0;')<text.index('owner = candidate;'),'real epoll success then source known40 then publication')
 result.update({'evidenceNegativeCases':len(negatives),'originalExecuted':False,'dotnetExecuted':False,'runtimeImplementationAdded':False})
 print(json.dumps(result,sort_keys=True))
if __name__=='__main__':main()
