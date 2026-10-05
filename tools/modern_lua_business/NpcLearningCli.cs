using System.Globalization;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessScripts;

// Operator-owned JSON-lines tool; this is not a game client or login protocol.
internal static class NpcLearningCli
{
    private static long Number(string value)=>long.Parse(value,CultureInfo.InvariantCulture);
    internal static int Run(string[] args)
    {
        if(args.Length<3)throw new ArgumentException("npc-init data save player generation level | npc-session data save player generation | npc-inspect data save");
        bool transfer=args[0] is "npc-init-transfer" or "npc-session-transfer" or "npc-inspect-transfer";
        IReadOnlyList<LearningActorSeed>? seeds=args[0] switch
        {
            "npc-init-transfer" when args.Length==12=>[TransferSeed(args)],
            "npc-session-transfer" when args.Length==6=>null,
            "npc-inspect-transfer" when args.Length==4=>null,
            "npc-init" when args.Length==6=>[new(Number(args[3]),checked((int)Number(args[4])),checked((int)Number(args[5])),100,[])],
            "npc-init-economy" when args.Length==11=>[EconomicSeed(args)],
            "npc-session" when args.Length==5=>null,
            "npc-inspect" when args.Length==3=>null,
            _=>throw new ArgumentException("invalid_npc_command")
        };
        using TransferWorldCatalog? worlds=transfer?TransferWorldCatalog.Load(args[3]):null;
        using NpcLearningService service=new(args[1],args[2],seeds,worlds:worlds,newParties:args[0]=="npc-init-transfer"?[]:null);
        if(args[0] is not("npc-session" or "npc-session-transfer")){Write(new{state=service.Snapshot(),npc=NpcLearningService.LiFengShou,worlds=worlds is null?null:service.WorldMemberships(),resources=worlds?.Snapshot()});return 0;}
        int actorIndex=transfer?4:3;ActorToken actor=new(Number(args[actorIndex]),checked((int)Number(args[actorIndex+1])));
        for(string? line=ReadBoundedLine();line is not null;line=ReadBoundedLine())
        {
            try
            {
                using JsonDocument doc=JsonDocument.Parse(line);JsonElement command=doc.RootElement;
                string op=command.GetProperty("op").GetString()??throw new InvalidDataException("missing_operation");
                if(op=="quit"){Write(new{ok=true,closed=true});return 0;}
                if(op=="snapshot"){Write(new{ok=true,state=service.Snapshot(),worlds=worlds is null?null:service.WorldMemberships()});continue;}
                LearningResult result=op switch
                {
                    "open"=>service.Open(actor,NpcLearningService.LiFengShou.Token),
                    "choose"=>service.Choose(actor,NpcLearningService.LiFengShou.Token,
                        command.GetProperty("session").GetString()??"",command.GetProperty("revision").GetInt32(),command.GetProperty("option").GetString()??""),
                    _=>throw new InvalidDataException("unknown_operation")
                };
                Write(new{ok=result.ScriptSucceeded&&result.Saved,result,dialogue=result.Dialogue is null?null:new
                {
                    result.Dialogue.Session,result.Dialogue.Revision,title=NpcLearningService.Decode(result.Dialogue.TitleBase64),
                    options=result.Dialogue.Options.Select(x=>new{x.Token,label=NpcLearningService.Decode(x.LabelBase64),x.Available,x.UnavailableReason})
                }});
            }
            catch(Exception ex){Write(new{ok=false,error=ex.GetType().Name+": "+ex.Message});}
        }
        return 0;
    }
    // These are explicit NEW fixture values. No missing travel/cash/team state is defaulted.
    private static LearningActorSeed TransferSeed(string[] args)
    {
        if(args[10]!="no-party"||args[11]!="owned-npc-only")throw new ArgumentException("explicit_no_party_and_owned_npc_domain_required");
        return new(Number(args[4]),checked((int)Number(args[5])),checked((int)Number(args[6])),100,
            [new(3,checked((int)Number(args[7])),checked((int)Number(args[8])),0)],Travel:new(){FightState=checked((int)Number(args[9])),PartyId=null,InteractionDomain=args[11]});
    }
    private static LearningActorSeed EconomicSeed(string[] args)
    {
        if(args[10].Length>8192)throw new InvalidDataException("recipe_seed_size_limit");
        List<long> recipes=JsonSerializer.Deserialize<List<long>>(args[10])??throw new InvalidDataException("explicit_recipe_list_required");
        return new(Number(args[3]),checked((int)Number(args[4])),checked((int)Number(args[5])),100,
            [new(3,checked((int)Number(args[6])),checked((int)Number(args[7])),0)],Economy:new(){Cash=Number(args[8]),ForgetTask1941=Number(args[9]),Skill3Recipes=recipes});
    }
    private static string? ReadBoundedLine()
    {
        StringBuilder builder=new();
        while(true)
        {
            int value=Console.In.Read();if(value<0)return builder.Length==0?null:builder.ToString();
            if(value=='\n')return builder.ToString().TrimEnd('\r');
            if(builder.Length==4096)throw new InvalidDataException("command_line_size_limit");builder.Append((char)value);
        }
    }
    private static void Write(object value)=>Console.WriteLine(JsonSerializer.Serialize(value));
}
