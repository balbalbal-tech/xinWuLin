using Godot;
namespace Jianxia2.Client.UI;

public partial class ConfiguredWorldMapView
{
    // Original type-11 short labels for three audited map25 static portal rows.
    // Not a destination selector, route, live roster claim or travel capability.
    private static string? OriginalPortalLabel(WorldMapCatalog catalog,WorldMapCatalogPortal row)
    {
        if(row.SourceMapId!=25||!catalog.Portals.Any(p=>ReferenceEquals(p,row)))return null;
        return row.SpawnId switch
        {
            281 when row.Key=="NEW-source-portal:25:281"&&row.Name=="泉州-罗浮山"&&row.TargetMapId==46&&
                row.X==123.61000061035156&&row.Z==22.51569938659668=>"罗浮山",
            282 when row.Key=="NEW-source-portal:25:282"&&row.Name=="泉州-泉州府北"&&row.TargetMapId==9&&
                row.X==117.9229965209961&&row.Z==77.54789733886719=>"泉州府北",
            283 when row.Key=="NEW-source-portal:25:283"&&row.Name=="泉州-泉州府西"&&row.TargetMapId==8&&
                row.X==30.767099380493164&&row.Z==79.61900329589844=>"泉州府西",
            _=>null
        };
    }
    private void AddOriginalPortalLabels(Control holder,IEnumerable<WorldMapCatalogPortal> portals,
        Func<double,double,Vector2?> project,Vector2 canvasSize)
    {
        if(_state.SelectedMapId!=25||_state.Catalog is not{} catalog||canvasSize.X<=0||canvasSize.Y<=0)return;
        var occupied=holder.GetChildren().OfType<Control>().Where(c=>c.Name.ToString().StartsWith("WorldMapNpcMarker_",StringComparison.Ordinal)||
            c.Name.ToString().StartsWith("WorldMapPortalMarker_",StringComparison.Ordinal))
            .Select(c=>new Rect2(c.Position,c.Name.ToString().StartsWith("WorldMapNpcMarker_",StringComparison.Ordinal)?new Vector2(12,12):new Vector2(18,18)).Grow(2)).ToList();
        var bounds=new Rect2(Vector2.One,canvasSize-Vector2.One*2);
        foreach(var portal in portals)
        {
            if(OriginalPortalLabel(catalog,portal) is not{} text||project(portal.X,portal.Z) is not{} at)continue;
            var label=Ui.Label(text,14,Ui.Gold);label.Name="WorldMapOriginalPortalLabel_"+portal.SpawnId;
            label.MouseFilter=MouseFilterEnum.Ignore;label.AddThemeColorOverride("font_outline_color",Colors.Black);
            label.AddThemeConstantOverride("outline_size",1);holder.AddChild(label);
            // Above the image (child0), behind all static and later dynamic markers.
            holder.MoveChild(label,1);
            var extent=label.GetMinimumSize();bool placed=false;
            // NEW bounded placement, not a recovered original pixel layout.
            foreach(var pos in new[]{at+new Vector2(12,-extent.Y/2),at-new Vector2(12+extent.X,extent.Y/2),
                at-new Vector2(extent.X/2,12+extent.Y),at+new Vector2(-extent.X/2,12)})
            {
                var box=new Rect2(pos,extent).Grow(1);
                if(!bounds.Encloses(box)||occupied.Any(r=>r.Intersects(box)))continue;
                label.Position=pos;label.Size=extent;occupied.Add(box);placed=true;break;
            }
            // Never cover an existing marker or push a label beyond the image.
            // Omission is safer than guessing a different position or destination.
            if(!placed){holder.RemoveChild(label);label.Free();}
        }
    }
}
