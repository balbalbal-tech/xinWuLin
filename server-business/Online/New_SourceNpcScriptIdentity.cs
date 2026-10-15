using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileWorldRegions;
namespace Jianxia2.BusinessHost;

// NEW cross-version pairing. The original CreateNpc return value is passed to
// SetNpcScript; neither mobile prototype1449 nor GS template category6 is a
// recovered root kind, script hash, or original native pool index.
internal sealed class New_SourceNpcScriptIdentity
{
    internal const string SourceCommit="5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string CreationBlob="26e3f989b54f5ad4ca2ca7d38303f9180d98a5a7";
    internal const string ScriptBlob="9d1d8115ab55358d39b7bd02e52681e77f9e9248";
    internal string TemplateName=>"村中少年";
    internal string Name=>"李丰收";
    internal string ScriptPath=>@"\script\中原二区\成都\npc\收耕学习.lua";
    internal int SourceMap=>100;
    internal int SourceScriptX=>1607;
    internal int SourceScriptY=>2970;
    internal object CreationIdentity {get;}
    private readonly New_CanonicalCreatureState creature;
    internal uint ScriptId => creature.ReadFixedLearningSourceScriptId();
    internal void ValidateCurrentBinding()
    {
        if(!ReferenceEquals(creature.CreationIdentity,CreationIdentity) || ScriptId!=0x4d26ea8f)
            throw new InvalidOperationException("learning_npc_source_binding_changed");
    }
    private New_SourceNpcScriptIdentity(New_CanonicalCreatureState creature,object creation)
    {this.creature=creature;CreationIdentity=creation;}
    internal static New_SourceNpcScriptIdentity? Bind(New_CanonicalCreatureState creature,InstGuid instance,New_MobileWorldRegionOwner? world)
    {
        if(creature.Guid.Uid!=24860)return null;
        var state=creature.Capture();
        if(instance.MapId!=25||world is null||world.IsRetired||world.Descriptor.MapId!=100||
           state.Configuration.PrototypeId!=1449||state.Configuration.ModelId!=4134||state.Configuration.Name!="李丰收")
            throw new InvalidDataException("learning_npc_source_binding");
        creature.BindFixedLearningSourceScript();
        var binding=new New_SourceNpcScriptIdentity(creature,state.CreationIdentity);
        binding.ValidateCurrentBinding();
        return binding;
    }
}
