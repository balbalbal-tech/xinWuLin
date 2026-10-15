using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;
void Check(bool v){if(!v)throw new Exception("launch assertion");checks++;}
void Reject(string[] args,bool mobile=true,bool equipment=true){try{MobileNpcDialogueLaunchOptions.Parse(args,mobile,equipment);}catch(InvalidDataException){checks++;return;}throw new Exception("launch accepted invalid flags");}
string flag=MobileNpcDialogueLaunchOptions.Flag;
Check(!MobileNpcDialogueLaunchOptions.Parse([],false,false));
Check(!MobileNpcDialogueLaunchOptions.Parse([],true,true));
Check(!MobileNpcDialogueLaunchOptions.Parse(["--mobile-repeated-v1"],true,true));
Check(MobileNpcDialogueLaunchOptions.Parse([flag],true,true));
Reject([flag],false,true);Reject([flag],true,false);Reject([flag,flag]);
Reject([flag,"true"]);Reject([flag,"false"]);Check(MobileNpcDialogueLaunchOptions.Parse([flag,"--business-port","5080"],true,true));
Reject([flag+"=true"]);Reject(["--mobile-npc-dialogue-v2"]);Reject(["--mobile-npc-dialogue-test"]);
Console.WriteLine($"PASS {checks} default-off NPC launch parser checks");
