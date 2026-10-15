using System.Buffers.Binary;
using Jianxia2.Server.GS.CacheReset;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public const int NewPlayerCheckerOffset=0x5cf0;
    public const int NewPlayerCheckerExtent=0x1c0;
    private sealed partial class Player
    {
        private bool checkerConstructed { get=>data!.CheckerConstructed; set=>data!.CheckerConstructed=value; }
        private bool checkerOwnerBound { get=>data!.CheckerOwnerBound; set=>data!.CheckerOwnerBound=value; }
        // Opaque fixed-source function identities, never callable/native pointers.
        private static readonly ulong[] CheckerMethods=
            [0x5318ce,0x52fc68,0x52ff94,0x5302f8,0x5305e0,0x530a04,0x530fb6,0x53159a,0x5317c6,0x5317d4];
        private void ConstructCheckerStorage()
        {
            Live();if(checkerConstructed)throw new InvalidOperationException("NEW checker constructor cannot replay.");
            var view=bytes!.AsSpan(NewPlayerCheckerOffset,NewPlayerCheckerExtent);
            // 52f1e4: vector53920a (three null words), reset52f3a2(C,0),
            // memset first a0, ten function/adjustor pairs, final slot=0.
            Recovered_CheckerDataReset.Recovered_InitializeDataState(view);
            MarkCheckerDataWrites();
            view[..0xa0].Clear();Mark(NewPlayerCheckerOffset,0xa0,true);
            for(int i=0;i<CheckerMethods.Length;i++)
            {
                Put64(NewPlayerCheckerOffset+i*16,CheckerMethods[i]);
                Put64(NewPlayerCheckerOffset+i*16+8,0);
            }
            Put32(NewPlayerCheckerOffset+0xa0,0);
            checkerConstructed=true;
        }
        private void MarkCheckerDataWrites()
        {
            // Exact union of constructor vector + full DATA-reset stores.
            // Holes/padding and pending-pair payload are deliberately unknown.
            foreach(var (offset,length) in new (int,int)[]{(0xa0,4),(0xa8,0x1a),(0xc4,0x46),
                (0x10c,6),(0x114,0x1e),(0x134,0x18),(0x150,0x58),(0x1bc,1)})
                Mark(NewPlayerCheckerOffset+offset,length,true);
        }
        internal void BindCheckerOwnerForNewAdmission()
        {
            Live();if(!checkerConstructed||checkerOwnerBound||ConnectionRegistration is not null)
                throw new InvalidOperationException("NEW checker owner binding requires fresh unpublished Player storage.");
            // Original4dacd6 reaches52f3a2(C,P) at4dafa4 before NPC binding.
            // This Host admission mapping is explicitly NEW storage initialization:
            // it does not establish execution of that whole original reset path,
            // eligibility for Player4dc0c2, or permission to call/check/send.
            Recovered_CheckerDataReset.Recovered_ResetDataState(
                bytes!.AsSpan(NewPlayerCheckerOffset,NewPlayerCheckerExtent),Address);
            checkerOwnerBound=true;
        }
    }
}
