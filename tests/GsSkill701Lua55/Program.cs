using Jianxia2.Server.GS.NativeSkill701;

int passed=0;
void Check(bool condition,string name){if(!condition)throw new Exception(name);Console.WriteLine($"PASS {++passed}: {name}");}
int Read(NewOwnedOriginalSkill701 owner,int offset)=>owner.NewTryReadKnownInt32(offset,out int value)?value:throw new Exception($"Unknown {offset:x}");
bool Throws<T>(Action action) where T:Exception{try{action();return false;}catch(T){return true;}}
using var owner=NewOwnedOriginalSkill701.NewAllocateUnpublished();
using var other=NewOwnedOriginalSkill701.NewAllocateUnpublished();
const int level=2*0x160,count=0x1d84+2*4,record=0x1dd8+2*0x5a0;
Check(Throws<InvalidOperationException>(()=>owner.NewContinueOriginal701Level2WithLua55()) && Read(owner,8)==0 && owner.NewCopyLuaQueryObservations().Length==0,
    "continuation requires actual held original script stop");
var prefix=owner.RecoveredLoadOriginal701Level2Prefix();
Check(prefix.NextSourcePc==0x6a6c8e && Read(owner,level+0xa4)==96 && Read(owner,count)==0 && Read(owner,level+0x98)==0,
    "real table-loaded owner begins with original range96 and empty L2 damage list");
var stop=owner.NewContinueOriginal701Level2WithLua55();
var queries=owner.NewCopyLuaQueryObservations();
Check(stop.State==NewSkill701LoadState.UnsupportedOriginalLevelNormalization && stop.NextSourcePc==0x6a712e &&
    queries.Length==7 && queries.Select(x=>x.Category).SequenceEqual(new[]{0,1,2,3,3,4,5}) &&
    queries.Select(x=>x.Index).SequenceEqual(new[]{1,1,1,1,2,1,1}) && queries.All(x=>x.Level==2),
    "actual bounded Lua5.5.1 executes seven queries in original six-category order");
const string vector="damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100";
Check(queries.Count(x=>x.OriginalNumericMinusOne)==6 && queries[3].CategoryName=="SKILL_MAGIC_DAMAGE_ATTRIB" &&
    queries[3].OriginalString==vector && !queries[3].OriginalNumericMinusOne,
    "unchanged original scripts produce exact L2 factor string and numeric minus-one terminators");
Check(Read(owner,count)==1 && Read(owner,record+0x3c)==10 && Read(owner,record+0x14+7*4)==100 &&
    new[]{0,1,2,3,4,5,6,8,9}.All(i=>Read(owner,record+0x14+i*4)==0) &&
    Read(owner,record)==0 && Read(owner,record+4)==0 && Read(owner,record+8)==0 && Read(owner,record+12)==100 && Read(owner,record+16)==100 &&
    Read(owner,record+0x40)==0 && Read(owner,record+0x44)==0,
    "recovered parser writes actual count, damage-name index10 and fifteen owned factor words");
Check(Read(owner,level+0xa4)==128 && Read(owner,level+0xe0)==0 && Read(owner,level+0x98)==0 &&
    !stop.OriginalLoaderReturned && !stop.ManagerCacheAdmitted,
    "original range postprocessing stops before manager-dependent normalization with loaded still zero");
Check(Throws<InvalidOperationException>(()=>owner.NewContinueOriginal701Level2WithLua55()) && Read(owner,count)==1 &&
    Read(owner,level+0xa4)==128 && Read(other,count)==0 && Read(other,8)==0 && other.NewCopyLuaQueryObservations().Length==0,
    "continuation cannot duplicate writes or mutate another fresh owner");
owner.Dispose();owner.Dispose();
Check(!owner.NewInspectOwnership().Held && owner.NewInspectOwnership().ReleaseCount==1 &&
    Throws<ObjectDisposedException>(()=>owner.NewContinueOriginal701Level2WithLua55()) &&
    Throws<ObjectDisposedException>(()=>owner.NewCopyLuaQueryObservations()),
    "release invalidates continuation and transcript view after private VM disposal");
Console.WriteLine($"TOTAL {passed}");
