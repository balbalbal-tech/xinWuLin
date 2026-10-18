using System.Reflection;
using System.Text;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

// Production parser, constructor, authentication helper and real82 codec/projection.
// Synthetic protocol samples, not a live Host or rendered map acceptance.
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException or InvalidOperationException or System.Text.Json.JsonException){rejected=true;}Check(rejected,label);}
object? Invoke(MobileBootstrapClient c,string name,params object[] args)
{
 try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(c,args);}
 catch(TargetInvocationException e)when(e.InnerException is not null){System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}
}
Check(!MobileFemaleProfileLaunchOptions.Parse([],true,true),"default flag remains false");
Check(MobileFemaleProfileLaunchOptions.Parse(["--mobile-repeated-v1","--mobile-female-map25-v1"],true,true),"exact female flag with repeated mode");
foreach(string[] flags in new[]{new[]{"--mobile-female-map25-v1=false"},new[]{"--mobile-female-map25-v1","false"},new[]{"--mobile-female-map25-v1","--mobile-female-map25-v1"},new[]{"--mobile-female-map25-v1","--mobile-multicorner-path","true"},new[]{"--mobile-female-map25-v1","--mobile-combat-practice","false"}})
 Reject(()=>MobileFemaleProfileLaunchOptions.Parse(flags,true,true),"strict independent flag rejects malformed or mixed input");
Reject(()=>MobileFemaleProfileLaunchOptions.Parse(["--mobile-female-map25-v1"],false,true),"female flag requires mobile world");
Reject(()=>MobileFemaleProfileLaunchOptions.Parse(["--mobile-female-map25-v1"],true,false),"female flag requires repeated movement");
foreach(var value in new Versioned[]{new AuthRequest(),new ResumeRequest(),new AuthResult()})
 Check(!Encoding.UTF8.GetString(System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(value,value.GetType(),WireJson.Options)).Contains("femaleProfile",StringComparison.OrdinalIgnoreCase),"old JSON omits false female field");
Reject(()=>WireJson.Decode<AuthRequest>(Encoding.UTF8.GetBytes("{\"femaleProfile\":\"false\"}")),"wire female flag requires actual bool");
using var female=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableNativeClock:true,femaleProfile:true);
using var male=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true);
Check(female.FemaleProfile&&!female.FemaleProfileAccepted&&!male.FemaleProfile,"explicit configuration is not server acceptance");
Reject(()=>new MobileBootstrapClient(femaleProfile:true),"female cannot bypass Godot repeated prerequisites");
var ctor=typeof(MobileBootstrapClient).GetConstructors().Single();var pars=ctor.GetParameters();
foreach(var p in pars.Where(p=>p.ParameterType==typeof(bool)&&p.Name is not ("requireGodotPresentation" or "enableRepeatedPath" or "enableNativeClock" or "femaleProfile" or "femaleEquipment")))
{
 var values=pars.Select(p=>p.DefaultValue).ToArray();
 for(int i=0;i<pars.Length;i++)if(pars[i].Name is "requireGodotPresentation" or "enableRepeatedPath" or "femaleProfile" || pars[i].Name==p.Name)values[i]=true;
 bool rejected=false;try{using var invalid=(MobileBootstrapClient)ctor.Invoke(values);}catch(TargetInvocationException e)when(e.InnerException is ArgumentException){rejected=true;}
 if(!rejected)throw new Exception("mixed female constructor accepted "+p.Name);
}
Check(true,"every other current gameplay switch rejected with female profile");
Check(Invoke(female,"PrepareFemaleProfileAuthentication",Op.AuthRegister,new AuthRequest()) is AuthRequest{FemaleProfile:true},"actual auth helper transmits configured female capability");
Check(Invoke(female,"PrepareFemaleProfileAuthentication",Op.AuthResume,new ResumeRequest()) is ResumeRequest{FemaleProfile:true},"actual resume helper transmits same capability");
Reject(()=>Invoke(male,"PrepareFemaleProfileAuthentication",Op.AuthLogin,new AuthRequest{FemaleProfile=true}),"male facade rejects caller injection");
Reject(()=>Invoke(female,"AcceptFemaleProfileAuthentication",new AuthResult()),"female rejects absent server acceptance");
Invoke(female,"AcceptFemaleProfileAuthentication",new AuthResult{FemaleProfileAccepted=true});Check(female.FemaleProfileAccepted,"matching server acceptance retained");
Invoke(female,"PrepareFemaleProfileAuthentication",Op.Logout,new EmptyRequest());Check(!female.FemaleProfileAccepted,"logout retires female acceptance");
var choice=new AdventureCreationChoice(10212,"female","女侠",MobileCreationProfile.FemalePolicy,2,new string('a',64));
var catalog=new AdventureCreationCatalog{Enabled=true,CanCreate=true,MaximumCharacters=4,PolicyId=choice.PolicyId,PolicyVersion=2,PolicySha256=choice.PolicySha256,Choices=[choice]};
Check(MobileCreationProfile.CatalogValid(catalog,true)&&ReferenceEquals(MobileCreationProfile.InitialChoice(catalog),choice),"actual female-only catalog opens original female creator choice");
Reject(()=>{if(!MobileCreationProfile.CatalogValid(catalog,false))throw new InvalidDataException();},"male catalog admission unchanged");
Check(!MobileCreationProfile.CatalogValid(catalog with{Choices=[choice with{Gender="male"}]},true)&&!MobileCreationProfile.CatalogValid(catalog with{PolicyVersion=1},true),"female identity and original policy version exact");
var maleChoice=new AdventureCreationChoice(1011,"male","男侠");var maleCatalog=new AdventureCreationCatalog{Enabled=true,CanCreate=true,MaximumCharacters=4,PolicyId=MobileCreationProfile.MalePolicy,PolicyVersion=1,PolicySha256=new string('a',64),Choices=[maleChoice]};
Check(MobileCreationProfile.CatalogValid(maleCatalog,false)&&ReferenceEquals(MobileCreationProfile.InitialChoice(maleCatalog),maleChoice),"old single male catalog preserved");
Check(ReferenceEquals(MobileCreationProfile.InitialChoice(maleCatalog with{Choices=[maleChoice,choice]}),maleChoice),"existing ordinary mixed creator retains male initial choice");
var hero=ObjGuid.Create(41,11);var map=InstGuid.Create(1,25,1);var pos=new Vector3f(1,0,2);var entered=new PlayerEnterMap(hero,map,pos,new(0,0,1));
HeroCreateBody Body(uint appearance)=>new(){Locatable=new(){InstanceGuidConsumedDiscarded=map,Position=pos,Direction=new(0,0,1)},Unit=new(){CharPrototypeId=900},Player=new(){CreateConfigId=appearance,Name="女侠原型"}};
var body=Body(10212);body.Values32[4]=1;body.Values64[3]=body.Values64[4]=100;
var encoded=MobileWorldCodec.EncodeCreateObject(new(hero,body),hero);var decoded=MobileWorldCodec.DecodeCreateObject(encoded,hero);
var projection=MobileBootstrapPresentation.ProjectHero(entered,decoded,femaleProfile:true);
Check(projection.AppearanceId==10212&&projection.Gender=="female"&&projection.ModelPath==MobileBootstrapPresentation.FemaleHeroModelPath,"real82 decoded female identity selects original female model");
body.Values64[3]=85;body.Values64[5]=7;body.Values64[6]=12;body.Values64[11]=4;body.Values64[12]=10;
var metricDecoded=MobileWorldCodec.DecodeCreateObject(MobileWorldCodec.EncodeCreateObject(new(hero,body),hero),hero);
var metricProjection=MobileBootstrapPresentation.ProjectHero(entered,metricDecoded,allowMetricMp:true,femaleProfile:true);
Check(metricProjection.AppearanceId==10212&&metricProjection.Hp==85&&metricProjection.MaxHp==100&&metricProjection.Mp==7&&metricProjection.MaxMp==12&&metricProjection.Ap==4&&metricProjection.MaxAp==10,"actual repeated82 configuration preserves real HP MP AP values without gameplay capability");
Check(projection.Level==1&&projection.Hp==100&&projection.Mp is null,"female display retains server values without invented combat resource state");
Reject(()=>MobileBootstrapPresentation.ProjectHero(entered,decoded),"old male projection rejects female82 without explicit capability");
Reject(()=>MobileBootstrapPresentation.ProjectHero(entered,decoded,allowEquipment:true,femaleProfile:true),"female projection cannot mix equipment allowance");
Reject(()=>MobileBootstrapPresentation.ProjectHero(entered with{InstanceGuid=InstGuid.Create(1,8,1)},decoded,femaleProfile:true),"female projection rejects other map");
var replacement=MobileBootstrapPresentation.ProjectHero(entered,decoded,femaleProfile:true);
var snapshot=new MobileBootstrapSnapshot(null,true,replacement,new Dictionary<ObjGuid,MobileNpcPresentation>());
Check(snapshot.ContainsCreation(hero,replacement)&&!snapshot.ContainsCreation(hero,projection)&&snapshot.Npcs.Count==0,"new82 retains distinct creation and owner-only projection");
female.Disconnect();Check(!female.FemaleProfileAccepted,"disconnect leaves capability retired");
Console.WriteLine($"FINALPASS {checks} finite female client contracts; synthetic inputs, no GUI");
