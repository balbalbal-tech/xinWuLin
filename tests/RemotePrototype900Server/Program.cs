using System.Reflection;
using Jianxia2.BusinessHost;
var p=MobileBootstrapLaunch.ReadProjection(Path.Combine(args[0],"docs/mobile-bootstrap-godot/godot-static-projection.json"));
var method=typeof(BusinessServer).GetMethod("ValidateMobileBootstrapOptions",BindingFlags.NonPublic|BindingFlags.Static)!;
void Validate(uint proto,MobileBootstrapAudience audience){var options=new BusinessServerOptions("unused","unused","unused",AdventureNavigationPath:"unused",MobileBootstrap:new(p with{HeroPrototypeId=proto},Audience:audience));method.Invoke(null,[options]);}
Validate(900,MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission);Console.WriteLine("PASS configured900 startup admission");
try{Validate(1011,MobileBootstrapAudience.GodotTwoPlayerRepeatedAdmission);throw new Exception("unsupported accepted");}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException i&&i.Message=="mobile_two_player_prototype_900_required"){Console.WriteLine("PASS wrong prototype rejected before Host allocation/listening");}
Validate(1011,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);Console.WriteLine("PASS existing singleHero profile remains unchanged");
Console.WriteLine("PASS 3 startup validation checks");
