using System.Text;
using System.IO.Compression;
using Jianxia2.Client.World;
void Check(bool value){if(!value)throw new Exception("background_check");}
void Throws(Action action,string message){try{action();}catch(InvalidOperationException e)when(e.Message==message){return;}throw new Exception("expected:"+message);}
byte[] Bytes(string value)=>Encoding.UTF8.GetBytes(value);
byte[] Zip(string value){using var memory=new MemoryStream();using(var gzip=new GZipStream(memory,CompressionLevel.Fastest,true))gzip.Write(Bytes(value));return memory.ToArray();}
var map=Bytes("""{"schemaVersion":1,"id":1,"name":"1_fixture","sourceCommit":"constructed","camera":{"size":10},"statistics":{"visibleSpriteRenderers":0}}""");
var nav=Zip("""{"schemaVersion":1,"navigation":{"kind":"unity-native-navmesh-v16","source":{"scene":"Assets/AssetUse/Scene/1_fixture.unity","commit":"constructed"},"vertices":[0,0,4,0,4,4,0,4],"polygons":[{"vertices":[0,1,2,3]}],"portals":[],"spawn":[2,2],"bounds":[0,0,4,4],"indices":[0,1,2,0,2,3]}}""");
var ground=Zip("""{"schemaVersion":1,"sourceCommit":"constructed","mask":270532609,"queriesHitTriggers":true,"queriesHitBackfaces":false,"shapes":[]}""");
var render=Zip("""{"schemaVersion":1,"sourceCommit":"constructed"}""");
NewOwnedMapPreparation Input(long? started=null)=>new(NewMapPreparationPermit.Acquire(),started??Environment.TickCount64,"fixture/map.json",null,map,nav,ground,render);
void Wait(NewMapPreparationAttempt attempt){Check(SpinWait.SpinUntil(()=>attempt.Completed,2000));}
var input=Input();Throws(()=>NewMapPreparationPermit.Acquire(),"map_preparation_busy_no_queue");
var saved=map[0];map[0]=0;var first=new NewMapPreparationAttempt(input);Wait(first);using(var result=first.Take()){Check(result.Header.Id==1&&result.Cpu.SpawnX==2);Throws(()=>NewMapPreparationPermit.Acquire(),"map_preparation_busy_no_queue");}map[0]=saved;
Throws(()=>first.Take(),"map_preparation_not_claimable");
var retired=new NewMapPreparationAttempt(Input());retired.Retire();Wait(retired);Check(SpinWait.SpinUntil(()=>{try{using var p=NewMapPreparationPermit.Acquire();return true;}catch(InvalidOperationException){return false;}},2000));Throws(()=>retired.Take(),"map_preparation_not_claimable");
var completed=new NewMapPreparationAttempt(Input());Wait(completed);completed.Retire();using(var p=NewMapPreparationPermit.Acquire()){}
try{_ = new NewMapPreparationAttempt(Input(Environment.TickCount64-100001));throw new Exception("timeout expected");}catch(InvalidDataException e){Check(e.Message=="map_capture_timeout");}using(var p=NewMapPreparationPermit.Acquire()){}
var corrupt=new NewOwnedMapPreparation(NewMapPreparationPermit.Acquire(),Environment.TickCount64,"fixture/map.json",null,Bytes("{"),nav,ground,render);var failed=new NewMapPreparationAttempt(corrupt);Wait(failed);try{using var x=failed.Take();throw new Exception("parse expected");}catch(System.Text.Json.JsonException){}using(var p=NewMapPreparationPermit.Acquire()){}
Console.WriteLine("Ownership checks passed: exclusive permit, cloned inputs, completed claim, retired completion, capture timeout and parse failure release. Constructed data only; no map assets or engine.");
