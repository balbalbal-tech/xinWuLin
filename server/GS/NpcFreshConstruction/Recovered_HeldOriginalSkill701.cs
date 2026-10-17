using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.Actors;

public enum NewNpcSkill701InstallDisposition { Installed, UnsupportedRepeatedInstallation }
public readonly record struct NewNpcSkill701Write(uint SourcePc,int NpcOffset,int Width,ulong Bits);
public sealed record NewNpcSkill701Inspection(object RootLifetime,object? MapEntryLifetime,int ChildOwnerIndex,int IndexCount,
    int MapCount,int MapSlot,int SlotId,byte BaseLevel,byte EffectiveLevel,byte SlotFlag,int?[] AiIds,int?[] AiLevels,int?[] AiWeights,
    bool RootMapReferencesMatch,NewBorrowedSkill701? Skill,NewNpcSkill701Write[] Writes);

public sealed partial class Recovered_NpcFreshConstruction
{
    private bool newSkill701Attempted,newSkill701Installed;
    private NewBorrowedSkill701? newSkill701View;
    private readonly List<NewNpcSkill701Write> newSkill701Writes=[];
    internal NewNpcSkill701InstallDisposition NewInstallHeldOriginal701(object owner,NewOwnedSkill701Cache cache)
    {
        NewAssertAuthority(owner);ArgumentNullException.ThrowIfNull(cache);
        if(newSkill701Attempted)return NewNpcSkill701InstallDisposition.UnsupportedRepeatedInstallation; //NEW one-shot boundary;6b395a not recovered.
        if(newTable5Template is null||!NewSourceTable5TemplateCapability.IsCanonical(newTable5Template)||CurrentKindAt15c!=0||
            CurrentIndexAt0c<=0||ReadKnownDword(0x14d8)!=(uint)CurrentIndexAt0c||!ReferenceEquals(CurrentOwnerAt118,this)||
            (ReadKnownDword(0x138)&0x200)!=0||queue.OwnedRawQueue.Count!=0||ReadKnownDword(0xef8)!=0||ReadKnownDword(0xefc)!=0)
            throw new NotSupportedException("Canonical held ordinary root, exact child index and source nonplayer flag required.");
        var child=child14d8??throw new InvalidOperationException("Missing actual child14d8 owner.");child.NewRequireFreshSkillIndex();
        for(int o=0x14d8+0x34;o<0x14d8+0x234;o++)
        {var b=ReadCurrent(o);if(!b.IsKnown||b.Value!=0)throw new NotSupportedException("Original fresh slot bytes required.");}
        if(!IsKnownNull(0x14d8+0x248+0x10)||ReadKnownDword(0x14d8+0x244)!=0||ReadKnownDword(0x14d8+0x248+0x28)!=0)
            throw new InvalidOperationException("Actual root map/index view is not fresh.");
        var skills=newTable5Template.CopyOriginalSkillSlots();
        if(skills.Length!=4||skills[0]!=new OriginalTable5SkillSlot(701,2,100)||skills.Skip(1).Any(x=>x!=default))
            throw new NotSupportedException("Only original first701/L2 and three empty template slots are recovered.");
        currentReferences.EnsureCapacity(currentReferences.Count+3);newSkill701Writes.EnsureCapacity(20);
        newSkill701Attempted=true; //NEW fail-stop, never replay partial source writes after an exception.
        //5adcbb ->6b2ea7 ->6c0140: load from the actual held cache before touching slots/map.
        if(cache.NewGetOriginal(skills[0].SkillId,skills[0].Level,out var view)==NewSkill701CacheResult.UnsupportedDomain||view is null||
            !view.NewTryReadKnownInt32(8,out int id)||id!=701||!view.NewTryReadKnownInt32(0x18,out int type)||type!=0||
            !view.NewTryReadKnownInt32(0x10,out int route)||route!=0||!view.NewTryReadKnownInt32(0x98+2*0x160,out int loaded)||loaded!=1)
            throw new NotSupportedException("Original loaded ordinary type0/route0 KSkill identity required.");
        var entry=child.NewInsertOriginal701Default(); //6b340c operator[] default0.
        foreach(int relative in new[]{0x10,0x18,0x20})
        {
            int offset=0x14d8+0x248+relative;currentReferences[offset]=entry;
            for(int i=0;i<8;i++)WriteCurrent(offset+i,new(offset+i,true,null,"NEW.original701.map.entry",0));
        }
        //Current root map view refers to the SAME NEW owned entry used for lookup and assignment.
        Write(0x4fc5b7,0x14d8+0x248+0x28,8,1);
        int slot=child.NewPeekFirstOriginalIndex(); //6b3470; count still0.
        if(slot!=1)throw new NotSupportedException("Only the actual fresh first index is supported.");
        Write(0x6b34a2,0x14d8+0x34+slot*8,4,unchecked((uint)skills[0].SkillId));
        Write(0x6b34c2,0x14d8+0x38+slot*8,1,unchecked((byte)skills[0].Level));
        Write(0x6b34e1,0x14d8+0x3b+slot*8,1,1);
        child.NewCommitFirstOriginalIndex(slot);Write(0xf6121f,0x14d8+0x244,4,(uint)child.SourceCountAt244);
        child.NewAssignOriginal701Slot(slot); //6b351e operator[],6b3529 slot assignment.
        if(child.NewReadOriginal701Map().Slot!=slot)throw new InvalidOperationException("Original map lookup lost committed slot.");
        //Same-pool resolution is checked by the pair caller under its owner gate before entry.
        //5ffb94 calls4b9eee: actual flags138 &200==0 =>null Player. Not a kind-based inference.
        //6b589e modifier0;6c3fbc(nullPlayer) returns-1 at6c3fe4;5d816b signed min(-1,base+0).
        int effective=Math.Min(-1,checked((int)skills[0].Level));
        Write(0x6b590e,0x14d8+0x39+slot*8,1,unchecked((byte)effective));
        //type0 skips6a2804; same nonplayer root skips notifications and6b3819 returns1.
        //5ad3f6 then publishes four AI tuples; effective slot byte is NOT AI levelF3C.
        for(int i=0;i<skills.Length;i++)
        {
            var s=skills[i];bool empty=s.SkillId==0||s.Level==0;
            Write(empty?0x5adc38u:0x5adce6u,0xf2c+4*i,4,empty?0:unchecked((uint)(int)s.SkillId));
            Write(empty?0x5adc51u:0x5add11u,0xf3c+4*i,4,empty?0:unchecked((uint)(int)s.Level));
            Write(empty?0x5adc6au:0x5add3au,0xf4c+4*i,4,empty?0:unchecked((uint)(int)s.Weight));
        }
        newSkill701View=view;newSkill701Installed=true;return NewNpcSkill701InstallDisposition.Installed;
        void Write(uint pc,int offset,int width,ulong bits)
        {NewFiniteScalar(owner,offset,width,bits);newSkill701Writes.Add(new(pc,offset,width,bits));}
    }
    internal NewNpcSkill701Inspection NewInspectHeldOriginal701(object owner)
    {
        NewAssertAuthority(owner);var child=child14d8??throw new InvalidOperationException("Missing actual child.");
        var m=child.NewReadOriginal701Map();int slot=m.Slot;
        int D(int offset)=>unchecked((int)ReadKnownDword(offset));
        int? KnownD(int offset)=>NewTryReadScalar(owner,offset,4,out var bits)?unchecked((int)bits):null;
        byte B(int offset){var b=ReadCurrent(offset);return b.IsKnown&&b.Value is{} v?v:throw new InvalidOperationException("Unknown source slot byte.");}
        bool same=newSkill701Installed?m.Entry is not null&&new[]{0x10,0x18,0x20}.All(o=>currentReferences.TryGetValue(0x14d8+0x248+o,out var e)&&ReferenceEquals(e,m.Entry)):
            m.Entry is null&&IsKnownNull(0x14d8+0x248+0x10);
        if(D(0x14d8+0x244)!=child.SourceCountAt244||D(0x14d8+0x248+0x28)!=m.Count)
            throw new InvalidOperationException("Root and actual child map/index views differ.");
        return new(this,m.Entry,D(0x14d8),child.SourceCountAt244,m.Count,slot,D(0x14d8+0x34+slot*8),B(0x14d8+0x38+slot*8),
            B(0x14d8+0x39+slot*8),B(0x14d8+0x3b+slot*8),Enumerable.Range(0,4).Select(i=>KnownD(0xf2c+4*i)).ToArray(),
            Enumerable.Range(0,4).Select(i=>KnownD(0xf3c+4*i)).ToArray(),Enumerable.Range(0,4).Select(i=>KnownD(0xf4c+4*i)).ToArray(),same,newSkill701View,newSkill701Writes.ToArray());
    }
}
