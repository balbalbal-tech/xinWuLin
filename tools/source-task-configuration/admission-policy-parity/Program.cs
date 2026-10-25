// Offline source compiler parity only; no server, evaluator, gameplay or original GS execution.
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.StarterStory;
if(args.Length!=1)throw new ArgumentException("Expected verified StarterStory resource root");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var encoding=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var results=new List<object>();
foreach(var (table,hash) in new[]{("condition","07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025"),("prize","2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f")})
{
    string path=Path.Combine(args[0],"original/settings/gtask/gtask_"+table+".txt");byte[] bytes=File.ReadAllBytes(path);
    if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=hash)throw new InvalidDataException("source_hash");
    foreach(string line in encoding.GetString(bytes).Replace("\r\n","\n",StringComparison.Ordinal).Split('\n'))
    {
        string[] cells=line.Split('\t');if(!int.TryParse(cells[0],out int id))continue;
        Inspect(table,cells,"source");
    }
}
foreach(string value in new[]{"3359","03359","+3359"," 3359","3359 ","3378","03378","0","3358","3379","2147483648"})
{
    Inspect("condition",new[]{"1","Tv",value,"0","1","","","","",""},"variable-lexical:"+value);
    Inspect("prize",new[]{"1","Tv",value,"0","","","","","",""},"variable-lexical:"+value);
}
foreach(string amount in new[]{"1","01","+1"," 1","1 ","-1","0","2147483648"})
    Inspect("prize",new[]{"1","Stat","MainTask_New1B",amount,"","","","","",""},"statistic-lexical:"+amount);
void Inspect(string table,string[] cells,string sample)
{
    int id=int.Parse(cells[0]);var rows=JsonSerializer.SerializeToElement(new[]{new{cells}});
    try
    {
        object rules=table=="condition"?StarterStoryConditionRules.Compile(cells[0],"",rows).Accept:StarterStoryActionRules.Compile(cells[0],"",rows).Accept;
        results.Add(new{table,id,sample,status="accepted",rules});
    }
    catch(InvalidDataException e){results.Add(new{table,id,sample,status="denied",error=e.Message});}
}
Console.WriteLine(JsonSerializer.Serialize(results));
