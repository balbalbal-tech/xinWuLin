namespace Jianxia2.BusinessHost.ActiveSkills;

// Only the already-published Jiaye child scripts at level 2. This runs the bounded
// C# literal evaluator, not Lua. Resource hashes are delivery evidence, not runtime gates.
internal static class ConfiguredJiayeLevelTwo
{
    private static readonly Lazy<byte[]> Helper=new(()=>Read("OrdinaryJiaye.LevelHelper"));
    private static readonly IReadOnlyDictionary<int,Lazy<SourceChildStageParameters>> Children=
        new[]{179,180}.ToDictionary(id=>id,id=>new Lazy<SourceChildStageParameters>(()=>
        {
            var source=SourceSkillConfiguration.Current.Require(id);
            if(source.MaxLevel is not{} maximum||maximum<2)throw new InvalidDataException("jiaye_l2_source_level");
            var bytes=Read(id==179?"OrdinaryJiaye.ChildSource":"OrdinaryJiaye.ReplacementSource");
            return SourceChildStageParameters.Compile(id,SourceSkillLiteralReader.ReadLevel(Helper.Value,bytes,2,maximum));
        }));
    private static byte[] Read(string name)
    {
        using var stream=typeof(ConfiguredJiayeLevelTwo).Assembly.GetManifestResourceStream(name)
            ??throw new InvalidDataException("jiaye_l2_resource_missing");
        using var bytes=new MemoryStream();stream.CopyTo(bytes);return bytes.ToArray();
    }
    internal static LuohanSourceRow Create(int source,int level)
    {
        if(level!=2||!Children.TryGetValue(source,out var child))throw new NotSupportedException("jiaye_l2_child_domain");
        return SourceConfiguredSkillRowFactory.Child(source,level,child.Value,ConfiguredSkillTableParameters.Require(source,level));
    }
}
