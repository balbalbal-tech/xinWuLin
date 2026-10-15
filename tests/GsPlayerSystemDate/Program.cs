using System.Text;
using Jianxia2.Server.GS.PlayerCallbackBinding;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using Jianxia2.Server.GS.PlayerTaskStateBinding;

int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
void Refuses(Action action,string label){try{action();}catch(ArgumentException){checks++;return;}catch(InvalidOperationException){checks++;return;}throw new Exception(label);}
const ulong tm=0x900000;
var outside=new Memory();
var local=new New_PlayerSystemDate(tm,outside);
Check(local.TimeZone.Id==TimeZoneInfo.Local.Id,"uses actual host local zone");
Refuses(()=>local.Read32(tm+0xc),"uninitialized tm is unknown");
using var task=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(0x200000);
using var config=Recovered_PlayerTaskConfiguration.Recovered_ConstructAt7e6d76(0x400000,new UnusedFactory());
var memory=new New_PlayerSegmentMemory(task,config,local);
int Date(New_PlayerSystemDate provider,New_PlayerSegmentMemory view,long timestamp)
{
    ulong p=provider.Localtime44b868(timestamp);
    Span<byte> text=stackalloc byte[9];text.Clear();
    int day=unchecked((int)view.Read32(p+0xc));
    int month=unchecked((int)view.Read32(p+0x10))+1;
    int year=unchecked((int)view.Read32(p+0x14))+1900;
    provider.Snprintf44b588(text,9,Recovered_PlayerPreCheckerSegments.DateFormatAddress,year,month,day);
    return provider.Atoi44b298(text);
}
long sample=new DateTimeOffset(2026,10,15,0,30,0,TimeSpan.Zero).ToUnixTimeSeconds();
var expected=DateTimeOffset.FromUnixTimeSeconds(sample).ToLocalTime();
Check(Date(local,memory,sample)==expected.Year*10000+expected.Month*100+expected.Day,"same actual local calendar from saved T");
Check(local.Read32(tm+0x10)==(uint)(expected.Month-1),"tm month zero-based");
Check(local.Read32(tm+0x14)==(uint)(expected.Year-1900),"tm year offset");
Refuses(()=>memory.Read32(tm),"other tm fields remain unknown");
Refuses(()=>memory.Read64(tm+0x14),"read crossing known fields refused");
Refuses(()=>memory.Write32(tm+0xc,1),"external tm write refused");
Refuses(()=>local.Write64(tm+0xc,1),"external wide tm write refused");
memory.Write32(0x800000,71);Check(memory.Read32(0x800000)==71,"same outside storage write/read");
local.Write64(0x800000,72);Check(memory.Read64(0x800000)==72,"existing Write64 forwarded");
foreach(int offset in new[]{14,-12})
{
    var zone=TimeZoneInfo.CreateCustomTimeZone("date-test"+offset,TimeSpan.FromHours(offset),"date-test","date-test");
    var provider=new New_PlayerSystemDate(tm,outside,zone);
    var view=new New_PlayerSegmentMemory(task,config,provider);
    long t=new DateTimeOffset(2026,1,1,offset==14?12:1,0,0,TimeSpan.Zero).ToUnixTimeSeconds();
    Check(Date(provider,view,t)==(offset==14?20260102:20251231),"explicit local offset calendar "+offset);
}
var utc=new New_PlayerSystemDate(tm,outside,TimeZoneInfo.Utc);
var utcMemory=new New_PlayerSegmentMemory(task,config,utc);
Check(Date(utc,utcMemory,new DateTimeOffset(2024,2,29,22,0,0,TimeSpan.Zero).ToUnixTimeSeconds())==20240229,"leap day");
Check(Date(utc,utcMemory,-1)==19691231,"negative Unix seconds normal domain");
uint previous=utc.Read32(tm+0xc);
Refuses(()=>utc.Localtime44b868(long.MaxValue),"unrepresentable localtime refused");
Check(utc.Read32(tm+0xc)==previous,"failed conversion does not invent date");
var collision=new New_PlayerSystemDate(task.Address+20,outside);
Refuses(()=>_=new New_PlayerSegmentMemory(task,config,collision),"owned task tm overlap refused");
var collision2=new New_PlayerSystemDate(config.Address+20,outside);
Refuses(()=>_=new New_PlayerSegmentMemory(task,config,collision2),"owned config tm overlap refused");
byte[] buffer=Enumerable.Repeat((byte)0x7f,12).ToArray();
Check(utc.Snprintf44b588(buffer,9,Recovered_PlayerPreCheckerSegments.DateFormatAddress,7,2,3)==5,"year has no artificial four-place padding");
Check(Encoding.ASCII.GetString(buffer,0,6)=="70203\0"&&buffer[6]==0x7f,"snprintf only writes output and NUL");
Check(utc.Atoi44b298(buffer)==70203,"atoi reached date");
Check(utc.Snprintf44b588(buffer,9,Recovered_PlayerPreCheckerSegments.DateFormatAddress,12345,12,31)==9,"snprintf untruncated return length");
Check(Encoding.ASCII.GetString(buffer,0,9)=="12345123\0","snprintf truncation and terminator");
Check(utc.Snprintf44b588(buffer,9,Recovered_PlayerPreCheckerSegments.DateFormatAddress,2026,-1,3)==8&&Encoding.ASCII.GetString(buffer,0,9)=="2026-103\0","C width2 sign behavior");
Check(utc.Atoi44b298(" \t-17tail\0"u8)==-17,"atoi whitespace sign and prefix");
Check(utc.Atoi44b298("not a number\0"u8)==0,"atoi no numeric prefix");
Check(utc.Atoi44b298("-2147483648\0"u8)==int.MinValue,"atoi lower finite bound");
Refuses(()=>utc.Atoi44b298("2147483648\0"u8),"atoi overflow refused");
Refuses(()=>utc.Atoi44b298("123"u8),"unterminated finite input refused");
Refuses(()=>utc.Snprintf44b588(buffer,9,0,2026,1,1),"unknown format refused");
Console.WriteLine($"PASS {checks} date-provider checks; host zone={local.TimeZone.Id}. No Player tick or network send invoked.");

sealed class UnusedFactory:IExternal_PlayerTaskTableFactory
{
    public IExternal_PlayerTaskTable? OpenF5a0d4(string path,int a,int b)=>throw new InvalidOperationException("Date checks never open task config.");
}
sealed class Memory:IExternal_PlayerSegmentStorage,IExternal_PlayerBindingMemory
{
    private readonly Dictionary<ulong,byte> data=new();
    private ulong Read(ulong a,int width){ulong v=0;for(int i=0;i<width;i++)v|=(ulong)data[checked(a+(ulong)i)]<<(i*8);return v;}
    private void Write(ulong a,ulong v,int width){for(int i=0;i<width;i++)data[checked(a+(ulong)i)]=unchecked((byte)(v>>(i*8)));}
    public byte Read8(ulong a)=>checked((byte)Read(a,1));public ushort Read16(ulong a)=>checked((ushort)Read(a,2));
    public uint Read32(ulong a)=>checked((uint)Read(a,4));public ulong Read64(ulong a)=>Read(a,8);
    public void Write8(ulong a,byte v)=>Write(a,v,1);public void Write32(ulong a,uint v)=>Write(a,v,4);public void Write64(ulong a,ulong v)=>Write(a,v,8);
}
