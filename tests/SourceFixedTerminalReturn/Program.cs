using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared.SourceWorld;
if(args.Length!=5)throw new ArgumentException("legacy-launch v2-launch maps navigation legacy-public-contract");
int checks=0;
void Check(bool ok,string why){checks++;if(!ok)throw new Exception(why);}
int Parse(string script,bool v2)
{
    try{return (int)typeof(SourceFixedShopPreviewCatalog).GetMethod(v2?"LiteralSaleV2":"LiteralSale",BindingFlags.Static|BindingFlags.NonPublic)!.Invoke(null,[Encoding.ASCII.GetBytes(script)])!;}
    catch(TargetInvocationException e) when(e.InnerException is InvalidDataException x){throw x;}
}
foreach(var script in new[]{"function main() Sale(34) return end", "function main() Sale(34); return;end;", "-- comment\r\nfunction main()\r\nSale(34)\r\nreturn -- tail\r\nend;"})
{
    Check(Parse(script,true)==34,"terminal return");bool rejected=false;try{Parse(script,false);}catch(InvalidDataException){rejected=true;}Check(rejected,"v1 must reject return");
}
foreach(var script in new[]{"function main() Sale(34) end", "function main() Sale(34); end;"})
    Check(Parse(script,true)==Parse(script,false),"direct Sale compatibility");
string[] invalid=["function main() return Sale(34) end","function main() Sale(34) return 1 end","function main() Sale(34) return nil end","function main() Sale(34) return Sale(34) end","function main() Sale(34) return; return end","function main() Sale(34) returnend","function main() Sale(34) return end Other()","function main() Sale(34) Other() return end","function main() if true then Sale(34) end return end","Include('x') function main() Sale(34) return end","function main() Sale(34) return --[[x]]\nend","function main() Sale(34) return; end function x() end","function main() Sale(34+0) return end","function main() Sale(34) return \"--x\" end","function main() Sale(34) return end\0", "function main() Sale(34) return;;end"];
foreach(var script in invalid)foreach(bool v2 in new[]{false,true}){bool rejected=false;try{Parse(script,v2);}catch(InvalidDataException){rejected=true;}Check(rejected,"reject executable/ambiguous grammar");}
var legacy=SourceWorldStartup.Load(args[0],args[2],args[3]);var modern=SourceWorldStartup.Load(args[1],args[2],args[3]);
var a=legacy.ShopPreview??throw new Exception("legacy catalog");var b=modern.ShopPreview??throw new Exception("v2 catalog");
Check(a.Identity==legacy.Revalidate(args[2],args[3]).ShopPreview?.Identity,"legacy revalidate");
Check(b.Identity==modern.Revalidate(args[2],args[3]).ShopPreview?.Identity,"v2 revalidate");
Check(SourceFixedShopPreviewWire.Encode(a.PublicContract).SequenceEqual(File.ReadAllBytes(args[4])),"v1 exact previously generated contract bytes");
Check(legacy.FixedPublicContract!.Identity==modern.FixedPublicContract!.Identity,"fixed contract unchanged");
Check(b.PublicContract.Capabilities.Length==6&&b.Blocked.Count==0,"six capabilities");
SourceFixedShopPreviewConfiguration Config(string path) => JsonDocument.Parse(File.ReadAllBytes(path)).RootElement.GetProperty("shopPreview").Deserialize<SourceFixedShopPreviewConfiguration>(new JsonSerializerOptions{PropertyNameCaseInsensitive=true})!;
var oldConfig=Config(args[0]);var newConfig=Config(args[1]);
foreach(var bad in new[]{oldConfig with{Version=2},newConfig with{Version=1},newConfig with{Version=3},newConfig with{NativeSemantics="unknown"}})
{bool rejected=false;try{SourceFixedShopPreviewCatalog.Compile(bad,legacy.FixedPopulation!,legacy.FixedPublicContract!);}catch(InvalidDataException e)when(e.Message=="fixed_shop_preview_source_configuration"){rejected=true;}Check(rejected,"explicit version/profile pair");}
bool oldFemaleRejected=false;try{SourceFixedShopPreviewCatalog.Compile(newConfig with{Version=1,NativeSemantics=SourceFixedShopPreviewCatalog.Semantics},legacy.FixedPopulation!,legacy.FixedPublicContract!);}catch(InvalidDataException e)when(e.Message=="fixed_shop_preview_source_unsupported_script_shape"){oldFemaleRejected=true;}Check(oldFemaleRejected,"actual female stays rejected by v1");
var sameFiveV2=SourceFixedShopPreviewCatalog.Compile(oldConfig with{Version=2,NativeSemantics=SourceFixedShopPreviewCatalog.TerminalReturnSemantics},legacy.FixedPopulation!,legacy.FixedPublicContract!);
Check(sameFiveV2.Identity.CatalogSha256!=a.Identity.CatalogSha256,"same bindings selected semantics catalog identity");

var expected=new Dictionary<int,int>{{30,24},{39,23},{33,33},{35,58},{42,38},{34,38}};int total=0,pages=0;
foreach(var cap in b.PublicContract.Capabilities){var rows=b.Offers(cap.OriginIdentitySha256);Check(expected.TryGetValue(cap.SaleArgument,out int count)&&rows.Length==count,"source count");Check(rows.All(o=>o.FinalPrice is null&&o.Currency is null),"unknown commercial values");total+=rows.Length;pages+=(rows.Length+19)/20;}
Check(total==214&&pages==13,"batch totals");
foreach(var cap in a.PublicContract.Capabilities){var v2=b.Capability(cap.OriginIdentitySha256)!;Check(v2.ScriptSha256==cap.ScriptSha256&&v2.StockSha256!=cap.StockSha256,"selected semantics stock digest");Check(a.Offers(cap.OriginIdentitySha256).SequenceEqual(b.Offers(cap.OriginIdentitySha256)),"existing offers unchanged");}
var bytes=SourceFixedShopPreviewWire.Encode(b.PublicContract);Check(SourceFixedShopPreviewWire.Encode(SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPublicContract>(bytes)).SequenceEqual(bytes),"v2 codec");
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,totalOffers=total,totalPages=pages,capabilities=6,legacyContractByteIdentical=true,selectedSemanticsChangesStockDigest=true,catalogSha256=b.Identity.CatalogSha256,publicSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(),canTransact=false,listenerOpened=false,nativeRootsAllocated=false,gameRun=false,hostProtocolExecuted=false}));
