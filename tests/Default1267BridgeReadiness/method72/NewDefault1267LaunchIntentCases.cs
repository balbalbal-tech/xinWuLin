using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Jianxia2.Client.Business;
using Jianxia2.Shared.ConfiguredWorld;
// Pure method test entry point; no engine, filesystem reads, sockets or store creation.
// Not run or compiled in this source-only candidate.
public static class NewDefault1267LaunchIntentCases
{
    public static int Run()
    {
        int checks=0;
        string[] names=new[]{"legacy_directory_options", "legacy_equipment14", "legacy_direct_route", "exact_agreement", "equipment22", "selected_route", "direct22_route_rejected", "actual_parse_retains_agreement", "mode_missing", "mode_wrong", "mode_duplicate", "manifest_missing", "manifest_wrong", "manifest_duplicate", "binding_missing", "binding_wrong", "binding_duplicate", "missing_manual", "missing_all31", "missing_questmode", "missing_questpolicy", "missing_npcsource", "direct22_parse_rejected", "legacy_direct_parse", "conflict_prepared", "conflict_observed", "conflict_field", "manifest_empty", "manifest_short", "manifest_nonhex", "binding_empty", "binding_short", "binding_nonhex", "missing_mode_value", "server_deployment_rejected"};
        void Check(bool ok){checks++;if(!ok)throw new Exception("launch_intent_case_"+checks);Console.WriteLine("CHECK parser/"+names[checks-1]);}
        void Reject(Action action){bool rejected=false;try{action();}catch(InvalidDataException){rejected=true;}Check(rejected);}
        string path=Path.GetFullPath("unused-source-fixture");
        var baseline=new Dictionary<string,string>{
            ["--configured-world-profile"]=NewConfiguredWorldContract.Profile,
            ["--configured-world-config"]=path,["--configured-world-population"]=path,
            [NewOrdinaryCharacterDirectoryLaunch.Option]=NewOrdinaryCharacterLobbyProtocol.Mode,
            [NewOrdinaryCharacterDirectoryLaunch.TokenFileOption]=path,
            [NewConfiguredQuest1201Protocol.ModeOption]=NewConfiguredQuest1201Protocol.Mode,
            [NewConfiguredQuest1201Protocol.PolicyOption]=path,[NewConfiguredNpcReadProtocol.SourceOption]=path,
            [NewConfiguredAll31CombatProtocol.ModeOption]=NewConfiguredAll31CombatProtocol.Mode,
            [NewConfiguredAll31CombatProtocol.RegistryOption]=path,
            [NewConfiguredManualLevelProtocol.ModeOption]=NewConfiguredManualLevelProtocol.Mode};
        string[] Args(Dictionary<string,string> d)=>d.SelectMany(x=>new[]{x.Key,x.Value}).ToArray();
        var selected=new Dictionary<string,string>(baseline){
            [NewDefault1267Launch.ModeOption]=NewDefault1267Protocol.Mode,
            [NewDefault1267Launch.ManifestOption]=new string('a',64),
            [NewDefault1267Launch.BindingOption]=new string('b',64)};
        var legacy=NewDefault1267LaunchIntent.Parse(Args(baseline));
        Check(legacy.Options==NewConfiguredWorldClientOptions.Parse(Args(baseline))&&legacy.Agreement is null);
        Check(legacy.EquipmentMode==NewTrainingEquipmentProtocol.Mode);
        legacy.RequireGameplayRoute(false); Check(true);
        var valid=NewDefault1267LaunchIntent.Parse(Args(selected));
        Check(valid.Agreement==new NewDefault1267Agreement(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,new string('a',64),new string('b',64)));
        Check(valid.EquipmentMode==NewTrainingEquipmentProtocol.Default1267Mode);
        valid.RequireGameplayRoute(true); Check(true);
        Reject(()=>valid.RequireGameplayRoute(false));
        // Real Parse must retain the intent; Connect still blocks runtime enabling.
        Check(NewConfiguredWorldClientOptions.Parse(Args(selected)).Default1267==valid.Agreement);
        foreach(var key in new[]{NewDefault1267Launch.ModeOption,NewDefault1267Launch.ManifestOption,NewDefault1267Launch.BindingOption})
        {
            var missing=new Dictionary<string,string>(selected);missing.Remove(key);Reject(()=>NewDefault1267LaunchIntent.Parse(Args(missing)));
            var wrong=new Dictionary<string,string>(selected){[key]="wrong"};Reject(()=>NewDefault1267LaunchIntent.Parse(Args(wrong)));
            Reject(()=>NewDefault1267LaunchIntent.Parse(Args(selected).Concat(new[]{key,selected[key]}).ToArray()));
        }
        foreach(var key in new[]{NewConfiguredManualLevelProtocol.ModeOption,NewConfiguredAll31CombatProtocol.ModeOption,NewConfiguredQuest1201Protocol.ModeOption,NewConfiguredQuest1201Protocol.PolicyOption,NewConfiguredNpcReadProtocol.SourceOption})
        {var missing=new Dictionary<string,string>(selected);missing.Remove(key);Reject(()=>NewDefault1267LaunchIntent.Parse(Args(missing)));}
        var direct=new Dictionary<string,string>(selected);direct.Remove(NewOrdinaryCharacterDirectoryLaunch.Option);direct.Remove(NewOrdinaryCharacterDirectoryLaunch.TokenFileOption);direct["--configured-world-token-file"]=path;
        Reject(()=>NewDefault1267LaunchIntent.Parse(Args(direct)));
        direct.Remove(NewDefault1267Launch.ModeOption);direct.Remove(NewDefault1267Launch.ManifestOption);direct.Remove(NewDefault1267Launch.BindingOption);
        Check(NewDefault1267LaunchIntent.Parse(Args(direct)).Options==NewConfiguredWorldClientOptions.Parse(Args(direct)));
        foreach(var pair in new[]{
            ("--configured-world-prepared-strike",NewConfiguredPreparedStrikeProtocol.Mode),
            (NewConfiguredWorldClientOptions.ObservedPreparedStrikeOption,NewConfiguredObservedPreparedStrikeProtocol.Mode),
            (NewConfiguredFieldAiProtocol.ModeOption,NewConfiguredFieldAiProtocol.Mode)})
        {var conflict=new Dictionary<string,string>(selected){[pair.Item1]=pair.Item2};Reject(()=>NewDefault1267LaunchIntent.Parse(Args(conflict)));}
        foreach(var key in new[]{NewDefault1267Launch.ManifestOption,NewDefault1267Launch.BindingOption})
        {foreach(var value in new[]{"",new string('a',63),new string('g',64)})
        {var malformed=new Dictionary<string,string>(selected){[key]=value};Reject(()=>NewDefault1267LaunchIntent.Parse(Args(malformed)));}}
        Reject(()=>NewDefault1267LaunchIntent.Parse(Args(baseline).Concat(new[]{NewDefault1267Launch.ModeOption}).ToArray()));
        Reject(()=>NewDefault1267LaunchIntent.Parse(Args(selected).Concat(new[]{NewDefault1267Launch.DeploymentOption,path}).ToArray()));
        return checks;
    }
}
