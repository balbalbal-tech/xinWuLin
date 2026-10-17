using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    public sealed partial class NativeTable5PairWorld
    {
        private NewOwnedSkill701Cache? newOriginalSkillCache;
        private bool newOriginalSkillInstallFaulted;
        /// <summary>NEW explicit one-shot experiment on this unpublished held source pair.
        /// The real cache, original row, pool lookup, root and FIFO are retained.</summary>
        public NewNpcSkill701InstallDisposition NewInstallOriginalTemplate701()
        {
            lock(registry.gate)
            {
                Live(false);ExactPool(sourceRoot);
                if(newOriginalSkillInstallFaulted)throw new InvalidOperationException("Original skill installation failed; pair is release-only.");
                //6b5856/6b355e relookup by the actual child+0 dword; no imported boolean proof.
                int index=unchecked((int)sourceRoot.ReadKnownDword(0x14d8));
                if(!ReferenceEquals(registry.playerPoolState!.AvatarNpcs.Resolve(index),sourceRoot))
                    throw new InvalidOperationException("Child index must resolve this exact held root in its actual NPC pool.");
                newOriginalSkillCache??=NewOwnedSkill701Cache.NewCreateUnpublished701Only();
                try{return sourceAuthority.NewInstallNativeOriginal701(this,newOriginalSkillCache);}
                catch{newOriginalSkillInstallFaulted=true;throw;}
            }
        }
        public NewNpcSkill701Inspection InspectOriginalSkill701()
        {lock(registry.gate){Live(false);ExactPool(sourceRoot);return sourceAuthority.NewInspectNativeOriginal701(this);}}
    }
}
public sealed partial class FiniteWalkAuthority
{
    internal NewNpcSkill701InstallDisposition NewInstallNativeOriginal701(NewMobileRuntimeRegistry.NativeTable5PairWorld pair,NewOwnedSkill701Cache cache)
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            if(heldRoot is null||metric is not null||!ReferenceEquals(pair,nativeTable5Pair))
                throw new InvalidOperationException("Actual bound unpublished source pair required.");
            if(revision==long.MaxValue)throw new OverflowException("Revision exhausted before original skill install.");
            var result=heldRoot.NewInstallHeldOriginal701(owner,cache);
            if(result==NewNpcSkill701InstallDisposition.Installed){pending=null;revision++;}
            return result;
        }
    }
    internal NewNpcSkill701Inspection NewInspectNativeOriginal701(NewMobileRuntimeRegistry.NativeTable5PairWorld pair)
    {
        lock(state.Gate)
        {
            RequireLiveHeldBinding();
            if(heldRoot is null||metric is not null||!ReferenceEquals(pair,nativeTable5Pair))throw new InvalidOperationException("Exact source pair required.");
            return heldRoot.NewInspectHeldOriginal701(owner);
        }
    }
}
