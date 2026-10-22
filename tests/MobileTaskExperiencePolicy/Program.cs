using Jianxia2.BusinessHost.StarterStory;
int checks=0;
void Check(bool b){if(!b)throw new Exception("check"+checks);checks++;}
void Reject(long before,int amount,long max){try{StarterStoryMobileExperiencePolicy.Award(before,amount,max);throw new Exception("accepted");}catch(Exception e)when(e is InvalidDataException or OverflowException){checks++;}}
Check(StarterStoryMobileExperiencePolicy.Award(0,37,47)==37);
Check(StarterStoryMobileExperiencePolicy.Award(10,37,47)==47);
Check(StarterStoryMobileExperiencePolicy.Award(0,1,2_000_000_000)==1);
Check(StarterStoryMobileExperiencePolicy.Award(0,2_000_000_000,2_000_000_000)==2_000_000_000);
Reject(0,0,2_000_000_000);Reject(0,-1,2_000_000_000);Reject(0,int.MinValue,2_000_000_000);
Reject(0,int.MaxValue,2_000_000_000);Reject(-1,37,47);Reject(48,1,47);Reject(11,37,47);
Reject(long.MaxValue,1,long.MaxValue);Reject(0,1,-1);
Check(StarterStoryMobileExperiencePolicy.Award(10,37,47)-10==37);
Console.WriteLine("FINALPASS "+checks);
