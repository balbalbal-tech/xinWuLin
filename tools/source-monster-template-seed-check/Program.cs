using Jianxia2.BusinessHost;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using P=Jianxia2.BusinessHost.SourceMonsterAiInitializationPolicy;
using D=Jianxia2.BusinessHost.SourceMonsterAiInitializationDisposition;
int checks=0;void C(bool v,string label){checks++;if(!v)throw new Exception(label);}
string Hash(byte[] v)=>Convert.ToHexString(SHA256.HashData(v)).ToLowerInvariant();
byte[] bytes=File.ReadAllBytes(args[0]);C(Hash(bytes)=="914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47","source table pin");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var rows=gbk.GetString(bytes).Split("\r\n");var headers=rows[0].Split('\t');
SourceMonsterBehaviorConfiguration Make(string[] cells,string key)
{
 var f=cells.Select((x,i)=>new SourceMonsterFieldConfiguration(key+":cell:"+i,i,headers[i],x,SourceMonsterValueState.Integer,999999)).ToArray();
 SourceMonsterReferenceConfiguration Ref(int i)=>new(f[i].SourceKey,cells[i],null,SourceMonsterReferenceState.UnresolvedSourceReference,"fixture");
 return new("5988037fa7f800370581c30c23d3b12a37655a9c",key,Array.AsReadOnly(f),f[9],f[23],f[24],f[38],Ref(37),Ref(46),Ref(52));
}
int? Parse(string raw)
{
 if(raw.Length>4096||raw.Any(c=>c>127||c=='\0'))return null;
 string t=raw[..Math.Min(31,raw.Length)];var m=System.Text.RegularExpressions.Regex.Match(t,@"\A[ \t\r\n\v\f]*([+-]?)([0-9]*)");
 if(m.Groups[2].Length==0)return 0;
 var n=System.Numerics.BigInteger.Parse((m.Groups[1].Value=="-"?"-":"")+m.Groups[2].Value,CultureInfo.InvariantCulture);
 return n<int.MinValue||n>int.MaxValue?null:(int)n;
}
string config=Path.GetFullPath(args[1]);var catalog=SourceMonsterConfiguration.Load(new(
 Path.Combine(config,"source-monster-authoring/manifest.json"),"148cbf3fdc0df715fa1353407b3542b135065af55ea112dc336c4447a6b8ce1d",
 Path.Combine(config,"source-monster-unlinked/unlinked-components.v1.json.gz"),Path.Combine(config,"source-monster-unlinked/unlinked-components.v1.receipt.json"),"7246f7f2a5a516aa672bdcaf5bc7aecf88b5fde70f7b466ba35134e7004b0468"));
int[] columns=[1,22,23,24,42],offsets=[0x44,0x7a,0x7c,0x7e,0x58];int?[] destinations=[0x15c,0xf10,null,0xf14,0xf18];
int count=0,fields=0,unknown=0,blank=0,narrowed=0,signedChanges=0,intervalDifferences=0;var unsupportedFields=new List<object>();var histogram=new SortedDictionary<int,int>();var digest=new StringBuilder();var examples=new List<object>();
foreach(var (raw,line) in rows.Select((r,i)=>(r,i+1)).Skip(1))
{
 if(raw.Length==0)continue;var cells=raw.Split('\t');C(cells.Length==54,"source width");
 string rowHash=Hash(gbk.GetBytes(raw)),key=$"npcs:914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47:{line}:{rowHash}";
 var lexical=SourceMonsterTemplateSeeds.ReadLexical(Make(cells,key));var imported=SourceMonsterTemplateSeeds.ReadTemplate(catalog,key);
 C(imported.ImportedRowOwnershipChecked&&!lexical.ImportedRowOwnershipChecked,"ownership distinct");
 C(!imported.RuntimeEnabled&&!imported.CurrentActorValuesAvailable&&imported.SourceRowId==key,"identity and runtime fence");
 for(int n=0;n<5;n++)
 {
  var f=imported.Fields[n];var l=lexical.Fields[n];string value=cells[columns[n]];int? parsed=Parse(value);
  int? stored=parsed is int p?n==0?p&255:p&65535:null;
  int? operand=stored is int s?n==0?s:s>=32768?s-65536:s:null;
  C(f.Integer.Field.RawValue==value&&f.Integer.Field.Header==headers[columns[n]]&&f.Integer.Field.ColumnIndex==columns[n],"exact fields");
  C(f.Integer.IntegerValue==parsed&&f.Integer.StoredValue==stored&&f.InitialConsumerOperand==operand,"independent parsed/stored/signed oracle");
  C(l.Integer.IntegerValue==parsed&&l.InitialConsumerOperand==operand,"untrusted lexical IntegerValue ignored");
  C(f.TemplateOffset==offsets[n]&&f.ActorDestinationOffset==destinations[n]&&!f.RuntimeEnabled&&!f.CurrentActorValueAvailable,"address-local metadata");
  C(f.Integer.Field.SourceKey==imported.SourceRevisionSha1+":"+key+":cell:"+columns[n],"imported field ownership key");
  if(parsed is null){unknown++;unsupportedFields.Add(new{line,name=cells[0],column=columns[n],raw=value});}if(value.Length==0)blank++;if(parsed!=stored)narrowed++;if(stored!=operand)signedChanges++;
  digest.Append(FormattableString.Invariant($"{line}:{columns[n]}:{parsed?.ToString(CultureInfo.InvariantCulture)??"?"}:{stored?.ToString(CultureInfo.InvariantCulture)??"?"}:{operand?.ToString(CultureInfo.InvariantCulture)??"?"}\n"));fields++;
 }
 var ai=imported.TableAi.InitialConsumerOperand;if(ai.HasValue)histogram[ai.Value]=histogram.GetValueOrDefault(ai.Value)+1;
 if(imported.AiProcessingInterval.InitialConsumerOperand!=imported.AttackSpeed.InitialConsumerOperand)
 {intervalDifferences++;if(examples.Count<8)examples.Add(new{line,name=cells[0],aiInterval=imported.AiProcessingInterval.InitialConsumerOperand,attackSpeed=imported.AttackSpeed.InitialConsumerOperand});}
 bool ro=false;try{((IList<SourceMonsterTemplateSeed>)imported.Fields)[0]=imported.Vision;}catch(NotSupportedException){ro=true;}C(ro,"immutable snapshot");count++;
}
C(count==4952&&catalog.Templates.Count==count&&fields==24760,"all source templates");
var cells0=Enumerable.Repeat("",54).ToArray();
foreach(string text in new[]{"","0","-1","256","65535","65536","32768","2147483647","-2147483648","2147483648","-2147483649"," +17tail","-0","+","  ",new string(' ',31)+"1","中文","2\0",new string('x',4097)})
{
 foreach(int col in columns)cells0[col]=text;
 var v=SourceMonsterTemplateSeeds.ReadLexical(Make(cells0,"synthetic"));int? parsed=Parse(text);
 for(int i=0;i<5;i++){int? s=parsed.HasValue?parsed.Value&(i==0?255:65535):null;int? op=s.HasValue?i==0?s.Value:s.Value>=32768?s.Value-65536:s.Value:null;C(v.Fields[i].Integer.IntegerValue==parsed&&v.Fields[i].InitialConsumerOperand==op,"synthetic atoi domain and width");}
}
var wrong=Make(cells0,"wrong");var copy=wrong.Fields.ToArray();copy[24]=copy[24] with{Header="wrong"};bool rejected=false;try{SourceMonsterTemplateSeeds.ReadLexical(wrong with{Fields=copy});}catch(InvalidDataException){rejected=true;}C(rejected,"header mismatch rejected");
int switchVectors=0;int?[] expected=[null,1,5,6,4,3,7,10,null];
for(int x=short.MinValue;x<=short.MaxValue;x++)
{
 var d=P.InspectTableAi((short)x);C(!d.RuntimeEnabled&&!d.InvocationOrAdmissionEstablished,"switch runtime fence");
 var e=x==8?D.AllocationBoundary:x is >=1 and <=7?D.RegistryLookupBoundary:D.NullBindingBoundary;
 C(d.Disposition==e&&d.RegistryIndex==(x is >=0 and <=8?expected[x]:null),"all signed WORD switch selectors");
 C(d.LaterRegistryIndexAfterAllocation==(x==8?22:null),"allocation is a stopping boundary");switchVectors++;
}
C(P.InspectTableAi(null).Disposition==D.Unavailable,"unknown selector");
C(P.InspectLocalDispatch(null,null,null,null,null,null).Disposition==D.Unavailable,"unknown reachability");
C(P.InspectLocalDispatch(false,null,null,null,null,null).Disposition==D.NotEntered,"not entered");
C(P.InspectLocalDispatch(true,0,null,null,null,null).Disposition==D.SkipBinding,"nonnegative1840 short circuit");
C(P.InspectLocalDispatch(true,-1,null,null,null,null).BoundaryPc==0x5add67,"missing lower read");
C(P.InspectLocalDispatch(true,-1,0,null,null,null).BoundaryPc==0x5add79,"missing upper read");
C(P.InspectLocalDispatch(true,-1,0,4,null,5).RegistryIndex==3,"table5 existing registry3 preserved");
C(P.InspectLocalDispatch(true,-1,0,4,null,null).Disposition==D.Unavailable,"unknown ai after reached table path");
C(P.InspectLocalDispatch(true,-1,-1,null,6,null).RegistryIndex==0,"negative first kind skips second read");
C(P.InspectLocalDispatch(true,-1,0,5,6,null).RegistryIndex==0,"third read not collapsed into second");
C(P.InspectLocalDispatch(true,-1,100,-1,null,1).RegistryIndex==1,"first and second kind reads distinct");
C(P.InspectLocalDispatch(true,-1,-1,null,5,null).Disposition==D.NullBindingBoundary,"kind5 no table switch");
C(P.InspectLocalDispatch(true,-1,-1,null,null,5).BoundaryPc==0x5adfee,"unknown third read cannot use template kind");
C(P.InspectLocalDispatch(true,null,0,0,0,0).Disposition==D.Unavailable,"missing1840 not inferred");
int localVectors=0;int[] vals=[int.MinValue,-1,0,4,5,6,7,int.MaxValue];
foreach(int a in vals)foreach(int low in vals)foreach(int high in vals)foreach(int six in vals)
{
 var v=P.InspectLocalDispatch(true,a,low,high,six,5);var expectedD=a>=0?D.SkipBinding:low>=0&&high<=4?D.RegistryLookupBoundary:six==6?D.RegistryLookupBoundary:D.NullBindingBoundary;
 int? expectedI=a>=0?null:low>=0&&high<=4?3:six==6?0:null;
 C(v.Disposition==expectedD&&v.RegistryIndex==expectedI,"independent local branch oracle");localVectors++;
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,sourceRows=count,seedFields=fields,unsupported=unknown,unsupportedFields,emptyDefaults=blank,narrowedValues=narrowed,signedChanges,aiAndAttackIntervalsDiffer=intervalDifferences,tableAiHistogram=histogram,intervalExamples=examples,projectionSha256=Hash(Encoding.UTF8.GetBytes(digest.ToString())),switchVectors,localVectors,runtimeEnabled=false,originalExecuted=false,scope="configuration integrity and independent scalar branches only; no original GS, Lua, actor, registry object, AI or gameplay execution"},new JsonSerializerOptions{WriteIndented=true}));
