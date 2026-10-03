#!/usr/bin/env python3
"""Independent original-package grids/counts, raw path mapping and source-loop byte witnesses."""
import hashlib,importlib.util,json,os,pathlib,struct,sys
base,pakfile,out=map(pathlib.Path,sys.argv[1:]);checks=[]
def check(ok,name):
 if not ok:raise AssertionError(name)
 checks.append(name)
def sha(b):return hashlib.sha256(b).hexdigest()
def u32(b,p=0):return struct.unpack_from('<I',b,p)[0]
sys.dont_write_bytecode=True
spec=importlib.util.spec_from_file_location('owned_inspection_pak',base/'docs/gs-foundation/pak/gs_pak.py');mod=importlib.util.module_from_spec(spec);sys.modules[spec.name]=mod;spec.loader.exec_module(mod)
packed=pakfile.read_bytes();check(sha(packed)=='97cc93524607372b46f6dfa5186ec38905714bb6a932f5e47864aeeeb87e3585','original map package hash');pak=mod.PakArchive(packed)
def read(path):return pak.extract(pak.lookup(path))
def ini_value(b,key):return next(line.split(b'=',1)[1].strip() for line in b.splitlines() if line.split(b'=',1)[0].strip()==key)
stem=ini_value(read(b'/maps/map_list.ini'),b'100');wor=read(b'/maps/'+stem+b'.wor');rect=tuple(map(int,ini_value(wor,b'rect').split(b',')));left,top,right,bottom=rect
report=json.loads((out/'owned-results.json').read_text());actual=report['actual'];o=actual['owned'];edit=actual['edit'];edited=actual['edited'];count=(right-left+1)*(bottom-top+1)
check(count==540 and len(o['Candidates'])==540,'independent actual wor rect540')
present=missing=npc=release=0
rows=[]
for i,(y,x) in enumerate((y,x) for y in range(top,bottom+1) for x in range(left,right+1)):
 canonical=b'\\maps\\'+stem+f'\\v_{y:03d}\\{x:03d}_Region_S.dat'.encode();raw=b'\\maps/'+stem.replace(b'\\',b'/')+f'/v_{y:03d}\\{x:03d}_Region_S.dat'.encode();row=o['Candidates'][i]
 check(row['CanonicalPathHex']==canonical.hex().upper() and row['RawRequestedPathHex']==raw.hex().upper(),'independent raw path formatting '+str(i))
 check(canonical.replace(b'\\',b'/')==raw.replace(b'\\',b'/') and mod.filename_hash(mod.canonical_archive_path(canonical))==mod.filename_hash(mod.canonical_archive_path(raw))==int(row['CommonFileIdHex'],16),'component and filename hash identity '+str(i))
 entry=pak.by_id.get(int(row['CommonFileIdHex'],16));b=None if entry is None else pak.extract(entry)
 if b is None:
  missing+=1;check(row['Status']=='SuppliedSourceUnobserved' and row['SelectedOrigin'] is None and row['SourceStop']['OriginalOuterReturn'] is None and row['Cleanup']['Receipt'] is None,'unobserved not failed-open '+str(i))
 else:
  present+=1;check(sha(b)==row['SelectedContentSha256'] and row['SelectedOrigin']['RequestedPathHex']==raw.hex().upper() and row['SelectedOrigin']['OpenedPathHex']==raw.replace(b'\\',b'/').hex().upper(),'unchanged actual FileSource path/origin/hash '+str(i))
  h=4+u32(b)*8;at=h+u32(b,20);size=u32(b,24);n=struct.unpack_from('<i',b,at)[0] if size>11 else 0
  if n>0:
   npc+=1;check(row['SourceStop']['PendingNpcHeaderCount']==n and row['Cleanup']['EndedState']=='Cancelled','pending raw NPC header and NEW cancel '+str(i))
  else:
   release+=1;check(row['Status']=='PendingManagedRelease' and row['Cleanup']['EndedState']=='ManagedAdaptedCompletion','actual empty callback/release boundary '+str(i))
  check(row['SourceStop']['OriginalOuterReturn'] is None and row['Cleanup']['Receipt']['ManagedBufferOwnershipEnded'] and row['Cleanup']['Receipt']['NativeCodeExecuted'] is False,'positive outer unknown after actual managed release '+str(i))
 rows.append(b)
check((present,missing,release,npc)==(301,239,265,36),'independent original301/239/265/36')
def grids(members):
 d=hashlib.sha256(b'GS-OWNED-GRID-v1\0'+struct.pack('<i',count));bk=bu=tk=tu=0
 for b in members:
  barrier=None;trap=[0]*512
  if b is not None:
   if len(b)<=51:barrier=[0]*512
   else:
    h=4+u32(b)*8;offset,size=struct.unpack_from('<II',b,4);barrier=list(struct.unpack_from('<512I',b,h+offset)) if size==2048 else [0]*512
    offset,size=struct.unpack_from('<II',b,12);t=b[h+offset:]
    if size>11 and 12+8*u32(t)==size:
     for i in range(u32(t)):
      x,y,n,unused,script=struct.unpack_from('<BBBBI',t,12+8*i)
      if y<=31 and x+n-1<=15:
       for xx in range(x,x+n):trap[xx*32+y]=script
  for plane in [barrier,trap]:
   for i in range(512):d.update(struct.pack('<BI',int(plane is not None),0 if plane is None else plane[i]))
  if barrier is None:bu+=512
  else:bk+=512
  tk+=512
 return {'HeldRegions':count,'KnownBarrierCells':bk,'UnknownBarrierCells':bu,'KnownMapTrapCells':tk,'UnknownMapTrapCells':tu,'CanonicalFormat':'GS-OWNED-GRID-v1','Sha256':d.hexdigest()}
original_grid=grids(rows);check(original_grid==o['PostMemberGrids'],'independent full held grid/knownness digest')
changed=list(rows);b=bytearray(changed[edit['Index']]);check(sha(b)==edit['originalMemberSha256'],'original edited member selected independently');struct.pack_into('<I',b,edit['byteOffset'],0x12345678);check(sha(b)==edit['editedMemberSha256'],'independent source cell edit bytes');changed[edit['Index']]=bytes(b);edited_grid=grids(changed);check(edited_grid==edited['PostMemberGrids'],'independent edited full held grid digest')
cli=json.loads((out/'owned-cli-results.json').read_text());check(cli['originalGrid']==original_grid and cli['editedGrid']==edited_grid and cli['objectGrid']==edited_grid and cli['headerOnlyGrid']==edited_grid,'actual CLI original/edited/object/header source-earlier grids agree')
elf=pathlib.Path(os.environ['GS_ELF']).read_bytes();check(sha(elf)=='ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf','pinned ELF inspected not executed');phoff=struct.unpack_from('<Q',elf,32)[0];entsize,num=struct.unpack_from('<HH',elf,54);segments=[]
for i in range(num):
 kind,flags,offset,vaddr,paddr,size,memsize,align=struct.unpack_from('<IIQQQQQQ',elf,phoff+i*entsize)
 if kind==1:segments.append((vaddr,offset,size))
def original(address,n):
 for va,offset,size in segments:
  if va<=address and address-va+n<=size:return elf[offset+address-va:offset+address-va+n]
 raise AssertionError('ELF address not present')
# Independent precise literals/calls and operand order for the member loop, including repeated setter.
witness=[(0x6dac3f,'488d9540ffffff488d8590fdffff488d35694ecf004889c7b800000000e85713d7ff'),(0x6dac76,'488d8590fdffff4889c7e81eb38700'),(0x6daca3,'488b8588fdffff8b4008'),(0x6dacd7,'89c64889dfe86332ffff'),(0x13cfabd,'5c6d6170735c257300')]
for address,hexbytes in witness:check(original(address,len(bytes.fromhex(hexbytes)))==bytes.fromhex(hexbytes),'source prefix/operand witness '+hex(address))
(out/'owned-oracle.json').write_text(json.dumps({'passed':True,'checks':len(checks),'originalPackageMembersReextracted':present,'unobserved':missing,'managedReleaseBoundaries':release,'pendingNpcHeaders':npc,'originalGrid':original_grid,'editedGrid':edited_grid,'memberLoopElfWitnesses':len(witness),'originalGsExecuted':False},indent=2)+'\n')
print('GS_OWNED_MEMBER_ORACLE PASS checks='+str(len(checks)))
