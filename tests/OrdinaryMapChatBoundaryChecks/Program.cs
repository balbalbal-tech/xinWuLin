using System;
using System.Linq;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared;

// Pure Shared DTO and boundary checks only. No Host, socket, UI or stored state.
internal static class Program
{
 static void Require(bool value){if(!value)throw new Exception("assertion_failed");}
 static void Group(string name,Action check){check();Console.WriteLine("PASS "+name);}
 static int Main()
 {
  Group("plain-text-preserved",()=>{foreach(var s in new[]{"hello","你好"," a ","e\u0301","👩‍💻"})Require(OrdinaryMapChatBoundary.TextValid(s));});
  Group("scalar-boundaries",()=>{Require(OrdinaryMapChatBoundary.TextValid(new string('中',160)));Require(!OrdinaryMapChatBoundary.TextValid(new string('中',161)));Require(OrdinaryMapChatBoundary.TextValid(string.Concat(Enumerable.Repeat("😀",160))));Require(!OrdinaryMapChatBoundary.TextValid(string.Concat(Enumerable.Repeat("😀",161))));});
  Group("invalid-utf16",()=>{foreach(var s in new[]{"\ud800","\udc00","a\ud800b","\udc00\ud800"})Require(!OrdinaryMapChatBoundary.TextValid(s));});
  Group("controls-and-bidi",()=>{foreach(int n in new[]{0,9,10,13,31,127,128,159,0x2028,0x2029,0x202a,0x202e,0x2066,0x2069})Require(!OrdinaryMapChatBoundary.TextValid("x"+char.ConvertFromUtf32(n)));});
  Group("empty-and-whitespace",()=>{foreach(var s in new string?[]{null,""," ","\u3000","\u00a0"})Require(!OrdinaryMapChatBoundary.TextValid(s));});
  var scope=new OrdinaryMapChatScope(uint.MaxValue,int.MaxValue,new string('f',32),204,10007,new string('f',64));
  Group("scope-value-and-domain",()=>{Require(OrdinaryMapChatBoundary.ScopeValid(scope));Require(scope==(scope with{}));Require(scope!=(scope with{MovementSession=new string('a',32)}));Require(!OrdinaryMapChatBoundary.ScopeValid(scope with{GsMap=100}));Require(!OrdinaryMapChatBoundary.ScopeValid(scope with{MapEpoch=""}));Require(!OrdinaryMapChatBoundary.ScopeValid(scope with{MovementSession=new string('F',32)}));});
  Group("real-wire-emoji-max",()=>{
   var text=string.Concat(Enumerable.Repeat("😀",160));Require(Encoding.UTF8.GetByteCount(text)==640);
   var request=new OrdinaryMapChatSend{RequestId=new string('r',64),Scope=scope,ClientSequence=long.MaxValue,Text=text};
   var bytes=WireJson.Encode(request);Require(bytes.Length<=OrdinaryMapChatBoundary.RequestBytes);var decoded=WireJson.Decode<OrdinaryMapChatSend>(bytes);Require(decoded.Scope==scope&&decoded.Text==text&&decoded.ClientSequence==long.MaxValue);
   var line=new OrdinaryMapChatLine{RecipientScope=scope,MessageSequence=long.MaxValue,UnixMs=253402300799999,SenderCharacterId=uint.MaxValue,SenderGeneration=int.MaxValue,SenderName=new string('中',20),Text=text};
   var wire=WireJson.Encode(line);Require(wire.Length<=OrdinaryMapChatBoundary.LineBytes);Require(FrameCodec.Encode(OrdinaryMapChatOp.Line,wire).Length==wire.Length+4);
  });
  Group("required-fields",()=>{bool rejected=false;try{WireJson.Decode<OrdinaryMapChatSend>(Encoding.UTF8.GetBytes("{\"version\":1,\"requestId\":\"x\",\"clientSequence\":1,\"text\":\"x\"}"));}catch(JsonException){rejected=true;}Require(rejected);});
  return 0;
 }
}
