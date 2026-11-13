"""Read-only generated-code contract; actual bool callRet bridge, no assembly loading."""
import re
def common_bridge(text,path):
 assert '[ScriptPathAttribute("res://UI/NewConfiguredNpcReadView.cs")]' in path
 assert 'partial class NewConfiguredNpcReadView' in path
 for method,argcount,call in [('UpdateKeyboardChoices',1,'@UpdateKeyboardChoices(global::Godot.NativeInterop.VariantUtils.ConvertTo<bool>(args[0]));'),('SetPending',1,'@SetPending(global::Godot.NativeInterop.VariantUtils.ConvertTo<bool>(args[0]));'),('_Process',1,'@_Process(global::Godot.NativeInterop.VariantUtils.ConvertTo<double>(args[0]));'),('ClearPanel',0,'@ClearPanel();')]:
  assert text.count('if (method == MethodName.@'+method+' && args.Count == '+str(argcount)+')')==1
  assert text.count(call)==1
def footer_bridge(text,path):
 common_bridge(text,path)
 assert text.count('StringName @RefreshTestEntryAvailability = "RefreshTestEntryAvailability";')==1
 assert text.count('if (method == MethodName.@RefreshTestEntryAvailability && args.Count == 0)')==1
 assert text.count('@RefreshTestEntryAvailability();')==1
 declaration=[line for line in text.splitlines() if 'methods.Add(new(name: MethodName.@RefreshTestEntryAvailability,' in line]
 assert len(declaration)==1 and 'returnVal: new(type: (global::Godot.Variant.Type)1,' in declaration[0] and 'arguments: null,' in declaration[0]
 block=r'if \(method == MethodName\.@RefreshTestEntryAvailability && args\.Count == 0\) \{\s*var callRet = @RefreshTestEntryAvailability\(\);\s*ret = global::Godot\.NativeInterop\.VariantUtils\.CreateFrom<bool>\(callRet\);\s*return true;\s*\}'
 assert len(re.findall(block,text))==1
 assert not any(x in text for x in ['FixtureRebuild','FixtureRefresh','FixtureButton','FixtureReadOnlyButtons'])
def config_gate(actual,expected):
 assert actual==expected
