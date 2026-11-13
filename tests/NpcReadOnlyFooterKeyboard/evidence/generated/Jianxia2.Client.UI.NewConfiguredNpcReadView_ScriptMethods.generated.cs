using Godot;
using Godot.NativeInterop;

namespace Jianxia2.Client.UI {

partial class NewConfiguredNpcReadView
{
#pragma warning disable CS0109 // Disable warning about redundant 'new' keyword
    /// <summary>
    /// Cached StringNames for the methods contained in this class, for fast lookup.
    /// </summary>
    public new class MethodName : global::Godot.Control.MethodName {
        /// <summary>
        /// Cached name for the 'RefreshTestEntryAvailability' method.
        /// </summary>
        public new static readonly global::Godot.StringName @RefreshTestEntryAvailability = "RefreshTestEntryAvailability";
        /// <summary>
        /// Cached name for the 'UpdateKeyboardChoices' method.
        /// </summary>
        public new static readonly global::Godot.StringName @UpdateKeyboardChoices = "UpdateKeyboardChoices";
        /// <summary>
        /// Cached name for the '_UnhandledKeyInput' method.
        /// </summary>
        public new static readonly global::Godot.StringName @_UnhandledKeyInput = "_UnhandledKeyInput";
        /// <summary>
        /// Cached name for the 'RevealKeyboardChoice' method.
        /// </summary>
        public new static readonly global::Godot.StringName @RevealKeyboardChoice = "RevealKeyboardChoice";
        /// <summary>
        /// Cached name for the 'RetireScrollMemory' method.
        /// </summary>
        public new static readonly global::Godot.StringName @RetireScrollMemory = "RetireScrollMemory";
        /// <summary>
        /// Cached name for the '_Process' method.
        /// </summary>
        public new static readonly global::Godot.StringName @_Process = "_Process";
        /// <summary>
        /// Cached name for the '_Ready' method.
        /// </summary>
        public new static readonly global::Godot.StringName @_Ready = "_Ready";
        /// <summary>
        /// Cached name for the '_ExitTree' method.
        /// </summary>
        public new static readonly global::Godot.StringName @_ExitTree = "_ExitTree";
        /// <summary>
        /// Cached name for the 'BindRowTooltip' method.
        /// </summary>
        public new static readonly global::Godot.StringName @BindRowTooltip = "BindRowTooltip";
        /// <summary>
        /// Cached name for the 'WrapRowTooltip' method.
        /// </summary>
        public new static readonly global::Godot.StringName @WrapRowTooltip = "WrapRowTooltip";
        /// <summary>
        /// Cached name for the 'SetPending' method.
        /// </summary>
        public new static readonly global::Godot.StringName @SetPending = "SetPending";
        /// <summary>
        /// Cached name for the 'Close' method.
        /// </summary>
        public new static readonly global::Godot.StringName @Close = "Close";
        /// <summary>
        /// Cached name for the 'ClearPanel' method.
        /// </summary>
        public new static readonly global::Godot.StringName @ClearPanel = "ClearPanel";
    }
    /// <summary>
    /// Get the method information for all the methods declared in this class.
    /// This method is used by Godot to register the available methods in the editor.
    /// Do not call this method.
    /// </summary>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    internal new static global::System.Collections.Generic.List<global::Godot.Bridge.MethodInfo> GetGodotMethodList()
    {
        var methods = new global::System.Collections.Generic.List<global::Godot.Bridge.MethodInfo>(13);
        methods.Add(new(name: MethodName.@RefreshTestEntryAvailability, returnVal: new(type: (global::Godot.Variant.Type)1, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: null, defaultArguments: null));
        methods.Add(new(name: MethodName.@UpdateKeyboardChoices, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: new() { new(type: (global::Godot.Variant.Type)1, name: "hadFocus", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false),  }, defaultArguments: null));
        methods.Add(new(name: MethodName.@_UnhandledKeyInput, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: new() { new(type: (global::Godot.Variant.Type)24, name: "input", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false, className: new global::Godot.StringName("InputEvent")),  }, defaultArguments: null));
        methods.Add(new(name: MethodName.@RevealKeyboardChoice, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: new() { new(type: (global::Godot.Variant.Type)24, name: "button", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false, className: new global::Godot.StringName("Button")),  }, defaultArguments: null));
        methods.Add(new(name: MethodName.@RetireScrollMemory, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: null, defaultArguments: null));
        methods.Add(new(name: MethodName.@_Process, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: new() { new(type: (global::Godot.Variant.Type)3, name: "delta", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false),  }, defaultArguments: null));
        methods.Add(new(name: MethodName.@_Ready, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: null, defaultArguments: null));
        methods.Add(new(name: MethodName.@_ExitTree, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: null, defaultArguments: null));
        methods.Add(new(name: MethodName.@BindRowTooltip, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: new() { new(type: (global::Godot.Variant.Type)24, name: "button", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false, className: new global::Godot.StringName("Button")), new(type: (global::Godot.Variant.Type)4, name: "text", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), new(type: (global::Godot.Variant.Type)2, name: "generation", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false),  }, defaultArguments: null));
        methods.Add(new(name: MethodName.@WrapRowTooltip, returnVal: new(type: (global::Godot.Variant.Type)4, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)33, arguments: new() { new(type: (global::Godot.Variant.Type)4, name: "text", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), new(type: (global::Godot.Variant.Type)24, name: "font", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false, className: new global::Godot.StringName("Font")), new(type: (global::Godot.Variant.Type)2, name: "fontSize", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), new(type: (global::Godot.Variant.Type)3, name: "width", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false),  }, defaultArguments: null));
        methods.Add(new(name: MethodName.@SetPending, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: new() { new(type: (global::Godot.Variant.Type)1, name: "pending", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false),  }, defaultArguments: null));
        methods.Add(new(name: MethodName.@Close, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: null, defaultArguments: null));
        methods.Add(new(name: MethodName.@ClearPanel, returnVal: new(type: (global::Godot.Variant.Type)0, name: "", hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)6, exported: false), flags: (global::Godot.MethodFlags)1, arguments: null, defaultArguments: null));
        return methods;
    }
#pragma warning restore CS0109
    /// <inheritdoc/>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    protected override bool InvokeGodotClassMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
    {
        if (method == MethodName.@RefreshTestEntryAvailability && args.Count == 0) {
            var callRet = @RefreshTestEntryAvailability();
            ret = global::Godot.NativeInterop.VariantUtils.CreateFrom<bool>(callRet);
            return true;
        }
        if (method == MethodName.@UpdateKeyboardChoices && args.Count == 1) {
            @UpdateKeyboardChoices(global::Godot.NativeInterop.VariantUtils.ConvertTo<bool>(args[0]));
            ret = default;
            return true;
        }
        if (method == MethodName.@_UnhandledKeyInput && args.Count == 1) {
            @_UnhandledKeyInput(global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.InputEvent>(args[0]));
            ret = default;
            return true;
        }
        if (method == MethodName.@RevealKeyboardChoice && args.Count == 1) {
            @RevealKeyboardChoice(global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Button>(args[0]));
            ret = default;
            return true;
        }
        if (method == MethodName.@RetireScrollMemory && args.Count == 0) {
            @RetireScrollMemory();
            ret = default;
            return true;
        }
        if (method == MethodName.@_Process && args.Count == 1) {
            @_Process(global::Godot.NativeInterop.VariantUtils.ConvertTo<double>(args[0]));
            ret = default;
            return true;
        }
        if (method == MethodName.@_Ready && args.Count == 0) {
            @_Ready();
            ret = default;
            return true;
        }
        if (method == MethodName.@_ExitTree && args.Count == 0) {
            @_ExitTree();
            ret = default;
            return true;
        }
        if (method == MethodName.@BindRowTooltip && args.Count == 3) {
            @BindRowTooltip(global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Button>(args[0]), global::Godot.NativeInterop.VariantUtils.ConvertTo<string>(args[1]), global::Godot.NativeInterop.VariantUtils.ConvertTo<long>(args[2]));
            ret = default;
            return true;
        }
        if (method == MethodName.@WrapRowTooltip && args.Count == 4) {
            var callRet = @WrapRowTooltip(global::Godot.NativeInterop.VariantUtils.ConvertTo<string>(args[0]), global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Font>(args[1]), global::Godot.NativeInterop.VariantUtils.ConvertTo<int>(args[2]), global::Godot.NativeInterop.VariantUtils.ConvertTo<float>(args[3]));
            ret = global::Godot.NativeInterop.VariantUtils.CreateFrom<string>(callRet);
            return true;
        }
        if (method == MethodName.@SetPending && args.Count == 1) {
            @SetPending(global::Godot.NativeInterop.VariantUtils.ConvertTo<bool>(args[0]));
            ret = default;
            return true;
        }
        if (method == MethodName.@Close && args.Count == 0) {
            @Close();
            ret = default;
            return true;
        }
        if (method == MethodName.@ClearPanel && args.Count == 0) {
            @ClearPanel();
            ret = default;
            return true;
        }
        return base.InvokeGodotClassMethod(method, args, out ret);
    }
#pragma warning disable CS0109 // Disable warning about redundant 'new' keyword
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    internal new static bool InvokeGodotClassStaticMethod(in godot_string_name method, NativeVariantPtrArgs args, out godot_variant ret)
    {
        if (method == MethodName.@WrapRowTooltip && args.Count == 4) {
            var callRet = @WrapRowTooltip(global::Godot.NativeInterop.VariantUtils.ConvertTo<string>(args[0]), global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Font>(args[1]), global::Godot.NativeInterop.VariantUtils.ConvertTo<int>(args[2]), global::Godot.NativeInterop.VariantUtils.ConvertTo<float>(args[3]));
            ret = global::Godot.NativeInterop.VariantUtils.CreateFrom<string>(callRet);
            return true;
        }
        ret = default;
        return false;
    }
#pragma warning restore CS0109
    /// <inheritdoc/>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    protected override bool HasGodotClassMethod(in godot_string_name method)
    {
        if (method == MethodName.@RefreshTestEntryAvailability) {
           return true;
        }
        if (method == MethodName.@UpdateKeyboardChoices) {
           return true;
        }
        if (method == MethodName.@_UnhandledKeyInput) {
           return true;
        }
        if (method == MethodName.@RevealKeyboardChoice) {
           return true;
        }
        if (method == MethodName.@RetireScrollMemory) {
           return true;
        }
        if (method == MethodName.@_Process) {
           return true;
        }
        if (method == MethodName.@_Ready) {
           return true;
        }
        if (method == MethodName.@_ExitTree) {
           return true;
        }
        if (method == MethodName.@BindRowTooltip) {
           return true;
        }
        if (method == MethodName.@WrapRowTooltip) {
           return true;
        }
        if (method == MethodName.@SetPending) {
           return true;
        }
        if (method == MethodName.@Close) {
           return true;
        }
        if (method == MethodName.@ClearPanel) {
           return true;
        }
        return base.HasGodotClassMethod(method);
    }
}

}
