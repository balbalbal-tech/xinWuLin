using Godot;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;

// Synthetic presentation inputs. Native controls/signals, not real server reads,
// mouse hit-testing, rendered pixel acceptance or training item grants.
public partial class Probe:Node
{
    int checks,claims;
    void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;GD.Print("PASS "+name);}
    public override async void _Ready()
    {
        try
        {
            var view=new NewTrainingEquipmentView{Size=new Vector2(1280,720)};AddChild(view);
            await ToSignal(GetTree(),SceneTree.SignalName.ProcessFrame);
            var owner=new NewTrainingEquipmentOwner("synthetic-character",1,25,1,1,1);
            var known=new NewTrainingEquipmentSnapshot(owner,1,"synthetic-profile","synthetic-policy",1,
                "synthetic-aggregate","synthetic-inventory","synthetic-key",1009,1,true,false,"synthetic-receipt","");
            void Present(long generation,NewTrainingEquipmentSnapshot? snapshot,bool claimAllowed,bool visible=true)=>
                view.Present(visible,generation,"synthetic status",snapshot,true,claimAllowed,false,false,false,
                    NewTrainingEquipmentAction.None,()=>{},a=>{if(a==NewTrainingEquipmentAction.Claim)claims++;},()=>{},()=>{});
            Button Claim()=>(Button)view.FindChild("NewTrainingEquipmentClaim",true,false);
            Label Body()=>(Label)view.FindChild("NewTrainingEquipmentBody",true,false);
            Present(1,null,false);
            Check(Claim().Text=="核验一次领取水火棍","unknown_state_neutral_claim_label");
            Check(Claim().Disabled&&Body().Text.Contains("状态未确认"),"unknown_snapshot_remains_disabled");
            Claim().EmitSignal(Button.SignalName.Pressed);
            Check(claims==0,"disabled_unknown_state_no_claim_callback");
            Present(2,known,false);
            var old=Claim();
            Check(old.Text=="核验一次领取水火棍"&&!old.Text.Contains("尚未领取"),"claimed_snapshot_has_no_false_unclaimed_label");
            Check(old.Disabled&&Body().Text.Contains("已领取，不可重复"),"claimed_body_and_permissions_preserved");
            old.EmitSignal(Button.SignalName.Pressed);
            Check(claims==0,"claimed_disabled_signal_cannot_prepare");
            Present(3,known with{OwnedQuantity=0,Claimed=false,ClaimReceiptSha256=""},true);
            var fresh=Claim();
            Check(!fresh.Disabled&&fresh.Text=="核验一次领取水火棍","unclaimed_authorized_snapshot_can_prepare");
            Check(Body().Text.Contains("一次训练领取：未领取"),"unclaimed_fact_stays_in_snapshot_body");
            old.EmitSignal(Button.SignalName.Pressed);
            Check(claims==0,"retired_button_cannot_invoke_new_delegate");
            fresh.EmitSignal(Button.SignalName.Pressed);
            Check(claims==1,"current_authorized_signal_prepares_once");
            view.Retire();fresh.EmitSignal(Button.SignalName.Pressed);
            Check(claims==1,"retired_view_cannot_prepare");
            Present(4,null,false,false);fresh.EmitSignal(Button.SignalName.Pressed);
            Check(claims==1&&!view.Visible,"hidden_view_cannot_prepare");
            GD.Print("TRAINING_EQUIPMENT_CLAIM_LABEL PASS "+checks);GetTree().Quit(0);
        }
        catch(Exception e){GD.PrintErr(e);GetTree().Quit(1);}
    }
}
