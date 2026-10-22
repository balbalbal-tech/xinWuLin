using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
int checks=0;void Check(bool ok,string why){if(!ok)throw new Exception(why);checks++;Console.WriteLine("PASS "+why);}
void Reject(Action a,string why){bool denied=false;try{a();}catch(InvalidOperationException){denied=true;}Check(denied,why);}
Check(MobileBladeManaV2Contract.SourceDigest==ConfiguredSkillManaDebit.V2SourceDigest,"shared and sealed debit share source digest");
foreach(var pair in new[]{(Old:BladeRootCombatDefinitions.Catalog44All,New:BladeRootCombatDefinitions.All),(Old:BladeRootEnduranceDefinitions.Catalog44All,New:BladeRootEnduranceDefinitions.All)})
{
 Check(MobileBladeManaV2Contract.MatchesCatalogVersion(44,pair.Old),"legacy44 shape");Check(MobileBladeManaV2Contract.MatchesCatalogVersion(45,pair.New),"current45 shape");
 Check(!MobileBladeManaV2Contract.MatchesCatalogVersion(45,pair.Old)&&!MobileBladeManaV2Contract.MatchesCatalogVersion(44,pair.New),"cross-domain catalogs rejected");
 Check(pair.Old.Count==pair.New.Count,"no new skills admitted");
 foreach(var old in pair.Old)
 {
  var current=pair.New.Single(d=>d.DisplaySkillId==old.DisplaySkillId);
  if(!MobileBladeManaV2Contract.IsV2(current.DefinitionId)){Check(old==current,"untouched other definition "+old.SourceSkillId);continue;}
  Check(current==MobileBladeManaV2Contract.Upgrade(old),"exact generated v2 wrapper "+old.SourceSkillId);
  Check(current.Requirement!.Amount==current.ManaCost&&MobileLuohanRootContract.IsRequirementValid(current),"shared resource and cost agree "+old.SourceSkillId);
  Check(ConfiguredSkillManaDebit.RequireV2(current.SourceSkillId,current.DisplaySkillId,1,current.ManaCost).Cost==current.ManaCost,"actual v2 token from Host definition "+old.SourceSkillId);
  Check(ConfiguredSkillManaDebit.Require(old.SourceSkillId,old.DisplaySkillId,1,old.ManaCost,true).Cost==old.ManaCost,"v1 token preserved "+old.SourceSkillId);
  Check(!MobileBladeManaV2Contract.MatchesDefinition(current with{ManaCost=current.ManaCost+1}),"cost tamper rejected");
  Check(!MobileBladeManaV2Contract.MatchesDefinition(current with{DefinitionId=old.DefinitionId}),"identity crossover rejected");
 }
}
Check(MobileBladeManaV2Contract.AcceptsClientCatalog(true,false,44)&&MobileBladeManaV2Contract.AcceptsClientCatalog(true,false,45),"v1 world accepts old and new client capability");
Check(MobileBladeManaV2Contract.AcceptsClientCatalog(true,true,45)&&!MobileBladeManaV2Contract.AcceptsClientCatalog(true,true,44),"v2 world requires explicit45 capability");
foreach(int bad in new[]{-1,0,43,46})Check(!MobileBladeManaV2Contract.AcceptsClientCatalog(true,false,bad)&&!MobileBladeManaV2Contract.AcceptsClientCatalog(true,true,bad),"unknown catalog denied");
foreach(var d in BladeActionDefinitions.All)Check(d.ManaCost==1&&ConfiguredSkillManaDebit.Require(d.SourceSkillId,d.DisplaySkillId,1,1,false).Cost==1,"demo MP1 preserved");
foreach(int skill in new[]{116,722}){var d=BladeRootCombatDefinitions.All.Single(d=>d.SourceSkillId==skill);Check(d.ManaCost==3&&!MobileBladeManaV2Contract.IsV2(d.DefinitionId),"weapon MP3 preserved");Reject(()=>ConfiguredSkillManaDebit.RequireV2(skill,d.DisplaySkillId,1,3),"weapon not granted v2 token");}
Reject(()=>ConfiguredSkillManaDebit.RequireV2(99999,99999,1,1),"unknown skill refused");
foreach(var item in new[]{(48,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.Hash),(49,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.FieldHash),(50,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.EnduranceHash),(51,MobileBladeRootCombatContract.RuntimeMode,MobileBladeRootCombatPolicy.V2Hash),(52,MobileBladeRootFieldContract.RuntimeMode,MobileBladeRootCombatPolicy.V2FieldHash),(53,MobileBladeRootEnduranceContract.RuntimeMode,MobileBladeRootCombatPolicy.V2EnduranceHash)})
{
 var state=new OnlineState{MobileTumoWorld=new(){Version=item.Item1,Policy=item.Item2,Sha256=item.Item3}};
 Check(MobileBladeRootCombatPolicy.WorldEnabled(state)&&MobileBladeRootCombatPolicy.LedgerVersion(state)==item.Item1,"explicit policy world pair "+item.Item1);
 Check(MobileBladeRootCombatPolicy.CatalogVersion(state)==(item.Item1<51?44:45),"explicit world catalog route "+item.Item1);
 state.MobileTumoWorld=state.MobileTumoWorld with{Sha256=new string('0',64)};Check(!MobileBladeRootCombatPolicy.WorldEnabled(state),"wrong source/world digest rejected "+item.Item1);
}
Console.WriteLine("PASS "+checks+" v2 structural checks; NOT whole-store or TCP acceptance evidence");
