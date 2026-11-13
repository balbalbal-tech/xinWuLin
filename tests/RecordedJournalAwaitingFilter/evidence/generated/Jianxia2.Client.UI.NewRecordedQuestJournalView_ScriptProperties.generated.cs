using Godot;
using Godot.NativeInterop;

namespace Jianxia2.Client.UI {

partial class NewRecordedQuestJournalView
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
        /// Cached name for the 'source' field.
        /// </summary>
        public new static readonly global::Godot.StringName @source = "source";
        /// <summary>
        /// Cached name for the 'grid' field.
        /// </summary>
        public new static readonly global::Godot.StringName @grid = "grid";
        /// <summary>
        /// Cached name for the 'template' field.
        /// </summary>
        public new static readonly global::Godot.StringName @template = "template";
        /// <summary>
        /// Cached name for the 'refresh' field.
        /// </summary>
        public new static readonly global::Godot.StringName @refresh = "refresh";
        /// <summary>
        /// Cached name for the 'closeButton' field.
        /// </summary>
        public new static readonly global::Godot.StringName @closeButton = "closeButton";
        /// <summary>
        /// Cached name for the 'filterButton' field.
        /// </summary>
        public new static readonly global::Godot.StringName @filterButton = "filterButton";
        /// <summary>
        /// Cached name for the 'filterMode' field.
        /// </summary>
        public new static readonly global::Godot.StringName @filterMode = "filterMode";
        /// <summary>
        /// Cached name for the 'filterChanged' field.
        /// </summary>
        public new static readonly global::Godot.StringName @filterChanged = "filterChanged";
        /// <summary>
        /// Cached name for the 'lastStatus' field.
        /// </summary>
        public new static readonly global::Godot.StringName @lastStatus = "lastStatus";
        /// <summary>
        /// Cached name for the 'lastCanRead' field.
        /// </summary>
        public new static readonly global::Godot.StringName @lastCanRead = "lastCanRead";
        /// <summary>
        /// Cached name for the 'rowRevision' field.
        /// </summary>
        public new static readonly global::Godot.StringName @rowRevision = "rowRevision";
        /// <summary>
        /// Cached name for the 'detailScroll' field.
        /// </summary>
        public new static readonly global::Godot.StringName @detailScroll = "detailScroll";
        /// <summary>
        /// Cached name for the 'generation' field.
        /// </summary>
        public new static readonly global::Godot.StringName @generation = "generation";
        /// <summary>
        /// Cached name for the 'destination' field.
        /// </summary>
        public new static readonly global::Godot.StringName @destination = "destination";
        /// <summary>
        /// Cached name for the 'navigationHelp' field.
        /// </summary>
        public new static readonly global::Godot.StringName @navigationHelp = "navigationHelp";
    }
    /// <inheritdoc/>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    protected override bool SetGodotClassPropertyValue(in godot_string_name name, in godot_variant value)
    {
        if (name == PropertyName.@source) {
            this.@source = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Jianxia2.Client.UI.SourcePrefabView>(value);
            return true;
        }
        if (name == PropertyName.@grid) {
            this.@grid = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Control>(value);
            return true;
        }
        if (name == PropertyName.@template) {
            this.@template = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Control>(value);
            return true;
        }
        if (name == PropertyName.@refresh) {
            this.@refresh = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Button>(value);
            return true;
        }
        if (name == PropertyName.@closeButton) {
            this.@closeButton = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Button>(value);
            return true;
        }
        if (name == PropertyName.@filterButton) {
            this.@filterButton = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Button>(value);
            return true;
        }
        if (name == PropertyName.@filterMode) {
            this.@filterMode = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Jianxia2.Client.Business.NewRecordedQuestJournalFilterMode>(value);
            return true;
        }
        if (name == PropertyName.@filterChanged) {
            this.@filterChanged = global::Godot.NativeInterop.VariantUtils.ConvertTo<bool>(value);
            return true;
        }
        if (name == PropertyName.@lastStatus) {
            this.@lastStatus = global::Godot.NativeInterop.VariantUtils.ConvertTo<string>(value);
            return true;
        }
        if (name == PropertyName.@lastCanRead) {
            this.@lastCanRead = global::Godot.NativeInterop.VariantUtils.ConvertTo<bool>(value);
            return true;
        }
        if (name == PropertyName.@rowRevision) {
            this.@rowRevision = global::Godot.NativeInterop.VariantUtils.ConvertTo<long>(value);
            return true;
        }
        if (name == PropertyName.@detailScroll) {
            this.@detailScroll = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Jianxia2.Client.UI.SourceScrollRegion>(value);
            return true;
        }
        if (name == PropertyName.@generation) {
            this.@generation = global::Godot.NativeInterop.VariantUtils.ConvertTo<long>(value);
            return true;
        }
        if (name == PropertyName.@destination) {
            this.@destination = global::Godot.NativeInterop.VariantUtils.ConvertTo<global::Godot.Button>(value);
            return true;
        }
        if (name == PropertyName.@navigationHelp) {
            this.@navigationHelp = global::Godot.NativeInterop.VariantUtils.ConvertTo<string>(value);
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
        if (name == PropertyName.@source) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Jianxia2.Client.UI.SourcePrefabView>(this.@source);
            return true;
        }
        if (name == PropertyName.@grid) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Control>(this.@grid);
            return true;
        }
        if (name == PropertyName.@template) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Control>(this.@template);
            return true;
        }
        if (name == PropertyName.@refresh) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Button>(this.@refresh);
            return true;
        }
        if (name == PropertyName.@closeButton) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Button>(this.@closeButton);
            return true;
        }
        if (name == PropertyName.@filterButton) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Button>(this.@filterButton);
            return true;
        }
        if (name == PropertyName.@filterMode) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Jianxia2.Client.Business.NewRecordedQuestJournalFilterMode>(this.@filterMode);
            return true;
        }
        if (name == PropertyName.@filterChanged) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<bool>(this.@filterChanged);
            return true;
        }
        if (name == PropertyName.@lastStatus) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<string>(this.@lastStatus);
            return true;
        }
        if (name == PropertyName.@lastCanRead) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<bool>(this.@lastCanRead);
            return true;
        }
        if (name == PropertyName.@rowRevision) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<long>(this.@rowRevision);
            return true;
        }
        if (name == PropertyName.@detailScroll) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Jianxia2.Client.UI.SourceScrollRegion>(this.@detailScroll);
            return true;
        }
        if (name == PropertyName.@generation) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<long>(this.@generation);
            return true;
        }
        if (name == PropertyName.@destination) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<global::Godot.Button>(this.@destination);
            return true;
        }
        if (name == PropertyName.@navigationHelp) {
            value = global::Godot.NativeInterop.VariantUtils.CreateFrom<string>(this.@navigationHelp);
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
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@source, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@grid, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@template, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@refresh, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@closeButton, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@filterButton, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)2, name: PropertyName.@filterMode, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)1, name: PropertyName.@filterChanged, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)4, name: PropertyName.@lastStatus, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)1, name: PropertyName.@lastCanRead, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)2, name: PropertyName.@rowRevision, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@detailScroll, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)2, name: PropertyName.@generation, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)24, name: PropertyName.@destination, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)4, name: PropertyName.@navigationHelp, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        properties.Add(new(type: (global::Godot.Variant.Type)1, name: PropertyName.@IsOpen, hint: (global::Godot.PropertyHint)0, hintString: "", usage: (global::Godot.PropertyUsageFlags)4096, exported: false));
        return properties;
    }
#pragma warning restore CS0109
}

}
