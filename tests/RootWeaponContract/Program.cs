using Jianxia2.Shared;
int n=0;void Check(bool b,string s){if(!b)throw new Exception(s);n++;Console.WriteLine("PASS "+s);}
Check(MobilePlayerRootWeaponContract.All.Count==2,"only_two_owned_source_roots");
foreach(var s in MobilePlayerRootWeaponContract.All)
{
 var d=MobilePlayerRootWeaponContract.Definition(s);Check(MobilePlayerRootWeaponContract.MatchesDefinition(d),"exact_"+s.GsSkillId);
 Check(MobilePlayerRootWeaponContract.Find(d.DefinitionId)==s&&MobilePlayerRootWeaponContract.FindClient(d.DisplaySkillId)==s,"find_"+s.GsSkillId);
 Check(d.ManaCost==3&&s.PrimaryHitCount==1,"one_primary_exactMP3_"+s.GsSkillId);
 Check(MobileBladeObserverContract.IsDefinitionValid(d)&&MobileBladeObserverContract.RequiresCompleteCapability(d),"observer_exact_complete_capability_"+s.GsSkillId);
 Check(MobileBladeObserverContract.PolicyIdFor(d)==MobileBladeObserverContract.CompletePolicyId&&MobileBladeObserverContract.VersionFor(d)==MobileBladeObserverContract.CompleteVersion,"observer_original_complete_policy_"+s.GsSkillId);
 var start=new MobileBladeObserverStart{PolicyId=MobileBladeObserverContract.CompletePolicyId,PolicyVersion=MobileBladeObserverContract.CompleteVersion,
  PublicationId=new string('a',32),ObserverCharacterId=2,ObserverGeneration=1,ObserverMovementSession=new string('b',32),MapId=8,
  CasterUid=1,CasterCharacterGeneration=1,CasterCreationGeneration=1,TargetSessionEpoch=new string('c',32),TargetUid=28732,TargetCreationGeneration=1,
  CastSerial=1,CastInstance=((ulong)1<<32)|1,Definition=d,RuntimeMode=MobileBladeRootCombatContract.RuntimeMode,MaximumHp=144};
 Check(MobileBladeObserverContract.IsStartValid(start),"observer_exact_start_"+s.GsSkillId);
 foreach(var bad in new[]{start with{PolicyVersion=1},start with{TargetCreationGeneration=0},start with{MapId=25},start with{CasterUid=2},start with{MaximumHp=1440}})
  Check(!MobileBladeObserverContract.IsStartValid(bad),"observer_bad_scope_life_policy_"+s.GsSkillId+"_"+n);
 foreach(var x in new[]{d with{Level=2},d with{ManaCost=1},d with{SourceSkillId=242},d with{DisplaySkillId=11076},d with{NormalStopMilliseconds=1000},d with{Requirement=d.Requirement! with{WeaponType=1001}},d with{Cooldown=d.Cooldown! with{DurationMs=1}},d with{ConfigurationDigest="wrong"},d with{Followup=new(242,1,1,"unknown")}})
  {Check(!MobilePlayerRootWeaponContract.MatchesDefinition(x),"tampered_"+s.GsSkillId+"_"+n);Check(!MobileBladeObserverContract.IsDefinitionValid(x),"observer_tampered_"+s.GsSkillId+"_"+n);}
}
Check(MobilePlayerRootWeaponContract.Stick.GsWeaponMask==32&&MobilePlayerRootWeaponContract.Stick.ItemType==1009,"stick_source_weapon_not_unitymask");
Check(MobilePlayerRootWeaponContract.Spear.GsWeaponMask==64&&MobilePlayerRootWeaponContract.Spear.ItemType==1006,"spear_source_weapon_not_unitymask");
Check(MobilePlayerRootWeaponContract.Stick.StopMs==701&&MobilePlayerRootWeaponContract.Spear.StopMs==1534,"full_original_keytail");
Check(MobilePlayerRootWeaponContract.Find("gs42-mobile11076-l1-three-impact-v2")==null,"old_v2_not_reinterpreted");
Check(MobilePlayerRootWeaponContract.FindClient(11807)==null,"no_child_grant");
Check(MobilePlayerRootExtensionContract.Sha256=="9F60512B3298F2E63D8E920CD2FA8AD91580268C506395BEA434A98F7F478734","catalog19_identity_unchanged");
Console.WriteLine("ROOT_WEAPON_CONTRACT_PASS "+n);
