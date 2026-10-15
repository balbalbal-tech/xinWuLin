using Jianxia2.Server.GS.WalkStep;
int checks=0;
void Check(int hp,int max,byte expected){if(Recovered_SourceHpPercent.Encode(hp,max)!=expected)throw new Exception($"percent {hp}/{max}");checks++;}
Check(100,100,100);Check(73,120,60);Check(9999,10000,99);Check(10000,10000,100);
Check(10000,10001,100);Check(9999,10001,99);Check(1,10001,0);Check(0,120,0);
Check(-1,100,255);Check(300,100,44);Check(101,100,101);Check(int.MaxValue,1,156);
Check(int.MinValue,100,0);Check(123,0,0);Check(123,-1,0);Check(1000000,1000000,100);
Console.WriteLine($"PASS {checks} source percent arithmetic checks");
