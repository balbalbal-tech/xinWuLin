using Godot;
using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
Check(CombatTestItemDescriptionScroll.InitialFocusMode(false)==Control.FocusModeEnum.Click,"mouse_open_accepts_click_focus_without_tab_stop");
Check(CombatTestItemDescriptionScroll.InitialFocusMode(true)==Control.FocusModeEnum.All,"keyboard_open_preserves_full_focus");
double? Target(Key key,double value,double max=1000,double page=100)=>CombatTestItemDescriptionNavigation.Target(key,value,max,page);
foreach(var key in new[]{Key.Up,Key.Down,Key.Pageup,Key.Pagedown,Key.Home,Key.End})Check(CombatTestItemDescriptionNavigation.Handles(key),"recognized_navigation");
foreach(var key in new[]{Key.Left,Key.Right,Key.Enter,Key.Space,Key.Escape,Key.Tab,Key.A})Check(!CombatTestItemDescriptionNavigation.Handles(key)&&Target(key,100) is null,"unrelated_keys_not_navigation");
Check(Target(Key.Up,100)==76&&Target(Key.Down,100)==124,"small_steps");
Check(Target(Key.Up,0)==0&&Target(Key.Down,900)==900,"arrows_clamped_at_edges");
Check(Target(Key.Up,10)==0&&Target(Key.Down,890)==900,"partial_last_step");
Check(Target(Key.Pageup,100)==24&&Target(Key.Pagedown,100)==176,"original_page_overlap_preserved");
Check(Target(Key.Home,200)==0&&Target(Key.End,200)==900,"original_home_end_preserved");
foreach(var key in new[]{Key.Up,Key.Down,Key.Pageup,Key.Pagedown,Key.Home,Key.End})
{
    Check(Target(key,0,0,0)==0&&Target(key,0,20,100)==0,"short_content_no_scroll");
    Check(Target(key,double.NaN) is null&&Target(key,0,double.PositiveInfinity) is null&&Target(key,0,100,double.NaN) is null,"nonfinite_geometry_not_written");
    Check(Target(key,0,-1,100) is null&&Target(key,0,100,-1) is null,"negative_geometry_not_written");
}
double position=0;
for(int i=0;i<100;i++){position=Target(Key.Down,position)!.Value;Check(position>=0&&position<=900,"repeated_down_bounded");}
Check(position==900,"held_down_reaches_end");
for(int i=0;i<100;i++){position=Target(Key.Up,position)!.Value;Check(position>=0&&position<=900,"repeated_up_bounded");}
Check(position==0,"held_up_reaches_start");
foreach(int maximum in new[]{0,1,24,25,100,1000})foreach(int page in new[]{0,1,24,25,100,1200})foreach(int current in new[]{0,1,24,100,1000})
{
    double last=Math.Max(0,maximum-page),step=Math.Max(1,page-24);
    Check(Target(Key.Pageup,current,maximum,page)==Math.Clamp(current-step,0,last),"pageup_legacy_equivalence");
    Check(Target(Key.Pagedown,current,maximum,page)==Math.Clamp(current+step,0,last),"pagedown_legacy_equivalence");
    Check(Target(Key.Home,current,maximum,page)==0&&Target(Key.End,current,maximum,page)==last,"home_end_legacy_equivalence");
}
Check(Target(Key.Down,double.MaxValue,double.MaxValue,1)==double.MaxValue,"extreme_finite_clamped");
Console.WriteLine($"COMBAT_TEST_ITEM_DESCRIPTION_NAVIGATION PASS {checks}");
