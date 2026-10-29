using System.Text.Json;
using Jianxia2.Client.Business.ConfiguredWorld;
int checks=0;void Check(bool ok,string label){checks++;if(!ok)throw new InvalidDataException(label);}
var specs=new[]{(Proto:1079u,Model:4038u,Name:"boss_10006",Roles:new[]{"attack","idle"}),
 (Proto:1303u,Model:4088u,Name:"monster_10024",Roles:new[]{"attack","death","idle","run"}),
 (Proto:1958u,Model:1709u,Name:"monster_10337",Roles:new[]{"idle"})};
foreach(var spec in specs)foreach(uint map in new uint[]{1,60000})foreach(uint spawn in new uint[]{1,25000000})
{
 var row=new NewConfiguredEntityPresentation(100000000+spawn,map,spec.Proto,spec.Model,"original","Monster",0,0,0,0,spec.Name,true,CombatEnabled:false,SourceId:spawn);
 var choice=NewConfiguredPresentationPolicy.Resolve(row);var binding=NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(row);
 Check(!choice.IsFallback&&choice.ModelPath=="res://assets/characters/"+spec.Name+".gltf","body_original_not_wulai");
 Check(binding?.Contract=="body-available-roles","available_roles_not_full_combat_promise");
 Check(binding!.Roles.Keys.Order().SequenceEqual(spec.Roles.Order()),"exact_original_role_set");
 Check(binding.SourceRoleLoops is{} loops && loops.Count==spec.Roles.Length && spec.Roles.All(role=>loops[role]==(role is "idle" or "run")),"exact_original_loop_flags");
 Check(NewConfiguredPresentationPolicy.IsConfiguredRetainedBody(row),"same_original_owned_body_route");
 Check(!row.CombatEnabled,"rendering_does_not_grant_combat");
 Check(NewConfiguredPresentationPolicy.RetainedRoleSource(choice.ModelPath,"hurt")==null,"no_borrowed_hurt");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{SourceId=0}).IsFallback,"source_identity_required");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{EntityId=row.EntityId+1}).IsFallback,"entity_identity_required");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{ModelId=uint.MaxValue}).IsFallback,"original_model_required");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{ResourceName="monster_10019"}).IsFallback,"original_resource_required");
 Check(NewConfiguredPresentationPolicy.Resolve(row with{ModelBindingVerified=false}).IsFallback,"verified_binding_required");
 Check(NewConfiguredPresentationPolicy.IsConfiguredNpcIdle(row with{Role="Npc"})&&!NewConfiguredPresentationPolicy.IsConfiguredRetainedBody(row with{Role="Npc"}),"npc_remains_passive_owner");
}
var wolf=new NewConfiguredEntityPresentation(100000001,1,1185,4060,"original","Monster",0,0,0,0,"monster_10021",true,SourceId:1);
Check(!NewConfiguredPresentationPolicy.Resolve(wolf).IsFallback,"complete_body_unchanged");
Check(NewConfiguredPresentationPolicy.ConfiguredCatalogBinding(wolf)!.SourceScale==1.2f,"original_wolf_scale_unchanged");
Check(NewConfiguredPresentationPolicy.RetainedRoleSource(NewConfiguredPresentationPolicy.Resolve(wolf).ModelPath,"hurt")=="hit_179","complete_hurt_unchanged");
Check(checks==159,"predeclared_160_including_this_check");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="partial_role_policy_only_no_native_loading_or_combat_authority"}));
