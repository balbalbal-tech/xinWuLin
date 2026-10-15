using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Server.GS.WalkStep;

// NEW immutable type-map projection of a verified, fixed original resource set.
// This is not a native SkillManager or a skill execution/level/script loader.
internal sealed class NewActualSkillTypeCatalog
{
    private readonly Dictionary<int,int> types;
    private static readonly Lazy<NewActualSkillTypeCatalog> fixedCatalog=new(LoadFixed);
    internal static NewActualSkillTypeCatalog Fixed=>fixedCatalog.Value;
    private NewActualSkillTypeCatalog(Dictionary<int,int> types){this.types=types;}
    internal int Lookup(short actualSignedWord)=>types.TryGetValue(actualSignedWord,out int type)?type:-1;
    private static byte[] ReadVerified(string name,int size,string digest)
    {
        using var stream=typeof(NewActualSkillTypeCatalog).Assembly.GetManifestResourceStream("QueuedSkillCatalog."+name+".gbk.base64")
            ??throw new InvalidDataException("Required fixed skill resource missing: "+name);
        using var reader=new StreamReader(stream,Encoding.ASCII);
        byte[] bytes=Convert.FromBase64String(reader.ReadToEnd());
        if(bytes.Length!=size || !Convert.ToHexString(SHA256.HashData(bytes)).Equals(digest,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Fixed original skill resource hash mismatch: "+name);
        return bytes;
    }
    private static NewActualSkillTypeCatalog LoadFixed()
    {
        // Original6BED47/99/EB opens all three before entering the skills rows.
        // Retain those real resources and verify them; do not claim their life-
        // skill execution machinery has been initialized by this projection.
        byte[] bytes=ReadVerified("skills",470245,"6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5");
        _=ReadVerified("skills_compose",1702,"9c846c5c9ba6836932f68b96fa81bd8a03a1444d874f92bbf1534bc77d56ea25");
        _=ReadVerified("skills_gather",1826,"1902347f6f2cf86cd2fb4c65b162be927ee8aae11e8db6ed0251ce86c8332927");
        // Latin1 preserves bytes. Only verified ASCII column labels/numbers and
        // TAB/CRLF are interpreted; no Chinese text or scripts are decoded/run.
        string[] lines=Encoding.Latin1.GetString(bytes).Split("\r\n",StringSplitOptions.None);
        if(lines.Length!=2897 || lines[^1].Length!=0)throw new InvalidDataException("Unexpected fixed skills row layout.");
        string[] header=lines[0].Split('\t');
        int idColumn=Array.IndexOf(header,"ID"),typeColumn=Array.IndexOf(header,"Type");
        if(header.Length!=61 || idColumn!=0 || typeColumn!=7)throw new InvalidDataException("Unexpected fixed skills header.");
        var result=new Dictionary<int,int>();
        for(int row=1;row<lines.Length-1;row++)
        {
            string[] cells=lines[row].Split('\t');
            if(cells.Length!=header.Length)throw new InvalidDataException("Incomplete fixed skills row.");
            // Every ID/Type cell in the verified snapshot is signed-decimal ASCII.
            // This finite parser intentionally does not invent native parsing of
            // arbitrary malformed files or accept caller-selected resource sets.
            int id=Decimal(cells[idColumn]),rawType=Decimal(cells[typeColumn]);
            int type=rawType%100; //6BEFF3..6BF019: signed remainder before range test
            if(id<=0 || id>65535 || type < -1 || type>50)continue; //6BF01F..6BF04A
            if(type==-1)type=0; //6BF3A8, before map[ID]=index at6BFA16..28
            result[id]=type; // Later accepted duplicate ID replaces earlier type.
        }
        if(result.Count!=2895)throw new InvalidDataException("Unexpected fixed skills accepted map size.");
        return new(result);
    }
    private static int Decimal(string value)
    {
        int start=value.StartsWith("-",StringComparison.Ordinal)?1:0;
        if(start==value.Length || value.AsSpan(start).IndexOfAnyExceptInRange('0','9')>=0)
            throw new InvalidDataException("Nondecimal fixed skill value.");
        return int.Parse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture);
    }
}

// The lookup capability is bound to the exact current held root and authority.
internal sealed class NewFixedSkillTypeDomain
{
    private readonly object exactRoot,exactAuthority;
    private readonly NewActualSkillTypeCatalog catalog;
    internal NewFixedSkillTypeDomain(object root,object authority)
    {exactRoot=root;exactAuthority=authority;catalog=NewActualSkillTypeCatalog.Fixed;}
    internal bool TryLookup(object root,object authority,short currentId,out int type)
    {
        type=default;
        if(!ReferenceEquals(exactRoot,root)||!ReferenceEquals(exactAuthority,authority))return false;
        type=catalog.Lookup(currentId);return true;
    }
}
