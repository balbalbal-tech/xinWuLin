using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Finite teacher-table data + the pinned get_learn_need_exp formula only.
// No Lua execution, prerequisites or learning admission. Level interpolation
// uses the separately recovered finite numeric native LinearValue contract.
internal sealed record SourceLearningExperienceParameters(int MaximumLevel,int BaseExperience,int IncrementExperience)
{
    private NativeLinearPoint[] LearningLevelPoints { get; init; }=[];
    internal int RequiredPlayerLevel(int nextLevel)
    {
        if(nextLevel<1||nextLevel>MaximumLevel)throw new ArgumentOutOfRangeException(nameof(nextLevel));
        float? value=NativeLinearValue.Evaluate(nextLevel,LearningLevelPoints);
        // Existing admitted teacher curves are integral. Do not silently floor,
        // ceil or admit a fractional/absent result if source coverage changes.
        if(value is not float result||result<0||result>int.MaxValue||result!=MathF.Truncate(result))
            throw new InvalidDataException("learning_level_existing_integral_domain");
        return checked((int)result);
    }
    internal const string HelperSha256="e00f08664e7e00b68f30326e767edbf6db5038b469599fc05ca36317847db361";
    internal long Cost(int currentLevel)
    {
        if(currentLevel<0||currentLevel>=MaximumLevel)throw new ArgumentOutOfRangeException(nameof(currentLevel));
        // n(n-1) is even for integer n, including unlearned n=0. Thus source
        // floor(base+(n-1)*n*increment/2) is exact here without floating rounding.
        return checked(BaseExperience+(currentLevel-1L)*currentLevel*IncrementExperience/2);
    }
    internal static SourceLearningExperienceParameters Parse(byte[] teacher,byte[] helper,string teacherSha256,int sourceSkillId)
    {
        ArgumentNullException.ThrowIfNull(teacher);ArgumentNullException.ThrowIfNull(helper);
        if(teacher.Length is <1 or >65536||helper.Length is <1 or >16384||sourceSkillId<=0)
            throw new InvalidDataException("learning_experience_source_budget");
        if(Convert.ToHexString(SHA256.HashData(teacher)).ToLowerInvariant()!=teacherSha256||
            Convert.ToHexString(SHA256.HashData(helper)).ToLowerInvariant()!=HelperSha256)
            throw new InvalidDataException("learning_experience_source_identity");
        string text=Regex.Replace(Encoding.Latin1.GetString(teacher),@"--[^\r\n]*","",RegexOptions.None,TimeSpan.FromSeconds(1));
        var starts=Regex.Matches(text,@"(?m)^\s*\["+sourceSkillId.ToString(CultureInfo.InvariantCulture)+@"\]\s*=\s*\{",RegexOptions.None,TimeSpan.FromSeconds(1));
        if(starts.Count!=1)throw new InvalidDataException("learning_experience_skill_entry");
        int begin=starts[0].Index+starts[0].Length,position=begin,depth=1;
        for(;position<text.Length&&depth>0;position++){if(text[position]=='{')depth++;else if(text[position]=='}')depth--;if(depth>3)throw new InvalidDataException("learning_experience_table_depth");}
        if(depth!=0)throw new InvalidDataException("learning_experience_unclosed_table");
        string body=text[begin..(position-1)];
        var entries=Regex.Matches(body,@"(levelless|\[[1-9][0-9]*\])\s*=\s*\{([^{}]*)\}",RegexOptions.None,TimeSpan.FromSeconds(1));
        int consumed=0;int[]? definition=null;var points=new Dictionary<int,int[]>();
        foreach(Match entry in entries)
        {
            if(body[consumed..entry.Index].Any(c=>!char.IsWhiteSpace(c)&&c!=','))throw new InvalidDataException("learning_experience_unknown_entry");
            consumed=entry.Index+entry.Length;
            string array=entry.Groups[2].Value.Trim();if(array.EndsWith(','))array=array[..^1];
            var parts=array.Split(',');
            if(parts.Length is <1 or >32)throw new InvalidDataException("learning_experience_point_budget");
            var values=new int[parts.Length];
            for(int i=0;i<parts.Length;i++)
            {string value=parts[i].Trim();if(!int.TryParse(value,NumberStyles.None,CultureInfo.InvariantCulture,out values[i])||values[i].ToString(CultureInfo.InvariantCulture)!=value)throw new InvalidDataException("learning_experience_integer");}
            if(entry.Groups[1].Value=="levelless")
            {if(definition is not null)throw new InvalidDataException("learning_experience_duplicate_definition");definition=values;}
            else
            {int key=int.Parse(entry.Groups[1].Value[1..^1],CultureInfo.InvariantCulture);if(values.Length!=4||!points.TryAdd(key,values))throw new InvalidDataException("learning_experience_point_shape");}
        }
        if(body[consumed..].Any(c=>!char.IsWhiteSpace(c)&&c!=',')||definition is not {Length:>=3}||definition[0] is <1 or >32||definition[1]>14||definition.Length!=3+2*definition[1]||definition[2] is not(0 or 1)||points.Count!=definition[0]||
            !Enumerable.Range(1,points.Count).All(points.ContainsKey)||points[1][0]!=1||points.Count>1&&points[2][0]!=2)
            throw new InvalidDataException("learning_experience_keypoints");
        for(int i=2;i<=points.Count;i++)if(points[i][0]<=points[i-1][0])throw new InvalidDataException("learning_experience_level_order");
        int maximum=points[points.Count][0];if(maximum is <1 or >1000)throw new InvalidDataException("learning_experience_maximum");
        return new(maximum,points[1][2],points.TryGetValue(2,out var second)?second[2]:0)
        {LearningLevelPoints=Enumerable.Range(1,points.Count).Select(i=>new NativeLinearPoint(points[i][0],points[i][1])).ToArray()};
    }
}
