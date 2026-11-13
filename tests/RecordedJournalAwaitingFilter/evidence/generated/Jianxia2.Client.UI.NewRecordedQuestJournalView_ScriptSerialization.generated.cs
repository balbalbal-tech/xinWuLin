using Godot;
using Godot.NativeInterop;

namespace Jianxia2.Client.UI {

partial class NewRecordedQuestJournalView
{
    /// <inheritdoc/>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    protected override void SaveGodotObjectData(global::Godot.Bridge.GodotSerializationInfo info)
    {
        base.SaveGodotObjectData(info);
        info.AddProperty(PropertyName.@source, global::Godot.Variant.From<global::Jianxia2.Client.UI.SourcePrefabView>(this.@source));
        info.AddProperty(PropertyName.@grid, global::Godot.Variant.From<global::Godot.Control>(this.@grid));
        info.AddProperty(PropertyName.@template, global::Godot.Variant.From<global::Godot.Control>(this.@template));
        info.AddProperty(PropertyName.@refresh, global::Godot.Variant.From<global::Godot.Button>(this.@refresh));
        info.AddProperty(PropertyName.@closeButton, global::Godot.Variant.From<global::Godot.Button>(this.@closeButton));
        info.AddProperty(PropertyName.@filterButton, global::Godot.Variant.From<global::Godot.Button>(this.@filterButton));
        info.AddProperty(PropertyName.@filterMode, global::Godot.Variant.From<global::Jianxia2.Client.Business.NewRecordedQuestJournalFilterMode>(this.@filterMode));
        info.AddProperty(PropertyName.@filterChanged, global::Godot.Variant.From<bool>(this.@filterChanged));
        info.AddProperty(PropertyName.@lastStatus, global::Godot.Variant.From<string>(this.@lastStatus));
        info.AddProperty(PropertyName.@lastCanRead, global::Godot.Variant.From<bool>(this.@lastCanRead));
        info.AddProperty(PropertyName.@rowRevision, global::Godot.Variant.From<long>(this.@rowRevision));
        info.AddProperty(PropertyName.@detailScroll, global::Godot.Variant.From<global::Jianxia2.Client.UI.SourceScrollRegion>(this.@detailScroll));
        info.AddProperty(PropertyName.@generation, global::Godot.Variant.From<long>(this.@generation));
        info.AddProperty(PropertyName.@destination, global::Godot.Variant.From<global::Godot.Button>(this.@destination));
        info.AddProperty(PropertyName.@navigationHelp, global::Godot.Variant.From<string>(this.@navigationHelp));
    }
    /// <inheritdoc/>
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
    protected override void RestoreGodotObjectData(global::Godot.Bridge.GodotSerializationInfo info)
    {
        base.RestoreGodotObjectData(info);
        if (info.TryGetProperty(PropertyName.@source, out var _value_source))
            this.@source = _value_source.As<global::Jianxia2.Client.UI.SourcePrefabView>();
        if (info.TryGetProperty(PropertyName.@grid, out var _value_grid))
            this.@grid = _value_grid.As<global::Godot.Control>();
        if (info.TryGetProperty(PropertyName.@template, out var _value_template))
            this.@template = _value_template.As<global::Godot.Control>();
        if (info.TryGetProperty(PropertyName.@refresh, out var _value_refresh))
            this.@refresh = _value_refresh.As<global::Godot.Button>();
        if (info.TryGetProperty(PropertyName.@closeButton, out var _value_closeButton))
            this.@closeButton = _value_closeButton.As<global::Godot.Button>();
        if (info.TryGetProperty(PropertyName.@filterButton, out var _value_filterButton))
            this.@filterButton = _value_filterButton.As<global::Godot.Button>();
        if (info.TryGetProperty(PropertyName.@filterMode, out var _value_filterMode))
            this.@filterMode = _value_filterMode.As<global::Jianxia2.Client.Business.NewRecordedQuestJournalFilterMode>();
        if (info.TryGetProperty(PropertyName.@filterChanged, out var _value_filterChanged))
            this.@filterChanged = _value_filterChanged.As<bool>();
        if (info.TryGetProperty(PropertyName.@lastStatus, out var _value_lastStatus))
            this.@lastStatus = _value_lastStatus.As<string>();
        if (info.TryGetProperty(PropertyName.@lastCanRead, out var _value_lastCanRead))
            this.@lastCanRead = _value_lastCanRead.As<bool>();
        if (info.TryGetProperty(PropertyName.@rowRevision, out var _value_rowRevision))
            this.@rowRevision = _value_rowRevision.As<long>();
        if (info.TryGetProperty(PropertyName.@detailScroll, out var _value_detailScroll))
            this.@detailScroll = _value_detailScroll.As<global::Jianxia2.Client.UI.SourceScrollRegion>();
        if (info.TryGetProperty(PropertyName.@generation, out var _value_generation))
            this.@generation = _value_generation.As<long>();
        if (info.TryGetProperty(PropertyName.@destination, out var _value_destination))
            this.@destination = _value_destination.As<global::Godot.Button>();
        if (info.TryGetProperty(PropertyName.@navigationHelp, out var _value_navigationHelp))
            this.@navigationHelp = _value_navigationHelp.As<string>();
    }
}

}
