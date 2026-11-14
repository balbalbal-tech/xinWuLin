using System;
using System.Collections.Generic;
using System.IO;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Candidate parser called by LaunchOptions; Connect explicitly blocks schema22 until full bridge closure.
// A syntactically valid intent is NOT an authenticated owner or permission to send gameplay traffic.
public sealed record NewDefault1267LaunchIntent(NewConfiguredWorldClientOptions Options,NewDefault1267Agreement? Agreement)
{
    public string EquipmentMode=>NewTrainingEquipmentProtocol.ModeFor(Agreement);
    public static NewDefault1267LaunchIntent Parse(string[] args)
    {
        var ordinary=new List<string>();
        var intent=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i++)
        {
            string key=args[i];
            if(key!=NewDefault1267Launch.ModeOption&&key!=NewDefault1267Launch.ManifestOption&&key!=NewDefault1267Launch.BindingOption)
            { ordinary.Add(key); continue; }
            if(i+1>=args.Length||string.IsNullOrWhiteSpace(args[i+1])||args[i+1].StartsWith("--",StringComparison.Ordinal)||!intent.TryAdd(key,args[++i]))
                throw new InvalidDataException("default1267_client_option");
        }
        // Delegate all existing options, paths, mode checks and dependencies unchanged.
        var options=NewConfiguredWorldClientOptions.ParseLegacy(ordinary.ToArray());
        if(intent.Count==0)return new(options,null);
        if(options.KillExperience is not null)throw new InvalidDataException("kill_experience_default1267_exclusive");
        if(intent.Count!=3)throw new InvalidDataException("default1267_client_complete_intent_required");
        var agreement=new NewDefault1267Agreement(NewDefault1267Protocol.Version,intent[NewDefault1267Launch.ModeOption],NewDefault1267Protocol.Schema,NewDefault1267Protocol.Profile,intent[NewDefault1267Launch.ManifestOption],intent[NewDefault1267Launch.BindingOption]);
        if(!NewDefault1267Agreement.Shape(agreement))throw new InvalidDataException("default1267_client_agreement_shape");
        if(!options.OrdinaryLobbyEnabled||!options.ManualLevelEnabled||!options.All31CombatEnabled||options.QuestPolicy is null||options.NpcSource is null||options.FieldAiEnabled||options.GenericDeployment is not null||options.PlayerHealthEnabled||options.PreparedStrikeEnabled||options.ObservedPreparedStrikeEnabled||options.SourceContracts is not null)
            throw new InvalidDataException("default1267_client_selected_ordinary_required");
        return new(options with{Default1267=agreement},agreement);
    }
    // Route assertion only. This bool cannot authorize selection; the server still consumes
    // its own same-stream single-use SelectionAuthorization. Call before any join send.
    public void RequireGameplayRoute(bool directorySelected)
    {
        if(Agreement is not null&&(!Options.OrdinaryLobbyEnabled||!directorySelected))
            throw new InvalidDataException("default1267_client_selected_join_required");
    }
}
