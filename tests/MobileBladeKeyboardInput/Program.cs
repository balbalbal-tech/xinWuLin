using Godot;
using Jianxia2.Client.Business;
BusinessMain.Run();
// Complete production dispatcher is linked; engine events/UI are headless seams.
namespace Godot
{
    public enum Key : long { Key1=49,Key2,Key3,Key4,Key5,Key6,K=75,W=87,Escape=4194305 }
    public class InputEvent { }
    public sealed class InputEventKey : InputEvent
    {
        public bool Pressed {get;set;}=true;
        public bool Echo {get;set;}
        public bool AltPressed {get;set;}
        public bool CtrlPressed {get;set;}
        public bool MetaPressed {get;set;}
        public bool ShiftPressed {get;set;}
        public Key Keycode {get;set;}
    }
}
namespace Jianxia2.Client.Business
{
    public partial class BusinessMain
    {
        private bool MobileBladeUiEnabled=true, MobileCombatWindowFocused=true, MobileBladeDamageUiEnabled=true, _ready=true;
        private bool MobileTumoInputReady=>_ready&&MobileCombatWindowFocused&&!_ui.TextFocused&&!_ui.MobileTumoDemoOpen;
        private readonly FakeUi _ui=new();
        private readonly FakeViewport _viewport=new();
        private int _cancelled,_selected=-1;
        private void CancelMobileTumoGesture()=>_cancelled++;
        private void SelectMobileRootHotbarSlot(int slot)=>_selected=slot;
        private FakeViewport GetViewport()=>_viewport;
        private sealed class FakeViewport { public int Handled; public void SetInputAsHandled()=>Handled++; }
        private sealed class FakeUi
        {
            public bool TextFocused,MobileTumoDemoOpen;
            public int Closed,Opened,Submitted,LastSlot=-1;
            public void CloseMobileTumoDemo(){Closed++;MobileTumoDemoOpen=false;}
            public bool ToggleMobileTumoDemo(){Opened++;MobileTumoDemoOpen=true;return true;}
            public bool HandleMobileTumoDemoShortcut(int slot){Submitted++;LastSlot=slot;return true;}
        }
        private static int _checks;
        private static void Check(bool ok,string why){if(!ok)throw new Exception(why);_checks++;}
        private static InputEventKey Event(Key key,int modifiers=0)=>new(){Keycode=key,AltPressed=(modifiers&1)!=0,CtrlPressed=(modifiers&2)!=0,MetaPressed=(modifiers&4)!=0,ShiftPressed=(modifiers&8)!=0};
        private bool Untouched=>_ui.Submitted==0&&_ui.Opened==0&&_ui.Closed==0&&_selected==-1&&_cancelled==0&&_viewport.Handled==0;
        internal static void Run()
        {
            Key[] keys=[Key.K,Key.Key1,Key.Key2,Key.Key3,Key.Key4,Key.Key5,Key.Key6];
            foreach(bool panel in new[]{false,true})foreach(Key key in keys)for(int mod=1;mod<16;mod++)
            {
                var b=new BusinessMain();b._ui.MobileTumoDemoOpen=panel;
                Check(!b.MobileTumoDemoKeyboardInput(Event(key,mod))&&b.Untouched,$"modified {key}/{mod}/panel={panel}");
            }
            foreach(Key key in keys.Append(Key.Escape))foreach(bool panel in new[]{false,true})for(int gate=0;gate<5;gate++)
            {
                var b=new BusinessMain();b._ui.MobileTumoDemoOpen=panel;var e=Event(key);
                if(gate==0)e.Echo=true;if(gate==1)e.Pressed=false;if(gate==2)b._ui.TextFocused=true;
                if(gate==3)b.MobileCombatWindowFocused=false;if(gate==4)b.MobileBladeUiEnabled=false;
                Check(!b.MobileTumoDemoKeyboardInput(e)&&b.Untouched,$"blocked {key}/{gate}/panel={panel}");
            }
            for(int slot=0;slot<6;slot++)
            {
                var b=new BusinessMain();var key=(Key)((long)Key.Key1+slot);
                Check(b.MobileTumoDemoKeyboardInput(Event(key))&&b._ui.Submitted==1&&b._ui.LastSlot==slot&&b._viewport.Handled==1,"plain slot submits once");
                b=new();b._ui.MobileTumoDemoOpen=true;
                Check(b.MobileTumoDemoKeyboardInput(Event(key))&&b._selected==slot&&b._ui.Submitted==0&&b._viewport.Handled==1,"panel only selects");
                b=new();b._ready=false;
                Check(!b.MobileTumoDemoKeyboardInput(Event(key))&&b.Untouched,"not ready does not queue");
                b._ready=true;Check(b._ui.Submitted==0,"recovery does not replay");
            }
            for(int mod=0;mod<16;mod++)
            {
                var b=new BusinessMain();b._ui.MobileTumoDemoOpen=true;
                Check(b.MobileTumoDemoKeyboardInput(Event(Key.Escape,mod))&&b._ui.Closed==1&&b._cancelled==1&&b._ui.Submitted==0,"Escape preserves local close");
            }
            var k=new BusinessMain();
            Check(k.MobileTumoDemoKeyboardInput(Event(Key.K))&&k._ui.Opened==1&&k._cancelled==1,"K opens and retires");
            Check(k.MobileTumoDemoKeyboardInput(Event(Key.K))&&k._ui.Closed==1&&k._cancelled==2,"K closes and retires");
            var movement=new BusinessMain();
            Check(!movement.MobileTumoDemoKeyboardInput(Event(Key.W,8))&&movement.Untouched,"Shift movement unhandled");
            Check(!movement.MobileTumoDemoKeyboardInput(new InputEvent())&&movement.Untouched,"nonkey untouched");
            var demo=new BusinessMain{MobileBladeDamageUiEnabled=false};
            Check(!demo.MobileTumoDemoKeyboardInput(Event(Key.Key2))&&demo.Untouched,"demo has no slot2");
            Check(demo.MobileTumoDemoKeyboardInput(Event(Key.Key1))&&demo._ui.Submitted==1,"demo slot1 retained");
            Console.WriteLine($"PASS MobileBladeKeyboardInput: {_checks} checks; production dispatcher linked, headless engine/UI seams");
        }
    }
}
