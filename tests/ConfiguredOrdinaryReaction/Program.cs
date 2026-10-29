using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using XinWuLin.All31SourceMonsters;
int n=0;void Check(bool value){n++;if(!value)throw new Exception("check_"+n);}
MonsterRow Row(uint proto,uint model)=>JsonSerializer.Deserialize<MonsterRow>(JsonSerializer.Serialize(new {PrototypeId=proto,ModelId=model,Role="Monster",SourceTable="creature_spawn",SourceJoinCombat=true,SourceUndead=false}))!;
var wolf=Row(1185,4060);Check(NewConfiguredOrdinaryReactionSource.Eligible(wolf));
Check(NewConfiguredOrdinaryReactionSource.Eligible(wolf with{MapId=170,SpawnId=987654,EntityId=123}));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(wolf with{Role="Npc"}));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(wolf with{SourceUndead=true}));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(wolf with{SourceJoinCombat=false}));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(wolf with{ModelId=1}));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(wolf with{PrototypeId=uint.MaxValue}));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(Row(1182,4052)));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(Row(3426,4052)));
Check(!NewConfiguredOrdinaryReactionSource.Eligible(Row(1958,1709)));
Check(NewConfiguredOrdinaryReactionSource.TryDirection(0,0,3,4,out var x,out var z)&&Math.Abs(x-.6)<1e-12&&Math.Abs(z-.8)<1e-12);
Check(NewConfiguredOrdinaryReactionSource.TryDirection(1,2,-2,-2,out x,out z)&&x<0&&z<0&&Math.Abs(x*x+z*z-1)<1e-12);
Check(!NewConfiguredOrdinaryReactionSource.TryDirection(1,2,1,2,out _,out _));
Check(!NewConfiguredOrdinaryReactionSource.TryDirection(double.NaN,0,1,1,out _,out _));
Check(!NewConfiguredOrdinaryReactionSource.TryDirection(0,0,double.PositiveInfinity,1,out _,out _));
using(var s=new MemoryStream(System.Text.Encoding.UTF8.GetBytes("[{\"prototypeId\":1,\"runSpeed\":1},{\"prototypeId\":1,\"runSpeed\":1}]"))){bool rejected=false;try{NewConfiguredOrdinaryReactionSource.Parse(s);}catch(InvalidDataException){rejected=true;}Check(rejected);}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks=n,scope="NEW_source_eligibility_and_server_direction_not_full_ai"}));
