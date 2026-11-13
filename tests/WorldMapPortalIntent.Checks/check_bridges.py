"""Exact read-only bridge assertions; input is clearly labelled recorded excerpts."""
def validate_view(g,field='_portalIntentNotice',method='RefreshPortalIntentNotice'):
 p,m,s,path=(g[x]for x in ['properties','methods','serialization','path'])
 assert p.count('partial class ConfiguredWorldMapView')==1
 assert p.count('StringName @'+field+' = "'+field+'";')==1
 assert p.count('if (name == PropertyName.@'+field+')')==2
 assert p.count('this.@'+field+' = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Label>(value);')==1
 assert p.count('value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Label>(this.@'+field+');')==1
 assert p.count('name: PropertyName.@'+field+',')==1
 assert s.count('info.AddProperty(PropertyName.@'+field+', global::Godot.Variant.From<global::Godot.Label>(this.@'+field+'));')==1
 assert s.count('if (info.TryGetProperty(PropertyName.@'+field+', out var _value_'+field+'))')==1
 assert s.count('this.@'+field+' = _value_'+field+'.As<global::Godot.Label>();')==1
 assert m.count('StringName @'+method+' = "'+method+'";')==1
 assert m.count('if (method == MethodName.@'+method+' && args.Count == 0)')==1
 assert m.count('@'+method+'();')==1
 assert m.count('if (method == MethodName.@'+method+')')==1
 assert path.count('[ScriptPathAttribute("res://UI/ConfiguredWorldMapView.cs")]')==1
 for text in [p,s]:assert '_portalIntentRead'not in text,'Func provider must not masquerade as generated Variant property'
 return {'property_get_set':True,'serialization':True,'method_dispatch':True,'script_path':True,'runtime_execution':False}
