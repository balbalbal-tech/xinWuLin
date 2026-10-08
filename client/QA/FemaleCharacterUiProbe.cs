using Godot;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;
using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.QA;

// Actual retained controls and original models, synthetic account transport.
// This probe never creates a hidden/privileged character and makes no TCP claim.
public partial class FemaleCharacterUiProbe : Node
{
    private GameUi _ui=null!;
    private int _checks;
    private readonly List<(string Name,uint Appearance,string Gender)> _creates=[];
    public override async void _Ready()
    {
        try
        {
            GetTree().Root.Size=new(1440,900);GetTree().Root.ContentScaleSize=new(1440,900);GetTree().Root.ContentScaleMode=Window.ContentScaleModeEnum.CanvasItems;
            var canvas=new CanvasLayer();AddChild(canvas);_ui=new GameUi{BusinessUiEnabled=true,AdventureUiEnabled=true};canvas.AddChild(_ui);await Frames();
            int cancelled=0;_ui.AdventureCreationCancelled+=()=>cancelled++;
            _ui.AdventureCreateRequested+=(name,appearance,gender)=>{_creates.Add((name,appearance,gender));_ui.SetAdventureCreationBusy(true);};
            var catalog=new AdventureCreationCatalog{RequestId="ui-probe",Enabled=true,CanCreate=true,MaximumCharacters=4,PolicyId=AdventureEnvelope.CreationPolicy,PolicyVersion=1,PolicySha256=new string('a',64),
                Choices=[new(1011,"male","男侠"),new(10212,"female","女侠",AdventureEnvelope.FemaleCreationPolicy,2,new string('b',64))]};
            _ui.BeginAdventureAccount();_ui.ShowCharacters([],"female_ui_probe");_ui.SetAdventureCreationCatalog(catalog);await Frames();
            Check(Preview().Name=="OriginalMale1011Preview","legacy default male preview");await Capture("male-creator");
            Check(SourceRolePreview.LivePreviews==1&&SourceRolePreview.LiveCachedModels==1,"one owned preview cache");
            for(int i=0;i<4;i++)
            {
                await Click(Button("CharacterBody_10212"));
                Check(Preview().Name=="OriginalFemale10212Preview"&&Preview().IsPreviewReady,"female original preview selected");
                var actor=Walk(Preview()).OfType<ActorView>().Single();Check(actor.ModelPath==AdventureAvatarAssets.FemaleModel&&actor.SourceMeshCount==4&&actor.CurrentClip.EndsWith("idle"),"exact female meshes and idle clip");
                Check(SourceRolePreview.LivePreviews==1&&SourceRolePreview.LiveCachedModels==1,"switch destroys retired preview immediately");
                if(i==0)await Capture("female-creator");
                await Click(Button("CharacterBody_1011"));Check(Preview().Name=="OriginalMale1011Preview","switch back retains original male");
            }
            await Click(Button("CharacterBody_10212"));float before=Preview().Heading;
            await Click(Button("CharacterRotateRight"));Check(Preview().Heading!=before,"retained rotation controls rotate female");
            Find<LineEdit>("CharacterName")!.Text="普通女侠";await Click(Button("CreateCharacterButton"));
            Check(_creates.SequenceEqual(new[]{("普通女侠",10212u,"female")}),"create sends selected name appearance and gender");
            Check(Button("CharacterBody_10212").Disabled&&Button("CharacterBody_1011").Disabled&&Button("CreateCharacterButton").Disabled,"inflight choice and create disabled");
            await Click(Button("CharacterCreateBack"));Check(cancelled==1&&SourceRolePreview.LivePreviews==0,"back retires preview and request context");
            _ui.SetAdventureCreationBusy(false);_ui.SetAdventureCreationCatalog(catalog);await Frames();
            Check(Find<SourceRolePreview>("OriginalFemale10212Preview")==null&&Find<SourceRolePreview>("OriginalMale1011Preview")==null,"late catalog cannot reopen dismissed creator");
            await Click(Button("OpenCharacterCreate"));Check(Preview().Name=="OriginalMale1011Preview","explicit reopen has fresh selection");
            await Click(Button("CharacterBody_10212"));_ui.ResetAdventureCreation();await Frames();
            Check(SourceRolePreview.LivePreviews==0&&SourceRolePreview.LiveCachedModels==0,"account reset cancels all preview ownership");
            _ui.ShowCharacters([new CharacterSummary{Id=7,Name="普通女侠",Gender="female",AppearanceId=10212,Level=1,MapId=100,Archetype="adventure"}],"female_ui_probe");await Frames();
            Check(Preview().Name=="OriginalFemale10212Preview","ordinary selector displays saved female identity");await Capture("female-selector");
            _ui.ShowLogin();await Frames();Check(SourceRolePreview.LivePreviews==0,"logout disposes female preview");
            GD.Print("FEMALE_CHARACTER_UI_PROBE PASS checks="+_checks+" synthetic=true TCP=false");GetTree().Quit();
        }
        catch(Exception e){GD.PushError("FEMALE_CHARACTER_UI_PROBE FAIL "+e);GetTree().Quit(1);}
    }
    private async Task Capture(string name)
    {
        string output=OS.GetEnvironment("FEMALE_UI_OUTPUT");if(output.Length==0)return;
        Check(DisplayServer.GetName()!="headless","real display for "+name);
        await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
        using var pixels=GetViewport().GetTexture().GetImage();
        Check(pixels.SavePng(Path.Combine(output,name+".png"))==Error.Ok,"capture saved "+name);
    }
    private static IEnumerable<Node> Walk(Node n){yield return n;foreach(var c in n.GetChildren())foreach(var d in Walk(c))yield return d;}
    private T? Find<T>(string name)where T:Node=>Walk(_ui).OfType<T>().FirstOrDefault(n=>n.Name==name&&!n.IsQueuedForDeletion());
    private Button Button(string name)=>Find<Button>(name)??throw new InvalidDataException("missing "+name);
    private SourceRolePreview Preview()=>Walk(_ui).OfType<SourceRolePreview>().Single(p=>!p.IsQueuedForDeletion());
    private void Check(bool result,string message){if(!result)throw new InvalidDataException(message);_checks++;GD.Print("FEMALE_CHARACTER_UI_CHECK "+message);}
    private async Task Frames(){for(int i=0;i<3;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);}
    private async Task Click(Button button)
    {
        Check(button.IsVisibleInTree()&&!button.Disabled,"visible retained control "+button.Name);
        // The retained right arrow has a rotated parent; transform its local center.
        var position=button.GetGlobalTransformWithCanvas()*(button.Size/2);
        Check(GetViewport().GetVisibleRect().HasPoint(position),"control within viewport "+button.Name);GetViewport().GuiReleaseFocus();
        GetViewport().PushInput(new InputEventMouseMotion{Position=position,GlobalPosition=position},true);
        GetViewport().PushInput(new InputEventMouseButton{Position=position,GlobalPosition=position,ButtonIndex=MouseButton.Left,ButtonMask=MouseButtonMask.Left,Pressed=true},true);await Frames();
        GetViewport().PushInput(new InputEventMouseButton{Position=position,GlobalPosition=position,ButtonIndex=MouseButton.Left,Pressed=false},true);await Frames();
    }
}
