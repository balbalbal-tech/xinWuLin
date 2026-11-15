using System.Text;
using Jianxia2.Client.UI;
// Pure codec checks only: no Godot, store, filesystem, user files, or network.
var owner=new WorldMapNoteOwner(WorldMapNoteDocumentCodec.Mode,"11111111111111111111111111111111","22222222222222222222222222222222","character-a");
bool Bounds(uint map,double x,double z)=>map==1&&x>=-100&&x<=100&&z>=-100&&z<=100;
void Require(bool value,string name){if(!value)throw new Exception(name);}
var notes=new[]{new WorldMapSavedNote("地点",0,2)};
Require(WorldMapNoteDocumentCodec.TryEncode(owner,1,notes,Bounds,out var bytes),"encode");
Require(WorldMapNoteDocumentCodec.TryDecode(bytes,owner,1,Bounds,out var roundtrip)&&roundtrip.SequenceEqual(notes),"roundtrip");
string json=Encoding.UTF8.GetString(bytes);
bool Decode(string value)=>WorldMapNoteDocumentCodec.TryDecode(Encoding.UTF8.GetBytes(value),owner,1,Bounds,out _);
Require(!Decode(json.Replace("\"X\":0,","")),"required-x");
Require(!Decode(json.Replace("\"X\":0","\"X\":0,\"X\":1")),"duplicate-x");
Require(!Decode(json.Replace("\"Version\":1","\"Version\":1,\"Extra\":0")),"unknown-field");
Require(!WorldMapNoteDocumentCodec.TryDecode(bytes,owner with{CharacterId="character-b"},1,Bounds,out _),"owner");
Require(!WorldMapNoteDocumentCodec.TryDecode(bytes,owner,2,Bounds,out _),"map");
Require(!WorldMapNoteDocumentCodec.TryEncode(owner,1,[new("\ud800",0,2)],Bounds,out _),"name-utf16");
Require(!WorldMapNoteDocumentCodec.TryEncode(owner,1,[new("outside",101,0)],Bounds,out _),"bounds");
Require(!WorldMapNoteDocumentCodec.TryDecode(new byte[16385],owner,1,Bounds,out _),"byte-budget");
Console.WriteLine("10 pure codec checks passed");
