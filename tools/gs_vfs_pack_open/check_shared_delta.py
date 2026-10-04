#!/usr/bin/env python3
import argparse,hashlib,json,sys
from pathlib import Path
sys.dont_write_bytecode=True
ROOT=Path(__file__).resolve().parents[2];E=ROOT/'docs/gs-foundation/vfs-pack-open/evidence';REL='server/GS/PackageMemberCache/Recovered_PackageMemberCache.cs';BEFORE='6b2be3e32f8569abab763fc0c590b0021c53b8817defd65416592c5436f7538d'
def sha(b):return hashlib.sha256(b).hexdigest()
def restore(after,before):
 a='// VFS_DESCRIPTOR_BRIDGE_BEGIN\n';z='// VFS_DESCRIPTOR_BRIDGE_END\n';start=after.index(a);end=after.index(z,start)+len(z);after=after[:start]+after[end:]
 after=after.replace('public sealed partial class New_OwnedPackageMemberCache : IDisposable','public sealed class New_OwnedPackageMemberCache : IDisposable')
 start=after.index('   // VFS_DESCRIPTOR_LOOKUP_BEGIN:');end=after.index('   // VFS_DESCRIPTOR_LOOKUP_END',start)+len('   // VFS_DESCRIPTOR_LOOKUP_END')
 lo=before.index('   int hint=Find(id,-1);At("metadata-lookup");');hi=before.index('   return new(this,id,-1,checked((short)packageIndex),directory,entry.DecodedSize);',lo)+len('   return new(this,id,-1,checked((short)packageIndex),directory,entry.DecodedSize);')
 return after[:start]+before[lo:hi]+after[end:]
def check(root=ROOT):
 before=(root/'docs/gs-foundation/vfs-pack-open/evidence/cache-before.cs.txt').read_text();after=(root/REL).read_text()
 if sha(before.encode())!=BEFORE or restore(after,before)!=before:raise ValueError('shared delta escaped approved declarations/lookup block')
 bridge=(root/'server/GS/PackageMemberCache/Recovered_PackageMemberDescriptorBridge.cs').read_text()
 if bridge.count('archive.TryFind(id,out var entry)')!=1 or 'archive.TryFind(' in after:raise ValueError('one actual directory lookup core required')
 return dict(path=REL,beforeSha256=BEFORE,afterSha256=sha(after.encode()),legacyOrder=['same lock','same Live/package-index/ID0 guards','Find with actual usage effects','metadata-lookup observation','hot cached selection or cold directory lookup','only then allocate legacy descriptor'],newSameInstanceOrder=dict(common=['Find/usage','Hint store including miss','metadata-lookup observation'],hot=['Id','PackageIndex','DirectoryIndex','Length','Cursor'],cold=['DirectoryIndex','Id','PackageIndex','Length','Cursor']),unchangedBodies=['Read','Insert','ClearSlot','Dispose'],nativeAllocationEquivalenceClaimed=False)
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--write',action='store_true');a=p.parse_args();result=json.dumps(check(),indent=2)+'\n';f=E/'shared-delta.json'
 if a.write:f.write_text(result)
 elif f.read_text()!=result:raise ValueError('shared after hash differs')
 print('PASS: exact approved cache delta reconstructs complete original source; one directory lookup core')
