using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;
void Check(bool b){if(!b)throw new Exception("check");checks++;}
void Reject(Action action){try{action();}catch(Exception e)when(e is ArgumentException or InvalidOperationException or ProtocolException){checks++;return;}throw new Exception("expected rejection");}
var token=new byte[]{1,2,3};
var session=new MmorpgLogin("d","o","g","v","p",1,1,2,7,token,"native-session",false);
var owner=new New_NativeLoginOwner(9,session);
token[0]=99;
Check(MobileWorldCodec.DecodeMmorpgLogin(owner.BeginAfterBootstrap(9)).Token![0]==1);
Reject(()=>owner.BeginAfterBootstrap(9));
var result=MobileWorldCodec.EncodeMmorpgLoginResponse(new(7,0,"",new byte[]{4,5}));
Reject(()=>owner.AcceptLoginResult(8,result));
Reject(()=>owner.AcceptLoginResult(9,new Packet(23,new byte[]{0})));
Check(owner.Phase==NativeLoginPhase.AwaitingLogin);
var decision=owner.AcceptLoginResult(9,result);
Check(decision.Action==NativeLoginAction.RequestCharacterList&&decision.Command!.Opcode==31);
Reject(()=>owner.AcceptLoginResult(9,result));
var copy=owner.ReconnectToken!;copy[0]=0;Check(owner.ReconnectToken![0]==4);
var listPacket = MobileWorldCodec.EncodeCharacterList(new[]{new CharacterPreview{PlayerId=42,Nickname="Actual",CreateConfigId=1011,CharTypeId=900,Level=3,LastMapId=25}});
Reject(()=>owner.ChooseCharacter(9,null!,null!));
var oldList=owner.AcceptCharacterList(9,listPacket);
var list=owner.AcceptCharacterList(9,listPacket);
Check(list.Options[0].Nickname=="Actual"&&list.Options[0].Guid==ObjGuid.Create(42,11));
Reject(()=>owner.ChooseCharacter(9,oldList,oldList.Options[0]));
Reject(()=>owner.ChooseCharacter(9,list,list.Options[0] with{}));
Reject(()=>owner.AcceptCharacterList(9,new Packet(32,new byte[]{1})));
Check(ReferenceEquals(owner.CharacterList,list));
Check(MobileWorldCodec.DecodeCharacterLogin(owner.ChooseCharacter(9,list,list.Options[0]))==42);
Reject(()=>owner.AcceptCharacterList(9,listPacket));
Reject(()=>owner.AcceptCharacterResultWithoutArguments(9,new Packet(34,new byte[5])));
Check(owner.Phase==NativeLoginPhase.AwaitingCharacter);
Check(owner.AcceptCharacterResultWithoutArguments(9,MobileWorldCodec.EncodeCharacterLoginSuccess()).Action==NativeLoginAction.CharacterAccepted);
Reject(()=>owner.AcceptCharacterResultWithoutArguments(9,MobileWorldCodec.EncodeCharacterLoginSuccess()));
owner.Retire();Check(owner.ReconnectToken is null&&owner.SelectedCharacter==0);
Reject(()=>owner.BeginAfterBootstrap(9));
var remembered=new New_NativeLoginOwner(10,session,31);remembered.BeginAfterBootstrap(10);
Check(MobileWorldCodec.DecodeCharacterLogin(remembered.AcceptLoginResult(10,result).Command!)==31);
Check(remembered.AcceptCharacterResultWithoutArguments(10,MobileWorldCodec.EncodeCharacterLoginResultWithoutArguments(-3)).Action==NativeLoginAction.ShowCharacterError);
foreach(int error in new[]{16777319,-8})
{
 var failed=new New_NativeLoginOwner(11,session);failed.BeginAfterBootstrap(11);
 var d=failed.AcceptLoginResult(11,MobileWorldCodec.EncodeMmorpgLoginResponse(new(7,error,"failure",new byte[]{6})));
 Check(d.Command is null&&failed.ReconnectToken![0]==6&&failed.Phase==NativeLoginPhase.Failed);
 Check(d.Action==(error==16777319?NativeLoginAction.RetryAccountLogin:NativeLoginAction.ShowLoginError));
}
Reject(()=>new New_NativeLoginOwner(1,session with{AccountId=0}));
Reject(()=>new New_NativeLoginOwner(1,session with{Token=Array.Empty<byte>()}));
Reject(()=>new New_NativeLoginOwner(1,session with{AccountSession=""}));
var empty=new New_NativeLoginOwner(15,session);empty.BeginAfterBootstrap(15);empty.AcceptLoginResult(15,result);
Check(empty.AcceptCharacterList(15,MobileWorldCodec.EncodeCharacterList(Array.Empty<CharacterPreview>())).Options.Count==0);
Reject(()=>empty.AcceptCharacterList(15,MobileWorldCodec.EncodeCharacterList(new[]{new CharacterPreview{PlayerId=0}})));
Reject(()=>empty.AcceptCharacterList(15,MobileWorldCodec.EncodeCharacterList(new[]{new CharacterPreview{PlayerId=1},new CharacterPreview{PlayerId=1}})));
Reject(()=>empty.ChooseCharacter(15,list,list.Options[0]));
empty.Retire();Check(empty.CharacterList is null);
Console.WriteLine($"PASS {checks} native-login owner checks");
