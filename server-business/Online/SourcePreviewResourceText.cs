using System.Globalization;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost;

// Data-only resource readers. Never execute Lua or interpret its runtime switches/triggers.
internal static class SourcePreviewResourceText
{
    private static readonly Encoding Gbk=CreateGbk();
    private static readonly Encoding Utf8=new UTF8Encoding(false,true);
    private static Encoding CreateGbk(){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);}
    internal static byte[] Read(string path,int maximum)
    {
        if(!Path.IsPathFullyQualified(path))throw Bad("absolute_path");
        using var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(stream.Length is <1||stream.Length>maximum)throw Bad("input_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw Bad("input_changed");return bytes;
    }
    internal static string Decode(ReadOnlySpan<byte> raw)
    {
        bool utf8=raw.StartsWith(new byte[]{239,187,191});if(utf8)raw=raw[3..];
        if(raw.IsEmpty||raw.IndexOf(new byte[]{239,187,191})>=0)throw Bad("embedded_or_repeated_bom");
        try
        {
            string text=(utf8?Utf8:Gbk).GetString(raw);
            if(text.Contains('\uFEFF')||text.Contains('\0'))throw Bad("text_control_or_bom");
            // Legacy unmarked GS resources remain GBK. A BOM explicitly selects strict UTF-8.
            // Every accepted character must round-trip losslessly to the existing GS cell domain.
            byte[] canonical=Gbk.GetBytes(text);if(Gbk.GetString(canonical)!=text)throw Bad("text_roundtrip");
            if(!utf8&&!canonical.AsSpan().SequenceEqual(raw))throw Bad("legacy_encoding_roundtrip");
            return text;
        }
        catch(DecoderFallbackException e){throw new InvalidDataException("source_preview_text_encoding",e);}
        catch(EncoderFallbackException e){throw new InvalidDataException("source_preview_text_encoding",e);}
    }
    internal static byte[][] Rows(byte[] raw,int width)
    {
        string text=Decode(raw);if(!text.EndsWith('\n'))throw Bad("table_trailing_row");
        string[] lines=text.Split('\n');var rows=new List<byte[]>(lines.Length-1);string[]? header=null;long total=0;
        for(int i=0;i<lines.Length-1;i++)
        {
            string line=lines[i];if(line.EndsWith('\r'))line=line[..^1];
            if(line.Any(c=>char.IsControl(c)&&c!='\t'))throw Bad("table_control");
            string[] cells=line.Split('\t');if(cells.Length!=width)throw Bad("table_width");
            if(i==0){if(cells.Any(string.IsNullOrEmpty)||cells.Distinct(StringComparer.Ordinal).Count()!=width)throw Bad("duplicate_or_empty_header");header=cells;}
            else if(cells.SequenceEqual(header!))throw Bad("duplicate_header_row");
            // Preserve every cell verbatim. Old exact GS tables already use CRLF, so row IDs stay identical.
            byte[] row=Gbk.GetBytes(line+"\r\n");total=checked(total+row.Length);if(total>2*1024*1024)throw Bad("canonical_table_budget");rows.Add(row);
        }
        if(rows.Count<1)throw Bad("empty_table");return rows.ToArray();
    }
    internal sealed record TaskMapData(string ActualScriptSha256,string LogicalIdentity,string IdentityPolicy,int[] Maps);
    private static readonly int[] PublishedMaps=[100,103,104,105,106,107,108,111,116,150,152,200,201,202,204,205,208,209,215,216,218,219,300,302,303,304,305,307,308,309,310,311,312,320,326,328,350,400,402,403,404,405,406,407,408,412,414,417,420,425,426,500,502,503,504,507,508,509,511,512,600,601,602,604,5084,6000,6009,6010,6011,6012,6013,6014,6015,6016,6017,6018,6024,6025,6073,6100,6200,6300,6400,8010,8012];
    internal static TaskMapData TaskMaps(byte[] raw)
    {
        if(raw.Length is <1 or >65536)throw Bad("task_script_budget");
        var tokens=Tokens(Decode(raw));var maps=new HashSet<int>();var blocks=new List<string>();int assignments=0,tableDepth=0;
        for(int i=0;i<tokens.Count;i++)
        {
            string token=tokens[i];
            // Unsupported global-environment mutation/alias mechanisms make this data extraction ambiguous.
            // Opaque original Include/callback behavior is never executed or certified by this reader.
            if(token is "_G" or "_ENV" or "rawset" or "setmetatable" or "getfenv" or "setfenv" or "load" or "loadstring" or "dofile")throw Bad("task_map_ambiguous_global_access");
            if(token=="{"){tableDepth++;continue;}
            if(token=="}"){if(tableDepth==0)throw Bad("task_script_table_shape");tableDepth--;continue;}
            if(token is "function" or "if" or "for" or "while" or "repeat"){blocks.Add(token is "for" or "while"?token+"-pending":token);continue;}
            if(token=="do"){if(blocks.Count>0&&blocks[^1].EndsWith("-pending",StringComparison.Ordinal))blocks[^1]=blocks[^1][..^8];else blocks.Add("do");continue;}
            if(token=="end"){if(blocks.Count==0||blocks[^1]=="repeat")throw Bad("task_script_block_shape");blocks.RemoveAt(blocks.Count-1);continue;}
            if(token=="until"){if(blocks.Count==0||blocks[^1]!="repeat")throw Bad("task_script_block_shape");blocks.RemoveAt(blocks.Count-1);continue;}
            if(token!="Map_Information")continue;
            if(i+1<tokens.Count&&tokens[i+1]=="[")
            {
                int end=i+2,depth=1;for(;end<tokens.Count&&depth>0;end++){if(tokens[end]=="[")depth++;else if(tokens[end]=="]")depth--;}
                if(depth!=0||end<tokens.Count&&tokens[end] is "=" or "." or ":" or "[" or ",")throw Bad("task_map_mutation");continue;
            }
            if(blocks.Count!=0||tableDepth!=0||i+2>=tokens.Count||tokens[i+1]!="="||tokens[i+2]!="{"||i>0&&tokens[i-1] is "local" or "." or ":" or ",")throw Bad("task_map_ambiguous_or_computed");
            if(++assignments!=1)throw Bad("task_map_multiple_assignments");int at=i+3;
            while(at<tokens.Count&&tokens[at]!="}")
            {
                if(at+4>=tokens.Count||tokens[at]!="["||!int.TryParse(tokens[at+1],NumberStyles.None,CultureInfo.InvariantCulture,out int map)||map is <1 or >1000000||tokens[at+2]!="]"||tokens[at+3]!="="||tokens[at+4]!="1"||!maps.Add(map))throw Bad("task_map_literal_row");
                if(maps.Count>10000)throw Bad("task_map_count");at+=5;
                if(at<tokens.Count&&tokens[at]==",")at++;else if(at>=tokens.Count||tokens[at]!="}")throw Bad("task_map_literal_delimiter");
            }
            if(at>=tokens.Count||maps.Count==0||at+1<tokens.Count&&tokens[at+1]!=";")throw Bad("task_map_literal_end");
            i=at;
        }
        if(blocks.Count!=0||tableDepth!=0||assignments!=1||!maps.Contains(100))throw Bad("task_map_profile_scope");
        int[] ordered=maps.Order().ToArray();bool known=ordered.SequenceEqual(PublishedMaps);
        using var memory=new MemoryStream();using(var writer=new BinaryWriter(memory,Encoding.UTF8,true)){writer.Write("NEW-fixed-task-contact-data-only-map-allowlist-v1");writer.Write(ordered.Length);foreach(int map in ordered)writer.Write(map);}
        string semantic=Convert.ToHexString(SHA256.HashData(memory.ToArray())).ToLowerInvariant();
        return new(Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant(),known?"ead81f132e327080f33e9c05688397c3a63afa784f8b88c34e343a8961677dfb":semantic,
            known?"known-complete-85-map-data-subset-legacy-logical-alias":"observed-data-only-map-allowlist-v1",ordered);
    }
    private static List<string> Tokens(string text)
    {
        var tokens=new List<string>();int i=0;
        bool LongStart(int at,out int equals,out int after){equals=0;after=at;if(at>=text.Length||text[at]!='[')return false;int p=at+1;while(p<text.Length&&text[p]=='='){equals++;p++;}if(p>=text.Length||text[p]!='[')return false;after=p+1;return true;}
        void SkipLong(int eq,int after){string end="]"+new string('=',eq)+"]";int close=text.IndexOf(end,after,StringComparison.Ordinal);if(close<0)throw Bad("unterminated_long_literal");i=close+end.Length;}
        while(i<text.Length)
        {
            char c=text[i];if(char.IsWhiteSpace(c)){i++;continue;}
            if(c=='-'&&i+1<text.Length&&text[i+1]=='-'){i+=2;if(LongStart(i,out int eq,out int after))SkipLong(eq,after);else while(i<text.Length&&text[i] is not('\r' or '\n'))i++;continue;}
            if(c is '\'' or '"')
            {
                char quote=c;int p=i+1;bool closed=false;while(p<text.Length){if(text[p]=='\\'){p+=2;continue;}if(text[p]==quote){closed=true;p++;break;}if(text[p] is '\r' or '\n')throw Bad("unterminated_quoted_literal");p++;}
                if(!closed)throw Bad("unterminated_quoted_literal");i=p;tokens.Add("<literal>");continue;
            }
            if(LongStart(i,out int equals,out int afterLong)){SkipLong(equals,afterLong);tokens.Add("<literal>");continue;}
            if(char.IsAsciiLetter(c)||c=='_'){int begin=i++;while(i<text.Length&&(char.IsAsciiLetterOrDigit(text[i])||text[i]=='_'))i++;tokens.Add(text[begin..i]);continue;}
            if(char.IsAsciiDigit(c)){int begin=i++;while(i<text.Length&&char.IsAsciiDigit(text[i]))i++;tokens.Add(text[begin..i]);continue;}
            if(i+1<text.Length&&text[i+1]=='='&&c is '=' or '~' or '<' or '>'){tokens.Add(text.Substring(i,2));i+=2;continue;}
            tokens.Add(c.ToString());i++;
        }
        return tokens;
    }
    private static InvalidDataException Bad(string code)=>new("source_preview_resource_"+code);
}
