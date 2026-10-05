#!/usr/bin/env python3
"""Read-only bounded original-byte/managed-gap proof. Never execute original GS."""
import argparse,copy,hashlib,importlib.util,json,re,struct,subprocess,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];DOC=ROOT/'docs/gs-foundation/epoll-event-contract'
def need(value,message):
 if not value:raise ValueError(message)
def sha(data):return hashlib.sha256(data).hexdigest()
def check_source(elf,evidence):
 for row in evidence['regions']:
  data=bytes.fromhex(row['bytes']);need(elf.read(int(row['address'],16),len(data))==data,row['meaning'])
 for row in evidence['calls']:
  va=int(row['address'],16);data=elf.read(va,5)
  need(data[0]==0xe8 and va+5+struct.unpack('<i',data[1:])[0]==int(row['target'],16),'call target')
 for row in evidence['functions']:
  need(sha(elf.read(int(row['address'],16),row['size']))==row['sha256'],row['name'])
 for row in evidence['branches']:
  va=int(row['address'],16);size=row['size'];data=elf.read(va,size)
  delta=struct.unpack('<i' if size==6 else '<b',data[2:] if size==6 else data[1:])[0]
  need(va+size+delta==int(row['target'],16),'branch target')
 for row in evidence['pltBindings']:
  va=int(row['address'],16);data=elf.read(va,6);got=va+6+struct.unpack('<i',data[2:])[0]
  need(data.hex()==row['bytes'] and data[:2]==b'\xff\x25' and got==int(row['got'],16),'PLT/GOT')
  r=elf.relocations[got];need(r['type']==7 and r['addend']==0 and r['symbol']==row['symbol'],'actual relocation identity')
 for address,names in evidence['allocationAliases'].items():
  need(sorted(s['symbol'] for s in elf.symbols if s['address']==int(address,16))==names,'allocation aliases')
 message=evidence['fillInsertMessage'];raw=message['ascii'].encode()+b'\0'
 need(elf.read(int(message['address'],16),len(raw))==raw,'vector insert string')
 need(elf.read(0x4abac0,5).hex()=='b900000000','timeout0')
 need(elf.read(0x4abb06,13).hex()=='488b520448895008488345e80c','packed12 to output16 data translation')
 need(elf.read(0x4acee8,22).hex()=='488b0a4889088b520889500848836df001488345f80c','fill writes whole12 and advances12')
 need(struct.unpack('<Q',elf.read(0x4acd80,8))[0]==((1<<64)-1)//12,'actual allocator max')
 return {'ranges':len(evidence['regions']),'directCalls':len(evidence['calls']),'functionHashes':len(evidence['functions']),'branches':len(evidence['branches']),'pltBindings':len(evidence['pltBindings'])}
def check_managed(root,scope):
 texts={}
 for row in scope['managedInputs']:
  data=(root/row['path']).read_bytes();need(sha(data)==row['sha256'] and len(data)==row['bytes'],'managed pin '+row['path'])
  texts[row['path']]=data.decode()
 prefix='server/GS/SetupSendLinuxX64/'
 need('internal nint[] Storage = [];' in texts[prefix+'Recovered_KG_SocketServerAcceptor.cs'],'existing scratch is not packed12')
 need('internal void Clear() => Count = 0;' in texts[prefix+'Recovered_KG_SocketServerAcceptor.cs'],'existing Clear retains storage')
 registry=texts[prefix+'New_EpollRegistration.cs']
 need('ObserveUnpublished' in registry and 'record.State != NewEpollRegistrationState.AddedUnpublished' in registry,'unpublished diagnostic role')
 need('generationRetired = true;' in registry and 'record.ClearBindings();' in registry,'retirement invalidates actual binding')
 need('record.State == NewEpollRegistrationState.Installed) continue;' in registry,'ordinary cleanup preserves installed ownership')
 need('if (newCleanupState is null && !newPublicationCommitted) registry.RetireAll();' in registry,'ordinary session is not event borrow')
 native=texts[prefix+'New_EpollCandidateControl.cs']
 need('Pack = 1' in native and 'Marshal.SizeOf<NewNativeEpollEvent>() != 12' in native and '!= 4' in native,'existing packed native entry proof')
 need(all('EntryPoint = "epoll_wait"' not in s for s in texts.values()),'no current production wait in pinned inputs')
 formal=texts[prefix+'New_LinuxFormalAccept.cs'];start=formal.index('internal void NewReleaseInstalled');stop=formal.index('internal IPEndPoint NewCopyInstalledEndpoint');release=formal[start:stop]
 need(release.index('registration.NewRetireInstalled')<release.index('NewBorrowInstalledResources'),'retirement precedes resource access')
 need('state.PendingFailure = true;' in release,'admission guard must precede cleanup catch')
 need(scope['batchManifestSha256']==sha((root/'docs/gs-foundation/accept-batch/PAYLOAD.sha256').read_bytes()),'accepted batch baseline manifest')
 return {'managedPins':len(texts),'gapGroups':6}
def main():
 p=argparse.ArgumentParser();p.add_argument('--elf',type=Path,required=True);p.add_argument('--reader',type=Path,required=True);p.add_argument('--managed-root',type=Path,required=True);a=p.parse_args()
 evidence=json.loads((DOC/'evidence.json').read_text());scope=json.loads((DOC/'proposed-scope.json').read_text())
 need(sha(a.reader.read_bytes())==evidence['readerSha256'],'reader pin')
 spec=importlib.util.spec_from_file_location('gs_static_reader',a.reader);m=importlib.util.module_from_spec(spec);spec.loader.exec_module(m)
 need(m.PIN==evidence['elfSha256'],'ELF pin');elf=m.Elf(a.elf);result=check_source(elf,evidence)
 negatives=[('regions','bytes','90'),('calls','target','0x4ac17e'),('functions','sha256','0'*64),('branches','target','0x4ab9ce'),('pltBindings','symbol','epoll_pwait')]
 for key,field,value in negatives:
  bad=copy.deepcopy(evidence);bad[key][0][field]=value
  try:check_source(elf,bad)
  except ValueError:pass
  else:raise ValueError('corrupt evidence accepted')
 for row in evidence['headers']:
  data=Path(row['path']).read_bytes();need(sha(data)==row['sha256'] and len(data)==row['bytes'],'installed header pin')
 # Static disassembly checks the whole providers, not an opcode-byte substring.
 for start,stop,expected in [(0x4ab9ce,0x4abb42,[0x4ac0e2,0x4ac17e,0x44b6f8]),(0x4abb42,0x4abbdb,[0x4ab78a,0x4ab9ce])]:
  asm=subprocess.check_output(['objdump','-d','-Mintel',f'--start-address={start}',f'--stop-address={stop}',str(a.elf)],text=True)
  lines=[line for line in asm.splitlines() if re.search(r'\bcall\s',line)]
  calls=[int(re.search(r'\bcall\s+([0-9a-f]+)\b',line).group(1),16) for line in lines]
  need(calls==expected,'provider has unexpected direct/indirect call')
 result.update(check_managed(a.managed_root,scope));result.update({'evidenceNegativeCases':len(negatives),'providerCallLists':2,'headerPins':len(evidence['headers']),'originalExecuted':False,'dotnetExecuted':False,'runtimeImplementation':False})
 print(json.dumps(result,sort_keys=True))
if __name__=='__main__':main()
