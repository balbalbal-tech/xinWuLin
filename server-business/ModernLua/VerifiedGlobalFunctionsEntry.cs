using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
namespace Jianxia2.BusinessScripts;

public static class VerifiedGlobalFunctionsEntry
{
    public const string ModulePath = @"\script\lib\globalfunctions.lua";
    public static byte[] Read(string path)
    {
        byte[] raw=File.ReadAllBytes(path);
        if(raw.Length!=123837||Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant()!="2bc3f7c1ab77174760b28a7677874d7dbf6e63f7efd2edec63eb781f7b2da4ae")throw new InvalidDataException("globalfunctions_source_identity");
        string s=Encoding.Latin1.GetString(raw);
        // Fixed original file only: keep every body, duplicate declaration and dependency.
        string[] loops={"for _, ckRoute in tValidRoute do","for i,j in org do","for i,v in base do","for k,v in tbOrg do","for k,v in arg[i] do","for idx, tInfo in tData do","for k,v in arg do","for _, t in tTraps do","for _, _ in tTable do","for index, value in RouteTable do","for index, value in t do","for k, v in tPet do","for k,v in %targ do"};
        int[] counts={1,1,1,1,1,2,2,1,1,1,1,1,2};
        for(int i=0;i<loops.Length;i++){string from=loops[i];int pos=from.IndexOf(" in ",StringComparison.Ordinal);string expr=from[(pos+4)..^3].Trim();s=Replace(s,from,from[..(pos+4)]+"pairs("+expr+") do",counts[i]);}
        foreach(var row in new[]{("%base",1),("%nDataIdx",4),("%targ",4),("%fields",2),("%f(",4)})s=Replace(s,row.Item1,row.Item1[1..],row.Item2);
        s=Replace(s,"settag(derive,newtag());\r\n\tsettagmethod(tag(derive),\"index\",foo);","setmetatable(derive,{__index=foo});",1);
        // These exact declarations contain Lua4's implicit per-call arg table.
        string[] headers={"function gf_MergeTable(...)","function gf_SetItemExpireTime(nItem, ...)","function gf_MkTimePass(...)","function gf_GetDataTable(...)","function gf_CopyInherit(...)","function gf_Merge2(...)","function gf_TeamOperate(func, ...)","function gf_TeamOperateEX(func, ...)","function gf_CallBack(...)","function callout(f, ...)","function rcallout(f, ...)","return function (...)","function StatLog(...)","function totable(...)"};
        int[] n={1,1,1,1,1,1,1,1,1,2,2,4,1,1};
        for(int i=0;i<headers.Length;i++)s=Replace(s,headers[i]+"\r\n",headers[i]+"\r\n\tlocal arg = table.pack(...)\r\n",n[i]);
        // GS lexer F9E6A7 -> F9E729 -> F9EBAE/F9EBC0 drops the slash for this unknown escape.
        s=Replace(s,@"""\%""",@"""%""",1);
        // Three original log strings escape GBK byte BB; the same lexer default keeps BB only.
        string logPrefix = @"AddEffectScroll:\t""..GetName()..""";
        s=Replace(s,logPrefix+"\\\u00bb\u00f1\u00b5\u00c3", logPrefix+"\u00bb\u00f1\u00b5\u00c3",3);
        return Encoding.Latin1.GetBytes(s);
    }
    private static string Replace(string source,string from,string to,int count)
    {if(Regex.Matches(source,Regex.Escape(from)).Count!=count)throw new InvalidDataException("globalfunctions_fixed_transform: "+from);return source.Replace(from,to,StringComparison.Ordinal);}
}
