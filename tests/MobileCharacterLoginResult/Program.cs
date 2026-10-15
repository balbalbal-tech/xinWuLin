using Jianxia2.MobileWorldProtocol;
int checks=0;
void Check(bool value){if(!value)throw new Exception("check failed");checks++;}
void Reject(Action action){try{action();}catch(ProtocolException){checks++;return;}throw new Exception("expected rejection");}
foreach(int value in new[]{0,1,-1,int.MinValue,int.MaxValue})
{
    var packet=MobileWorldCodec.EncodeCharacterLoginResultWithoutArguments(value);
    Check(packet.Opcode==34&&packet.Payload.Length==4);
    Check(MobileWorldCodec.DecodeCharacterLoginResultWithoutArguments(packet)==value);
}
Check(MobileWorldCodec.EncodeCharacterLoginSuccess().Payload.SequenceEqual(MobileWorldCodec.EncodeCharacterLoginResultWithoutArguments(0).Payload));
Reject(()=>MobileWorldCodec.DecodeCharacterLoginSuccess(MobileWorldCodec.EncodeCharacterLoginResultWithoutArguments(1)));
Reject(()=>MobileWorldCodec.DecodeCharacterLoginResultWithoutArguments(new Packet(34,new byte[3])));
Reject(()=>MobileWorldCodec.DecodeCharacterLoginResultWithoutArguments(new Packet(34,new byte[5])));
Reject(()=>MobileWorldCodec.DecodeCharacterLoginResultWithoutArguments(new Packet(33,new byte[4])));
Console.WriteLine($"PASS {checks} character-login result checks");
