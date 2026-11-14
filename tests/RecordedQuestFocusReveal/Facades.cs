global using System;
using Godot;
namespace Jianxia2.Client.UI;
public partial class NewRecordedQuestJournalView {public bool IsOpen=>true;Func<bool> current=()=>true;SourceScrollRegion? listScroll;}
public partial class SourceScrollRegion:Control {public float Offset{get;set;}public float Maximum{get;set;}public void RefreshBounds(){}public void SetOffset(float value){}}
