using System;
namespace Godot { public enum Key { Escape,I,F4,Other } public class InputEvent {} public class InputEventKey:InputEvent {public bool Pressed,Echo;public Key Keycode;} }
namespace Jianxia2.Client.Business {
using Godot;
public sealed class Ui {public bool MobileEquipmentOpen=true,Tip=true,TextFocused;public int TipCloses,BagCloses;bool MobileBagInspectionOpen=>MobileEquipmentOpen&&Tip;
void CloseMobileBagInspection(){Tip=false;TipCloses++;}
    internal bool TryCloseMobileBagInspection()
    {
        if (!MobileBagInspectionOpen) return false;
        CloseMobileBagInspection();
        return true;
    }


public void ResetMobileEquipment(){MobileEquipmentOpen=false;BagCloses++;}}
public sealed class Owner {public bool EquipmentInventoryEnabled=true;}
public sealed class View {public int Handled;public void SetInputAsHandled(){Handled++;}}
public partial class BusinessMain {public Ui _ui=new();public Owner? _mobile=new();public View view=new();View GetViewport()=>view;bool ToggleMobileEquipment()=>false;
    private bool _mobileInspectionEscapeHeld;
    private bool MobileEquipmentInput(InputEvent input)
    {
        // Do not let a repeat of the same Escape close the bag after closing its tip.
        if (input is InputEventKey { Keycode: Key.Escape } escape)
        {
            if (!escape.Pressed || !escape.Echo) _mobileInspectionEscapeHeld = false;
            else if (_mobileInspectionEscapeHeld)
            { GetViewport().SetInputAsHandled(); return true; }
        }
        if (_mobile is not { EquipmentInventoryEnabled: true } ||
            input is not InputEventKey { Pressed: true, Echo: false } key || _ui.TextFocused) return false;
        if (key.Keycode == Key.Escape && _ui.MobileEquipmentOpen)
        {
            if (_ui.TryCloseMobileBagInspection()) _mobileInspectionEscapeHeld = true;
            else _ui.ResetMobileEquipment();
            GetViewport().SetInputAsHandled(); return true;
        }
        if (key.Keycode is not (Key.I or Key.F4)) return false;
        if (!ToggleMobileEquipment()) return false;
        GetViewport().SetInputAsHandled(); return true;
    }

public bool Input(bool pressed=true,bool echo=false,Key key=Key.Escape)=>MobileEquipmentInput(new InputEventKey{Pressed=pressed,Echo=echo,Keycode=key});}
static class Program {static void Need(bool b,string m){if(!b)throw new Exception(m);}
static void Main(){
 var a=new BusinessMain();Need(a.Input()&&a._ui.TipCloses==1&&a._ui.BagCloses==0&&a._ui.MobileEquipmentOpen,"tip first");
 Need(a.Input(echo:true)&&a._ui.BagCloses==0,"same press echo");Need(!a.Input(pressed:false),"release");Need(a.Input()&&a._ui.BagCloses==1,"next press bag");Console.WriteLine("PASS layered Escape and echo/release");
 var b=new BusinessMain();b.Input();Need(b.Input()&&b._ui.BagCloses==1,"fresh press without observed release");Console.WriteLine("PASS new non-echo resets latch");
 var c=new BusinessMain();c._ui.Tip=false;Need(c.Input()&&c._ui.BagCloses==1,"no tip original close");Console.WriteLine("PASS no tip retains original close");
 var d=new BusinessMain();d._ui.MobileEquipmentOpen=false;Need(!d.Input()&&d._ui.TipCloses==0,"bag closed");Console.WriteLine("PASS closed bag unchanged");
 var e=new BusinessMain();e._ui.TextFocused=true;Need(!e.Input()&&e._ui.TipCloses==0,"text focused");Console.WriteLine("PASS text focus unchanged");
 var f=new BusinessMain();f._mobile!.EquipmentInventoryEnabled=false;Need(!f.Input()&&f._ui.TipCloses==0,"profile disabled");Console.WriteLine("PASS profile gate unchanged");
 var g=new BusinessMain();Need(!g.Input(echo:true)&&g._ui.TipCloses==0,"initial echo ignored");Console.WriteLine("PASS unowned echo unchanged");
}}
}
