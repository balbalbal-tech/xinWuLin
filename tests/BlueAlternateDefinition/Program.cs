using Jianxia2.SourceComponents;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
foreach(int raw in new[]{0,1,35,32767,32768,65535})for(int level=0;level<256;level++)foreach(bool found in new[]{false,true})
{
 var o=new Owner{Id=(ushort)raw,Level=(byte)level};var d=new object();int calls=0;
 var result=BlueAlternateDefinition.RunReached6a0a55<object>(o,(id,l,z,m)=>{calls++;Check(id==unchecked((short)raw)&&l==level&&z==0&&m==-1);return found?d:null;});
 int signed=unchecked((short)raw);
 Check(result.Id==signed&&result.Level==level);Check(result.ContinuesAt6a0ad6==(signed<=0||found));
 Check(calls==(signed>0?1:0));Check(ReferenceEquals(result.Definition,signed>0&&found?d:null));Check(o.Trace=="word,byte,");
}
{
 var o=new Owner{Id=35,Level=1};o.OnWord=()=>o.Level=255;object definition=new();
 var r=BlueAlternateDefinition.RunReached6a0a55<object>(o,(id,l,z,m)=>{Check(id==35&&l==255);o.Id=0;o.Level=0;return definition;});
 Check(r.Id==35&&r.Level==255&&ReferenceEquals(r.Definition,definition));
}
{
 var o=new Owner{Id=0,Level=8};o.OnByte=()=>o.Id=35;
 Check(BlueAlternateDefinition.RunReached6a0a55<object>(o,(a,b,c,d)=>throw new Exception()).Definition is null);
}
{
 var o=new Owner{Id=1};
 try{BlueAlternateDefinition.RunReached6a0a55<object>(o,(a,b,c,d)=>throw new InvalidOperationException());throw new Exception();}catch(InvalidOperationException){}
 Check(o.Trace=="word,byte,");
}
Console.WriteLine($"BlueAlternateDefinition: {checks} checks passed");
sealed class Owner:IBlueAlternateDefinitionOwner
{
 public ushort Id;public byte Level;public Action? OnWord,OnByte;public string Trace="";
 public ushort ReadWord1394(){Trace+="word,";ushort v=Id;OnWord?.Invoke();return v;}
 public byte ReadByte1396(){Trace+="byte,";byte v=Level;OnByte?.Invoke();return v;}
}
