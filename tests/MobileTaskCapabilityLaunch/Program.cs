using Jianxia2.Client.Networking.MobileBootstrap;
int checks=0;
void Check(bool condition){if(!condition)throw new Exception("assert");checks++;}
Check(!MobileTaskValueNotificationLaunchOptions.Parse([],false));
Check(!MobileTaskValueNotificationLaunchOptions.Parse(["--other"],true));
Check(MobileTaskValueNotificationLaunchOptions.Parse([MobileTaskValueNotificationLaunchOptions.Flag],true));
foreach(var sample in new[]{new[]{MobileTaskValueNotificationLaunchOptions.Flag,MobileTaskValueNotificationLaunchOptions.Flag},new[]{MobileTaskValueNotificationLaunchOptions.Flag,"true"},new[]{MobileTaskValueNotificationLaunchOptions.Flag,"false"},new[]{"--mobile-task-value-notifications-v2"},new[]{"--mobile-task-value-notifications-v1=true"}}){bool rejected=false;try{MobileTaskValueNotificationLaunchOptions.Parse(sample,true);}catch(InvalidDataException){rejected=true;}Check(rejected);}
bool wrongMode=false;try{MobileTaskValueNotificationLaunchOptions.Parse([MobileTaskValueNotificationLaunchOptions.Flag],false);}catch(InvalidDataException){wrongMode=true;}Check(wrongMode);
Console.WriteLine($"PASS {checks} actual parser checks");
