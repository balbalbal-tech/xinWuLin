using System.Reflection;
using System.Text.Json;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
internal static class SourceOfferChecks
{
 const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
 static object? Sources(MobileBootstrapClient client)=>typeof(MobileBootstrapClient).GetField("_configuredSourceOffer",Private)!.GetValue(client);
 internal static void Cleared(MobileBootstrapClient client,Action<bool,string> check)=>check(Sources(client)is null&&Equals(typeof(MobileBootstrapClient).GetField("_configuredCombatAccepted",Private)!.GetValue(client),false),"disconnect clears source offer and capability");
 internal static void Run(MobileBootstrapClient client,AuthResult auth,ConfiguredWeaponViewV2 view,Action<bool,string> check)
 {
  var offer=ConfiguredWeaponSourceOffers.Validate(auth.ConfiguredSourceOffer);check(Sources(client) is ConfiguredWeaponSourceOfferV3 current&&current.Sha256==offer.Sha256,"actual Auth source set committed");
  void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or TargetInvocationException){rejected=true;}check(rejected,label);}
  var preflight=typeof(MobileBootstrapClient).GetMethod("PreflightConfiguredCombatAuthentication",Private)!;
  object before=Sources(client)!;
  Reject(()=>preflight.Invoke(client,[auth with{ConfiguredSourceOffer=offer with{Sha256=new string('0',64)}}]),"bad source-set digest rejected by pure preflight");
  check(ReferenceEquals(before,Sources(client)),"failed preflight leaves accepted source state unchanged");
  _=preflight.Invoke(client,[auth]);check(ReferenceEquals(before,Sources(client)),"successful preflight also has no side effects");
  var binding=new ConfiguredWeaponSourceBindingV3(3,new string('b',64),new string('c',64));var item=view.Items.Single();
  var forged=item with{SourceBinding=binding,DefinitionSha256=ConfiguredWeaponViewValidation.DefinitionHash(item.TemplateKey,binding)};
  var changed=view with{Version=3,CapabilitySha256=ConfiguredWeaponCombatContract.Sha256,Items=Array.AsReadOnly(new[]{forged})};
  ConfiguredWeaponViewValidation.Validate(changed,view.Character,true);
  Reject(()=>ConfiguredWeaponSourceOffers.ValidateView(offer,changed),"self-consistent but unoffered source rejected");
  check(ReferenceEquals(before,Sources(client)),"cross-source rejected view does not replace current source set");
  string json=JsonSerializer.Serialize(offer);
  check(ConfiguredWeaponSourceOffers.Validate(JsonSerializer.Deserialize<ConfiguredWeaponSourceOfferV3>(json)).Sha256==offer.Sha256,"bounded offer JSON roundtrip");
  Reject(()=>JsonSerializer.Deserialize<ConfiguredWeaponSourceOfferV3>(json.Replace("\"version\":3","\"version\":3,\"version\":3")),"duplicate offer keys rejected");
  Reject(()=>JsonSerializer.Deserialize<ConfiguredWeaponSourceOfferV3>(json.Insert(1,"\"unknown\":0,")),"unknown offer fields rejected");
  Reject(()=>JsonSerializer.Deserialize<ConfiguredWeaponSourceOfferV3>("{\"version\":3,\"sha256\":\""+new string('a',32769)+"\",\"bindings\":[]}"),"oversized source offer rejected");
  string descriptor=JsonSerializer.Serialize(new{templateKey=item.TemplateKey,binding=new{version=3,sourceSha256=new string('b',64),rowSha256=new string('c',64)},definitionSha256=forged.DefinitionSha256});
  Reject(()=>JsonSerializer.Deserialize<ConfiguredWeaponSourceOfferV3>("{\"version\":3,\"sha256\":\""+new string('a',64)+"\",\"bindings\":["+string.Join(',',Enumerable.Repeat(descriptor,65))+"]}"),"65 source descriptors exceed bound");
  Reject(()=>JsonSerializer.Deserialize<ConfiguredWeaponSourceOfferV3>("{\"version\":3,\"sha256\":{},\"bindings\":[]}"),"nested object in scalar offer field rejected");
  if(offer.Bindings.Count>0)
  {
   Reject(()=>ConfiguredWeaponSourceOffers.Create([offer.Bindings[0],offer.Bindings[0]]),"duplicate source descriptors rejected");
   Reject(()=>JsonSerializer.Deserialize<ConfiguredWeaponSourceOfferV3>(json.Replace("\"rowSha256\":","\"bad\":0,\"rowSha256\":")),"nested unknown source field rejected");
  }
 }
}
