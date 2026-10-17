using Jianxia2.Server.GS.NativeSkill701;

int passed = 0;
void Check(bool condition, string name) { if (!condition) throw new Exception(name); Console.WriteLine($"PASS {++passed}: {name}"); }
int Read(NewOwnedOriginalSkill701 owner, int offset) => owner.NewTryReadKnownInt32(offset, out int value) ? value : throw new Exception($"Unknown offset {offset:x}");
bool Throws<T>(Action action) where T : Exception { try { action(); return false; } catch (T) { return true; } }
using var skill = NewOwnedOriginalSkill701.NewAllocateUnpublished();
using var independent = NewOwnedOriginalSkill701.NewAllocateUnpublished();
var fresh = skill.NewInspectOwnership();
Check(fresh.Held && fresh.AllocationSize == 98576 && fresh.SourceVtableStart == 0x1c228a0 && fresh.SourceVptrAddressPoint == 0x1c228b0 &&
    fresh.TreeColor == 0 && fresh.EmptyTreeRoot && fresh.LeftIsOwnSentinel && fresh.RightIsOwnSentinel && fresh.TreeCount == 0 && fresh.ReleaseCount == 0,
    "actual fresh owner, source address point and empty owned sentinel tree");
Check(Read(skill, 8) == 0 && Read(skill, 0x98 + 2 * 0x160) == 0 && Read(skill, 0x180dc) == 0 &&
    !skill.NewTryReadKnownInt32(0, out _) && !skill.NewTryReadKnownInt32(0x180e0, out _) && !skill.NewTryReadKnownInt32(9, out _),
    "constructor-known zero region excludes native pointers and unwritten tree padding");
var stop = skill.RecoveredLoadOriginal701Level2Prefix();
Check(stop.State == NewSkill701LoadState.UnsupportedOriginalLuaScriptLookup && stop.NextSourcePc == 0x6a6c8e && !stop.OriginalLoaderReturned && !stop.ManagerCacheAdmitted &&
    skill.RecoveredTryReadHeaderSelector(0, out int id) && id == 701 && skill.RecoveredTryReadHeaderSelector(2, out int route) && route == 0 &&
    skill.RecoveredTryReadHeaderSelector(4, out int type) && type == 0 && !skill.RecoveredTryReadHeaderSelector(36, out _),
    "canonical 701 actual selector reads stop before unknown Lua and manager cache");
Check(Read(skill, 0x14) == 7 && Read(skill, 0x1c) == 0 && Read(skill, 0x24) == 2 && Read(skill, 0x30) == 2 && Read(skill, 0x34) == -1 &&
    Read(skill, 0x40) == 1 && Read(skill, 0x44) == 1 && Read(skill, 0x74) == 199 && Read(skill, 0x78) == 1 && Read(skill, 0x7c) == 1 &&
    Read(skill, 0x80) == 2 && Read(skill, 0x90) == 1000 && Read(skill, 0x3c) == 0,
    "static byte fields preserve original defaults, type split and state mask");
const int l2 = 2 * 0x160;
Check(Read(skill,l2+0x9c)==456 && Read(skill,l2+0xa4)==96 && Read(skill,l2+0xd8)==17 && Read(skill,l2+0xd0)==100 &&
    Read(skill,l2+0xdc)==0 && Read(skill,l2+0xd4)==100 && Read(skill,l2+0xec)==0 && Read(skill,l2+0x194)==1 &&
    Read(skill,l2+0x198)==0 && Read(skill,l2+0x19c)==6 && Read(skill,l2+0xb8)==0 && Read(skill,l2+0xa8)==1 && Read(skill,l2+0xac)==0 &&
    new[]{0x108,0x10c,0x110,0x118}.All(o=>Read(skill,l2+o)==-1),
    "original level2 fields, one-token radius and four minus-one defaults");
Check(skill.NewCopyPendingScriptBytes().AsSpan().SequenceEqual(Convert.FromHexString("5c7363726970745c736b696c6c5cc6d5cda8b9a5bbf75c6e7063c6d5cda8b9a5bbf72e6c7561")) &&
    Read(skill,l2+0x98)==0 && Read(skill,0x98+0x160)==0 && Read(skill,0x98+3*0x160)==0,
    "original GBK Lua path retained while loaded flag and unrelated levels remain zero");
Check(Throws<InvalidOperationException>(()=>skill.RecoveredLoadOriginal701Level2Prefix()) && Read(independent,8)==0 &&
    independent.NewInspectOwnership().Held && independent.NewCopyPendingScriptBytes().Length==0,
    "suspended call cannot replay and independently allocated owner is untouched");
skill.Dispose(); skill.Dispose();
var released = skill.NewInspectOwnership();
Check(!released.Held && released.ReleaseCount==1 && released.SourceVptrAddressPoint==0x1c22910 && released.EmptyTreeRoot &&
    !skill.NewTryReadKnownInt32(8,out _) && Throws<ObjectDisposedException>(()=>skill.RecoveredLoadOriginal701Level2Prefix()) &&
    Throws<ObjectDisposedException>(()=>skill.NewCopyPendingScriptBytes()),
    "empty-tree destructor/base transition releases exactly once and invalidates all byte access");
Console.WriteLine($"TOTAL {passed}");
