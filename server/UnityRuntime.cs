using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Server;

/// <summary>Opt-in source-data host. Missing server semantics fail closed; the old rules remain demo fixtures.</summary>
public sealed partial class GameServer
{
    private const string UnitySourceCommit="10997606fbcb870f23762487239e6a5fa9f7db72";
    private JsonElement _unityRoles,_unityNpcs,_unityItems;
    private readonly Dictionary<uint,NpcState> _nativeNpcs=[];
    private readonly Dictionary<uint,JsonElement> _nativeItems=[];
    private JsonElement _nativeRole;
    private List<NativeModelState> _nativeBody=[];
    private readonly Dictionary<uint,(string Sprite,string Atlas)> _nativeIcons=[];
    private string UnityDataDirectory=>_options.UnityDataDirectory??Path.Combine(AppContext.BaseDirectory,"data");
    private JsonElement ReadUnityData(string name)
    {
        string path=Path.Combine(UnityDataDirectory,name);
        if(!File.Exists(path))throw new InvalidDataException("unity_data_missing:"+name);
        byte[] bytes=File.ReadAllBytes(path);
        if(!_unityExpectedHashes.TryGetValue(name,out var hash)||Sha256(bytes)!=hash)throw new InvalidDataException("configuration_output_hash_mismatch:"+name);
        using var doc=JsonDocument.Parse(bytes);var root=doc.RootElement;
        if(root.GetProperty("formatVersion").GetInt32()!=1||root.GetProperty("provenance").GetProperty("sourceCommit").GetString()!=UnitySourceCommit)
            throw new InvalidDataException("unity_data_provenance:"+name);
        return root.Clone();
    }
    private GameRules LoadUnityRuntime(GameRules transportRules)
    {
        LoadUnityConfiguration();
        if(_options.UnityCombat){if(transportRules.TickSeconds>.1f)throw new InvalidDataException("native_combat_tick_must_not_exceed_100ms");LoadNativeCombatRules();}
        _unityRoles=ReadUnityData("unity_roles.json");_unityNpcs=ReadUnityData("unity_npcs.json");_unityItems=ReadUnityData("unity_items.json");
        foreach(var icon in ReadUnityData("unity_item_icons.json").GetProperty("records").EnumerateArray())
            _nativeIcons.TryAdd(U(icon,"itemIconId"),(S(icon.GetProperty("iconResource"),"strFile"),S(icon.GetProperty("iconAtlas"),"name")));
        _nativeRole=_unityRoles.GetProperty("roles").EnumerateArray().Single(r=>U(r.GetProperty("native"),"Id")==1011);
        var role=_nativeRole.GetProperty("native");
        _nativeBody=new[]{"modHr","modHd","modBd","modLe"}.Select(k=>NativeModel(_nativeRole.GetProperty("defaultBodyModels").GetProperty(k))!).ToList();
        foreach(var item in _unityItems.GetProperty("items").EnumerateArray())_nativeItems.Add(U(item.GetProperty("native"),"itemTypeID"),item);
        foreach(var npc in _unityNpcs.GetProperty("npcs").EnumerateArray())
        {
            var spawn=npc.GetProperty("spawn");var proto=npc.GetProperty("prototype");var model=NativeModel(npc.GetProperty("model"))??throw new InvalidDataException("unity_npc_model_missing");
            uint map=U(spawn,"map_id"),id=U(spawn,"spawnId");
            var state=new NpcState{Id=id,SourceSpawnId=id,SourceEntryId=U(spawn,"entry"),SourceMapId=map,MapId=UnityClientMap(map),SourceKey=$"unity:{map}:{id}",
                Name=S(npc,"name"),Role="native",Position=new(F(spawn,"x"),F(spawn,"y"),F(spawn,"z")),HeadingDegrees=F(spawn,"o"),
                ModelId=model.ModelId,ModelResource=model.ResourceName,ModelPath=model.ModelPath,DefaultAnimation=model.DefaultAnimation,ModelScale=F(proto,"modelScale"),
                LeftProp=NativeModel(npc.GetProperty("leftWeapon")),RightProp=NativeModel(npc.GetProperty("rightWeapon")),
                HideName=proto.GetProperty("charFlags").GetProperty("isHideName").GetBoolean(),Interactive=true,InteractionRadius=F(proto,"interactiveBestDist"),
                Functions=npc.GetProperty("functions").EnumerateArray().Select(f=>new NativeNpcFunction{Id=U(f,"Id"),Type=U(f,"funcType"),Param1=U(f,"funcParam1"),Param2=U(f,"funcParam2"),Params1=UInts(f,"funcVParams1"),Params2=UInts(f,"funcVParams2"),Supported=false}).ToList()};
            if(!state.Position.IsFinite||!float.IsFinite(state.HeadingDegrees)||state.ModelScale<=0||state.InteractionRadius<=0||!_nativeNpcs.TryAdd(id,state))throw new InvalidDataException("unity_npc_invalid_or_duplicate");
        }
        LoadUnityQuests();
        if(_nativeNpcs.Count!=68)throw new InvalidDataException("unity_npc_scope_mismatch");
        var birth=role.GetProperty("birthPos");uint birthMap=UnityClientMap(U(role,"birthMap"));
        var scene=_unityNpcs.GetProperty("maps").EnumerateArray().Single(m=>U(m,"clientMapId")==birthMap).GetProperty("scene");
        return transportRules with{Ruleset="unity-source-runtime-v1",MapId=birthMap,Spawn=new(birth[0].GetSingle(),birth[1].GetSingle(),birth[2].GetSingle()),
            MinX=F(scene,"world_min_x"),MaxX=F(scene,"world_max_x"),MinZ=F(scene,"world_min_z"),MaxZ=F(scene,"world_max_z"),
            MonsterSpawns=[],KillExperience=0,LootGold=0,QuestKills=0,QuestRewardGold=0,SpawnSafeRadius=0,PlayerMaxHp=1,PlayerMaxMp=1,PlayerAttack=0};
    }
    private void LoadUnityZones()
    {
        if(_options.CatalogPath is not { } catalogPath||!File.Exists(catalogPath))throw new InvalidDataException("unity_runtime_requires_catalog");
        using var catalog=JsonDocument.Parse(File.ReadAllBytes(catalogPath));string root=Path.GetDirectoryName(Path.GetFullPath(catalogPath))!;
        foreach(var map in _unityNpcs.GetProperty("maps").EnumerateArray())
        {
            uint id=U(map,"clientMapId");var native=map.GetProperty("map");var scene=map.GetProperty("scene");
            var entry=catalog.RootElement.GetProperty("maps").EnumerateArray().SingleOrDefault(m=>U(m,"id")==id&&S(m,"status")=="converted");
            if(entry.ValueKind!=JsonValueKind.Object)throw new InvalidDataException("unity_map_unavailable:"+id);
            string asset=S(entry,"path");const string prefix="res://assets/maps/";
            if(!asset.StartsWith(prefix,StringComparison.Ordinal))throw new InvalidDataException("unity_map_asset_path");
            string file=Path.GetFullPath(Path.Combine(root,asset[prefix.Length..]));
            if(!file.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.Ordinal))throw new InvalidDataException("unity_map_asset_path");
            var nav=NavigationSurface.Load(file);
            if(nav.ValidatedSpawn==null)throw new InvalidDataException("unity_runtime_requires_native_navigation:"+id);
            Vec3 spawn=id==Rules.MapId?Rules.Spawn:nav.ValidatedSpawn.Value;
            if(!nav.Contains(spawn.X,spawn.Z))throw new InvalidDataException("unity_source_birth_not_walkable:"+id);
            var rules=Rules with{MapId=id,Spawn=spawn,MinX=F(scene,"world_min_x"),MaxX=F(scene,"world_max_x"),MinZ=F(scene,"world_min_z"),MaxZ=F(scene,"world_max_z"),Skills=[]};
            var zone=new WorldZone{Id="world:"+id,Rules=rules,Navigation=nav,Summary=new(){MapId=id,Name=S(native,"strName"),AssetPath=asset,Spawn=spawn,MinimumLevel=1,RecommendedLevel=1}};
            _worldZones.Add(id,zone);_zones.Add(zone.Id,zone);
        }
        _contextZone=HomeZone;
    }
    private uint UnityClientMap(uint nativeMap)=>U(_unityNpcs.GetProperty("maps").EnumerateArray().Single(m=>U(m.GetProperty("map"),"Id")==nativeMap),"clientMapId");
    private static NativeModelState? NativeModel(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Null)return null;
        var native=e.GetProperty("native");string resource=S(native,"strFile");
        if(resource.Length==0||resource.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c!='_'))throw new InvalidDataException("unity_model_resource_name");
        return new(){ModelId=U(native,"Id"),ResourceName=resource,ModelPath="res://assets/characters/"+resource+".gltf",DefaultAnimation=e.TryGetProperty("defaultAnimation",out var a)&&a.ValueKind==JsonValueKind.Object?S(a,"name"):""};
    }
    private static uint U(JsonElement e,string key)=>e.GetProperty(key).GetUInt32();
    private static float F(JsonElement e,string key)=>e.GetProperty(key).GetSingle();
    private static string S(JsonElement e,string key)=>e.GetProperty(key).GetString()??"";
    private static List<uint> UInts(JsonElement e,string key)=>e.GetProperty(key).ValueKind==JsonValueKind.Array?e.GetProperty(key).EnumerateArray().Select(x=>x.GetUInt32()).ToList():[];
    private Vec3 ValidateUnityPosition(Vec3 p)
    {
        if(!ValidPoint(p)||_navigation==null||!_navigation.Contains(p.X,p.Z))throw new InvalidDataException("native_saved_position_invalid");return p;
    }
    private bool BlockUnsupportedUnityOperation(Peer peer,ushort op,string requestId)
    {
        if(_options.UnityCombat&&peer.CharacterId is uint id&&_players.TryGetValue(id,out var p)&&op is Op.Move or Op.Travel or Op.Equip)
        {
            if(p.Record.Hp<=0){Reply(peer,op,false,"dead",requestId);return true;}
            if(p.NativeActionUntil>Now){Reply(peer,op,false,"action_locked",requestId);return true;}
        }
        string? error=op switch{
            Op.Cast or Op.Revive when !_options.UnityCombat=>"native_combat_host_unavailable",
            Op.ShopCatalog or Op.ShopBuy or Op.ShopSell or Op.Forge=>"native_service_host_unavailable",
            Op.SkillUpgrade=>"native_learning_cost_unresolved",
            Op.DungeonEnter or Op.DungeonLeave or Op.DungeonClaim=>"native_dungeon_host_unavailable",
            Op.Mount=>"native_mount_ownership_unresolved",
            Op.UseItem or Op.Pickup=>"native_item_effect_host_unavailable",
            SocialOp.TradeInvite or SocialOp.TradeRespond or SocialOp.TradeOffer or SocialOp.TradeConfirm=>"native_trade_host_unavailable",
            _=>null};
        if(error==null)return false;Reply(peer,op,false,error,requestId);return true;
    }
    private void CreateUnityCharacter(Peer peer,CharacterCreateRequest request)
    {
        using var zoneScope=EnterZone(HomeZone);string name=(request.Name??"").Trim();
        if(name.Length is <2 or >20||name.Any(char.IsControl)){Reply(peer,Op.CharacterCreate,false,"invalid_character",request.RequestId);return;}
        if(request.AppearanceId!=1011||request.Gender!="male"||request.Archetype!="sword"){Reply(peer,Op.CharacterCreate,false,"native_role_not_enabled",request.RequestId);return;}
        var account=_store.State.Accounts[peer.Account!];
        if(account.CharacterIds.Count(id=>!_store.State.Characters[id].Archived)>=4){Reply(peer,Op.CharacterCreate,false,"character_limit",request.RequestId);return;}
        if(account.CharacterIds.Count>=100){Reply(peer,Op.CharacterCreate,false,"character_history_limit",request.RequestId);return;}
        if(_store.State.Characters.Values.Any(c=>c.Name.Equals(name,StringComparison.OrdinalIgnoreCase))){Reply(peer,Op.CharacterCreate,false,"name_taken",request.RequestId);return;}
        uint id=_store.State.NextCharacterId;
        var c=new CharacterRecord{Id=id,Name=name,Account=peer.Account!,NativeRoleId=1011,AppearanceId=1011,Archetype="sword",Gender="male",MapId=Rules.MapId,Position=ValidateUnityPosition(Rules.Spawn),Hp=1,Mp=0};
        if(_options.UnityCombat)InitializeNativePlayerCombat(c);
        uint next=_store.State.NextItemId;
        foreach(var stack in _nativeRole.GetProperty("initialInventory").EnumerateArray())c.Inventory.Add(MakeUnityItem(U(stack,"itemTypeID"),next++,stack.GetProperty("count").GetInt32()));
        _store.State.NextCharacterId++;_store.State.NextItemId=next;_store.State.Characters.Add(id,c);account.CharacterIds.Add(id);
        SavePersistentState();SendCharacters(peer,request.RequestId);
    }
    private InventoryItem MakeUnityItem(uint nativeId,uint instanceId,int quantity)
    {
        var row=_nativeItems[nativeId];var p=row.GetProperty("native");var equip=row.GetProperty("equipment");var model=NativeModel(row.GetProperty("model"));uint icon=U(p,"itemIconId");
        if(quantity<1||quantity>p.GetProperty("itemStack").GetInt32())throw new InvalidDataException("native_item_stack_invalid");
        return new(){InstanceId=instanceId,NativeItemId=nativeId,DefinitionId="unity:"+nativeId,Name=S(row,"name"),Description=S(row.GetProperty("descriptionText"),"stringCN"),Quantity=quantity,Equipped=false,
            Kind=U(p,"itemClass")==1&&U(p,"itemSubClass")==1?"weapon":"native",Slot=U(p,"itemClass")==1&&U(p,"itemSubClass")==1?"weapon":"",RequiredLevel=(int)U(p,"itemReqLevel"),
            IconId=icon,IconSprite=_nativeIcons.GetValueOrDefault(icon).Sprite??"",IconAtlas=_nativeIcons.GetValueOrDefault(icon).Atlas??"",ModelId=model?.ModelId??0,ModelPath=model?.ModelPath??"",HandType=U(equip,"handType"),AttachType=U(equip,"itemAttach"),SellPrice=0};
    }
    private PlayerState UnityPlayerInfo(RuntimePlayer player,bool includePrivate)
    {
        var c=player.Record;var role=_nativeRole.GetProperty("native");
        return new(){Id=c.Id,Name=c.Name,AppearanceId=c.AppearanceId,NativeRoleId=c.NativeRoleId,CareerId=U(role,"genreId"),BodyType=U(role,"sizeId"),BodyModels=_nativeBody,
            MapId=c.MapId,Archetype=c.Archetype,Gender=c.Gender,Position=c.Position,Destination=player.Destination,Moving=Vec3.Distance(c.Position,player.Destination)>0.01f,MoveSpeed=MoveSpeed(c),
            Hp=c.Hp,MaxHp=MaxHp(c),Mp=0,MaxMp=0,Dead=c.Hp<=0,Level=c.Level,Attack=Attack(c),Defense=Defense(c),NextLevelExperience=0,NativeGeneration=c.NativeGeneration,ActionUntilUnixMs=player.NativeActionUntil,LastAction=player.LastAction,LastActionSequence=player.LastActionSequence,CastReadyAtUnixMs=c.Cooldowns.GetValueOrDefault("11017"),NativeExperience=includePrivate?c.NativeExperience:0,
            ProgressionStatus="native_exp_ledger_level_curve_unresolved",CombatStatus=_options.UnityCombat?"source-basic-with-new-host-rules":"native_combat_host_unavailable",InventoryCapacity=includePrivate?InventoryCapacity:0,
            Inventory=includePrivate?c.Inventory.ToList():c.Inventory.Where(i=>i.Equipped).Select(i=>i with{InstanceId=0,Name="",Description="",Quantity=1}).ToList(),Quest=includePrivate?UnityQuestInfo(c,1201):new(){Id="",Name="",Required=0,RewardGold=0},Quests=includePrivate?UnityVisibleQuests(c):[],Skills=includePrivate&&_options.UnityCombat?[NativeBasicSkill(c)]:[]};
    }
}
