global using System;
global using System.Collections.Generic;
global using System.Linq;
using Jianxia2.Client.UI;
using Jianxia2.Client.Business;
sealed class Clock:TimeProvider {public long Now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>Now;}
static class Program
{
 static readonly WorldMapCatalogNpc Npc=new(3,41,"目标",4,5,SourceNpc:true,EntityId:10,PrototypeId:7,SourceRecordSha256:new string('a',64));
 static WorldMapCatalog Catalog(bool second)=>new("x",new[]{new WorldMapCatalogMap(1,"甲"),new WorldMapCatalogMap(2,"乙"),new WorldMapCatalogMap(3,"丙")},new[]{new WorldMapCatalogPortal("a",1,11,"入口",0,0,2),new WorldMapCatalogPortal("b",2,12,"入口",0,0,3,Available:second){AvailabilityKnown=second}},new[]{Npc});
 static readonly ReadOnlyItineraryOwner Owner=new(new object(),1,2,"c",3,4,"deploy");
 static ReadOnlyItineraryPosition At(uint map=1,long epoch=1,long revision=1)=>new(Owner,map,epoch,revision);
 static NewReadOnlyMapItinerary Start(){var m=new NewReadOnlyMapItinerary();if(!m.Start(At(),Catalog(false),3,Npc))throw new Exception("start");return m;}
 static void Check(bool value,string name){if(!value)throw new Exception(name);Console.WriteLine("PASS "+name);}
 static void Main()
 {
  var m=Start();m.ObserveDispatch(At(),"a");Check(m.Stage==NewReadOnlyMapItinerary.Phase.AwaitingPosition,"send invocation not success");
  m.ObservePosition(At(2,2,2));Check(m.Stage==NewReadOnlyMapItinerary.Phase.AwaitingRoster,"position alone not next leg");
  m.ObserveRoster(At(2,2,2),Catalog(true),[]);Check(m.Stage==NewReadOnlyMapItinerary.Phase.WaitingForExplicitLeg,"fresh roster permits display only");
  m.ObserveDispatch(At(2,2,2),"b");m.ObservePosition(At(3,3,3));m.ObserveRoster(At(3,3,3),Catalog(true),new[]{new ReadOnlyItineraryNpcProof(Npc,9,true)});Check(m.Stage==NewReadOnlyMapItinerary.Phase.TargetReady,"exact fresh NPC identity");
  m.Tick(Owner with{LifeSequence=5});Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"changed life retires result");
  m=Start();m.ObservePosition(At(2,2,2));Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"unobserved travel stops");
  m=Start();m.ObserveDispatch(At(),"wrong");Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"wrong portal stops");
  m=Start();m.ObserveDispatch(At(),"a");m.ObserveWriteUnknown();Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"explicit send failure stops");
  m=Start();m.ObserveDispatch(At(),"a");m.ObservePosition(At(3,2,2));Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"unexpected destination stops");
  m=Start();m.ObservePosition(At() with{Owner=Owner with{Transport=new object()}});Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"replacement transport stops");
  m=Start();m.ObserveDispatch(At(),"a");m.ObservePosition(At(2,2,2));m.ObserveRoster(At(2,2,2),Catalog(true),[],new uint[]{1,2});Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"destination outside admitted scope stops");
  var clock=new Clock();m=new(clock);m.Start(At(),Catalog(false),3);m.ObserveDispatch(At(),"a");clock.Now=120000;m.Tick(Owner);Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"unknown outcome times out without retry");
  m=new();m.Start(At(3),Catalog(true),3,Npc);m.ObserveRoster(At(3),Catalog(true),new[]{new ReadOnlyItineraryNpcProof(Npc,0,true)});Check(m.Stage==NewReadOnlyMapItinerary.Phase.Stopped,"unproven NPC generation stops");
 }
}
