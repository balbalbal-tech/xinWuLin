using Jianxia2.Server.GS.PlayerCallbackBinding;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        private bool saveOwnerBound { get=>data!.SaveOwnerBound; set=>data!.SaveOwnerBound=value; }
        private void ConstructSaveOwnerStorage()
            =>Recovered_PlayerCallbackBinding.InitializeAt51eba8(checked(Address+0x47120),new SaveOwnerMemory(this,null));
        internal void BindSaveOwnerForNewAdmission(Func<uint> freshFrame)
        {
            ArgumentNullException.ThrowIfNull(freshFrame);Live();
            if(saveOwnerBound||ConnectionRegistration is not null)
                throw new InvalidOperationException("NEW save-owner binding requires fresh unpublished Player.");
            // Explicit NEW pool admission mapping of original51ebd0. It is not
            // proof that all4dacd6 ran or that51ec10 may execute. Owner store
            // precedes the mandatory fresh actual Core.Frame read, even on failure.
            Recovered_PlayerCallbackBinding.BindAt51ebd0(checked(Address+0x47120),Address,new SaveOwnerMemory(this,freshFrame));
            saveOwnerBound=true;
        }
        private sealed class SaveOwnerMemory(Player owner,Func<uint>? freshFrame):IExternal_PlayerBindingMemory
        {
            // Opaque NEW alias for the actual Host Core frame provider, not a
            // native/global allocation, queue, or default-filled memory source.
            private const ulong CoreAlias=0x7f00000000000000;
            public ulong Read64(ulong address){owner.Live();return address==Recovered_PlayerPreCheckerCallbacks.GlobalVariableGot
                ?CoreAlias:owner.ReadAbsolute(address,8);}
            public uint Read32(ulong address){owner.Live();return address==CoreAlias+0x1c
                ?(freshFrame??throw new InvalidOperationException("NEW current Core frame unavailable."))()
                :checked((uint)owner.ReadAbsolute(address,4));}
            private int Offset(ulong address,int width)
            {
                if(address<owner.Address||address>checked(owner.Address+(ulong)NewPlayerRepresentedExtent-(ulong)width))
                    throw new ArgumentOutOfRangeException(nameof(address));
                return checked((int)(address-owner.Address));
            }
            public void Write32(ulong address,uint value)=>owner.Put32(Offset(address,4),value);
            public void Write64(ulong address,ulong value)=>owner.Put64(Offset(address,8),value);
        }
    }
}
