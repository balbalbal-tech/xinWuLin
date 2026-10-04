namespace Jianxia2.Server.GS.PackageMemberCache;

public sealed partial class New_OwnedPackageMemberCache
{
 // Only the normal-flow VFS assembly can allocate closed descriptor storage. It is not an open token.
 internal Recovered_CachedPackageMember New_CreateClosedDescriptor()
 {lock(Gate){Live();return new(this,0,0,-1,0,0);}}
 internal bool Recovered_FindIntoAtF82938(int packageIndex,uint id,Recovered_CachedPackageMember destination)
 {
  lock(Gate)
  {
   Member(destination);if(packageIndex<0||packageIndex>=archives!.Length)throw new ArgumentOutOfRangeException(nameof(packageIndex));
   if(id==0)return false;
   return FindMemberCore(packageIndex,id,destination) is not null;
  }
 }
 // One actual Find/cache/directory algorithm. Legacy allocation remains after lookup, as before.
 Recovered_CachedPackageMember? FindMemberCore(int packageIndex,uint id,Recovered_CachedPackageMember? destination)
 {
  int hint=Find(id,-1);
  if(destination is not null)destination.Hint=checked((short)hint); // f82987, including directory miss.
  At("metadata-lookup");
  if(hint>=0)
  {
   var s=slots[hint];
   if(destination is null)return new(this,id,checked((short)hint),checked((short)s.PackageIndex),s.DirectoryIndex,s.Length);
   destination.Id=id;At("metadata-hot-id",destination);
   destination.PackageIndex=checked((short)s.PackageIndex);At("metadata-hot-package",destination);
   destination.DirectoryIndex=s.DirectoryIndex;At("metadata-hot-directory",destination);
   destination.Length=s.Length;At("metadata-hot-length",destination);
   destination.Cursor=0;At("metadata-hot-cursor",destination);return destination;
  }
  var archive=archives![packageIndex];if(!archive.TryFind(id,out var entry))return null;
  int directory=archive.Entries.IndexOf(entry);
  if(destination is null)return new(this,id,-1,checked((short)packageIndex),directory,entry.DecodedSize);
  destination.DirectoryIndex=directory;At("metadata-cold-directory",destination);
  destination.Id=id;At("metadata-cold-id",destination);
  destination.PackageIndex=checked((short)packageIndex);At("metadata-cold-package",destination);
  destination.Length=entry.DecodedSize;At("metadata-cold-length",destination);
  destination.Cursor=0;At("metadata-cold-cursor",destination);return destination;
 }
}
