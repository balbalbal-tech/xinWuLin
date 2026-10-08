using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using System.Text.Json;
namespace Jianxia2.Client.QA;
// LAYOUT ONLY; no account, network or progression.
public partial class OrdinaryCraftingLayoutProbe : Node
{
    public override async void _Ready()
    {
        try
        {
            string output=OS.GetEnvironment("ORDINARY_CRAFTING_LAYOUT_OUTPUT");
            if(output.Length==0 || Directory.Exists(output))throw new InvalidOperationException("fresh_output_required");
            Directory.CreateDirectory(output);var ui=new GameUi();AddChild(ui);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            ui.ShowAdventureWorld(new BusinessActorState{CharacterId=1,Generation=1,Level=8,Name="LAYOUT ONLY",Revision=20});
            ui.OpenOrdinaryCrafting();
            var recipe=new OrdinaryCraftingRecipe(1,"窝头",1,"家传技艺",1,1,2,1,3000,3,"unknown",1,0,1,1,99);
            var state=new OrdinaryCraftingState(1,1,20,20,true,"layout-only",1,100,100,0,100,true,"",recipe,null,null);
            ui.ShowOrdinaryCrafting(state,false,true,"");
            for(int i=0;i<6;i++)await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            List<object> evidence=[];
            foreach(string name in new[]{"OrdinaryCraftingLifeTab","OrdinaryCraftingFamily1","OrdinaryCraftingRecipe1","OrdinaryCraftingStart","OrdinaryCraftingCancel"})
            {
                var b=Find<Button>(ui).Single(n=>n.Name==name);var r=b.GetGlobalRect();
                if(!b.IsVisibleInTree()||!GetViewport().GetVisibleRect().HasPoint(r.GetCenter()))throw new InvalidOperationException("hidden_or_offscreen:"+name);
                evidence.Add(new{Name=name,b.Disabled,Bounds=new[]{r.Position.X,r.Position.Y,r.Size.X,r.Size.Y}});
            }
            await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            using var image=GetViewport().GetTexture().GetImage();image.SavePng(Path.Combine(output,"crafting-layout-only.png"));
            File.WriteAllText(Path.Combine(output,"report.json"),JsonSerializer.Serialize(new{Passed=true,Scope="LAYOUT ONLY",Controls=evidence},new JsonSerializerOptions{WriteIndented=true}));
            GD.Print("ORDINARY_CRAFTING_LAYOUT_ONLY_PASS");GetTree().Quit();
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
    }
    private static IEnumerable<T> Find<T>(Node root) where T:Node
    {if(root.IsQueuedForDeletion())yield break;if(root is T item)yield return item;foreach(var c in root.GetChildren())foreach(var n in Find<T>(c))yield return n;}
}
