using Recovered.GS.Configuration;
using System.Text;
using System.Globalization;
internal static class Program
{
 static int checks;
 static readonly byte[] Section="S"u8.ToArray(), Key="p"u8.ToArray();
 static byte[] A(string x)=>Encoding.ASCII.GetBytes(x);
 static void Check(bool ok,string label){if(!ok)throw new Exception("FAIL: "+label);checks++;}
 static ArgumentException Reject(Action action,string label)
 {
  try{action();}catch(ArgumentException e){checks++;return e;}catch(Exception e){throw new Exception("Wrong exception: "+label,e);}
  throw new Exception("Expected rejection: "+label);
 }
 static KIniFile Ini(byte[] value)=>new("[S]\np="u8.ToArray().Concat(value).ToArray());
 static KIniFile Ini(string value)=>Ini(A(value));
 static int Read(KIniFile ini,ref int x,ref int y)=>ini.Recovered_GetIntegerPair(Section,Key,ref x,ref y);
 static void Sections()
 {
  foreach(string raw in new[]{"","[S]","[S]\n;comment","[S]\n ignored=1","[S]\n[T]\np=1"})
   Check(new KIniFile(A(raw)).Recovered_SectionExists(Section)==0,"empty heading is no node");
  var ini=new KIniFile(A("before=8\n[S]\np=1\n[S]\np=2\n[Empty]\n[Odd] suffix\nz=3\n[]\na=4"));
  foreach(string s in new[]{"MAIN","[MAIN]","S","[S]","[Odd] suffix","","[]"})Check(ini.Recovered_SectionExists(A(s))==1,"exact existing section "+s);
  foreach(string s in new[]{"main","s","Empty","Odd","[Odd]","S ","S]"})Check(ini.Recovered_SectionExists(A(s))==0,"exact missing section "+s);
  Check(ini.Recovered_GetInteger(Section,Key).Value==2,"old getter unchanged duplicate key");
  string c1="Yqmik9Dxvq",c2="qNvynR8LK8";
  Check(KIniFile.Recovered_Hash(A("["+c1+"]"))==0x9fcfd2ba && KIniFile.Recovered_Hash(A("["+c2+"]"))==0x9fcfd2ba,"independent collision vector");
  var collision=new KIniFile(A("["+c1+"]\np=3,4"));
  Check(collision.Recovered_SectionExists(A(c2))==1,"hash collision identity not byte equality");
  int x=51,y=-72;Check(collision.Recovered_GetIntegerPair(A(c2),Key,ref x,ref y)==1&&x==3&&y==4,"pair collision shares existing slot");
  byte[] high={91,200,93,10,112,61,49};var highIni=new KIniFile(high);Check(highIni.Recovered_SectionExists(new byte[]{200})==1,"section signed high byte hash preserved");
  foreach(int length in new[]{0,1,60,61}){string s=new('x',length);Check(new KIniFile(A("["+s+"]\np=1")).Recovered_SectionExists(A(s))==1,"unbracketed name bound");}
  string bracketed="["+new string('x',62);Check(new KIniFile(A(bracketed+"\np=1")).Recovered_SectionExists(A(bracketed))==1,"bracketed 63 bytes");
  Reject(()=>ini.Recovered_SectionExists(A(new string('x',62))),"section guard 62 unbracketed");
  Reject(()=>ini.Recovered_SectionExists(A("["+new string('x',63))),"section guard 64 bracketed");
  Reject(()=>ini.Recovered_SectionExists(new byte[]{83,0}),"section embedded NUL");
 }
 static void PairCases()
 {
  var cases=new (string Value,int Status,int First,int? Second)[]{("",0,0,null),("19",0,19,null),("no_digits",0,0,null),("+",0,0,null),(" -0012tail",0,-12,null),("0x10",0,0,null),("1,2",1,1,2),("1,2,3",1,1,2),("1,,3",1,1,0),(",",1,0,0),(",7",1,0,7),("8,",1,8,0),("garbage,-0",1,0,0),("\t+4,\v\f-8end",1,4,-8),("2147483647,-2147483648",1,int.MaxValue,int.MinValue)};
  foreach(var c in cases)foreach(int prior in new[]{int.MinValue,-10003,-1,0,1,7221,int.MaxValue})
  {
   int x=prior,y=~prior;var ini=Ini(c.Value);int status=Read(ini,ref x,ref y);Check(status==c.Status&&x==c.First&&y==(c.Second??~prior),"pair case "+c.Value);
   int alias=prior;status=Read(ini,ref alias,ref alias);Check(status==c.Status&&alias==c.First,"same output alias final first");
   var old=ini.Recovered_GetString(Section,Key,null,64);Check(old.Status==1&&old.Recovered_CopyBytes().SequenceEqual(A(c.Value).Take(63)),"pair does not mutate stored value");
  }
  foreach(string raw in new[]{"","[S]\nq=9","[Other]\np=1,2","[S]"})foreach(int prior in new[]{int.MinValue,-1,0,1,int.MaxValue})
  {
   int x=prior,y=~prior;var ini=new KIniFile(A(raw));Check(Read(ini,ref x,ref y)==0&&x==prior&&y==~prior,"missing preserves both real priors");
   int alias=prior;Check(Read(ini,ref alias,ref alias)==0&&alias==prior,"missing aliases untouched");
  }
  foreach(int comma in new[]{0,1,30,31,60,61,62,63,64,100})
  {
   string value=new('0',comma);value+=",12";int x=55,y=66;int status=Read(Ini(value),ref x,ref y);
   int expectedSecond=comma>=63?66:comma==62?0:comma==61?1:12;
   Check(status==(comma<63?1:0)&&x==0&&y==expectedSecond,"64 buffer comma boundary "+comma);
  }
  int a=123,b=456;Check(Read(Ini(new string('0',62)+"7,9"),ref a,ref b)==0&&a==7&&b==456,"last data byte preserved, comma at63 gone");
  a=123;b=456;Check(Read(Ini(new string('0',63)+"9999999999999999999999"),ref a,ref b)==0&&a==0&&b==456,"overflow text after truncation ignored");
  a=123;b=456;Check(Read(Ini(A("1,2"+new string(' ',60)).Concat(new byte[]{255}).ToArray()),ref a,ref b)==1&&a==1&&b==2,"high byte after63 ignored");
 }
 static void DomainFailures()
 {
  foreach(byte[] bad in new[]{A("2147483648"),A("-2147483649"),A(new string('9',40)),new byte[]{255},new byte[]{49,128}})
  foreach(int prior in new[]{int.MinValue,-314,0,919,int.MaxValue})
  {
   int x=prior,y=~prior;var ini=Ini(bad.Concat(",7"u8.ToArray()).ToArray());
   var ex=Reject(()=>Read(ini,ref x,ref y),"first conversion rejection after second");Check(x==prior&&y==7,"partial second write retained");Check(ex.Message.Contains("after second output write"),"partial source prefix diagnostic");
   int alias=prior;Reject(()=>Read(ini,ref alias,ref alias),"alias rejected first");Check(alias==7,"aliased prior changed by second before first rejection");
   x=prior;y=~prior;ini=Ini("6,"u8.ToArray().Concat(bad).ToArray());ex=Reject(()=>Read(ini,ref x,ref y),"second rejection");Check(x==prior&&y==~prior,"second failure leaves both unchanged");Check(ex.Message.Contains("second conversion")&&ex.Message.Contains("before either"),"second prefix diagnostic");
   alias=prior;Reject(()=>Read(ini,ref alias,ref alias),"alias rejected second");Check(alias==prior,"alias second failure unchanged");
   x=prior;y=~prior;ini=Ini(bad);ex=Reject(()=>Read(ini,ref x,ref y),"no comma rejection");Check(x==prior&&y==~prior,"no comma invalid preserves both");Check(ex.Message.Contains("before either"),"no comma prefix diagnostic");
  }
  int a=9,b=8;var invalid=new byte[]{255};var safe=Ini("1,2");Reject(()=>safe.Recovered_GetIntegerPair(new byte[]{83,0},Key,ref a,ref b),"section guard before any write");Check(a==9&&b==8,"section rejection untouched");
  Reject(()=>safe.Recovered_GetIntegerPair(Section,new byte[]{112,0},ref a,ref b),"key guard before any write");Check(a==9&&b==8,"key rejection untouched");
  var mixed=Ini(new byte[]{255,44,49,128});var error=Reject(()=>Read(mixed,ref a,ref b),"second checked before invalid first");Check(error.Message.Contains("second conversion")&&a==9&&b==8,"conversion order including domain guards");
 }
 static void Randomized()
 {
  var rng=new Random(575006);
  for(int i=0;i<8000;i++)
  {
   int x=rng.Next(int.MinValue,int.MaxValue),y=rng.Next(int.MinValue,int.MaxValue);string value=x.ToString(CultureInfo.InvariantCulture)+","+y.ToString(CultureInfo.InvariantCulture);var ini=Ini(value);int a=~x,b=~y;
   Check(Read(ini,ref a,ref b)==1&&a==x&&b==y,"random distinct writes");
   a=~x;Check(Read(ini,ref a,ref a)==1&&a==x,"random alias write order");
  }
 }
 static void Main(){Sections();PairCases();DomainFailures();Randomized();Console.WriteLine($"PASS: {checks} assertions; actual ref writes, missing/partial/alias/truncation/domain failures, hash identities; momentum loader remains unimplemented");}
}
