using System.Collections;
using System.Globalization;
using System.Text;

namespace Jianxia2.BusinessScripts;

// NEW finite pure-data domain. No evaluation, metatables, cross-VM references,
// or @ source strings. Repeated tables serialize independently; cycles fail.
public static class New_GdataDataTree
{
    public static byte[] Serialize(object? value)
    {
        var output=new StringBuilder(); var active=new HashSet<object>(ReferenceEqualityComparer.Instance); int nodes=0;
        void Append(string s) { if(output.Length+s.Length>65536)throw new InvalidDataException("gdata_byte_budget");output.Append(s); }
        void String(string s)
        {
            if(s.StartsWith('@'))throw new InvalidDataException("gdata_code_string_rejected");
            var utf8=new UTF8Encoding(false,true);
            if(utf8.GetByteCount(s)>65536)throw new InvalidDataException("gdata_byte_budget");
            byte[] bytes=utf8.GetBytes(s); Append("\"");
            foreach(byte b in bytes)
                Append(b is >=32 and <=126 && b is not 34 and not 92 ? ((char)b).ToString() : "\\"+b.ToString("D3",CultureInfo.InvariantCulture));
            Append("\"");
        }
        void Write(object? item,int depth,bool key=false)
        {
            if(++nodes>4096||depth>32)throw new InvalidDataException("gdata_tree_budget");
            switch(item)
            {
                case null when !key: Append("nil");return;
                case string s: String(s);return;
                case bool b when !key: String(b?"true":"false");return; // Original gVal2String emits a STRING.
                case double d when double.IsFinite(d): Append(d.ToString("R",CultureInfo.InvariantCulture));return;
                case float f when float.IsFinite(f): Append(((double)f).ToString("R",CultureInfo.InvariantCulture));return;
                case int i: Append(i.ToString(CultureInfo.InvariantCulture));return;
                case long l when l>=-9007199254740991L&&l<=9007199254740991L: Append(l.ToString(CultureInfo.InvariantCulture));return;
                case IDictionary table when !key:
                    if(!active.Add(table))throw new InvalidDataException("gdata_cycle");
                    try
                    {
                        Append("{"); var keys=new HashSet<object>();
                        foreach(DictionaryEntry entry in table)
                        {
                            object canonicalKey=entry.Key switch
                            {
                                string keyText=>keyText,
                                int number=>(double)number,
                                long number when number>=-9007199254740991L&&number<=9007199254740991L=>(double)number,
                                float number when float.IsFinite(number)=>(double)number,
                                double number when double.IsFinite(number)=>number,
                                _=>throw new InvalidDataException("gdata_unsupported_key")
                            };
                            if(!keys.Add(canonicalKey))throw new InvalidDataException("gdata_duplicate_lua_key");
                            Append("[");Write(entry.Key,depth+1,true);Append("]=");Write(entry.Value,depth+1);Append(",");
                        }
                        Append("}");
                    }
                    finally { active.Remove(table); }
                    return;
                default: throw new InvalidDataException("gdata_unsupported_value");
            }
        }
        Write(value,0); return Encoding.ASCII.GetBytes(output.ToString());
    }
}
