namespace Jianxia2.Server.GS.Actors;
public sealed partial class Recovered_NpcFreshConstruction
{
    internal void NewResetOriginal701TargetPrefix(object owner,Action<NewNpc701AdmissionStep> mark)
    {
        NewAssertAuthority(owner);
        if(!NewHasInstalledOriginal701(owner)||CurrentKindAt15c!=0)throw new InvalidOperationException("Actual held NPC701 required.");
        NewFiniteScalar(owner,0x13c0,1,0);mark(new(0x5d76b1,"TargetWrite",0x13c0,1,0)); //5b8ad2 ->5d769c
        if(!NewTryReadScalar(owner,0x13c0,1,out var v)||v!=0)throw new InvalidOperationException("Target prefix write lost root view.");
    }
    internal bool NewInitializeOriginal701TargetBytes(object owner,Action<NewNpc701AdmissionStep> mark)
    {
        NewAssertAuthority(owner);
        if(!NewTryReadScalar(owner,0x1441,1,out var initialized))return false;
        mark(new(0x5b8c23,"SourceRead",0x1441,1,initialized));
        if(initialized!=0)return true;
        void Write(uint pc,int at,byte value)
        {
            NewFiniteScalar(owner,at,1,value);mark(new(pc,"TargetWrite",at,1,value));
            if(!NewTryReadScalar(owner,at,1,out var v)||v!=value)throw new InvalidOperationException("Target byte write lost root view.");
        }
        if(!NewTryReadScalar(owner,8,4,out var uid))return false;
        mark(new(0x5b8c35,"SourceRead",8,4,uid));
        //5b8c38 sign-extends low byte,5d7612 stores that same byte. No random call here.
        Write(0x5d7630,0x1440,unchecked((byte)uid));Write(0x5d75bd,0x1441,1);Write(0x5d75c7,0x1442,1);
        if(!NewTryReadScalar(owner,8,4,out uid))return false;
        mark(new(0x5b8c58,"SourceRead",8,4,uid));Write(0x5b8c64,0x1443,unchecked((byte)uid));return true;
    }
}
