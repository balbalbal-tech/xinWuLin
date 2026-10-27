namespace Jianxia2.Client.Business;
// Visibility budget only; never owns HP, life advancement, actor position, or gameplay death.
public sealed class NewWorldCorpseWindow
{
 private long life;private double left;
 public bool Active=>left>0;
 public void Begin(long generation,double importedClipSeconds)
 {Clear();if(generation<1||!double.IsFinite(importedClipSeconds)||importedClipSeconds<=0||importedClipSeconds>5)throw new InvalidDataException("source_corpse_window");life=generation;left=importedClipSeconds;}
 public void Clear(){life=0;left=0;}
 public bool Advance(long currentGeneration,bool serverDead,double delta)
 {if(!Active||!serverDead||currentGeneration!=life||!double.IsFinite(delta)||delta<0||delta>60){Clear();return false;}left=Math.Max(0,left-delta);return Active;}
}
