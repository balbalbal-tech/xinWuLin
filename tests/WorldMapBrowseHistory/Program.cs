global using System;
global using System.Linq;
global using System.Collections.Generic;
using Jianxia2.Client.UI;
static class Program
{
 static int checks;
 static void Need(bool ok){checks++;if(!ok)throw new Exception("check "+checks);}
 static WorldMapCatalog Catalog()=>new("history",Enumerable.Range(1,40).Select(i=>new WorldMapCatalogMap((uint)i,"Map"+i)),Array.Empty<WorldMapCatalogPortal>(),Array.Empty<WorldMapCatalogNpc>());
 static void Main()
 {
  var s=new WorldMapWindowState();s.SetCatalog(Catalog());s.SetLocation(1,0,0,5);Need(s.Open());Need(s.BrowseHistoryTarget(-1)==null);
  Need(s.Select(2)&&s.Select(3));Need(s.MoveBrowseHistory(-1)&&s.SelectedMapId==2);Need(s.BrowseHistoryTarget(1)==3);
  long g=s.ViewGeneration;Need(!s.Select(999)&&s.ViewGeneration==g&&s.BrowseHistoryTarget(1)==3);
  Need(s.Select(4)&&s.BrowseHistoryTarget(1)==null&&s.BrowseHistoryTarget(-1)==2);
  Need(s.Select(4)&&s.BrowseHistoryTarget(-1)==2);Need(!s.MoveBrowseHistory(0));
  s.ResetBrowseHistory();Need(s.BrowseHistoryTarget(-1)==null&&s.SelectedMapId==4);
  for(uint i=5;i<=40;i++)Need(s.Select(i));int count=1;while(s.MoveBrowseHistory(-1))count++;Need(count==32&&s.SelectedMapId==9);
  s.SetCatalog(Catalog());Need(s.IsOpen&&s.BrowseHistoryTarget(1)==null&&s.BrowseHistoryTarget(-1)==null);
  s.Select(2);s.Close();Need(!s.MoveBrowseHistory(-1));Need(s.Open()&&s.SelectedMapId==1&&s.BrowseHistoryTarget(-1)==null);
  s.Select(2);s.SetLocation(1,1,1,6);Need(!s.IsOpen&&s.BrowseHistoryTarget(-1)==null);
  Need(s.Open());s.Select(2);s.SetLocation(3,1,1,6);Need(!s.IsOpen);Need(s.Open()&&s.SelectedMapId==3&&s.BrowseHistoryTarget(-1)==null);
  s.Select(4);g=s.ViewGeneration;s.SetLocation(3,2,2,6);Need(s.IsOpen&&s.ViewGeneration==g&&s.BrowseHistoryTarget(-1)==3);
  Console.WriteLine("PASS history "+checks+" assertions (36 are bounded insertion loop)");
 }
}
