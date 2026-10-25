namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class ConfiguredLearningExperience
{
    internal const string LuohanTeacherSha256="38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3";
    internal const string Existing1228TeacherSha256="dade0a4b34c7c095f5888fd2120bf0a4fb9add8a911ed1c5a8f6fe48fd3863e7";
    private static readonly Lazy<SourceLearningExperienceParameters> LuohanValue=new(()=>Read(35,"luohan35.source.base64",LuohanTeacherSha256,true));
    private static readonly Lazy<SourceLearningExperienceParameters> Existing1228Value=new(()=>Read(1228,"teacher.lua",Existing1228TeacherSha256,false));
    internal static SourceLearningExperienceParameters Luohan=>LuohanValue.Value;
    internal static SourceLearningExperienceParameters Existing1228=>Existing1228Value.Value;
    private static SourceLearningExperienceParameters Read(int source,string file,string sha,bool base64)
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources","teacher");
        byte[] teacher=ReadBounded(Path.Combine(root,file),65536),helper=ReadBounded(Path.Combine(root,"skill_tree.lua"),16384);
        if(base64)teacher=Convert.FromBase64String(System.Text.Encoding.ASCII.GetString(teacher));
        var value=SourceLearningExperienceParameters.Parse(teacher,helper,sha,source);
        if(value.MaximumLevel!=(source==35?7:8))throw new InvalidDataException("learning_experience_existing_maximum");
        return value;
    }
    private static byte[] ReadBounded(string path,int maximum)
    {
        using var input=File.OpenRead(path);using var memory=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=input.Read(buffer,0,buffer.Length))!=0)
        {if(memory.Length+count>maximum)throw new InvalidDataException("learning_experience_file_budget");memory.Write(buffer,0,count);}
        return memory.ToArray();
    }
}
