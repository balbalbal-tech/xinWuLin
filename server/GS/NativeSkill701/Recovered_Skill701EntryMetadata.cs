namespace Jianxia2.Server.GS.NativeSkill701;
public sealed partial class NewOwnedSkill701Cache
{
    // The actual callee's KSkill+8 and this same owner's metadata+30 are paired.
    // A foreign borrowed identity cannot use this manager as a detached projection.
    public bool NewTryReadOriginal701EntryMetadata(NewBorrowedSkill701 view,out int id,out int index,out int maxExpand)
    {
        lock(gate)
        {
            RequireHeld();id=0;index=-1;maxExpand=-1;
            if(!ReferenceEquals(view,borrowed)||view is null||!view.NewTryReadKnownInt32(8,out id)||id!=701)return false;
            index=inputs.Find(id);
            if(index!=inputs.OriginalIndex701)return false;
            maxExpand=inputs.MaxExpand701(id);return true; //6a0800 ->5d71b8(...,true), metadata+30
        }
    }
}
