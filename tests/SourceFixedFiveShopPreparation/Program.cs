using System.Text.Json;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.Shared.SourceWorld;

if (args.Length != 4) throw new ArgumentException("launch maps navigation public-shop-contract");
var startup = SourceWorldStartup.Load(args[0], args[1], args[2]);
var again = startup.Revalidate(args[1], args[2]);
if (startup.FixedPopulation is not { } population || population.Entries.Count != 38 || population.Entries.Any(e=>e.Preallocation is null)) throw new Exception("fixed source population");
if (startup.FixedPublicContract is not { } fixedContract || fixedContract.Templates.Any(t=>t.MappedVisualIdentitySha256 is not null || t.FallbackPolicySha256 is null)) throw new Exception("unmapped shared fallback");
var shop = startup.ShopPreview ?? throw new Exception("shop missing");
if (shop.Identity != again.ShopPreview?.Identity) throw new Exception("revalidation");
byte[] raw = File.ReadAllBytes(args[3]);
var contract = SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPublicContract>(raw);
if (contract.Identity != shop.Identity || !contract.Capabilities.SequenceEqual(shop.PublicContract.Capabilities) ||
    !SourceFixedShopPreviewWire.Encode(contract).SequenceEqual(raw)) throw new Exception("public contract roundtrip");
var expected = new Dictionary<int,int>{{30,24},{39,23},{33,33},{35,58},{42,38}};
if (contract.Capabilities.Length != 5 || shop.Blocked.Count != 0 ||
    contract.Capabilities.Select(c=>c.SaleArgument).Distinct().Count()!=5) throw new Exception("five unique capabilities");
int total = 0, pages = 0;
var observations = new List<object>();
foreach (var capability in contract.Capabilities)
{
    var offers = shop.Offers(capability.OriginIdentitySha256);
    if (!expected.TryGetValue(capability.SaleArgument,out int count) || offers.Length != count) throw new Exception("offer count");
    if (offers.Any(o=>o.FinalPrice is not null || o.Currency is not null)) throw new Exception("unknown commercial values fabricated");
    if (offers.Select(o=>o.SourceSlot).Distinct().Count()!=count || !offers.Select(o=>o.SourceSlot).SequenceEqual(offers.Select(o=>o.SourceSlot).Order())) throw new Exception("source slots");
    int pageCount = (count + SourceFixedShopPreviewWire.OffersPerPage - 1) / SourceFixedShopPreviewWire.OffersPerPage;
    for (int i=0;i<pageCount;i++)
    {
        var page=offers.Skip(i*SourceFixedShopPreviewWire.OffersPerPage).Take(SourceFixedShopPreviewWire.OffersPerPage).ToArray();
        if(page.Length<1||page.Length>SourceFixedShopPreviewWire.OffersPerPage)throw new Exception("page bounds");
    }
    observations.Add(new { capability.OriginIdentitySha256, capability.SaleArgument, offers=count, pages=pageCount });
    total+=count;pages+=pageCount;
}
if(total!=176||pages!=11)throw new Exception("batch totals");
Console.WriteLine(JsonSerializer.Serialize(new {passed=true,observations,totalOffers=total,totalPages=pages,
    catalogIdentity=shop.Identity,publicContractSha256=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant(),
    normalLoadAndRevalidate=true,actualPublicContractRoundtrip=true,canTransact=false,fixedRecords=38,allFixedLogicallyReady=true,allModelsUnmapped=true,
    gameRun=false,listenerOpened=false,nativeRootsAllocated=false,liveTargetsResolved=false,
    pageSlicesOnly=true,hostPageProtocolExecuted=false}));
