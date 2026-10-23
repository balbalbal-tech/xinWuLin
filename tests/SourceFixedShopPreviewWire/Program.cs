using System.Text;
using Jianxia2.Shared.SourceWorld;

// Synthetic codec boundaries only; no source data, Host, native root or game run.
string h=new('a',64),h2=new('b',64);
var fixedId=new SourceFixedIdentity(1,SourceFixedWire.Profile,h,h,h,h,h,h);
var identity=new SourceFixedShopPreviewIdentity(1,SourceFixedShopPreviewWire.Profile,fixedId,h);
var scope=new SourceFixedShopPreviewScope("11111111111111111111111111111111",1,1);
var target=new SourceFixedShopPreviewTarget(920000,1,h);
var offer=new SourceFixedShopPreviewOffer(0,126,h,1,0,2,0,1,1,true,"",null,null);
var page=new SourceFixedShopPreviewPage(identity,scope,target,1,"open","","22222222222222222222222222222222",0,1,[offer]);
int checkedCases=0;
void Check(bool ok){if(!ok)throw new Exception("assertion");checkedCases++;}
void Reject(Action action){try{action();}catch(InvalidDataException){checkedCases++;return;}throw new Exception("accepted_bad_input");}
byte[] encoded=SourceFixedShopPreviewWire.Encode(page);
var decoded=SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(encoded);
Check(!decoded.CanTransact&&decoded.Offers[0].FinalPrice is null&&decoded.Offers[0].Currency is null);
string json=Encoding.UTF8.GetString(encoded);
Reject(()=>SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(Encoding.UTF8.GetBytes(json.Replace("\"canTransact\":false","\"canTransact\":true"))));
Reject(()=>SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(Encoding.UTF8.GetBytes(json.Replace(",\"canTransact\":false",""))));
Reject(()=>SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(Encoding.UTF8.GetBytes(json.Replace("\"canTransact\":false","\"canTransact\":false,\"canTransact\":false"))));
Reject(()=>SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(Encoding.UTF8.GetBytes(json.Replace("\"canTransact\":false","\"canTransact\":false,\"buy\":true"))));
Reject(()=>SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(new byte[32769]));
Reject(()=>SourceFixedShopPreviewWire.Encode(page with{Offers=[offer with{FinalPrice=0}]}));
Reject(()=>SourceFixedShopPreviewWire.Encode(page with{Offers=[offer with{Currency="silver"}]}));
Reject(()=>SourceFixedShopPreviewWire.Encode(page with{Offers=[offer with{SourceQuantityParameter=2}]}));
Reject(()=>SourceFixedShopPreviewWire.Encode(page with{Sequence=0}));
Reject(()=>SourceFixedShopPreviewWire.Encode(page with{Target=target with{Generation=0}}));
Reject(()=>SourceFixedShopPreviewWire.Encode(page with{TotalOffers=2}));
Reject(()=>SourceFixedShopPreviewWire.Encode(page with{Status="closed"}));
Reject(()=>SourceFixedShopPreviewWire.Encode(new SourceFixedShopPreviewRequest(identity,scope,target,1,"",1)));
Reject(()=>SourceFixedShopPreviewWire.RequireContext(identity,scope,identity,scope with{SelectionEpoch=2}));
Reject(()=>SourceFixedShopPreviewWire.RequireContext(identity,scope,identity with{CatalogSha256=h2},scope));
var capability=new SourceFixedShopPreviewCapability(h,h,h,30);
Reject(()=>SourceFixedShopPreviewWire.Encode(new SourceFixedShopPreviewPublicContract(identity,[capability,capability])));
Reject(()=>SourceFixedShopPreviewWire.Encode(new SourceFixedShopPreviewCapabilitiesResult(identity,scope,1,false,"unavailable",[capability])));
var empty=page with{TotalOffers=0,Offers=[]};Check(SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(SourceFixedShopPreviewWire.Encode(empty)).Offers.Length==0);
var closed=page with{Status="closed",MenuToken="",TotalOffers=0,Offers=[]};Check(SourceFixedShopPreviewWire.Decode<SourceFixedShopPreviewPage>(SourceFixedShopPreviewWire.Encode(closed)).Status=="closed");
Console.WriteLine($"PASS {checkedCases} synthetic codec cases");
