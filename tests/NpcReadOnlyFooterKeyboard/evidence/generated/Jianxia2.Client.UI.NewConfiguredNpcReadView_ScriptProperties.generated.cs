using Godot;
using Godot.NativeInterop;

namespace Jianxia2.Client.UI {

partial class NewConfiguredNpcReadView
{
#pragma warning disable CS0109 // Disable warning about redundant 'new' keyword
    /// <summary>
    /// Cached StringNames for the properties and fields contained in this class, for fast lookup.
    /// </summary>
    public new class PropertyName : global::Godot.Control.PropertyName {
        /// <summary>
        /// Cached name for the 'IsOpen' property.
        /// </summary>
        public new static readonly global::Godot.StringName @IsOpen = "IsOpen";
        /// <summary>
        /// Cached name for the '_keyboardClose' field.
        /// </summary>
        public new static readonly global::Godot.StringName @_keyboardClose = "_keyboardClose";
        /// <summary>
        /// Cached name for the '_textScroll' field.
        /// </summary>
        public new static readonly global::Godot.StringName @_textScroll = "_textScroll";
        /// <summary>
        /// Cached name for the '_optionsScroll' field.
        /// </summary>
        public new static readonly global::Godot.StringName @_optionsScroll = "_optionsScroll";
    }
    /// <inheritdoc/>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
    {
        if (name == PropertyName.@_keyboardClose) {
            this.@_keyboardClose = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Button>(value);
            return true;
        }
        if (name == PropertyName.@_textScroll) {
            this.@_textScroll = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Jianxia2.Client.UI.SourceScrollRegion>(value);
            return true;
        }
        if (name == PropertyName.@_optionsScroll) {
            this.@_optionsScroll = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Jianxia2.Client.UI.SourceScrollRegion>(value);
            return true;
        }
        return base.SetGodotClassPropertyValue(name, value);
    }
    /// <inheritdoc/>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    protected override bool GetGodotClassPropertyValue(in godot_string_name name, out godot_variant value)
    {
        if (name == PropertyName.@IsOpen) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<bool>(this.@IsOpen);
            return true;
        }
        if (name == PropertyName.@_keyboardClose) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Button>(this.@_keyboardClose);
            return true;
        }
        if (name == PropertyName.@_textScroll) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Jianxia2.Client.UI.SourceScrollRegion>(this.@_textScroll);
            return true;
        }
        if (name == PropertyName.@_optionsScroll) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Jianxia2.Client.UI.SourceScrollRegion>(this.@_optionsScroll);
            return true;
        }
        return base.GetGodotClassPropertyValue(name, out value);
    }
    /// <summary>
    /// Get the property information for all the properties declared in this class.
    /// This method is used by Godot to register the available properties in the editor.
    /// Do not call this method.
    /// </summary>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    internal new static global::System.Collections.Generic.List<global::Godot.Bridge.PropertyInfo> GetGodotPropertyList()
    {
        var properties = new global::System.Collections.Generic.List<global::Godot.Bridge.PropertyInfo>();
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@_textScroll, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@_optionsScroll, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)1, name: PropertyName.@IsOpen, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@_keyboardClose, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        return properties;
    }
#pragma warning restore CS0109
}

}
