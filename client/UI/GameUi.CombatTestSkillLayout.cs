using Godot;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW PC catalogue layout. The original JiBenPage displayed only three
    // career-basic entries; its retained artwork now contains a six-row list.
    private const float CombatTestSkillRowHeight=100;
    private static void CombatTestFixedLabel(Label label,Vector2 position,Vector2 size,int fontSize)
    {
        if(label.HasMeta("unity_resize_height"))label.RemoveMeta("unity_resize_height");
        label.SetMeta("unity_fixed_layout",true);label.SetMeta("unity_bound_text_rect",size);
        label.Position=position;label.Size=size;label.AutowrapMode=TextServer.AutowrapMode.Off;
        label.ClipText=true;label.TextOverrunBehavior=TextServer.OverrunBehavior.TrimEllipsis;
        label.HorizontalAlignment=HorizontalAlignment.Left;label.VerticalAlignment=VerticalAlignment.Center;
        label.AddThemeFontSizeOverride("font_size",fontSize);
    }
    private void ConfigureCombatTestSkillList(SourcePrefabView panel,Control page,Control list,SourceScrollRegion? scroll)
    {
        if(scroll is null)throw new InvalidDataException("combat_test_skill_scroll_missing");
        list.Position=new Vector2(list.Position.X,311.59894f);scroll.Size=new Vector2(456,640);
        if(SourcePrefabView.ChildNamed(page,"bg2") is{} background)
        {
            background.Position=new Vector2(-14,110);
            if(background.GetChildren().OfType<SourcePrefabImage>().FirstOrDefault() is{} image)
            {image.Position=new Vector2(-275,-335);image.Size=new Vector2(550,670);image.QueueRedraw();}
        }
        if(SourcePrefabView.ChildComponent<Label>(page,"$info") is{} info)
        {
            ((Control)info.GetParent()).Position=new Vector2(-263,-279);
            CombatTestFixedLabel(info,Vector2.Zero,new Vector2(456,60),23);
            info.AutowrapMode=TextServer.AutowrapMode.WordSmart;
        }
        if(SourcePrefabView.ChildNamed(page,"baseSkill") is{} careerHeader)
            VisibleIn(careerHeader,"$icon",false); // No authoritative Career for the all-skills directory.
        if(SourcePrefabView.ChildNamed(page,"$slider") is not{} slider)return;
        slider.Position=new Vector2(240,115);
        foreach(var child in slider.GetChildren().OfType<Control>())child.Visible=false;
        var rail=slider.GetChildren().OfType<Control>().FirstOrDefault(c=>c.HasMeta("unity_file_id")&&c.GetMeta("unity_file_id").AsString()=="1009845771175780");
        var thumb=slider.GetChildren().OfType<Control>().FirstOrDefault(c=>c.HasMeta("unity_file_id")&&c.GetMeta("unity_file_id").AsString()=="1062737349233234");
        if(rail is null||thumb is null)throw new InvalidDataException("combat_test_original_scroll_art_missing");
        rail.Visible=thumb.Visible=true;rail.Position=Vector2.Zero;
        var railImage=rail.GetChildren().OfType<SourcePrefabImage>().First();
        railImage.Position=new Vector2(-20,-320);railImage.Size=new Vector2(40,640);railImage.QueueRedraw();
        void SyncThumb(){if(GodotObject.IsInstanceValid(thumb))thumb.Position=new Vector2(0,-260+(scroll.Maximum>0?scroll.Offset/scroll.Maximum:0)*520);}
        scroll.Changed+=SyncThumb;SyncThumb();
        var receiver=new Control{Name="CombatTestSkillScrollTrack",Position=new Vector2(-20,-320),Size=new Vector2(40,640),MouseFilter=MouseFilterEnum.Stop};
        slider.AddChild(receiver);bool dragging=false;
        receiver.GuiInput+=input=>
        {
            if(!CombatTestPanelCurrent(panel))return;
            if(input is InputEventMouseButton mouse)
            {
                if(mouse.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
                {if(mouse.Pressed)scroll.SetOffset(scroll.Offset+(mouse.ButtonIndex==MouseButton.WheelDown?100:-100));receiver.AcceptEvent();return;}
                if(mouse.ButtonIndex!=MouseButton.Left)return;
                receiver.AcceptEvent();dragging=mouse.Pressed;
                if(!mouse.Pressed)return;
                if(mouse.Position.Y<40){dragging=false;scroll.SetOffset(scroll.Offset-100);}
                else if(mouse.Position.Y>600){dragging=false;scroll.SetOffset(scroll.Offset+100);}
                else scroll.SetOffset(Math.Clamp((mouse.Position.Y-60)/520,0,1)*scroll.Maximum);
            }
            else if(input is InputEventMouseMotion motion&&dragging)
            {scroll.SetOffset(Math.Clamp((motion.Position.Y-60)/520,0,1)*scroll.Maximum);receiver.AcceptEvent();}
        };
    }
    private static void LayoutCombatTestSkillRow(Control row,Control grid,int index)
    {
        if(grid.GetParent() is Control content)grid.Position=new Vector2(-content.Position.X,0);
        row.Position=new Vector2(0,index*CombatTestSkillRowHeight);
        foreach(var button in row.GetChildren().OfType<Button>())
        {button.Position=Vector2.Zero;button.Size=new Vector2(456,100);}
        if(SourcePrefabView.ChildNamed(row,"$skillIcon") is{} icon)
        {
            icon.Position=new Vector2(12,14);
            if(icon.GetChildren().OfType<SourcePrefabImage>().FirstOrDefault() is{} image)
            {image.Position=Vector2.Zero;image.Size=new Vector2(72,72);image.QueueRedraw();}
        }
        foreach(var (name,y) in new[]{("$skillName",8f),("$skillInfo",46f)})
            if(SourcePrefabView.ChildComponent<Label>(row,name) is{} label)
            {
                ((Control)label.GetParent()).Position=Vector2.Zero;
                CombatTestFixedLabel(label,new Vector2(100,y),new Vector2(350,36),24);
            }
    }
    private static void CombatTestMissingIconLabel(Control owner,Texture2D? icon,SourcePrefabImage? source,Vector2 position,Vector2 size)
    {
        var missing=owner.GetChildren().OfType<Label>().FirstOrDefault(c=>c.Name=="CombatTestIconUnmapped");
        if(missing is null)
        {
            missing=new Label{Name="CombatTestIconUnmapped",Text="未对应",MouseFilter=MouseFilterEnum.Ignore,
                HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,
                ZAsRelative=false,ZIndex=source?.ZIndex??1505};
            var font=Tree(owner).OfType<Label>().FirstOrDefault();
            if(font is not null)missing.AddThemeFontOverride("font",font.GetThemeFont("font"));
            missing.AddThemeFontSizeOverride("font_size",18);missing.AddThemeColorOverride("font_outline_color",Colors.Black);missing.AddThemeConstantOverride("outline_size",4);missing.AddThemeColorOverride("font_color",new Color(.85f,.85f,.85f));owner.AddChild(missing);
        }
        missing.Position=position+new Vector2(0,size.Y-22);missing.Size=new Vector2(size.X,22);missing.Visible=icon is null;
    }
    private void RenderCombatTestSelectedIcon(Control page,CombatTestSkillView skill)
    {
        if(SourcePrefabView.ChildNamed(page,"$Tips") is not{} tips||SourcePrefabView.ChildNamed(tips,"$infoTable") is not{} table)return;
        var image=tips.GetChildren().OfType<SourcePrefabImage>().FirstOrDefault(c=>c.Name=="CombatTestSelectedSkillIcon");
        if(image is null)
        {
            image=new SourcePrefabImage{Name="CombatTestSelectedSkillIcon",MouseFilter=MouseFilterEnum.Ignore,
                ImageType=0,ZAsRelative=false,ZIndex=SourcePrefabView.ChildComponent<Label>(table,"$SpellName")?.ZIndex??1505};
            tips.AddChild(image);
        }
        image.Position=new Vector2(-167,-416);image.Size=new Vector2(72,72);
        image.Texture=CombatTestDisplayIcon(skill);image.Visible=image.Texture is not null;image.QueueRedraw();
        CombatTestMissingIconLabel(tips,CombatTestKnownIcon(skill),image,image.Position,image.Size);
        // This selected-skill preview is NEW, not the original Career emblem.
        table.Position=new Vector2(table.Position.X,-326);
    }
}
