global using System;
global using System.Linq;
global using System.Collections.Generic;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
sealed class Clock:TimeProvider {public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
static class Program
{
 static void Need(bool x){if(!x)throw new Exception("tracked browse");}
 static void Main()
 {
  var owner=new ReadOnlyItineraryOwner(new object(),1,2,"c",3,4,"d");var at=new ReadOnlyItineraryPosition(owner,1,1,1);
  var c=new WorldMapCatalog("c",new[]{new WorldMapCatalogMap(1,"one"),new WorldMapCatalogMap(2,"two")},new[]{new WorldMapCatalogPortal("p",1,2,"portal",0,0,2)},Array.Empty<WorldMapCatalogNpc>());
  var clock=new Clock();var m=new NewReadOnlyMapItinerary(clock);Need(m.BrowseTarget(owner)==null);Need(m.Start(at,c,2));var old=m.BrowseTarget(owner);Need(old is{Map:2});
  Need(m.Start(at,c,2));Need(m.BrowseTarget(owner)!=old);m.Clear();Need(m.BrowseTarget(owner)==null);Need(m.Start(at,c,2));Need(m.BrowseTarget(owner with{LifeSequence=5})==null);
  Need(m.Start(at,c,1));Need(m.BrowseTarget(owner) is{Map:1});m.ObserveRoster(at,c,Array.Empty<ReadOnlyItineraryNpcProof>());Need(m.Stage==NewReadOnlyMapItinerary.Phase.TargetReady&&m.BrowseTarget(owner) is{Map:1});
  clock.Now=120000;Need(m.BrowseTarget(owner)==null);Need(m.Start(at,c,2));m.Stop("cancelled");Need(m.BrowseTarget(owner)==null);
  Console.WriteLine("PASS target generation, same-ID restart, clear, owner retirement, current-map target, ready and timeout");
 }
}
